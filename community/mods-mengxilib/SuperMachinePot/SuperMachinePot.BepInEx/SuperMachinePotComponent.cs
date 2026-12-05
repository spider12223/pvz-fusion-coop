using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuperMachinePot.BepInEx;

public class SuperMachinePotComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private class ProtectedPlantState
	{
		public bool OriginalCanBeCrashed;

		public bool OriginalCanBeCursed;

		public int HealthBoost;
	}

	private Plant _selfPlant;

	private Pot _selfPot;

	private float _nextUpdateTime;

	private float _nextHealthDistributionTime;

	private float _textInitRetryTime;

	private bool _initialHealthSet;

	private float _lastDamageTime;

	private const float UPDATE_INTERVAL = 0.1f;

	private const float HEALTH_DISTRIBUTION_INTERVAL = 300f;

	private const float TEXT_INIT_RETRY_INTERVAL = 0.5f;

	private const float DAMAGE_COOLDOWN = 1f;

	private const float DAMAGE_REDUCTION = 0.33f;

	private const int MAX_DAMAGE_PER_HIT = 8000;

	private const int HEALTH_BOOST_ON_FISH_DEATH = 6400;

	private const int IRON_ITEM_HEAL_WHEN_COUNT_GT_4 = 12000;

	private readonly Dictionary<IntPtr, ProtectedPlantState> _protectedPlants = new Dictionary<IntPtr, ProtectedPlantState>();

	private TextMeshPro _healthText;

	private TextMeshPro _healthTextShadow;

	private Transform _textAnchor;

	private bool _healthTextInitialized;

	private static readonly Color HealthTextColor = new Color32(0, byte.MaxValue, 0, byte.MaxValue);

	private static readonly Color HealthShadowColor = new Color32(0, 0, 0, byte.MaxValue);

	private static readonly Vector2 HealthTextOffset = new Vector2(0f, 1.2f);

	private static readonly Vector2 HealthShadowOffset = new Vector2(0.08f, 1.08f);

	private const float HealthTextFontSize = 6f;

	private void Awake()
	{
		try
		{
			_selfPlant = GetComponent<Plant>();
			_selfPot = GetComponent<Pot>();
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				_selfPlant.alwaysLightUp = true;
				_selfPlant.isShort = true;
				_selfPlant.thePlantMaxHealth = 1000000000;
			}
			_nextUpdateTime = Time.time + 0.1f;
			_nextHealthDistributionTime = Time.time + 300f;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperMachinePot] 初始化失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null && !_initialHealthSet)
			{
				_selfPlant.thePlantMaxHealth = 1000000000;
				_selfPlant.thePlantHealth = 640000;
				_initialHealthSet = true;
				_selfPlant.UpdateText();
			}
			EnsureHealthTextInitialized();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperMachinePot] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || _selfPlant.isCrashed)
		{
			return;
		}
		if (!_initialHealthSet && _selfPlant.thePlantHealth < 640000)
		{
			_selfPlant.thePlantHealth = 640000;
			_initialHealthSet = true;
		}
		IronVanishWatcher.Tick();
		try
		{
			if (!_healthTextInitialized)
			{
				if (Time.time >= _textInitRetryTime)
				{
					EnsureHealthTextInitialized();
				}
			}
			else if ((UnityEngine.Object)(object)_healthText == null || (UnityEngine.Object)(object)_healthTextShadow == null)
			{
				_healthTextInitialized = false;
				if (Time.time >= _textInitRetryTime)
				{
					EnsureHealthTextInitialized();
				}
			}
			UpdateHealthText();
			_selfPlant.UpdateText();
		}
		catch
		{
		}
		if (Time.time >= _nextUpdateTime)
		{
			_nextUpdateTime = Time.time + 0.1f;
			UpdateProtection();
		}
		if (Time.time >= _nextHealthDistributionTime)
		{
			_nextHealthDistributionTime = Time.time + 300f;
			DistributeFishBallHealth();
		}
	}

	private void UpdateProtection()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || _selfPlant.isCrashed || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			if (allPlantsSafe == null || allPlantsSafe.Length == 0)
			{
				return;
			}
			int thePlantColumn = _selfPlant.thePlantColumn;
			int thePlantRow = _selfPlant.thePlantRow;
			HashSet<IntPtr> hashSet = new HashSet<IntPtr>();
			Plant[] array = allPlantsSafe;
			foreach (Plant val in array)
			{
				if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_selfPlant || val.isCrashed)
				{
					continue;
				}
				int num = Math.Abs(val.thePlantColumn - thePlantColumn);
				int num2 = Math.Abs(val.thePlantRow - thePlantRow);
				if (num > 1 || num2 > 1)
				{
					continue;
				}
				hashSet.Add(((Il2CppObjectBase)(object)val).Pointer);
				if (!_protectedPlants.ContainsKey(((Il2CppObjectBase)(object)val).Pointer))
				{
					bool originalCanBeCrashed = false;
					bool originalCanBeCursed = false;
					try
					{
						Type type = ((object)val).GetType();
						PropertyInfo property = type.GetProperty("canBeCrashed");
						PropertyInfo property2 = type.GetProperty("canBeCursed");
						if (property != null && property.CanRead)
						{
							originalCanBeCrashed = (bool)(property.GetValue(val) ?? ((object)false));
						}
						if (property2 != null && property2.CanRead)
						{
							originalCanBeCursed = (bool)(property2.GetValue(val) ?? ((object)false));
						}
					}
					catch
					{
					}
					_protectedPlants[((Il2CppObjectBase)(object)val).Pointer] = new ProtectedPlantState
					{
						OriginalCanBeCrashed = originalCanBeCrashed,
						OriginalCanBeCursed = originalCanBeCursed,
						HealthBoost = 0
					};
				}
				_ = _protectedPlants[((Il2CppObjectBase)(object)val).Pointer];
				try
				{
					Type type2 = ((object)val).GetType();
					PropertyInfo property3 = type2.GetProperty("canBeCrashed");
					PropertyInfo property4 = type2.GetProperty("canBeCursed");
					if (property3 != null && property3.CanWrite)
					{
						property3.SetValue(val, false);
					}
					if (property4 != null && property4.CanWrite)
					{
						property4.SetValue(val, false);
					}
				}
				catch
				{
				}
			}
			List<IntPtr> list = new List<IntPtr>();
			foreach (KeyValuePair<IntPtr, ProtectedPlantState> protectedPlant in _protectedPlants)
			{
				if (hashSet.Contains(protectedPlant.Key))
				{
					continue;
				}
				try
				{
					Plant plantByPointerSafe = GetPlantByPointerSafe(protectedPlant.Key);
					if ((UnityEngine.Object)(object)plantByPointerSafe != null && !plantByPointerSafe.isCrashed)
					{
						Type type3 = ((object)plantByPointerSafe).GetType();
						PropertyInfo property5 = type3.GetProperty("canBeCrashed");
						PropertyInfo property6 = type3.GetProperty("canBeCursed");
						if (property5 != null && property5.CanWrite)
						{
							property5.SetValue(plantByPointerSafe, protectedPlant.Value.OriginalCanBeCrashed);
						}
						if (property6 != null && property6.CanWrite)
						{
							property6.SetValue(plantByPointerSafe, protectedPlant.Value.OriginalCanBeCursed);
						}
					}
				}
				catch
				{
				}
				list.Add(protectedPlant.Key);
			}
			foreach (IntPtr item in list)
			{
				_protectedPlants.Remove(item);
			}
		}
		catch
		{
		}
	}

	public bool HandleDamageForProtectedPlants(Plant targetPlant, int damage, int damageType)
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)targetPlant == null || _selfPlant.isCrashed)
		{
			return false;
		}
		if (!IsPlantIn3x3Range(targetPlant))
		{
			return false;
		}
		int num = Mathf.RoundToInt((float)damage * 0.67f);
		if (_selfPlant.thePlantHealth > 0 && num > 0)
		{
			PlantHelper.ApplyDamage(_selfPlant, num);
		}
		return true;
	}

	private bool IsPlantIn3x3Range(Plant plant)
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		int num = Mathf.Abs(plant.thePlantColumn - _selfPlant.thePlantColumn);
		int num2 = Mathf.Abs(plant.thePlantRow - _selfPlant.thePlantRow);
		if (num <= 1)
		{
			return num2 <= 1;
		}
		return false;
	}

	private void DistributeFishBallHealth()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (Plant item in GetAllPlantsOnBoard())
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && IsFishBall(item))
			{
				num += item.thePlantHealth;
				num2++;
			}
		}
		if (num2 == 0)
		{
			return;
		}
		int num3 = num / 3;
		Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
		int thePlantColumn = _selfPlant.thePlantColumn;
		int thePlantRow = _selfPlant.thePlantRow;
		List<Plant> list = new List<Plant>();
		Plant[] array = allPlantsSafe;
		foreach (Plant val in array)
		{
			if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_selfPlant) && !val.isCrashed)
			{
				int num4 = Math.Abs(val.thePlantColumn - thePlantColumn);
				int num5 = Math.Abs(val.thePlantRow - thePlantRow);
				if (num4 <= 1 && num5 <= 1)
				{
					list.Add(val);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num6 = Mathf.Min(3, list.Count);
		int num7 = num3 / num6;
		int num8 = 0;
		foreach (Plant item2 in list)
		{
			if (!((UnityEngine.Object)(object)item2 == null) && !((UnityEngine.Object)(object)item2 == (UnityEngine.Object)(object)_selfPlant) && !item2.isCrashed && num8 < 3)
			{
				item2.Recover((float)num7, (DamageType)0, true, false);
				num8++;
			}
		}
	}

	public void OnFishBallDeath()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null)
		{
			return;
		}
		Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
		int thePlantColumn = _selfPlant.thePlantColumn;
		int thePlantRow = _selfPlant.thePlantRow;
		Plant[] array = allPlantsSafe;
		foreach (Plant val in array)
		{
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_selfPlant || val.isCrashed)
			{
				continue;
			}
			int num = Math.Abs(val.thePlantColumn - thePlantColumn);
			int num2 = Math.Abs(val.thePlantRow - thePlantRow);
			if (num <= 1 && num2 <= 1)
			{
				val.thePlantMaxHealth += 6400;
				val.Recover(6400f, (DamageType)0, true, false);
				if (_protectedPlants.ContainsKey(((Il2CppObjectBase)(object)val).Pointer))
				{
					_protectedPlants[((Il2CppObjectBase)(object)val).Pointer].HealthBoost += 6400;
				}
			}
		}
	}

	[HideFromIl2Cpp]
	private List<Plant> GetAllPlantsOnBoard()
	{
		List<Plant> list = new List<Plant>();
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return list;
		}
		try
		{
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			if (allPlantsSafe != null)
			{
				Plant[] array = allPlantsSafe;
				foreach (Plant val in array)
				{
					if ((UnityEngine.Object)(object)val != null)
					{
						list.Add(val);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private bool IsFishBall(Plant plant)
	{
		_ = (UnityEngine.Object)(object)plant == null;
		return false;
	}

	private Plant GetPlantByPointerSafe(IntPtr ptr)
	{
		if (ptr == IntPtr.Zero)
		{
			return null;
		}
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
				int thePlantColumn = _selfPlant.thePlantColumn;
				int thePlantRow = _selfPlant.thePlantRow;
				Plant[] array = allPlantsSafe;
				foreach (Plant val in array)
				{
					if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && !(((Il2CppObjectBase)(object)val).Pointer != ptr))
					{
						int num = Math.Abs(val.thePlantColumn - thePlantColumn);
						int num2 = Math.Abs(val.thePlantRow - thePlantRow);
						if (num <= 1 && num2 <= 1)
						{
							return val;
						}
					}
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void EnsureHealthTextInitialized()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (_healthTextInitialized && (UnityEngine.Object)(object)_healthText != null && (UnityEngine.Object)(object)_healthTextShadow != null) || Time.time < _textInitRetryTime)
		{
			return;
		}
		try
		{
			Transform transform = ResolveTextAnchor();
			if (transform == null)
			{
				_textInitRetryTime = Time.time + 0.5f;
				return;
			}
			if ((UnityEngine.Object)(object)_healthText == null)
			{
				_healthText = TryCreateHealthText("SuperMachinePotHealth", HealthTextColor, HealthTextOffset, transform, 1);
			}
			if ((UnityEngine.Object)(object)_healthTextShadow == null)
			{
				_healthTextShadow = TryCreateHealthText("SuperMachinePotHealthShadow", HealthShadowColor, HealthShadowOffset, transform, 0);
			}
			if ((UnityEngine.Object)(object)_healthText != null && (UnityEngine.Object)(object)_healthTextShadow != null)
			{
				_healthTextInitialized = true;
				_textAnchor = transform;
				UpdateHealthText();
			}
			else
			{
				_textInitRetryTime = Time.time + 0.5f;
			}
		}
		catch (Exception ex)
		{
			_textInitRetryTime = Time.time + 0.5f;
			if (_textInitRetryTime == Time.time + 0.5f)
			{
				Debug.LogWarning($"[SuperMachinePot] 初始化血量文本失败，将在 {0.5f} 秒后重试: {ex.Message}");
			}
		}
	}

	private Transform ResolveTextAnchor()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null)
		{
			return null;
		}
		Transform transform = null;
		try
		{
			PropertyInfo property = ((object)_selfPlant).GetType().GetProperty("textHead");
			if (property != null)
			{
				GameObject gameObject = property.GetValue(_selfPlant) as GameObject;
				if (gameObject != null)
				{
					transform = gameObject.transform;
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)_selfPlant).transform.Find("TextHead");
				if (transform == null)
				{
					transform = ((Component)(object)_selfPlant).transform.Find("textHead");
				}
				if (transform == null)
				{
					transform = ((Component)(object)_selfPlant).transform;
				}
			}
			catch
			{
			}
		}
		return transform;
	}

	private TextMeshPro TryCreateHealthText(string name, Color color, Vector2 offset, Transform anchor, int order)
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || anchor == null)
		{
			return null;
		}
		try
		{
			TextMeshPro val = TrySetPlantText(name, color, offset, anchor, "0", order);
			if ((UnityEngine.Object)(object)val != null)
			{
				((TMP_Text)val).fontSize = 6f;
			}
			return val;
		}
		catch
		{
			return null;
		}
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
				((TMP_Text)val).fontSize = 6f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}

	public void UpdateHealthText()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!_healthTextInitialized || (UnityEngine.Object)(object)_selfPlant == null)
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				if ((UnityEngine.Object)(object)_healthText != null)
				{
					((Component)(object)_healthText).gameObject.SetActive(value: false);
				}
				if ((UnityEngine.Object)(object)_healthTextShadow != null)
				{
					((Component)(object)_healthTextShadow).gameObject.SetActive(value: false);
				}
				return;
			}
			if ((UnityEngine.Object)(object)_healthText != null)
			{
				((Component)(object)_healthText).gameObject.SetActive(value: true);
			}
			if ((UnityEngine.Object)(object)_healthTextShadow != null)
			{
				((Component)(object)_healthTextShadow).gameObject.SetActive(value: true);
			}
			int thePlantHealth = _selfPlant.thePlantHealth;
			string text = FormatHealthText(thePlantHealth);
			if ((UnityEngine.Object)(object)_healthText != null)
			{
				((TMP_Text)_healthText).text = text;
			}
			if ((UnityEngine.Object)(object)_healthTextShadow != null)
			{
				((TMP_Text)_healthTextShadow).text = text;
			}
			if (!(_textAnchor != null))
			{
				return;
			}
			Transform transform = ResolveTextAnchor();
			if (transform != null && transform != _textAnchor)
			{
				_textAnchor = transform;
				if ((UnityEngine.Object)(object)_healthText != null)
				{
					_healthText.transform.SetParent(_textAnchor, worldPositionStays: false);
				}
				if ((UnityEngine.Object)(object)_healthTextShadow != null)
				{
					_healthTextShadow.transform.SetParent(_textAnchor, worldPositionStays: false);
				}
			}
		}
		catch
		{
		}
	}

	private string FormatHealthText(int health)
	{
		return health.ToString();
	}

	public bool CanTakeDamage()
	{
		float time = Time.time;
		if (time - _lastDamageTime >= 1f)
		{
			_lastDamageTime = time;
			return true;
		}
		return false;
	}

	private void OnDestroy()
	{
		if ((UnityEngine.Object)(object)_healthText != null)
		{
			UnityEngine.Object.Destroy(((Component)(object)_healthText).gameObject);
			_healthText = null;
		}
		if ((UnityEngine.Object)(object)_healthTextShadow != null)
		{
			UnityEngine.Object.Destroy(((Component)(object)_healthTextShadow).gameObject);
			_healthTextShadow = null;
		}
		foreach (KeyValuePair<IntPtr, ProtectedPlantState> protectedPlant in _protectedPlants)
		{
			try
			{
				Plant plantByPointerSafe = GetPlantByPointerSafe(protectedPlant.Key);
				if (!((UnityEngine.Object)(object)plantByPointerSafe != null) || plantByPointerSafe.isCrashed)
				{
					continue;
				}
				try
				{
					Type type = ((object)plantByPointerSafe).GetType();
					PropertyInfo property = type.GetProperty("canBeCrashed");
					PropertyInfo property2 = type.GetProperty("canBeCursed");
					if (property != null && property.CanWrite)
					{
						property.SetValue(plantByPointerSafe, protectedPlant.Value.OriginalCanBeCrashed);
					}
					if (property2 != null && property2.CanWrite)
					{
						property2.SetValue(plantByPointerSafe, protectedPlant.Value.OriginalCanBeCursed);
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
		}
		_protectedPlants.Clear();
	}
}
