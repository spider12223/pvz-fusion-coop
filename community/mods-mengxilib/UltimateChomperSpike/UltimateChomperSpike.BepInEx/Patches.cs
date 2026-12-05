using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateChomperSpike.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(Caltrop), "AnimAttack")]
	public static class AnimAttackPatch
	{
		[HarmonyPostfix]
		public static void Postfix(Caltrop __instance)
		{
			try
			{
				Plant component = ((Component)(object)__instance).GetComponent<Plant>();
				if (Combat.IsOurs(component))
				{
					UltimateChomperSpikeComponent component2 = ((Component)(object)__instance).GetComponent<UltimateChomperSpikeComponent>();
					Combat.DoAttack(component, component2);
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[战神刺] AnimAttack 补丁异常: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
	public static class CherryHealPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant)
		{
			try
			{
				if (!Combat.IsOurs(plant))
				{
					return true;
				}
				if (plant.thePlantHealth <= 0)
				{
					return true;
				}
				HealUtil.Heal(plant, 200);
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	public static class ShovelDropCardPatch
	{
		[HarmonyPrefix]
		public static void Prefix(Plant __instance, Plant.DieReason reason)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			try
			{
				if (Combat.IsOurs(__instance) && (int)reason == 7)
				{
					Vector3 vector = (((object)((Entity)__instance).axis != null) ? ((Entity)__instance).axis.position : ((Component)(object)__instance).transform.position);
					Lawnf.SetDroppedCard(new Vector2(vector.x, vector.y), (PlantType)903, 0);
					Core.Log?.LogInfo("[战神刺] 被铲除，掉落卡片 ID=" + 903);
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[战神刺] 铲子掉卡失败: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	public static class UncrashablePlantPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (!Combat.IsOurs(plant))
				{
					return true;
				}
				__result = true;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(BombCherry), "Explode", new Type[] { typeof(float) })]
	public static class CherryExplodeHealPatch
	{
		[HarmonyPostfix]
		public static void Postfix(BombCherry __instance, float range)
		{
			try
			{
				if (__instance == null)
				{
					return;
				}
				Vector2 bombPosition = __instance.bombPosition;
				int bombRow = __instance.bombRow;
				int num = ((__instance.maxRow <= 0) ? 1 : __instance.maxRow);
				float radius = ((range > 0f) ? range : 2f);
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(bombPosition, radius);
				if (il2CppReferenceArray == null)
				{
					return;
				}
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if ((object)item != null)
					{
						Plant component = item.GetComponent<Plant>();
						if (Combat.IsOurs(component) && Mathf.Abs(component.thePlantRow - bombRow) <= num)
						{
							HealUtil.Heal(component, 200);
							Core.Log?.LogInfo("[战神刺] 受到附近樱桃爆炸，回血 " + 200 + "（当前血量 " + component.thePlantHealth + "/" + HealUtil.HealthCap(component) + "）");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[战神刺] 樱桃爆炸回血异常: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "LimHealth")]
	public static class OverhealthLimHealthPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance)
		{
			try
			{
				if (!Combat.IsOurs(__instance))
				{
					return true;
				}
				int num = HealUtil.HealthCap(__instance);
				if (__instance.thePlantHealth > num)
				{
					__instance.thePlantHealth = num;
				}
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	public const int EntryFastSwallow = 1;

	public const int EntryBloodThirsty = 0;

	public const int EntryLegend = 3000;

	internal static bool HasEntry(int plantId, int entryId)
	{
		if (entryId == 3000)
		{
			return EntryUtil.HasAdvanced(entryId);
		}
		return EntryUtil.HasUltimate(entryId);
	}
}
