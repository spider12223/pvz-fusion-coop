using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSunflower_new;

[BepInPlugin("com.solarsunflower.new.bepinex", "究极太阳神向日葵 SolarSunflower New (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	[HarmonyPatch]
	private class GetSunPatch
	{
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Board), "GetSun")]
		public static void Postfix(float count, bool save, Board __instance)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Invalid comparison between Unknown and I4
			int num = 50000;
			if (Lawnf.TravelAdvanced((AdvBuff)25))
			{
				num = 100000;
			}
			if (__instance.theSun < num)
			{
				return;
			}
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if ((int)allPlant.thePlantType == 1662)
				{
					SolarSunflower component = ((Component)(object)allPlant).GetComponent<SolarSunflower>();
					if (component.State == SolarSunflower.StateType.Light)
					{
						component.Monitor++;
					}
				}
			}
		}
	}

	[HarmonyPatch]
	private class SunflowerPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Producer), "ProduceSun")]
		private static bool Prefix(Producer __instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)((Plant)__instance).thePlantType != 1662)
			{
				return true;
			}
			CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 1, 0, ((Entity)__instance).axis.position, false);
			CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 1, 0, ((Entity)__instance).axis.position, false);
			SolarSunflower component = ((Component)(object)__instance).GetComponent<SolarSunflower>();
			if (component == null)
			{
				return true;
			}
			component.Monitor += 2;
			if (component.State != SolarSunflower.StateType.Feather)
			{
				return false;
			}
			int num = 2;
			if (Board.Instance.theSun < 15000)
			{
				num = 3;
			}
			for (int i = 0; i < num; i++)
			{
				CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 1, 0, ((Entity)__instance).axis.position, false);
				CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 1, 0, ((Entity)__instance).axis.position, false);
				component.Monitor += 2;
			}
			return false;
		}
	}

	public class SolarSunflower : MonoBehaviour
	{
		public enum StateType
		{
			Light,
			Feather
		}

		public const int PlantId = 1662;

		private readonly int _lightId = Animator.StringToHash("Light");

		private readonly int _featherId = Animator.StringToHash("Feather");

		public Animator anim;

		private StateType _state;

		private int _monitor;

		private const float IntensifierSolarTime = 2f;

		private float _intensifierSolarTimer = 2f;

		private const float CreateSolarTime = 30f;

		private float _createSolarTimer = 30f;

		private bool _isCreatorSolar;

		private static bool IsCreatedSolarCreator;

		private TextMeshPro _monitorText;

		private TextMeshPro _monitorTextShadow;

		private TextMeshPro _solarEnergyText;

		private TextMeshPro _solarEnergyTextShadow;

		private float _initRetryTimer;

		private const float InitRetryInterval = 0.5f;

		private bool _textHeadPositionAdjusted;

		public StateType State
		{
			get
			{
				return _state;
			}
			set
			{
				_state = value;
				Animator animator = anim;
				if (!(animator == null))
				{
					animator.SetTrigger((value == StateType.Light) ? _lightId : _featherId);
				}
			}
		}

		public int Monitor
		{
			get
			{
				return _monitor;
			}
			set
			{
				_monitor = value;
				UpdateText();
				LogDebug("======== Debug(Monitor) ========");
				LogDebug($"Add Monitor : {value}. Monitor is {_monitor} now.");
			}
		}

		private Plant Plant => (Plant)(object)GetComponent<SunFlower>();

		public static void CreateSolar()
		{
			if (!(UnityEngine.Object)(object)Solar.Instance)
			{
				GameObject original = GameAPP.itemPrefab[46];
				Vector3 position = new Vector3(-25f, 33f, 0f);
				Solar component = UnityEngine.Object.Instantiate(original, position, Quaternion.identity, ((Component)(object)GameAPP.board.GetComponent<Board>()).transform).GetComponent<Solar>();
				component.SetDamage();
				GameAPP.PlaySound(95, 0.5f, 1f);
				Solar.Instance = component;
				component.deathTime = 30f;
				EnsureEnhanceSolar(component);
			}
			else
			{
				Solar instance = Solar.Instance;
				instance.deathTime += 32f;
				if (((Component)(object)Solar.Instance).TryGetComponent(out EnhanceSolar component2))
				{
					component2.energy += 5;
				}
				else
				{
					EnsureEnhanceSolar(Solar.Instance);
				}
			}
		}

		public void Start()
		{
			if (!IsCreatedSolarCreator)
			{
				IsCreatedSolarCreator = true;
				_isCreatorSolar = true;
			}
			anim = GetComponent<Animator>();
			InitText();
		}

		private void Update()
		{
			if (IsInGame())
			{
				InitText();
				if ((UnityEngine.Object)(object)Solar.Instance != null)
				{
					EnsureEnhanceSolar(Solar.Instance);
				}
				UpdateIntensifierSolarTimer();
				UpdateCreateSolarTimer();
				UpdateSolarEnergyText();
			}
		}

		private void UpdateIntensifierSolarTimer()
		{
			if (_intensifierSolarTimer <= 0f)
			{
				_intensifierSolarTimer = 2f;
				if (!(EnhanceSolar.Instance == null))
				{
					if (HasGoldenShineBuff() && Board.Instance.theSun > 15000)
					{
						float num = (float)Board.Instance.theSun * 0.005f;
						Board.Instance.UseSun((float)Mathf.CeilToInt(num));
						EnhanceSolar.Instance.energy += Mathf.CeilToInt(num / 2f);
						LogDebug($"Add {Mathf.CeilToInt(num / 2f)} to solar");
					}
					if ((bool)(UnityEngine.Object)(object)Solar.Instance && Monitor >= 5)
					{
						Monitor -= 5;
						EnhanceSolar.Instance.energy += 10;
						LogDebug("Add 10 to solar");
					}
				}
			}
			else
			{
				_intensifierSolarTimer -= Time.deltaTime;
			}
		}

		private void UpdateCreateSolarTimer()
		{
			if (_isCreatorSolar)
			{
				if (_createSolarTimer <= 0f)
				{
					_createSolarTimer = 30f;
					CreateSolar();
				}
				else
				{
					_createSolarTimer -= Time.deltaTime;
				}
			}
		}

		private Transform ResolveTextHead()
		{
			if (!(UnityEngine.Object)(object)Plant)
			{
				return null;
			}
			try
			{
				if (_healthSliderProperty == null)
				{
					_healthSliderProperty = ((object)Plant).GetType().GetProperty("healthSlider");
				}
				if (_healthSliderProperty != null)
				{
					object value = _healthSliderProperty.GetValue(Plant);
					if (value != null)
					{
						if (_textHeadProperty == null)
						{
							_textHeadProperty = value.GetType().GetProperty("textHead");
						}
						if (_textHeadProperty != null)
						{
							Transform transform = _textHeadProperty.GetValue(value) as Transform;
							if (transform != null)
							{
								return transform;
							}
						}
						Component component = value as Component;
						if (component != null)
						{
							Transform transform2 = component.transform.Find("Background");
							if (transform2 != null)
							{
								return transform2;
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Transform transform3 = ((Component)(object)Plant).transform.Find("textHead");
				if (transform3 == null)
				{
					transform3 = ((Component)(object)Plant).transform.Find("TextHead");
				}
				return transform3 ?? ((Component)(object)Plant).transform;
			}
			catch
			{
				return ((Component)(object)Plant).transform;
			}
		}

		private TextMeshPro CreatePlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
		{
			if (anchor == null)
			{
				return null;
			}
			try
			{
				if (_setPlantTextMethod == null)
				{
					_setPlantTextMethod = ((object)Plant).GetType().GetMethod("SetPlantText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				}
				if (_setPlantTextMethod != null)
				{
					object? obj = _setPlantTextMethod.Invoke(Plant, new object[6] { name, color, offset, anchor, text, order });
					TextMeshPro val = (TextMeshPro)((obj is TextMeshPro) ? obj : null);
					if (val != null)
					{
						ConfigurePlantText(val, color, offset, order);
						return val;
					}
				}
			}
			catch
			{
			}
			return TrySetPlantText(name, color, offset, anchor, text, order);
		}

		private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
		{
			if (anchor == null)
			{
				return null;
			}
			try
			{
				Transform transform = anchor.Find(name);
				TextMeshPro val;
				if (transform != null)
				{
					val = transform.GetComponent<TextMeshPro>();
					if ((UnityEngine.Object)(object)val == null)
					{
						return null;
					}
				}
				else
				{
					GameObject gameObject = new GameObject(name);
					gameObject.transform.SetParent(anchor, worldPositionStays: false);
					val = gameObject.AddComponent<TextMeshPro>();
					((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				}
				((TMP_Text)val).text = text;
				ConfigurePlantText(val, color, offset, order);
				return val;
			}
			catch
			{
				return null;
			}
		}

		private void ConfigurePlantText(TextMeshPro textMeshPro, Color color, Vector2 offset, int order)
		{
			if ((UnityEngine.Object)(object)textMeshPro == null)
			{
				return;
			}
			try
			{
				if ((UnityEngine.Object)(object)GameAPP.font != null)
				{
					((TMP_Text)textMeshPro).font = GameAPP.font;
				}
				((TMP_Text)textMeshPro).fontSize = 2.8f;
				((Graphic)(object)textMeshPro).color = color;
				textMeshPro.sortingOrder = order;
				((TMP_Text)textMeshPro).enableWordWrapping = false;
				((Graphic)(object)textMeshPro).raycastTarget = false;
				textMeshPro.transform.localPosition = new Vector3(offset.x, offset.y, textMeshPro.transform.localPosition.z);
			}
			catch
			{
			}
		}

		private void InitText()
		{
			if (!(UnityEngine.Object)(object)Plant)
			{
				return;
			}
			Transform transform = ResolveTextHead();
			if (transform == null)
			{
				return;
			}
			if (!_textHeadPositionAdjusted)
			{
				transform.position = new Vector3(transform.position.x, transform.position.y + 0.55f, 0f);
				_textHeadPositionAdjusted = true;
			}
			if ((bool)(UnityEngine.Object)(object)_monitorText && (bool)(UnityEngine.Object)(object)_monitorTextShadow && (bool)(UnityEngine.Object)(object)_solarEnergyText && (bool)(UnityEngine.Object)(object)_solarEnergyTextShadow)
			{
				ApplyPlantTextStyle();
				return;
			}
			try
			{
				if (!(UnityEngine.Object)(object)_monitorText)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
					defaultInterpolatedStringHandler.AppendLiteral("Energy:");
					defaultInterpolatedStringHandler.AppendFormatted(Monitor);
					_monitorText = CreatePlantText("SolarSunflowerMonitor", PlantTextGoldColor, MonitorTextOffset, transform, defaultInterpolatedStringHandler.ToStringAndClear(), 20);
				}
				if (!(UnityEngine.Object)(object)_monitorTextShadow)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
					defaultInterpolatedStringHandler2.AppendLiteral("Energy:");
					defaultInterpolatedStringHandler2.AppendFormatted(Monitor);
					_monitorTextShadow = CreatePlantText("SolarSunflowerMonitorShadow", Color.black, MonitorTextShadowOffset, transform, defaultInterpolatedStringHandler2.ToStringAndClear(), 19);
				}
				if (!(UnityEngine.Object)(object)_solarEnergyText)
				{
					_solarEnergyText = CreatePlantText("SolarSunflowerEnergy", PlantTextGoldColor, SolarEnergyTextOffset, transform, "Solar energy: none", 20);
				}
				if (!(UnityEngine.Object)(object)_solarEnergyTextShadow)
				{
					_solarEnergyTextShadow = CreatePlantText("SolarSunflowerEnergyShadow", Color.black, SolarEnergyTextShadowOffset, transform, "Solar energy: none", 19);
				}
				ApplyPlantTextStyle();
			}
			catch
			{
			}
		}

		private void ApplyPlantTextStyle()
		{
			ApplySinglePlantTextStyle(_monitorText, PlantTextGoldColor, MonitorTextOffset, 20);
			ApplySinglePlantTextStyle(_monitorTextShadow, Color.black, MonitorTextShadowOffset, 19);
			ApplySinglePlantTextStyle(_solarEnergyText, PlantTextGoldColor, SolarEnergyTextOffset, 20);
			ApplySinglePlantTextStyle(_solarEnergyTextShadow, Color.black, SolarEnergyTextShadowOffset, 19);
		}

		private void ApplySinglePlantTextStyle(TextMeshPro text, Color color, Vector2 offset, int order)
		{
			ConfigurePlantText(text, color, offset, order);
		}

		private void UpdateText()
		{
			if (!(UnityEngine.Object)(object)_monitorText || !(UnityEngine.Object)(object)_monitorTextShadow)
			{
				InitText();
			}
			if ((bool)(UnityEngine.Object)(object)Plant && IsInGame() && !((UnityEngine.Object)(object)_monitorText == null) && !((UnityEngine.Object)(object)_monitorTextShadow == null))
			{
				((TMP_Text)_monitorText).text = $"Energy:{Monitor}";
				((TMP_Text)_monitorTextShadow).text = $"Energy:{Monitor}";
				ApplyPlantTextStyle();
			}
		}

		private void UpdateSolarEnergyText()
		{
			if (!(UnityEngine.Object)(object)_solarEnergyText && !(UnityEngine.Object)(object)_solarEnergyTextShadow)
			{
				InitText();
			}
			if ((bool)(UnityEngine.Object)(object)Plant && IsInGame() && ((bool)(UnityEngine.Object)(object)_solarEnergyText || (bool)(UnityEngine.Object)(object)_solarEnergyTextShadow))
			{
				if (EnhanceSolar.Instance == null)
				{
					((TMP_Text)_solarEnergyText).text = "Solar energy: none";
					((TMP_Text)_solarEnergyTextShadow).text = "Solar energy: none";
					ApplyPlantTextStyle();
					return;
				}
				((TMP_Text)_solarEnergyText).text = $"Solar energy:{EnhanceSolar.Instance.energy}";
				((TMP_Text)_solarEnergyTextShadow).text = $"Solar energy:{EnhanceSolar.Instance.energy}";
				ApplyPlantTextStyle();
			}
		}

		private void OnDestroy()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Invalid comparison between Unknown and I4
			if (_isCreatorSolar)
			{
				IsCreatedSolarCreator = false;
			}
			if (!IsInGame() || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && (int)item.thePlantType == 1662 && ((Component)(object)item).TryGetComponent(out SolarSunflower component))
				{
					component._isCreatorSolar = true;
					IsCreatedSolarCreator = true;
					break;
				}
			}
		}
	}

	[HarmonyPatch(typeof(Lawnf), "GetPlantCount", new Type[]
	{
		typeof(PlantType),
		typeof(Board)
	})]
	public static class LawnfGetPlantCountPatch
	{
		[HarmonyPostfix]
		public static void Postfix(ref PlantType theSeedType, ref int __result)
		{
			if ((int)theSeedType == 26)
			{
				__result += Lawnf.GetPlantCount((PlantType)1662, Board.Instance);
			}
		}
	}

	[HarmonyPatch(typeof(Solar))]
	public static class SolarPatch
	{
		[HarmonyPostfix]
		[HarmonyPatch("Awake")]
		public static void AwakePostfix(Solar __instance)
		{
			TryAttachEnhanceSolar(__instance);
		}
	}

	public class EnhanceSolar : MonoBehaviour
	{
		public static EnhanceSolar Instance;

		private const float BombCoolDown = 10f;

		private float _bombTimer = 10f;

		private const float BombInterval = 0.2f;

		private float _bombIntervalTimer = 0.2f;

		private bool _isBombing;

		private int _currentBombColumn;

		private const int EnergyCeiling = 5000;

		[NonSerialized]
		private int _energy = 1;

		private const float LossEnergyInterval = 3f;

		private float _lossEnergyTimer = 3f;

		private const float PassiveEnergyInterval = 5f;

		private float _passiveEnergyTimer = 5f;

		private const float ScanSunInterval = 1f;

		private float _scanSunTimer = 1f;

		public int energy
		{
			get
			{
				if (_energy <= 0)
				{
					_energy = 1;
				}
				return _energy;
			}
			set
			{
				_energy = ((value <= 0) ? 1 : value);
				if (_energy <= 0)
				{
					_energy = 1;
				}
			}
		}

		public EnhanceSolar()
		{
			_energy = 1;
			Instance = this;
		}

		public void AddEnergy(int amount)
		{
			if (_energy <= 0)
			{
				_energy = 1;
			}
			int num = _energy + amount;
			if (num <= 0)
			{
				num = 1;
			}
			_energy = num;
			if (_energy <= 0)
			{
				_energy = 1;
			}
		}

		public void Awake()
		{
			Instance = this;
			if (energy <= 0)
			{
				energy = 1;
			}
		}

		public void Start()
		{
			if (Instance == null || Instance == this)
			{
				Instance = this;
			}
			else if (!Instance.gameObject || !Instance.enabled)
			{
				Instance = this;
			}
			if (energy <= 0)
			{
				energy = 1;
			}
		}

		public void OnDestroy()
		{
			Instance = null;
		}

		private void Update()
		{
			if (!IsInGame())
			{
				return;
			}
			if (Instance == null || Instance != this)
			{
				Instance = this;
			}
			if (_energy <= 0)
			{
				_energy = 1;
			}
			if (energy <= 0)
			{
				_energy = 1;
				energy = 1;
			}
			UpdateBomb();
			if (Input.GetKey(KeyCode.T))
			{
				LogDebug($"Energy : {energy}");
			}
			if (_energy <= 1 && Time.frameCount % 10 == 0)
			{
				AddEnergy(1);
			}
			UpdatePassiveEnergy();
			UpdateEnergyFromSunsOnBoard();
			UpdateLossEnergy();
			UpdateStarGodUnitySolar();
			_bombTimer -= Time.deltaTime;
			if (_bombTimer <= 0f)
			{
				_bombTimer = 10f;
				if (HasArtificialSunBuff())
				{
					_bombTimer *= 0.5f;
				}
				StartBomb();
			}
		}

		private void UpdatePassiveEnergy()
		{
			_passiveEnergyTimer -= Time.deltaTime;
			if (!(_passiveEnergyTimer > 0f))
			{
				_passiveEnergyTimer = 5f;
				AddEnergy(5);
			}
		}

		private void UpdateEnergyFromSunsOnBoard()
		{
			_scanSunTimer -= Time.deltaTime;
			if (_scanSunTimer > 0f)
			{
				return;
			}
			_scanSunTimer = 1f;
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			int num = 0;
			try
			{
				foreach (GameObject item in UnityEngine.Object.FindObjectsOfType<GameObject>())
				{
					if (item != null && item.activeInHierarchy && item.name.Contains("Sun") && item.name.Contains("Clone") && item.transform.parent != null && (item.transform.parent == ((Component)(object)Board.Instance).transform || item.transform.IsChildOf(((Component)(object)Board.Instance).transform)))
					{
						num++;
					}
				}
			}
			catch
			{
			}
			if (num > 0)
			{
				AddEnergy(num);
			}
		}

		private void UpdateStarGodUnitySolar()
		{
			if (HasStarGodUnityActive() && !((UnityEngine.Object)(object)Solar.Instance == null))
			{
				Solar.Instance.deathTime = 999999f;
			}
		}

		private void UpdateLossEnergy()
		{
			_lossEnergyTimer -= Time.deltaTime;
			if (_lossEnergyTimer > 0f)
			{
				return;
			}
			int num = energy;
			if (num > 1000)
			{
				float num2 = ((num > 5000) ? 0.3f : 0.15f);
				energy -= Mathf.CeilToInt((float)energy * num2);
				if (energy <= 1000)
				{
					energy = 1000;
				}
				_lossEnergyTimer = 3f;
			}
		}

		private void StartBomb()
		{
			LogDebug("Enhance solar attack!");
			_isBombing = true;
			_currentBombColumn = 0;
			_bombIntervalTimer = 0.2f;
			SpawnBombEffectsForColumn(0);
		}

		private void SpawnBombEffectsForColumn(int column)
		{
			for (int i = 0; i < 6; i++)
			{
				float x = (float)column - 5f;
				float y = (float)(i - 2) * 1.5f - 1f;
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(x, y), i, true);
				TrySpawnSolarBombEffect(new Vector3(x, y, 0f));
			}
		}

		private void TrySpawnSolarBombEffect(Vector3 position)
		{
			try
			{
				Solar component = GetComponent<Solar>();
				if ((UnityEngine.Object)(object)component != null && component.solarBomb != null)
				{
					UnityEngine.Object.Instantiate(component.solarBomb, position, Quaternion.identity, ((Component)(object)component).transform);
				}
			}
			catch
			{
			}
		}

		private void UpdateBomb()
		{
			if (energy > 5000 && !HasUncappedSolarEnergy())
			{
				energy = 5000;
			}
			if (!_isBombing)
			{
				return;
			}
			_bombIntervalTimer -= Time.deltaTime;
			if (_bombIntervalTimer > 0f)
			{
				return;
			}
			_bombIntervalTimer = 0.2f;
			if (_currentBombColumn > 14)
			{
				_isBombing = false;
				return;
			}
			LogDebug("======== Debug(Solar) ========");
			int num;
			if (HasArtificialSunBuff())
			{
				if (energy > 5000)
				{
					num = 20000 + energy - 5000;
				}
				else
				{
					num = ((energy > 1000) ? (10000 + Mathf.FloorToInt((float)(energy - 1000) / 2f) * 5) : (energy * 10));
				}
			}
			else
			{
				num = ((energy > 1000) ? (10000 + Mathf.FloorToInt((float)(energy - 1000) / 2f) * 5) : (energy * 10));
			}
			if (HasArtificialSunBuff())
			{
				num *= 3;
			}
			if (HasStarGodUnityActive())
			{
				num *= 5;
			}
			if (Input.GetKey(KeyCode.T))
			{
				LogDebug($"Damage : {num}");
			}
			for (int i = 0; i < 6; i++)
			{
				float x = (float)_currentBombColumn - 5f;
				float y = (float)(i - 2) * 1.5f - 1f;
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(x, y), i, true);
				TrySpawnSolarBombEffect(new Vector3(x, y, 0f));
				LayerMask layerMask = 128;
				Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(x, y), 2f, layerMask);
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].gameObject.TryGetComponent<Zombie>(out var component))
					{
						component.TakeDamage((DamageType)10, num, (PlantType)(-1));
					}
				}
				if (HasArtificialSunBuff())
				{
					CreateItem.Instance.SetCoin(Mathf.FloorToInt((float)_currentBombColumn / 1.5f), i, 1, 0, new Vector3(x, y), false);
				}
			}
			_currentBombColumn++;
			LogDebug($"Bomb column: {_currentBombColumn}");
		}
	}

	private static readonly bool IsDebugging;

	public static int BuffGoldenShineId = -1;

	public static int BuffArtificialSunId = -1;

	public const string BuffGoldenShineText = "金光闪闪：太阳在场时，究极太阳神向日葵使太阳每1秒会消耗超过15000阳光的0.5%部分，使下次太阳的伤害增加（10x消耗阳光）的伤害，给太阳增加（0.5x消耗阳光）的能量。";

	public const string BuffArtificialSunText = "人造太阳：太阳的获取能量效率x3,太阳产生的爆炸会产生阳光。";

	private const int StarGodUnityAdvBuffId = 45;

	private static readonly Color PlantTextGoldColor = new Color(1f, 0.84f, 0f);

	private static readonly Vector2 MonitorTextOffset = new Vector2(0f, 0.2f);

	private static readonly Vector2 MonitorTextShadowOffset = new Vector2(0.02f, 0.18f);

	private static readonly Vector2 SolarEnergyTextOffset = new Vector2(0f, -0.35f);

	private static readonly Vector2 SolarEnergyTextShadowOffset = new Vector2(0.02f, -0.37f);

	private const float TextHeadRaise = 0.55f;

	private const float PlantTextFontSize = 2.8f;

	private static PropertyInfo _healthSliderProperty;

	private static PropertyInfo _textHeadProperty;

	private static MethodInfo _setPlantTextMethod;

	public override void Load()
	{
		Log.LogInfo("SolarSunflower_new_BepInEx: 开始加载插件...");
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<SolarSunflower>();
			ClassInjector.RegisterTypeInIl2Cpp<EnhanceSolar>();
			Log.LogInfo("SolarSunflower_new_BepInEx: 卸载所有已加载的 AssetBundle 以避免冲突...");
			AssetBundle.UnloadAllAssetBundles(unloadAllObjects: false);
			AssetBundle assetBundle = null;
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "solarsunflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
				Log.LogInfo("SolarSunflower_new_BepInEx: 成功从嵌入资源加载资源包");
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(55, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("SolarSunflower_new_BepInEx: 从嵌入资源加载 solarsunflower 失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			if (assetBundle == null)
			{
				string text = null;
				try
				{
					string location = System.Reflection.Assembly.GetExecutingAssembly().Location;
					if (!string.IsNullOrEmpty(location))
					{
						string directoryName = Path.GetDirectoryName(location);
						if (!string.IsNullOrEmpty(directoryName))
						{
							text = Path.Combine(directoryName, "SolarSunflower_new_BepInEx.solarsunflower");
						}
					}
					if (!string.IsNullOrEmpty(text) && File.Exists(text))
					{
						ManualLogSource log2 = Log;
						bool isEnabled2 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(40, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SolarSunflower_new_BepInEx: 从指定路径加载资源包: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
						}
						log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						assetBundle = AssetBundle.LoadFromFile(text);
						if (assetBundle != null)
						{
							Log.LogInfo("SolarSunflower_new_BepInEx: 成功从指定路径加载资源包");
						}
					}
					else
					{
						Log.LogInfo("SolarSunflower_new_BepInEx: 插件目录未找到 SolarSunflower_new_BepInEx.solarsunflower，继续尝试 Mods 等通用路径。");
					}
				}
				catch (Exception ex2)
				{
					ManualLogSource log3 = Log;
					bool isEnabled3 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(42, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("SolarSunflower_new_BepInEx: 从指定路径加载资源包失败: ");
						bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
					}
					log3.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
				}
			}
			if (assetBundle == null)
			{
				System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>
				{
					Application.streamingAssetsPath + "/Mods/solarsunflower",
					Application.streamingAssetsPath + "/Mods/SolarSunflower.solarsunflower",
					Application.dataPath + "/StreamingAssets/Mods/solarsunflower",
					Application.dataPath + "/StreamingAssets/Mods/SolarSunflower.solarsunflower"
				};
				try
				{
					string directoryName2 = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
					if (!string.IsNullOrEmpty(directoryName2))
					{
						list.Add(Path.Combine(directoryName2, "solarsunflower"));
						list.Add(Path.Combine(directoryName2, "SolarSunflower.solarsunflower"));
					}
				}
				catch
				{
				}
				foreach (string item in list)
				{
					try
					{
						if (!File.Exists(item))
						{
							continue;
						}
						ManualLogSource log4 = Log;
						bool isEnabled4 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(40, 1, ref isEnabled4);
						if (isEnabled4)
						{
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("SolarSunflower_new_BepInEx: 尝试从文件加载资源包: ");
							bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(item);
						}
						log4.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
						assetBundle = AssetBundle.LoadFromFile(item);
						if (assetBundle != null)
						{
							ManualLogSource log5 = Log;
							bool isEnabled5 = true;
							bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(42, 1, ref isEnabled5);
							if (isEnabled5)
							{
								bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("SolarSunflower_new_BepInEx: 成功从文件路径加载资源包: ");
								bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(item);
							}
							log5.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
							break;
						}
					}
					catch (Exception ex3)
					{
						ManualLogSource log6 = Log;
						bool isEnabled6 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(38, 2, ref isEnabled6);
						if (isEnabled6)
						{
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("SolarSunflower_new_BepInEx: 资源包加载失败 ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(item);
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(": ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
						}
						log6.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
					}
				}
			}
			if (!(assetBundle == null))
			{
				CustomCore.RegisterSuperSkill(1662, (Plant _) => 1000, (Plant plant) =>
				{
					SolarSunflower component = ((Component)(object)plant).GetComponent<SolarSunflower>();
					component.State = ((component.State == SolarSunflower.StateType.Light) ? SolarSunflower.StateType.Feather : SolarSunflower.StateType.Light);
					SolarSunflower.CreateSolar();
				});
				CustomCore.AddFusion(934, 26, 1662);
				CustomCore.AddFusion(934, 1662, 26);
				CustomCore.RegisterCustomPlant<SunFlower, SolarSunflower>(1662, assetBundle.GetAsset<GameObject>("SunflowerPrefab"), assetBundle.GetAsset<GameObject>("SunflowerPreview"), new System.Collections.Generic.List<(int, int)>
				{
					(934, 1),
					(1, 934)
				}, 0f, 5f, 0, 300, 10f, 425);
				CustomCore.AddPlantAlmanacStrings(1662, "Ultimate Solar Sunflower(" + 1662 + ")", "Energy-refund sunflower that periodically supplies a steady stream of sun.\n\nAuthors: 梧萱梦汐X (remake), 小小青云呀\n\n<color=#3D1400>Unlock:</color><color=red>Drawn from the Travel mode recipe pool</color>\n<color=#3D1400>Conversion recipe:</color><color=red>Cabbage ←→ Sunflower</color>\n<color=#3D1400>Sun output:</color><color=red>100 / 5 s</color>\n<color=#3D1400>Traits:</color><color=red>①Each sun produced stores 2 energy\n②Every 30 s, summons a Sun\n③Wing state: each sun produced yields 2 extra suns; 3 extra if sun is below 15000\n④Radiant state: each sun overflowing the cap stores 1 energy\n<color=#3D1400>Solar energy:</color><color=red>①Cap 5000\n②While energy is above 1000, loses 15% every 3 s</color>\n<color=#3D1400>Sun:</color><color=red>①Same mechanics as Ultimate Solar Cabbage\n②While on field, every 2 s consumes 5 energy to charge the Sun by 10\n③Every 10 s, explodes the whole field for (energy up to 1000 ×10) + (energy above 1000 ×2.5) damage</color>\n<color=#3D1400>Ultimate:</color><color=red>Costs 1000 money, 2 s cooldown. Summons a Sun and switches state: Wing ←→ Radiant</color>\n<color=#3D1400>Trait 1: </color><color=red>Golden Shine: while a Sun is present, every 1 s consumes 0.5% of the sun above 15000 from the Sun; the next Sun's damage increases by (10x sun consumed), and the Sun gains (0.5x sun consumed) energy.</color>\n<color=#3D1400>Trait 2: </color><color=red>Artificial Sun: Sun energy gain efficiency x3; Sun explosions produce sun.</color>\n<color=#3D1400>Linked trait:</color><color=red>Star God Unity: when there are at least 10 Ultimate Starfruit Emperors (and variants) and at least 10 Ultimate Solar Cabbages (and Ultimate Solar Sunflowers): Sun lasts indefinitely and deals x5 damage, Sun energy has no cap, and excess energy loses an extra 15% every 3 s</color>\n\n\"We spend our lives watching the sun, seeing it rise and set, its light passing through the air onto the endless land. Even on cloudy or rainy days the sun watches over us and our growth, like the creator of all plants.\" The Ultimate Solar Sunflower is the sunflower closest to the sun. They guided plants to study the sun and co-wrote a series of books, We and the Sun Are One and Plants from the Sun's Perspective, which were widely acclaimed. \"We are not a sect. We just want everyone to know and understand the sun. Water is the source of life; the sun is the foundation of life.\" The Ultimate Solar Sunflower always carries a heavy pack and travels the world, never stopping, just like the sun, day after day.");
				RegisterTravelBuffs();
				assetBundle.Unload(unloadAllLoadedObjects: false);
				Log.LogInfo("SolarSunflower_new_BepInEx: 插件加载完成");
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 2, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SolarSunflower_new_BepInEx: 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex4.StackTrace);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void LogDebug(string message)
	{
		if (IsDebugging)
		{
			Debug.Log(message);
		}
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			int num = AllocateNextAdvancedBuffId();
			int buffId = AllocateNextAdvancedBuffId(num + 1);
			BuffGoldenShineId = RegisterCustomBuffCompat("金光闪闪：太阳在场时，究极太阳神向日葵使太阳每1秒会消耗超过15000阳光的0.5%部分，使下次太阳的伤害增加（10x消耗阳光）的伤害，给太阳增加（0.5x消耗阳光）的能量。", (BuffType)1, () => true, num, (PlantType)1662, 1, BuffBgType.Day, (ZombieType)(-1), 0, (PlantType)(-1), isLink: false);
			BuffArtificialSunId = RegisterCustomBuffCompat("人造太阳：太阳的获取能量效率x3,太阳产生的爆炸会产生阳光。", (BuffType)1, () => true, buffId, (PlantType)1662, 1, BuffBgType.Day, (ZombieType)(-1), 0, (PlantType)(-1), isLink: false);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(55, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SolarSunflower_new_BepInEx: 词条注册完成 - 金光闪闪 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(BuffGoldenShineId);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 人造太阳 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(BuffArtificialSunId);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SolarSunflower_new_BepInEx: 注册旅行词条失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static int RegisterCustomBuffCompat(string text, BuffType buffType, Func<bool> unlock, int buffId, PlantType plantType, int level, BuffBgType bgType, ZombieType zombieType, int cost, PlantType targetPlantType, bool isLink)
	{
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			MethodInfo[] methods = typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!string.Equals(methodInfo.Name, "RegisterCustomBuff", StringComparison.Ordinal))
				{
					continue;
				}
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length < 3)
				{
					continue;
				}
				object[] array = new object[parameters.Length];
				bool flag = true;
				for (int j = 0; j < parameters.Length; j++)
				{
					ParameterInfo obj = parameters[j];
					string text2 = obj.Name ?? string.Empty;
					Type parameterType = obj.ParameterType;
					if (parameterType == typeof(string))
					{
						array[j] = text;
					}
					else if (parameterType == typeof(BuffType))
					{
						array[j] = buffType;
					}
					else if (parameterType == typeof(Func<bool>))
					{
						array[j] = unlock;
					}
					else if (parameterType == typeof(int))
					{
						if (text2.IndexOf("buff", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("id", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							array[j] = buffId;
						}
						else if (text2.IndexOf("level", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							array[j] = level;
						}
						else if (text2.IndexOf("cost", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("price", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							array[j] = cost;
						}
						else if (text2.IndexOf("id", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							array[j] = buffId;
						}
						else
						{
							array[j] = 0;
						}
					}
					else if (parameterType == typeof(bool))
					{
						array[j] = isLink;
					}
					else if (parameterType == typeof(BuffBgType))
					{
						array[j] = bgType;
					}
					else if (parameterType == typeof(ZombieType))
					{
						array[j] = zombieType;
					}
					else
					{
						if (!(parameterType == typeof(PlantType)))
						{
							flag = false;
							break;
						}
						if (text2.IndexOf("target", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							array[j] = targetPlantType;
						}
						else
						{
							array[j] = plantType;
						}
					}
				}
				if (flag)
				{
					object obj2 = methodInfo.Invoke(null, array);
					if (obj2 is int)
					{
						return (int)obj2;
					}
				}
			}
		}
		catch
		{
		}
		return CustomCore.RegisterCustomBuff(text, buffType, unlock, buffId, plantType, level, bgType, zombieType, cost, targetPlantType, isLink);
	}

	private static int AllocateNextAdvancedBuffId(int startFrom = 1000)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
		try
		{
			if (CustomCore.CustomAdvancedBuffs != null)
			{
				foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
				{
					hashSet.Add(customAdvancedBuff.Key);
				}
			}
		}
		catch
		{
		}
		try
		{
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string> advancedBuffsText = TravelDictionary.advancedBuffsText;
			if (advancedBuffsText != null)
			{
				foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, string> item in advancedBuffsText)
				{
					hashSet.Add((int)item.Key);
				}
			}
		}
		catch
		{
		}
		int i;
		for (i = Math.Max(startFrom, 1); hashSet.Contains(i); i++)
		{
		}
		return i;
	}

	private static int GetBuffIdByText(string text)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected I4, but got Unknown
		try
		{
			if (CustomCore.CustomAdvancedBuffs != null)
			{
				foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
				{
					if (customAdvancedBuff.Value.Item2 == text)
					{
						return customAdvancedBuff.Key;
					}
				}
			}
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string> advancedBuffsText = TravelDictionary.advancedBuffsText;
			if (advancedBuffsText != null)
			{
				foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, string> item in advancedBuffsText)
				{
					if (item.Value == text)
					{
						return (int)item.Key;
					}
				}
			}
			return -1;
		}
		catch
		{
			return -1;
		}
	}

	public static bool HasGoldenShineBuff()
	{
		int num = ((BuffGoldenShineId >= 0) ? BuffGoldenShineId : GetBuffIdByText("Golden Glow: While suns are on the field, the Ultimate Sun God Sunflower consumes 0.5% of the sun amount above 15000 every 1 second. This increases the damage of the next sun by (10x the consumed sun) and gives the sun (0.5x the consumed sun) of energy."));
		if (num < 0)
		{
			return false;
		}
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)num);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasArtificialSunBuff()
	{
		int num = ((BuffArtificialSunId >= 0) ? BuffArtificialSunId : GetBuffIdByText("Artificial Sun: sun energy gain efficiency ×3; explosions caused by the sun produce sun."));
		if (num < 0)
		{
			return false;
		}
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)num);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasStarGodUnityActive()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			if (!Lawnf.TravelAdvanced((AdvBuff)45))
			{
				return false;
			}
			int plantCount = Lawnf.GetPlantCount((PlantType)934, Board.Instance);
			int plantCount2 = Lawnf.GetPlantCount((PlantType)26, Board.Instance);
			return plantCount >= 10 && plantCount2 >= 10;
		}
		catch
		{
			return false;
		}
	}

	private static bool HasUncappedSolarEnergy()
	{
		if (!HasArtificialSunBuff())
		{
			return HasStarGodUnityActive();
		}
		return true;
	}

	private AssetBundle TryFindLoadedAssetBundle()
	{
		return null;
	}

	private static bool IsInGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)GameAPP.theGameStatus == 0;
	}

	private static void TryAttachEnhanceSolar(Solar solar)
	{
		if (!((UnityEngine.Object)(object)solar == null) && !((UnityEngine.Object)(object)Board.Instance == null) && (Board.Instance.ObjectExist<SolarSunflower>() || Lawnf.GetPlantCount((PlantType)1662, Board.Instance) > 0))
		{
			EnsureEnhanceSolar(solar);
		}
	}

	private static void EnsureEnhanceSolar(Solar solar)
	{
		if (!((UnityEngine.Object)(object)solar == null) && !((Component)(object)solar).TryGetComponent(out EnhanceSolar _))
		{
			((UnityEngine.Object)(object)solar).AddComponent<EnhanceSolar>();
		}
	}
}
