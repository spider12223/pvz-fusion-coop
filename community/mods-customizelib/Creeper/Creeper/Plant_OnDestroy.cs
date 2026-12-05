using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using HarmonyLib;
using Il2CppSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace Creeper;

[HarmonyPatch(typeof(Plant), "Die")]
public class Plant_OnDestroy
{
	[HarmonyPostfix]
	public static void Prefix(Plant __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)__instance != (Object)null) || (int)__instance.thePlantType != Creeper.PlantID || !((Object)(object)Board.Instance != (Object)null) || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			for (int i = 0; i < Board.Instance.columnNum; i++)
			{
				for (int j = 0; j < Board.Instance.rowNum; j++)
				{
					Board.Instance.boardAction.SetDoom(i, j, true, default(Vector2), 99999999, null, true, (PlantType)(-1), (ParticleType)25);
					Board.Instance.boardAction.SetPit(i, j);
				}
			}
			Board.Instance.SetSun(250);
			for (int num = Board.Instance.griditemArray.Count - 1; num >= 0; num--)
			{
				Object.Destroy((Object)(object)ComponentHolderProtocol.GameObject((Object)(object)Board.Instance.griditemArray[num]));
			}
			Board.Instance.griditemArray.Clear();
			Board.Instance.SetSun(99999);
			return;
		}
		for (int k = 0; k < Board.Instance.columnNum; k++)
		{
			for (int l = 0; l < Board.Instance.rowNum; l++)
			{
				Board.Instance.boardAction.SetDoom(k, l, true, default(Vector2), 99999999, null, true, (PlantType)(-1), (ParticleType)25);
				Board.Instance.boardAction.SetPit(k, l);
			}
		}
		Board.Instance.SetSun(99999);
	}
}
