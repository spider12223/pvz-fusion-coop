using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

public class GalaxyUltimateSunflowerComponent : MonoBehaviour
{
	private bool lightLevelAdded;

	public UltimateSunflower plant => gameObject.GetComponent<UltimateSunflower>();

	public GalaxyUltimateSunflowerComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public GalaxyUltimateSunflowerComponent()
		: base(ClassInjector.DerivedConstructorPointer<GalaxyUltimateSunflowerComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	private void Awake()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).thePlantType != Core.PlantID)
		{
			((Plant)plant).thePlantType = (PlantType)Core.PlantID;
		}
	}

	private void Start()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			InitializePlantFields();
			if ((UnityEngine.Object)(object)((Entity)plant).board != null && !lightLevelAdded)
			{
				((Entity)plant).board.AddLightLevel(20);
				lightLevelAdded = true;
				Core.Instance.Log.LogInfo("GalaxyUltimateSunflower: 已为全场添加20光照等级");
			}
		}
	}

	private void OnDestroy()
	{
		if (lightLevelAdded && (UnityEngine.Object)(object)plant != null && (UnityEngine.Object)(object)((Entity)plant).board != null)
		{
			((Entity)plant).board.AddLightLevel(-20);
			Core.Instance.Log.LogInfo("GalaxyUltimateSunflower: 已移除20光照等级");
		}
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).thePlantType == Core.PlantID)
		{
			if ((UnityEngine.Object)(object)((Entity)plant).board != null && !lightLevelAdded)
			{
				((Entity)plant).board.AddLightLevel(20);
				lightLevelAdded = true;
				Core.Instance.Log.LogInfo("GalaxyUltimateSunflower: 已为全场添加20光照等级（延迟初始化）");
			}
			if (plant.blink != null && plant.blink.activeSelf && ((Plant)plant).attributeCount > ((Plant)plant).attackDamage)
			{
				int attackDamage = ((Plant)plant).attackDamage;
				UltimateSunflower val = plant;
				((Plant)val).attributeCount = ((Plant)val).attributeCount - attackDamage;
				plant.Shoot(attackDamage);
				((Plant)plant).UpdateText();
			}
		}
	}

	private void InitializePlantFields()
	{
		try
		{
			bool isEnabled = true;
			if (((Plant)plant).shoot == null)
			{
				((Plant)(object)plant).FindShoot(base.transform);
				if (((Plant)plant).shoot == null)
				{
					((Plant)plant).shoot = FindTransformRecursive(base.transform, "Shoot");
					if (((Plant)plant).shoot == null)
					{
						((Plant)plant).shoot = FindTransformRecursive(base.transform, "Shoot1");
					}
					if (((Plant)plant).shoot == null)
					{
						((Plant)plant).shoot = FindTransformRecursive(base.transform, "shoot");
					}
					if (((Plant)plant).shoot == null)
					{
						((Plant)plant).shoot = FindTransformRecursive(base.transform, "shoot1");
					}
				}
				if (((Plant)plant).shoot != null)
				{
					ManualLogSource log = Core.Instance.Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: shoot字段已初始化，位置: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Plant)plant).shoot.name);
					}
					log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				else
				{
					Core.Instance.Log.LogWarning("GalaxyUltimateSunflower: 无法找到shoot Transform，尝试使用默认位置");
					GameObject gameObject = new GameObject("Shoot");
					gameObject.transform.SetParent(base.transform);
					gameObject.transform.localPosition = Vector3.zero;
					((Plant)plant).shoot = gameObject.transform;
				}
			}
			if (((Entity)plant).axis == null)
			{
				((Entity)plant).axis = FindTransformRecursive(base.transform, "Axis");
				if (((Entity)plant).axis == null)
				{
					((Entity)plant).axis = FindTransformRecursive(base.transform, "axis");
				}
				if (((Entity)plant).axis != null)
				{
					ManualLogSource log2 = Core.Instance.Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(40, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("GalaxyUltimateSunflower: axis字段已初始化，位置: ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(((Entity)plant).axis.name);
					}
					log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
			}
			if (plant.blink == null)
			{
				Transform transform = FindTransformRecursive(base.transform, "Blink");
				if (transform == null)
				{
					transform = FindTransformRecursive(base.transform, "blink");
				}
				if (transform != null)
				{
					plant.blink = transform.gameObject;
					ManualLogSource log3 = Core.Instance.Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("GalaxyUltimateSunflower: blink字段已初始化，位置: ");
						bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(transform.name);
					}
					log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
				}
			}
			Core.Instance.Log.LogInfo("GalaxyUltimateSunflower: 植物字段初始化完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log4 = Core.Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 初始化字段时出错: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private Transform FindTransformRecursive(Transform parent, string name)
	{
		if (parent.name == name)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			Transform transform = FindTransformRecursive(child, name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
