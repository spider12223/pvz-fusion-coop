using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace PuffUltimateGatling.BepInEx;

[HarmonyPatch(typeof(UltimateGatling._Shooting_d__3), "MoveNext")]
public static class StarPatch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateGatling._Shooting_d__3 __instance, ref bool __result)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance.__4__this).thePlantType == PuffUltimateGatling.PlantID)
		{
			switch (__instance.__1__state)
			{
			case 0:
			{
				__instance.__1__state = -1;
				if ((Object)(object)__instance.__4__this == (Object)null || (Object)(object)((Plant)__instance.__4__this).shoot == (Object)null)
				{
					__result = false;
					return false;
				}
				Vector3 position = ((Plant)__instance.__4__this).shoot.position;
				__instance._pos_5__2 = position;
				break;
			}
			case 1:
			{
				__instance.__1__state = -1;
				int i_5__ = __instance._i_5__3;
				__instance._i_5__3 = i_5__ + 1;
				break;
			}
			}
			if (__instance._i_5__3 >= 5)
			{
				__result = false;
				return false;
			}
			for (int i = 0; i < 5; i++)
			{
				float num = Random.Range(-0.1f, 0.1f);
				float num2 = Random.Range(-0.1f, 0.1f);
				float num3 = __instance._pos_5__2.x + num;
				float num4 = __instance._pos_5__2.y + num2;
				Bullet val = CreateBullet.Instance.SetBullet(num3, num4, ((Plant)__instance.__4__this).thePlantRow, (BulletType)PuffUltimateGatling.PlantID, (BulletMoveWay)16, false);
				if ((Object)(object)val != (Object)null)
				{
					float num5 = Random.Range(-15f, 15f) * ((float)Math.PI / 180f);
					Quaternion rotation = Quaternion.Euler(0f, 0f, num5);
					((Component)val).transform.rotation = rotation;
					val.fromType = ((Plant)__instance.__4__this).thePlantType;
					val.Damage = ((Plant)__instance.__4__this).attackDamage;
					val.normalSpeed = Random.Range(12f, 14f);
				}
			}
			__instance.__2__current = (Il2CppSystem.Object)new WaitForFixedUpdate();
			__instance.__1__state = 1;
			__result = true;
			return false;
		}
		return true;
	}
}
