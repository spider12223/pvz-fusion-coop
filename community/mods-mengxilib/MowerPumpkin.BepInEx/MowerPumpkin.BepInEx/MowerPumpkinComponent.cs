using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

public class MowerPumpkinComponent : MonoBehaviour
{
	internal const int FullStageHealth = 6000;

	internal const int DamagedStageHealth = 3000;

	private const string PathBack = "pumpkin_back";

	private const string PathDamage0 = "pumpkin_damage0";

	private const string PathStageFull = "pumpkin_damage0/图层7";

	private const string PathStageDamaged = "pumpkin_damage0/pumpkin_damage1";

	private const string PathStageBroken = "pumpkin_damage0/pumpkin_damage2";

	private GameObject _shellBack;

	private GameObject _shellDamage0;

	private GameObject _stageFull;

	private GameObject _stageDamaged;

	private GameObject _stageBroken;

	private bool _visualsResolved;

	private float _checkCountDown = 1f;

	private Plant _plant;

	internal Plant Plant
	{
		get
		{
			try
			{
				if (this == null || gameObject == null)
				{
					return null;
				}
				if ((UnityEngine.Object)(object)_plant == null)
				{
					_plant = gameObject.GetComponent<Plant>();
				}
				return _plant;
			}
			catch
			{
				return null;
			}
		}
	}

	public MowerPumpkinComponent()
		: base(ClassInjector.DerivedConstructorPointer<MowerPumpkinComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MowerPumpkinComponent(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Start()
	{
		EnsureStats(Plant);
		UpdateVisual();
	}

	private void Update()
	{
		UpdateVisual();
		_checkCountDown -= Time.deltaTime;
		if (!(_checkCountDown > 0f))
		{
			_checkCountDown = 1f;
			EnsureStats(Plant);
		}
	}

	private static bool InLevel()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		try
		{
			return (UnityEngine.Object)(object)Board.Instance != null && (int)GameAPP.theGameStatus == 0;
		}
		catch
		{
			return false;
		}
	}

	private static void EnsureStats(Plant plant)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && !(((Component)(object)plant).gameObject == null) && InLevel() && !((UnityEngine.Object)(object)((Entity)plant).board == null))
			{
				bool flag = false;
				if ((int)plant.thePlantType != 8001)
				{
					plant.thePlantType = (PlantType)8001;
					flag = true;
				}
				if (plant.thePlantMaxHealth != 8000)
				{
					plant.thePlantMaxHealth = 8000;
					flag = true;
				}
				if (plant.thePlantHealth > plant.thePlantMaxHealth)
				{
					plant.thePlantHealth = plant.thePlantMaxHealth;
					flag = true;
				}
				if (flag)
				{
					MowerPumpkinUtil.RefreshHealthText(plant);
				}
			}
		}
		catch
		{
		}
	}

	private void ResolveVisuals()
	{
		if (_visualsResolved)
		{
			return;
		}
		Transform transform = base.transform;
		if (!(transform == null))
		{
			_shellBack = FindGo(transform, "pumpkin_back");
			_shellDamage0 = FindGo(transform, "pumpkin_damage0");
			_stageFull = FindGo(transform, "pumpkin_damage0/图层7");
			_stageDamaged = FindGo(transform, "pumpkin_damage0/pumpkin_damage1");
			_stageBroken = FindGo(transform, "pumpkin_damage0/pumpkin_damage2");
			if (!(_shellBack == null) && !(_shellDamage0 == null) && !(_stageFull == null) && !(_stageDamaged == null) && !(_stageBroken == null))
			{
				_visualsResolved = true;
			}
		}
	}

	private static GameObject FindGo(Transform root, string path)
	{
		try
		{
			Transform transform = root.Find(path);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		catch
		{
		}
		try
		{
			string[] array = path.Split('/');
			Transform transform2 = root;
			string[] array2 = array;
			foreach (string text in array2)
			{
				transform2 = FindChildByName(transform2, text);
				if (transform2 == null)
				{
					return null;
				}
			}
			return transform2.gameObject;
		}
		catch
		{
			return null;
		}
	}

	private static Transform FindChildByName(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		int childCount = parent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child != null && child.name == name)
			{
				return child;
			}
		}
		return null;
	}

	private static int GetStage(int health)
	{
		if (health > 6000)
		{
			return 0;
		}
		if (health < 3000)
		{
			return 2;
		}
		return 1;
	}

	private void UpdateVisual()
	{
		try
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			ResolveVisuals();
			if (_visualsResolved)
			{
				Plant plant = Plant;
				if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)((Entity)plant).board == null))
				{
					int stage = GetStage(plant.thePlantHealth);
					SetActive(_shellBack, active: true);
					SetActive(_shellDamage0, active: true);
					SetActive(_stageFull, stage == 0);
					SetActive(_stageDamaged, stage == 1);
					SetActive(_stageBroken, stage == 2);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 外壳外观刷新异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static void SetActive(GameObject go, bool active)
	{
		if (!(go == null) && go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}
}
