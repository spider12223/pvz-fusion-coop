using Il2Cpp;
using MelonLoader;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CherryTallNut;

[HarmonyPatch(typeof(BoardAction), "CreateCherryExplode")]
public class Board_CreateCherryExplode_Patch
{
	[HarmonyPostfix]
	public static void Postfix(object[] __args)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		try
		{
			if (__args == null || __args.Length == 0)
			{
				return;
			}
			Vector2? vector = null;
			int? num = null;
			foreach (object obj in __args)
			{
				if (obj is Vector3 vector2)
				{
					vector = new Vector2(vector2.x, vector2.y);
				}
				else if (obj is Vector2 value)
				{
					vector = value;
				}
				else if (obj is int value2 && !num.HasValue)
				{
					num = value2;
				}
			}
			if (!vector.HasValue || !num.HasValue || (Object)(object)Mouse.Instance == null)
			{
				return;
			}
			foreach (Plant item in Lawnf.Get3x3Plants(Mouse.Instance.GetColumnFromX(vector.Value.x), num.Value).ToArray().ToList())
			{
				if ((Object)(object)item != null && (int)item.thePlantType == CherryTallNut.PlantID)
				{
					item.Recover(1000f, (DamageType)0, true, false);
				}
			}
		}
		catch
		{
		}
	}
}
