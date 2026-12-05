using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

[HarmonyPatch(typeof(CreateBullet), "SetBullet")]
internal static class WatermelonRetargetPatch
{
	[HarmonyPostfix]
	public static void Postfix(Bullet __result)
	{
		RedEmeraldUmbrella pendingWatermelonPlant = RedStoneUmbrellaComponent.PendingWatermelonPlant;
		if ((UnityEngine.Object)(object)pendingWatermelonPlant == null || (UnityEngine.Object)(object)__result == null)
		{
			return;
		}
		try
		{
			__result.umbrellaed = true;
		}
		catch
		{
		}
		try
		{
			Zombie val = ((EmeraldUmbrella)pendingWatermelonPlant).UmbrellaSearchZombie();
			if ((UnityEngine.Object)(object)val != null)
			{
				Vector2 vector = ((Component)(object)__result).transform.position;
				Vector2 velocity = val.Velocity;
				Vector2 colliderPosition = val.ColliderPosition;
				float num = ((Vector2.Distance(vector, colliderPosition) < 1.5f) ? 0.1f : 1.5f);
				__result.SetSpeed(vector, velocity, colliderPosition, num);
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[红石伞] 西瓜弹重定向失败: " + ex.Message);
		}
	}
}
