using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using Il2CppCore;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace CrazySqualourBepInEx;

[HarmonyPatch(typeof(Squash), "AttackZombie")]
public class SqualourDiePatch
{
	[HarmonyPostfix]
	public static void Postfix(Squash __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		EndoFlameSaver endoFlameSaver = default;
		if (((int)((Plant)__instance).thePlantType != 248 && (int)((Plant)__instance).thePlantType != 1913 && (int)((Plant)__instance).thePlantType != 1914) || !((Component)__instance).TryGetComponent<EndoFlameSaver>(out endoFlameSaver) || !((Object)(object)endoFlameSaver.endoFlame != (Object)null))
		{
			return;
		}
		EndoFlame val = default;
		for (int i = 0; i < endoFlameSaver.endoFlame.attributeCount; i++)
		{
			if (((Component)endoFlameSaver.endoFlame).TryGetComponent<EndoFlame>(out val))
			{
				SpawnSun(((Component)((Entity)val).axis).transform.position);
			}
		}
		endoFlameSaver.endoFlame.Crashed(0, 0, (Zombie)null);
		if (GameAPP.theBoardLevel == Core.levelID && (int)GameAPP.theBoardType == 66)
		{
			GetRandomEvent(__instance);
		}
		if ((int)((Plant)__instance).thePlantType == 1913)
		{
			GameAPP.board.GetComponent<Board>().boardAction.CreateFireLine(((Component)__instance).GetComponent<Plant>().thePlantRow, 1800, false, false, true, (Action<Zombie>)null, (PlantType)(-1));
		}
		if ((int)((Plant)__instance).thePlantType == 1914)
		{
			GameAPP.board.GetComponent<Board>().boardAction.CreateFreeze(Vector2.zero, 4f, true);
		}
		((Component)__instance).GetComponent<Squalour>().LourDie();
	}

	public static void GetRandomEvent(Squash plant)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Invalid comparison between Unknown and I4
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Invalid comparison between Unknown and I4
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Invalid comparison between Unknown and I4
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Invalid comparison between Unknown and I4
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Invalid comparison between Unknown and I4
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Invalid comparison between Unknown and I4
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		int columnFromX = Mouse.Instance.GetColumnFromX(((Component)((Entity)plant).axis).transform.position.x);
		int num = Mouse.Instance.GetRowFromY(((Component)((Entity)plant).axis).transform.position.x, ((Component)((Entity)plant).axis).transform.position.y) + 1;
		int num2 = Random.Range(0, 100);
		if (num2 < 5)
		{
			CreatePlant.Instance.SetPlant(columnFromX + 1, num - 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX + 1, num, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX + 1, num + 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX, num, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX, num + 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX, num - 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX - 1, num - 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX - 1, num, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
			CreatePlant.Instance.SetPlant(columnFromX - 1, num + 1, (PlantType)1054, (Plant)null, default(Vector2), false, true, (Plant)null);
		}
		else if (num2 < 25)
		{
			switch (Random.Range(1, 3))
			{
			case 0:
				if ((int)((Plant)plant).thePlantType == 248)
				{
					Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)248, 0);
				}
				else if ((int)((Plant)plant).thePlantType == 1913)
				{
					Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)1913, 0);
				}
				else if ((int)((Plant)plant).thePlantType == 1914)
				{
					Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)1914, 0);
				}
				break;
			case 1:
			{
				for (int i = 0; i < 2; i++)
				{
					if ((int)((Plant)plant).thePlantType == 248)
					{
						Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)248, 0);
					}
					else if ((int)((Plant)plant).thePlantType == 1913)
					{
						Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)1913, 0);
					}
					else if ((int)((Plant)plant).thePlantType == 1914)
					{
						Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)1914, 0);
					}
				}
				break;
			}
			case 2:
				CreatePlant.Instance.SetPlant(columnFromX, num, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX + 1, num - 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX + 1, num, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX + 1, num + 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX, num + 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX, num - 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX, num - 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX - 1, num - 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX - 1, num, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				CreatePlant.Instance.SetPlant(columnFromX - 1, num + 1, (PlantType)1057, (Plant)null, default(Vector2), false, true, (Plant)null);
				break;
			}
		}
		else if (num2 < 100)
		{
			Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)plant).axis).transform.position)), (PlantType)1202, 0);
		}
		InGameText.Instance.ShowText("Cat Squash's Gift!", 1.5f, false, -400f);
	}

	public static void SpawnSun(Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		CreateItem.Instance.SetCoin(0, 0, 0, 0, position, false);
	}
}
