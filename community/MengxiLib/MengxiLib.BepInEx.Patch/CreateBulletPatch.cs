using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using Unity.VisualScripting;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(CreateBullet))]
public static class CreateBulletPatch
{
	[HarmonyPatch("SetBullet")]
	[HarmonyPrefix]
	public static void PreSetBullet(float x, float y, ref BulletType theBulletType, out (bool, BulletType, BulletType, PlantType) __state)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected I4, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Expected I4, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected I4, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		foreach (Collider2D item4 in Physics2D.OverlapCircleAll(new Vector2(x - 0.1f, y), 0.2f, LayerMask.GetMask("Plant")))
		{
			if (!(item4 == null) && !(item4.gameObject == null) && !item4.IsDestroyed() && !item4.gameObject.IsDestroyed() && item4.TryGetComponent<Plant>(out var component) && !((Object)(object)component == null) && !((Object)(object)component).IsDestroyed() && GameAPP.resourcesManager.plantSkinDic.TryGetValue(component.thePlantType, out var value) && CustomCore.CustomBulletsSkinID.TryGetValue((component.thePlantType, theBulletType, value), out List<BulletType> value2))
			{
				BulletType item = theBulletType;
				theBulletType = (BulletType)(int)value2[Random.Range(0, value2.Count)];
				__state = (true, item, theBulletType, component.thePlantType);
				return;
			}
		}
		foreach (Collider2D item5 in Physics2D.OverlapCircleAll(new Vector2(x - 0.1f, y), 0.2f, LayerMask.GetMask("Bullet")))
		{
			if (!(item5 == null) && !(item5.gameObject == null) && !item5.IsDestroyed() && !item5.gameObject.IsDestroyed() && item5.TryGetComponent<Bullet>(out var component2) && !((Object)(object)component2 == null) && !((Object)(object)component2).IsDestroyed() && ((Component)(object)component2).GetData("MengxiLib_SkinFromType") != null && ((Component)(object)component2).GetData("MengxiLib_SkinData") != null)
			{
				PlantType data = ((Component)(object)component2).GetData<PlantType>("MengxiLib_SkinFromType");
				if (GameAPP.resourcesManager.plantSkinDic.TryGetValue(data, out var value3) && CustomCore.CustomBulletsSkinID.TryGetValue((data, theBulletType, value3), out List<BulletType> value4))
				{
					BulletType item2 = theBulletType;
					theBulletType = (BulletType)(int)value4[Random.Range(0, value4.Count)];
					__state = (true, item2, theBulletType, data);
					return;
				}
			}
		}
		foreach (PositionRecorder.RecordPosition recordPosition in PositionRecorder.GetRecordPositions(new Vector2(x - 0.1f, y), 0.1f))
		{
			if (GameAPP.resourcesManager.plantSkinDic.TryGetValue(recordPosition.plantType, out var value5) && CustomCore.CustomBulletsSkinID.TryGetValue((recordPosition.plantType, theBulletType, value5), out List<BulletType> value6))
			{
				BulletType item3 = theBulletType;
				theBulletType = (BulletType)(int)value6[Random.Range(0, value6.Count)];
				__state = (true, item3, theBulletType, recordPosition.plantType);
				PositionRecorder.RemovePosition(recordPosition.index);
				return;
			}
		}
		__state = (false, (BulletType)(-1), (BulletType)(-1), (PlantType)(-1));
	}

	[HarmonyPatch("SetBullet")]
	[HarmonyPostfix]
	public static void PostSetBullet(ref Bullet __result, (bool, BulletType, BulletType, PlantType) __state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (__state.Item1)
		{
			__result.theBulletType = __state.Item2;
			((Component)(object)__result).SetData("MengxiLib_SkinData", __state.Item3);
			((Component)(object)__result).SetData("MengxiLib_SkinFromType", __state.Item4);
		}
	}
}
