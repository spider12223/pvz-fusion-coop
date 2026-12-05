using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateGatlingBlover))]
public static class UltimateGatlingBloverPatch
{
	[HarmonyPatch("AttributeEvent")]
	[HarmonyPrefix]
	public static bool PreAttributeEvent(UltimateGatlingBlover __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && (((Plant)__instance).thePlantType == DoomGatlingBlover.PlantID || ((Plant)__instance).thePlantType == UltimateDoomGatlingBlover.PlantID))
		{
			int attributeCount = ((Plant)__instance).attributeCount;
			((Plant)__instance).attributeCount = attributeCount + 1;
			Vector3 position = ((Plant)__instance).shoot.position;
			DoomGatlingBlover component = ((Component)__instance).GetComponent<DoomGatlingBlover>();
			BulletType bulletType = component.GetBulletType();
			Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)__instance).thePlantRow, bulletType, (BulletMoveWay)0, false);
			if ((Object)(object)val == (Object)null)
			{
				return false;
			}
			val.Damage = ((Plant)__instance).attackDamage;
			val.fromType = ((Plant)__instance).thePlantType;
			if (component.IsBigShoot())
			{
				val.theStatus = (BulletStatus)6;
				val.Damage *= 6;
				((Plant)__instance).attributeCount = 0;
			}
			GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
			return false;
		}
		return true;
	}

	[HarmonyPatch("DieEventMustExecute")]
	[HarmonyPrefix]
	public static bool DieEventMustExecute(UltimateGatlingBlover __instance, ref Plant.DieReason reason)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && (int)reason == 7)
		{
			if (((Plant)__instance).thePlantType == DoomGatlingBlover.PlantID)
			{
				Lawnf.SetDroppedCard(((Vector2)(((Plant)__instance).shoot.position)), (PlantType)907, 0);
				return false;
			}
			if (((Plant)__instance).thePlantType == UltimateDoomGatlingBlover.PlantID)
			{
				Lawnf.SetDroppedCard(((Vector2)(((Plant)__instance).shoot.position)), (PlantType)971, 0);
				return false;
			}
		}
		return true;
	}
}
