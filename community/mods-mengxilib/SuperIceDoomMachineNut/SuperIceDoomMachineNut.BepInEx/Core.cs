using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperIceDoomMachineNut.BepInEx;

[BepInPlugin("SuperIceDoomMachineNut.BepInEx", "SuperIceDoomMachineNut", "1.0.0")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	private static class FreezeHealPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
				{
					return;
				}
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if (!((UnityEngine.Object)(object)allPlant == null) && (int)allPlant.thePlantType == 1719 && !allPlant.isCrashed)
					{
						allPlant.Recover(32000f, (DamageType)0, true, false);
						allPlant.UpdateText();
						SuperIceDoomMachineNutComponent component = ((Component)(object)allPlant).GetComponent<SuperIceDoomMachineNutComponent>();
						if (component != null)
						{
							component.UpdateSpriteBasedOnHealth(allPlant.thePlantHealth);
						}
					}
				}
			}
			catch (Exception ex)
			{
				BasePlugin instance = Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SuperIceDoomMachineNut] 寒冰菇效果回复血量异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch]
	private static class SnowBallHitPlantPatch
	{
		private static PropertyInfo _bulletProp;

		private static PropertyInfo _gameObjectProp;

		private static MethodBase TargetMethod()
		{
			try
			{
				Type type = System.Reflection.Assembly.Load("Assembly-CSharp").GetType("Bullet_snowBall");
				if (type != null)
				{
					MethodInfo method = type.GetMethod("HitPlant", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						return method;
					}
				}
			}
			catch (Exception ex)
			{
				BasePlugin instance = Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(59, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SuperIceDoomMachineNut] 查找 Bullet_snowBall.HitPlant 方法失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return null;
		}

		[HarmonyPrefix]
		private static bool Prefix(object __instance, Plant p)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)p == null || (int)p.thePlantType != 1719 || p.isCrashed)
				{
					return true;
				}
				Bullet val = null;
				try
				{
					Bullet val2 = (Bullet)((__instance is Bullet) ? __instance : null);
					if ((UnityEngine.Object)(object)val2 != null)
					{
						val = val2;
					}
					else
					{
						if (_bulletProp == null)
						{
							_bulletProp = __instance.GetType().GetProperty("bullet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						}
						if (_bulletProp != null)
						{
							object? value = _bulletProp.GetValue(__instance);
							val = (Bullet)((value is Bullet) ? value : null);
						}
						else
						{
							if (_gameObjectProp == null)
							{
								_gameObjectProp = __instance.GetType().GetProperty("gameObject", BindingFlags.Instance | BindingFlags.Public);
							}
							PropertyInfo gameObjectProp = _gameObjectProp;
							GameObject gameObject = ((gameObjectProp != null) ? gameObjectProp.GetValue(__instance) : null) as GameObject;
							if (gameObject != null)
							{
								val = gameObject.GetComponent<Bullet>();
							}
						}
					}
				}
				catch (Exception ex)
				{
					BasePlugin instance = Instance;
					if (instance != null)
					{
						ManualLogSource log = instance.Log;
						bool isEnabled = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SuperIceDoomMachineNut] 获取子弹对象失败: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
					return true;
				}
				if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)Board.Instance == null)
				{
					return true;
				}
				p.Recover(4000f, (DamageType)0, true, false);
				p.UpdateText();
				SuperIceDoomMachineNutComponent component = ((Component)(object)p).GetComponent<SuperIceDoomMachineNutComponent>();
				if (component != null)
				{
					component.UpdateSpriteBasedOnHealth(p.thePlantHealth);
				}
				try
				{
					if (((Component)(object)val).gameObject != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)val).gameObject);
					}
				}
				catch
				{
				}
				return false;
			}
			catch (Exception ex2)
			{
				BasePlugin instance2 = Instance;
				if (instance2 != null)
				{
					ManualLogSource log2 = instance2.Log;
					bool isEnabled2 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[SuperIceDoomMachineNut] 雪球子弹转换异常: ");
						bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
					}
					log2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
				}
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "UpdateText")]
	private static class PlantUpdateTextPatch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int __state)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1719 && !__instance.isCrashed)
				{
					__state = __instance.thePlantMaxHealth;
					__instance.thePlantMaxHealth = 8000;
				}
			}
			catch
			{
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance, int __state)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1719 && !__instance.isCrashed)
				{
					if (__state > 0)
					{
						__instance.thePlantMaxHealth = __state;
					}
					else
					{
						__instance.thePlantMaxHealth = 1000000000;
					}
				}
			}
			catch
			{
			}
		}
	}

	public const int PlantID = 1719;

	public const int SuperIceMachineNutID = 1718;

	public const int DoomShroomID = 11;

	public const int IceShroomID = 10;

	public const int PLANT_TOUGHNESS = 8000;

	public const int MAX_HEALTH = 1000000000;

	private const float PLANT_COOLDOWN = 30f;

	private const int PLANT_SUN_COST = 800;

	internal static BasePlugin Instance;

	public override void Load()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperIceDoomMachineNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supericedoommachinenut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperIceDoomMachineNut] 资源包 supericedoommachinenut 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperIceDoomMachineNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperIceDoomMachineNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperIceDoomMachineNut] 无法从 assetbundle 读取 SuperIceDoomMachineNutPrefab/SuperIceDoomMachineNutPreview，请检查资源名称。");
			return;
		}
		CustomCore.RegisterCustomPlant<WallNut, SuperIceDoomMachineNutComponent>(1719, asset, asset2, new List<(int, int)>
		{
			(1718, 11),
			(11, 1718)
		}, 0f, 0f, 0, 1000000000, 30f, 800);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)1719))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1719);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)1719))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)1719);
		}
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1719, value, (Action<Plant>)((Plant plant) =>
			{
				plant.Recover(8000f, (DamageType)0, true, false);
			}));
		}
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1719, (Action<Plant>)((Plant plant) =>
		{
			try
			{
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					plant.Recover(8000f, (DamageType)0, true, false);
					plant.UpdateText();
					SuperIceDoomMachineNutComponent component = ((Component)(object)plant).GetComponent<SuperIceDoomMachineNutComponent>();
					if (component != null)
					{
						component.UpdateSpriteBasedOnHealth(plant.thePlantHealth);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[SuperIceDoomMachineNut] 肥料使用事件错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}));
		CustomCore.AddFusion((PlantType)1719, (PlantType)1718, (PlantType)11);
		CustomCore.AddFusion((PlantType)1719, (PlantType)11, (PlantType)1718);
		string name = "冰毁机械坚果";
		string description = "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>配方：</color><color=red>寒冰机械坚果+毁灭菇</color>\n\n<color=#3D1400>特性：</color>\n①拥有超级机械坚果的一切效果\n②为啃咬自己的僵尸赋予减速效果及2点冻结值\n③每丢失3倍韧性会释放一次寒冰菇效果，该特性最快3秒释放一次\n④每丢失10倍韧性会释放一次寒冰毁灭菇效果，该特性最快30秒释放一次\n⑤受到子弹时会吸收并反弹出一颗爆炸冰锥子弹\n⑥受到寒冰菇回复4倍韧性，受到雪球恢复0.5倍韧性\n\n<color=#FFD700>宝开语：</color>\n超高效率的运算……自身携带散热……但很可惜他不能装在你的电脑上……";
		CustomCore.AddPlantAlmanacStrings(1719, name, description);
		Log.LogInfo("[SuperIceDoomMachineNut] 插件加载完成。");
	}
}
