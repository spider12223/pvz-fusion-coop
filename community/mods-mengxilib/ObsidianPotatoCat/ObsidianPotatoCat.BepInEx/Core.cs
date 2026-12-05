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
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ObsidianPotatoCat.BepInEx;

[BepInPlugin("inf75.obsidianpotatocat", "ObsidianPotatoCat", "1.0.0")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(GameAPP), "Awake")]
	private static class TypeMarkPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			try
			{
				if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5102))
				{
					CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5102);
				}
				if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5102))
				{
					CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5102);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 类型标记失败：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	private static class UncrashablePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(ref Plant plant, ref bool __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5102)
				{
					__result = true;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(40, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] UncrashablePatch 异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(ObsidianPotatoNut), "TakeDamage")]
	private static class DamageClampPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(ref int damage, ObsidianPotatoNut __instance, DamageType damageType)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected I4, but got Unknown
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5102)
			{
				return true;
			}
			if (damage > 200)
			{
				damage = 200;
			}
			ObsidianPotatoCatComponent component = ((Component)(object)__instance).GetComponent<ObsidianPotatoCatComponent>();
			if (component != null)
			{
				component.OnDamaged(damage, (int)damageType);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	private static class FreezeHealPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			try
			{
				HealCatPlants(10);
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] FreezeHealPatch 异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFireLine")]
	private static class FireHealPatch
	{
		[HarmonyPostfix]
		private static void Postfix(BoardAction __instance)
		{
			try
			{
				HealCatPlants(10);
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(37, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] FireHealPatch 异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	private static class PlantTakeDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected I4, but got Unknown
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || damage <= 0)
				{
					return true;
				}
				bool flag = (int)__instance.thePlantType == 5102;
				if (!flag && IsUltimateBuffActive(17))
				{
					Plant val = FindCatNeighbor(__instance);
					if ((UnityEngine.Object)(object)val != null && val.thePlantHealth > 0)
					{
						val.TakeDamage(damage, (int)damageType);
						return false;
					}
				}
				if (flag && IsAdvancedBuffActive(40) && HasWarGodOnBoard())
				{
					damage = Mathf.Max(1, Mathf.CeilToInt((float)damage * 0.1f));
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] TakeDamagePatch 异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}

		private static Plant FindCatNeighbor(Plant target)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return null;
			}
			int thePlantRow = target.thePlantRow;
			int thePlantColumn = target.thePlantColumn;
			Plant result = null;
			int num = -1;
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && (int)allPlant.thePlantType == 5102 && allPlant.thePlantHealth > 0 && allPlant.thePlantRow == thePlantRow && Mathf.Abs(allPlant.thePlantColumn - thePlantColumn) <= 1 && allPlant.thePlantHealth > num)
				{
					result = allPlant;
					num = allPlant.thePlantHealth;
				}
			}
			return result;
		}

		private static bool HasWarGodOnBoard()
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return false;
			}
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && allPlant.thePlantHealth > 0 && ((int)allPlant.thePlantType == 903 || (int)allPlant.thePlantType == 921))
				{
					return true;
				}
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(UltimateTallNut), "GetUltimateTallNuts")]
	private static class TallNutSharePatch
	{
		[HarmonyPostfix]
		private static void Postfix(ref Il2CppSystem.Collections.Generic.List<Plant> __result, UltimateTallNut __instance)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Invalid comparison between Unknown and I4
			try
			{
				if (__result == null || !((UnityEngine.Object)(object)Board.Instance != null) || Lawnf.GetAllPlants() == null)
				{
					return;
				}
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 5102 && !__result.Contains(allPlant))
					{
						__result.Add(allPlant);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 承伤列表补充失败：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "PlantUpdate")]
	private static class PlantUpdateGuard
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if (((Entity)__instance).axis == null)
			{
				((Entity)__instance).axis = ((Component)(object)__instance).transform;
			}
			return !((UnityEngine.Object)(object)((Entity)__instance).board == null);
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	private static class PlantStartGuard
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if (((Entity)__instance).axis == null)
			{
				((Entity)__instance).axis = ((Component)(object)__instance).transform;
			}
			return !((UnityEngine.Object)(object)((Entity)__instance).board == null);
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "CheckMix")]
	private static class CreatePlantCheckMixPatch
	{
		[HarmonyPostfix]
		private static void Postfix(CreatePlant __instance, int theColumn, int theRow, ref Plant __result)
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Invalid comparison between Unknown and I4
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Invalid comparison between Unknown and I4
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Invalid comparison between Unknown and I4
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Invalid comparison between Unknown and I4
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Invalid comparison between Unknown and I4
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Invalid comparison between Unknown and I4
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected I4, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected I4, but got Unknown
			try
			{
				if ((UnityEngine.Object)(object)__result == null || (UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)Board.Instance == null)
				{
					return;
				}
				Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(theColumn, theRow);
				if (list == null || list.Count < 2)
				{
					return;
				}
				Plant val = list[0];
				Plant val2 = list[1];
				if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val2 == null)
				{
					return;
				}
				PlantType thePlantType = val.thePlantType;
				PlantType thePlantType2 = val2.thePlantType;
				Plant val3 = __result;
				if (!((UnityEngine.Object)(object)val3 != null) || (int)val3.thePlantType != 248)
				{
					return;
				}
				if (((int)thePlantType == 925 && (int)thePlantType2 == 5102) || ((int)thePlantType == 5102 && (int)thePlantType2 == 925))
				{
					__result = null;
					ManualLogSource logger = Logger;
					if (logger != null)
					{
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(51, 2, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 在 CheckMix 中阻止融合：");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)thePlantType);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" + ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)thePlantType2);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" -> 248（猫瓜）");
						}
						logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
				else
				{
					if ((int)thePlantType != 5102 || (int)thePlantType2 != 5102)
					{
						return;
					}
					__result = null;
					ManualLogSource logger2 = Logger;
					if (logger2 != null)
					{
						bool isEnabled2 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(51, 2, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[ObsidianPotatoCat] 在 CheckMix 中阻止融合：");
							bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(5102);
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(" + ");
							bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(5102);
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(" -> 248（猫瓜）");
						}
						logger2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger3 = Logger;
				if (logger3 != null)
				{
					bool isEnabled3 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(48, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] CreatePlantCheckMixPatch 异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	public const int PlantID = 5102;

	private const int SunCost = 475;

	internal static ManualLogSource Logger;

	internal static AssetBundle CachedBundle;

	private const int DropCardId = 13;

	private const int BuffLegendary = 40;

	private const int BuffCenturyShield = 16;

	private const int BuffTwoRibs = 17;

	public override void Load()
	{
		Logger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianPotatoCatComponent>();
		try
		{
			if (CachedBundle == null)
			{
				CachedBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "obsidianpotatocat" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			AssetBundle cachedBundle = CachedBundle;
			if (cachedBundle == null)
			{
				Logger?.LogError("[ObsidianPotatoCat] 资源包 obsidianpotatocat 加载失败，请确认已正确配置 EmbeddedResource。");
				return;
			}
			GameObject asset = cachedBundle.GetAsset<GameObject>("ObsidianPotatoCatPrefab");
			GameObject asset2 = cachedBundle.GetAsset<GameObject>("ObsidianPotatoCatPreview");
			if (asset == null || asset2 == null)
			{
				Logger?.LogError("[ObsidianPotatoCat] 无法从资源包读取 ObsidianPotatoCatPrefab / ObsidianPotatoCatPreview，请检查资源命名。");
				return;
			}
			if ((UnityEngine.Object)(object)asset.GetComponent<ObsidianPotatoNut>() == null)
			{
				try
				{
					asset.AddComponent<ObsidianPotatoNut>();
				}
				catch
				{
				}
			}
			object obj2 = null;
			try
			{
				Type type = Type.GetType("MengxiLib.MelonLoader.PlantDataManager, MengxiLib.MelonLoader");
				if (type != null)
				{
					FieldInfo field = type.GetField("plantData", BindingFlags.Static | BindingFlags.Public);
					if (field != null)
					{
						object value = field.GetValue(null);
						if (value != null)
						{
							PropertyInfo property = value.GetType().GetProperty("Length");
							if (property != null && (int)property.GetValue(value) > 925)
							{
								PropertyInfo property2 = value.GetType().GetProperty("Item", new Type[1] { typeof(int) });
								if (property2 != null)
								{
									obj2 = property2.GetValue(value, new object[1] { 925 });
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			float attackInterval = 0f;
			float produceInterval = 0f;
			int attackDamage = 0;
			float cd = 0f;
			if (obj2 != null)
			{
				try
				{
					Type type2 = obj2.GetType();
					FieldInfo field2 = type2.GetField("cd");
					FieldInfo field3 = type2.GetField("field_Public_Single_1");
					PropertyInfo property3 = type2.GetProperty("attackDamage");
					FieldInfo field4 = type2.GetField("attackDamage");
					MemberInfo memberInfo = ((property3 != null) ? ((MemberInfo)property3) : ((MemberInfo)field4));
					FieldInfo field5 = type2.GetField("field_Public_Single_2");
					if (field2 != null)
					{
						attackInterval = (float)field2.GetValue(obj2);
					}
					if (field3 != null)
					{
						produceInterval = (float)field3.GetValue(obj2);
					}
					if (memberInfo != null)
					{
						PropertyInfo propertyInfo = memberInfo as PropertyInfo;
						attackDamage = (int)((propertyInfo != null) ? propertyInfo.GetValue(obj2) : ((FieldInfo)memberInfo).GetValue(obj2));
					}
					if (field5 != null)
					{
						cd = (float)field5.GetValue(obj2);
					}
				}
				catch
				{
				}
			}
			int sun = 475;
			CustomCore.RegisterCustomPlant<ObsidianPotatoNut, ObsidianPotatoCatComponent>(5102, asset, asset2, new System.Collections.Generic.List<(int, int)>
			{
				(925, 248),
				(248, 925)
			}, attackInterval, produceInterval, attackDamage, 32000, cd, sun);
			Logger?.LogInfo("[ObsidianPotatoCat] RegisterCustomPlant 成功。");
			CustomCore.AddPlantAlmanacStrings(5102, $"黑曜石猫瓜土豆雷 ({5102})", "坚硬的黑曜石也能和猫结合吗...？\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、AQS_白鱼</color>\n<color=#3D1400>融合配方：</color><color=red>究极黑曜石土豆雷 + 猫瓜</color>\n<color=#3D1400>韧性：</color><color=red>32000</color><color=#3D1400>，单次受伤限伤 </color><color=red>200</color>\n<color=#3D1400>特性：</color><color=red>拥有究极黑曜石土豆雷的所有特性，阻止碾压并击退；与究极黑曜石高坚果、究极黑曜石土豆雷平摊伤害；享受所有黑高词条；每次受伤有10%概率生成小猫瓜；每进入破损状态时生成一张窝瓜卡片；受到寒冰菇或火爆辣椒影响时回复已损生命的10%；可以阻挡撑杆翻越。</color>\n\n<color=red>“喵喵喵喵喵~”黑曜石猫瓜土豆雷又开始卖萌了，尽管她不是一只真正意义上的猫，对了，记得在她卖萌后给她一支冰淇淋，她会在别人面前说你的好话。</color>\n-----\n<color=#3D1400>鸣谢：</color><color=red>红烧黛鱼、慕容孤晴、MC屑鱼、城外的影</color>");
			Logger?.LogInfo("[ObsidianPotatoCat] 插件加载完成。");
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 初始化失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static void HealCatPlants(int percent)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
		{
			return;
		}
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if (!((UnityEngine.Object)(object)allPlant == null) && (int)allPlant.thePlantType == 5102)
			{
				int num = allPlant.thePlantMaxHealth - allPlant.thePlantHealth;
				if (num > 0)
				{
					int num2 = Mathf.Max(1, num * percent / 100);
					allPlant.Recover((float)num2, (DamageType)0, true, false);
				}
			}
		}
	}

	internal static void DropCard(Vector3 pos, PlantType cardType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Lawnf.SetDroppedCard((Vector2)pos, cardType, 0);
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 掉落卡片失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static bool IsAdvancedBuffActive(int id)
	{
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)id);
		}
		catch
		{
		}
		return false;
	}

	internal static bool IsUltimateBuffActive(int id)
	{
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)id);
		}
		catch
		{
		}
		return false;
	}
}
