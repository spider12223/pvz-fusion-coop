using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateJalapenoBigSniper.BepInEx;

public class UltimateJalapenoBigSniperComponent : MonoBehaviour
{
	private UltimateBigSniper _plant;

	private TextMeshPro _energyText;

	private TextMeshPro _energyTextShadow;

	private GameObject _energyTextObject;

	private int _energy;

	public static float Global70_30Until = 0f;

	public static float BackToSeaEndTime = 0f;

	public static System.IntPtr BackToSeaChosenPlantPtr = System.IntPtr.Zero;

	public static readonly System.Collections.Generic.Dictionary<System.IntPtr, float> Trait1ReductionUntilByPlant = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, float> BackToSeaOriginalAttackIntervalByPlant = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, float> LowHpOriginalAttackIntervalByPlant = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, float> LaserFirstSeenTimeByPtr = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	private static int _lastEmergencyRescueCastFrame = -1;

	private static UltimateBigSniper _deferredEmergencyRescueSource;

	private static int _deferredEmergencyRescueFrame = -1;

	private static int _forceLaserCleanupPasses = 0;

	private static int _lastForceLaserCleanupFrame = -1;

	private static readonly System.Collections.Generic.Dictionary<System.IntPtr, float> EmergencyProtectionUntilByPlant = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	public new System.IntPtr Pointer
	{
		get
		{
			UltimateBigSniper plant = _plant;
			if ((UnityEngine.Object)(object)plant == null)
			{
				return System.IntPtr.Zero;
			}
			return ((Il2CppObjectBase)(object)plant).Pointer;
		}
	}

	public int Energy => _energy;

	public static bool BackToSeaActive => false;

	public UltimateJalapenoBigSniperComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateJalapenoBigSniperComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateJalapenoBigSniperComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_plant = GetComponent<UltimateBigSniper>();
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = GetComponentInChildren<UltimateBigSniper>(includeInactive: true);
			}
			TryBindEnergyTexts();
			EnsureEnergyTextInitialized();
			if (!((UnityEngine.Object)(object)_plant != null))
			{
				return;
			}
			try
			{
				_plant.maxAngle = 45f;
			}
			catch
			{
			}
			try
			{
				Plant.PlantTag plantTag = ((Plant)_plant).plantTag;
				plantTag.doubleBoxPlant = true;
				((Plant)_plant).plantTag = plantTag;
				((Plant)_plant).isConnected = true;
			}
			catch
			{
			}
			try
			{
				if (_plant.headPos == null)
				{
					Transform transform = FindChildTransformByNameContains(((Component)(object)_plant).transform, "HeadPos") ?? FindChildTransformByNameContains(((Component)(object)_plant).transform, "head");
					if (transform != null)
					{
						_plant.headPos = transform;
					}
				}
				if (_plant.laserStart == null)
				{
					try
					{
						Transform root = ((_plant.headPos != null) ? _plant.headPos : ((Component)(object)_plant).transform);
						Transform transform2 = FindChildTransformByNameContains(root, "Shoot");
						if (transform2 != null)
						{
							Transform transform3 = FindChildTransformByNameContains(transform2, "pos");
							if (transform3 != null)
							{
								_plant.laserStart = transform3;
							}
						}
						if (_plant.laserStart == null)
						{
							Transform transform4 = FindChildTransformByNameContains(root, "pos");
							if (transform4 != null)
							{
								_plant.laserStart = transform4;
							}
						}
					}
					catch
					{
					}
				}
				try
				{
					if (((Plant)_plant).shoot == null && _plant.laserStart != null)
					{
						((Plant)_plant).shoot = _plant.laserStart;
					}
				}
				catch
				{
				}
				try
				{
					((Entity)_plant).zombieLayer = LayerMask.GetMask("Zombie");
				}
				catch
				{
				}
			}
			catch
			{
			}
			try
			{
				Il2CppArrayBase<Component> componentsInChildren = ((Component)(object)_plant).GetComponentsInChildren<Component>(true);
				if (componentsInChildren != null)
				{
					foreach (Component item in componentsInChildren)
					{
						if (item == null || !string.Equals(item.GetType().Name, "Animator", System.StringComparison.Ordinal))
						{
							continue;
						}
						try
						{
							PropertyInfo property = item.GetType().GetProperty("enabled");
							if (property != null && property.CanWrite)
							{
								property.SetValue(item, false);
							}
						}
						catch
						{
						}
						break;
					}
				}
			}
			catch
			{
			}
			try
			{
				if ((UnityEngine.Object)(object)_plant != null && _plant.laserPrefab == null && Core.LaserPrefabAsset != null)
				{
					_plant.laserPrefab = Core.LaserPrefabAsset;
				}
			}
			catch
			{
			}
			_energy = Mathf.Clamp(1, 0, 10);
			SyncEnergyToUI();
		}
		catch
		{
		}
	}

	public void Update()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				TickLowHpAttackSpeed();
				TickLaserResidueCleanup();
				TickForcedGlobalLaserCleanup();
				TickManager();
			}
		}
		catch
		{
		}
	}

	private void TickManager()
	{
		CleanupEmergencyProtection(Time.time);
	}

	private static void CleanupEmergencyProtection(float now)
	{
		try
		{
			if (EmergencyProtectionUntilByPlant.Count <= 0)
			{
				return;
			}
			System.Collections.Generic.List<System.IntPtr> list = new System.Collections.Generic.List<System.IntPtr>();
			foreach (System.Collections.Generic.KeyValuePair<System.IntPtr, float> item in EmergencyProtectionUntilByPlant)
			{
				if (now > item.Value)
				{
					list.Add(item.Key);
				}
			}
			foreach (System.IntPtr item2 in list)
			{
				EmergencyProtectionUntilByPlant.Remove(item2);
			}
		}
		catch
		{
		}
	}

	private void TickLowHpAttackSpeed()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (int)((Plant)_plant).thePlantType != 5124)
			{
				return;
			}
			System.IntPtr pointer = ((Il2CppObjectBase)(object)_plant).Pointer;
			if (((Plant)_plant).thePlantHealth <= 2000)
			{
				if (!LowHpOriginalAttackIntervalByPlant.TryGetValue(pointer, out var value))
				{
					value = ((Plant)_plant).thePlantAttackInterval;
					LowHpOriginalAttackIntervalByPlant[pointer] = value;
				}
				float num = Mathf.Max(0.01f, value / 96f);
				if (!Mathf.Approximately(((Plant)_plant).thePlantAttackInterval, num))
				{
					((Plant)_plant).thePlantAttackInterval = num;
				}
				if (((Plant)_plant).thePlantAttackCountDown > num)
				{
					((Plant)_plant).thePlantAttackCountDown = num;
				}
			}
			else
			{
				RestoreLowHpAttackInterval(_plant);
			}
		}
		catch
		{
		}
	}

	private static void RestoreLowHpAttackInterval(UltimateBigSniper plant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && !((Plant)plant).isCrashed)
			{
				System.IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
				if (LowHpOriginalAttackIntervalByPlant.TryGetValue(pointer, out var value))
				{
					((Plant)plant).thePlantAttackInterval = value;
					LowHpOriginalAttackIntervalByPlant.Remove(pointer);
				}
			}
		}
		catch
		{
		}
	}

	private void TickLaserResidueCleanup()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (int)((Plant)_plant).thePlantType != 5124)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<LineRenderer> allLasers = _plant.allLasers;
			if (allLasers == null || allLasers.Count <= 0)
			{
				return;
			}
			float time = Time.time;
			for (int num = allLasers.Count - 1; num >= 0; num--)
			{
				LineRenderer lineRenderer = allLasers[num];
				if (!(lineRenderer == null))
				{
					System.IntPtr pointer = lineRenderer.Pointer;
					if (!(pointer == System.IntPtr.Zero))
					{
						if (!LaserFirstSeenTimeByPtr.TryGetValue(pointer, out var value))
						{
							LaserFirstSeenTimeByPtr[pointer] = time;
						}
						else if (time - value >= 1.2f)
						{
							try
							{
								GameObject gameObject = lineRenderer.gameObject;
								if (gameObject != null)
								{
									UnityEngine.Object.Destroy(gameObject);
								}
								else
								{
									UnityEngine.Object.Destroy(lineRenderer);
								}
							}
							catch
							{
							}
						}
					}
				}
			}
			if (LaserFirstSeenTimeByPtr.Count <= 2048)
			{
				return;
			}
			System.Collections.Generic.List<System.IntPtr> list = new System.Collections.Generic.List<System.IntPtr>();
			foreach (System.Collections.Generic.KeyValuePair<System.IntPtr, float> item in LaserFirstSeenTimeByPtr)
			{
				if (time - item.Value > 10f)
				{
					list.Add(item.Key);
				}
			}
			foreach (System.IntPtr item2 in list)
			{
				LaserFirstSeenTimeByPtr.Remove(item2);
			}
		}
		catch
		{
		}
	}

	private void TickForcedGlobalLaserCleanup()
	{
		try
		{
			if (_forceLaserCleanupPasses > 0)
			{
				int frameCount = Time.frameCount;
				if (_lastForceLaserCleanupFrame != frameCount)
				{
					_lastForceLaserCleanupFrame = frameCount;
					ClearAllSniperLaserResidue();
					_forceLaserCleanupPasses = Mathf.Max(0, _forceLaserCleanupPasses - 1);
				}
			}
		}
		catch
		{
		}
	}

	private void TryBindEnergyTexts()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = GetComponent<UltimateBigSniper>();
			}
			if (!((UnityEngine.Object)(object)_plant == null))
			{
				_energyText = FindTextByNameContains(((Component)(object)_plant).transform, "energy") ?? FindTextByNameContains(((Component)(object)_plant).transform, "充能");
				if ((UnityEngine.Object)(object)_energyText != null)
				{
					_energyTextObject = ((Component)(object)_energyText).gameObject;
				}
				if ((UnityEngine.Object)(object)_energyText != null)
				{
					_energyTextShadow = FindTextByNameContains(((Component)(object)_plant).transform, "shadow") ?? FindTextSecondByNameContains(((Component)(object)_plant).transform, "energy");
				}
			}
		}
		catch
		{
		}
	}

	private static TextMeshPro FindTextByNameContains(Transform root, string keyword)
	{
		try
		{
			foreach (TextMeshPro componentsInChild in root.GetComponentsInChildren<TextMeshPro>(includeInactive: true))
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && (((Component)(object)componentsInChild).gameObject.name ?? string.Empty).IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return componentsInChild;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static TextMeshPro FindTextSecondByNameContains(Transform root, string keyword)
	{
		try
		{
			Il2CppArrayBase<TextMeshPro> componentsInChildren = root.GetComponentsInChildren<TextMeshPro>(includeInactive: true);
			TextMeshPro val = null;
			foreach (TextMeshPro item in componentsInChildren)
			{
				if (!((UnityEngine.Object)(object)item == null) && (((Component)(object)item).gameObject.name ?? string.Empty).IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					if (!((UnityEngine.Object)(object)val == null))
					{
						return item;
					}
					val = item;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static Transform FindChildTransformByNameContains(Transform root, string keyword)
	{
		try
		{
			foreach (Transform componentsInChild in root.GetComponentsInChildren<Transform>(includeInactive: true))
			{
				if (!(componentsInChild == null) && (componentsInChild.name ?? string.Empty).IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return componentsInChild;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void SyncEnergyToUI()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				return;
			}
			try
			{
				((Plant)_plant).attributeCount = _energy;
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)_energyText != null)
			{
				string text = _energy.ToString();
				((TMP_Text)_energyText).text = text;
				if ((UnityEngine.Object)(object)_energyTextShadow != null)
				{
					((TMP_Text)_energyTextShadow).text = text;
				}
			}
			try
			{
				((Plant)_plant).UpdateText();
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void EnsureEnergyTextInitialized()
	{
		try
		{
			if ((UnityEngine.Object)(object)_energyText != null || (UnityEngine.Object)(object)_plant == null || ((Component)(object)_plant).transform == null)
			{
				return;
			}
			_energyTextObject = new GameObject("EnergyText");
			_energyTextObject.transform.SetParent(((Component)(object)_plant).transform, worldPositionStays: false);
			_energyTextObject.transform.localPosition = new Vector3(0f, 1.5f, 0f);
			_energyTextObject.transform.localScale = Vector3.one;
			_energyText = _energyTextObject.AddComponent<TextMeshPro>();
			((TMP_Text)_energyText).text = _energy.ToString();
			((TMP_Text)_energyText).fontSize = 18f;
			((Graphic)(object)_energyText).color = new Color(0.85f, 0.75f, 0.95f);
			((TMP_Text)_energyText).outlineWidth = 0.15f;
			((TMP_Text)_energyText).outlineColor = Color.black;
			((TMP_Text)_energyText).alignment = (TextAlignmentOptions)514;
			((TMP_Text)_energyText).enableWordWrapping = false;
			((Graphic)(object)_energyText).raycastTarget = false;
			try
			{
				Renderer component = ((Component)(object)_energyText).GetComponent<Renderer>();
				if (component != null)
				{
					component.sortingOrder = 32760;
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

	private void LateUpdate()
	{
		try
		{
			if (_energyTextObject == null || (UnityEngine.Object)(object)_plant == null || ((Component)(object)_plant).transform == null)
			{
				return;
			}
			Camera main = Camera.main;
			if (!(main == null))
			{
				try
				{
					Vector3 position = ((Component)(object)_plant).transform.position;
					_energyTextObject.transform.position = new Vector3(position.x, position.y + 1.5f, position.z);
					_energyTextObject.transform.localScale = Vector3.one;
				}
				catch
				{
				}
				_energyTextObject.transform.rotation = main.transform.rotation;
			}
		}
		catch
		{
		}
	}

	public void AddEnergy(int amount)
	{
		if (amount > 0)
		{
			_energy = Mathf.Min(10, _energy + amount);
			SyncEnergyToUI();
		}
	}

	public void ConsumeAllEnergy()
	{
		if (_energy > 0)
		{
			_energy = 0;
			SyncEnergyToUI();
		}
	}

	public bool ConsumeEnergy(int amount)
	{
		if (amount <= 0)
		{
			return false;
		}
		if (_energy < amount)
		{
			return false;
		}
		_energy -= amount;
		SyncEnergyToUI();
		return true;
	}

	public bool TryCastManualSkillByClick()
	{
		if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		if (((Plant)_plant).isCrashed || ((Plant)_plant).thePlantHealth <= 0)
		{
			return false;
		}
		if (!ConsumeEnergy(1))
		{
			return false;
		}
		CastRowFireFreezeAndHeal(_plant);
		ApplyEmergencyGlobalProtection(3f);
		if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID))
		{
			Trait1ReductionUntilByPlant[Pointer] = Time.time + 30f;
		}
		return true;
	}

	public static bool TryConsumeOneEnergyForEmergencyRescue(out UltimateBigSniper sourcePlant)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		sourcePlant = null;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			System.Collections.Generic.List<(UltimateBigSniper, UltimateJalapenoBigSniperComponent)> list = new System.Collections.Generic.List<(UltimateBigSniper, UltimateJalapenoBigSniperComponent)>();
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5124)
				{
					continue;
				}
				UltimateBigSniper val = (UltimateBigSniper)(object)((item is UltimateBigSniper) ? item : null);
				if (!((UnityEngine.Object)(object)val == null))
				{
					UltimateJalapenoBigSniperComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoBigSniperComponent>();
					if (!(component == null) && component.Energy > 0)
					{
						list.Add((val, component));
					}
				}
			}
			if (list.Count <= 0)
			{
				return false;
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			(UltimateBigSniper, UltimateJalapenoBigSniperComponent) tuple = list[index];
			if ((UnityEngine.Object)(object)tuple.Item1 == null || tuple.Item2 == null)
			{
				return false;
			}
			if (!tuple.Item2.ConsumeEnergy(1))
			{
				return false;
			}
			(sourcePlant, _) = tuple;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void QueueEmergencyRescueCast(UltimateBigSniper sourcePlant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)sourcePlant == null))
			{
				_deferredEmergencyRescueSource = sourcePlant;
				_deferredEmergencyRescueFrame = Time.frameCount;
			}
		}
		catch
		{
		}
	}

	public static void FlushQueuedEmergencyRescueCast()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_deferredEmergencyRescueSource == null) && _deferredEmergencyRescueFrame == Time.frameCount)
			{
				CastEmergencyRescueEffects(_deferredEmergencyRescueSource);
			}
		}
		catch
		{
		}
		finally
		{
			_deferredEmergencyRescueSource = null;
			_deferredEmergencyRescueFrame = -1;
		}
	}

	private static void CastEmergencyRescueEffects(UltimateBigSniper sourcePlant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)sourcePlant == null) && !((Plant)sourcePlant).isCrashed && ((Plant)sourcePlant).thePlantHealth > 0)
			{
				int frameCount = Time.frameCount;
				if (_lastEmergencyRescueCastFrame != frameCount)
				{
					_lastEmergencyRescueCastFrame = frameCount;
					CastRowFireFreezeAndHeal(sourcePlant);
					ApplyEmergencyGlobalProtection(3f);
					_forceLaserCleanupPasses = Mathf.Max(_forceLaserCleanupPasses, 3);
					ClearAllSniperLaserResidue();
				}
			}
		}
		catch
		{
		}
	}

	private static void ApplyEmergencyGlobalProtection(float seconds)
	{
		try
		{
			if (!(seconds > 0f))
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			float value = Time.time + seconds;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && item.thePlantHealth > 0)
				{
					EmergencyProtectionUntilByPlant[((Il2CppObjectBase)(object)item).Pointer] = value;
				}
			}
		}
		catch
		{
		}
	}

	public static bool IsEmergencyProtectionActive(Plant plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null || plant.isCrashed)
			{
				return false;
			}
			if (EmergencyProtectionUntilByPlant.TryGetValue(((Il2CppObjectBase)(object)plant).Pointer, out var value))
			{
				return Time.time <= value;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void CastRowFireFreezeAndHeal(UltimateBigSniper sourcePlant)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)sourcePlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		Board instance = Board.Instance;
		int num = ((Plant)sourcePlant).attackDamage;
		if (num <= 0)
		{
			num = 1000;
		}
		for (int i = 0; i < instance.rowNum; i++)
		{
			instance.boardAction.CreateFireLine(i, num, false, true, true, (Il2CppSystem.Action<Zombie>)null, ((Plant)sourcePlant).thePlantType);
		}
		float x = ((((Entity)sourcePlant).axis != null) ? ((Entity)sourcePlant).axis.position.x : ((Component)(object)sourcePlant).transform.position.x);
		for (int j = 0; j < instance.rowNum; j++)
		{
			float boxYFromRow = Lawnf.GetBoxYFromRow(j, instance.rowNum);
			instance.boardAction.CreateFreeze(new Vector2(x, boxYFromRow), 4f, true);
		}
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && item.thePlantMaxHealth > 0 && ShouldHealTarget((Plant)(object)sourcePlant, item))
			{
				int num2 = Mathf.CeilToInt((float)item.thePlantMaxHealth * 0.5f);
				if (num2 > 0)
				{
					item.Recover((float)num2, (DamageType)0, false, false);
				}
			}
		}
	}

	private static bool ShouldHealTarget(Plant source, Plant target)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)source == null || (UnityEngine.Object)(object)target == null)
			{
				return false;
			}
			if (((Il2CppObjectBase)(object)source).Pointer == ((Il2CppObjectBase)(object)target).Pointer)
			{
				return false;
			}
			if (source.thePlantType == target.thePlantType)
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static void ClearAllSniperLaserResidue()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5124)
				{
					continue;
				}
				UltimateBigSniper val = (UltimateBigSniper)(object)((item is UltimateBigSniper) ? item : null);
				if ((UnityEngine.Object)(object)val == null)
				{
					continue;
				}
				try
				{
					Il2CppSystem.Collections.Generic.List<LineRenderer> allLasers = val.allLasers;
					if (allLasers == null || allLasers.Count <= 0)
					{
						continue;
					}
					for (int num = allLasers.Count - 1; num >= 0; num--)
					{
						LineRenderer lineRenderer = allLasers[num];
						if (!(lineRenderer == null))
						{
							try
							{
								GameObject gameObject = lineRenderer.gameObject;
								if (gameObject != null)
								{
									UnityEngine.Object.Destroy(gameObject);
								}
								else
								{
									UnityEngine.Object.Destroy(lineRenderer);
								}
								System.IntPtr pointer = lineRenderer.Pointer;
								if (pointer != System.IntPtr.Zero)
								{
									LaserFirstSeenTimeByPtr.Remove(pointer);
								}
							}
							catch
							{
							}
						}
					}
					try
					{
						allLasers.Clear();
					}
					catch
					{
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void TryTriggerBackToSea()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		int num = 0;
		foreach (Plant item in allPlants)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && item.thePlantMaxHealth > 0 && (float)item.thePlantHealth / (float)item.thePlantMaxHealth < 0.3f)
			{
				num++;
			}
		}
		if (num < 10)
		{
			return;
		}
		System.Collections.Generic.List<(UltimateBigSniper, UltimateJalapenoBigSniperComponent)> list = new System.Collections.Generic.List<(UltimateBigSniper, UltimateJalapenoBigSniperComponent)>();
		foreach (Plant item2 in allPlants)
		{
			if ((UnityEngine.Object)(object)item2 == null || item2.isCrashed || (int)item2.thePlantType != 5124)
			{
				continue;
			}
			UltimateJalapenoBigSniperComponent component = ((Component)(object)item2).GetComponent<UltimateJalapenoBigSniperComponent>();
			if (!(component == null))
			{
				UltimateBigSniper val = (UltimateBigSniper)(object)((item2 is UltimateBigSniper) ? item2 : null);
				if (!((UnityEngine.Object)(object)val == null))
				{
					list.Add((val, component));
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		(UltimateBigSniper, UltimateJalapenoBigSniperComponent) tuple = list[index];
		if ((UnityEngine.Object)(object)tuple.Item1 == null || tuple.Item2 == null)
		{
			return;
		}
		tuple.Item2.ConsumeAllEnergy();
		BackToSeaChosenPlantPtr = ((Il2CppObjectBase)(object)tuple.Item1).Pointer;
		foreach (Plant item3 in allPlants)
		{
			if (!((UnityEngine.Object)(object)item3 == null) && !item3.isCrashed && ShouldHealTarget((Plant)(object)tuple.Item1, item3))
			{
				int num2 = Mathf.CeilToInt((float)item3.thePlantMaxHealth * 0.2f);
				if (num2 > 0)
				{
					item3.Recover((float)num2, (DamageType)0, false, false);
				}
			}
		}
		BackToSeaEndTime = Time.time + 30f;
		ApplyBackToSeaAttackIntervals();
	}

	private static void ApplyBackToSeaAttackIntervals()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		BackToSeaOriginalAttackIntervalByPlant.Clear();
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		_ = Time.time;
		foreach (Plant item in allPlants)
		{
			if ((UnityEngine.Object)(object)item == null || item.isCrashed)
			{
				continue;
			}
			System.IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
			if (!BackToSeaOriginalAttackIntervalByPlant.ContainsKey(pointer))
			{
				BackToSeaOriginalAttackIntervalByPlant[pointer] = item.thePlantAttackInterval;
			}
			float num = BackToSeaOriginalAttackIntervalByPlant[pointer];
			float num2 = (item.thePlantAttackInterval = (((int)item.thePlantType != 5124 || !(pointer == BackToSeaChosenPlantPtr)) ? (num * 2f) : 1f));
			if (item.thePlantAttackCountDown > 0f)
			{
				if (num2 > num)
				{
					item.thePlantAttackCountDown = Mathf.Max(item.thePlantAttackCountDown, num2);
				}
				else
				{
					item.thePlantAttackCountDown = Mathf.Min(item.thePlantAttackCountDown, num2);
				}
			}
		}
	}

	private static void RestoreBackToSeaAttackIntervals()
	{
		if (BackToSeaOriginalAttackIntervalByPlant.Count <= 0)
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
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed)
			{
				System.IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
				if (BackToSeaOriginalAttackIntervalByPlant.TryGetValue(pointer, out var value))
				{
					item.thePlantAttackInterval = value;
				}
			}
		}
		BackToSeaOriginalAttackIntervalByPlant.Clear();
	}
}
