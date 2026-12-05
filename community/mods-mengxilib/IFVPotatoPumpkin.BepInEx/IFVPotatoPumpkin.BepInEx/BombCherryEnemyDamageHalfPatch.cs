using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
internal static class BombCherryEnemyDamageHalfPatch
{
	private static readonly BindingFlags BombFlags;

	private static readonly FieldInfo ExplodeDamageField;

	private static readonly FieldInfo FromEnermyField;

	[HarmonyPrefix]
	public static void Prefix(BombCherry __instance, ref Plant plant, ref int __state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		__state = int.MinValue;
		if (__instance == null || (Object)(object)plant == null || (int)plant.thePlantType != 1791)
		{
			return;
		}
		bool flag;
		try
		{
			FieldInfo fromEnermyField = FromEnermyField;
			if (fromEnermyField == null)
			{
				return;
			}
			object value = fromEnermyField.GetValue(__instance);
			flag = value is bool && (bool)value;
		}
		catch
		{
			return;
		}
		if (!flag || ExplodeDamageField == null)
		{
			return;
		}
		try
		{
			if (ExplodeDamageField.GetValue(__instance) is int num)
			{
				__state = num;
				int num2 = num / 2;
				if (num2 < 1 && num > 0)
				{
					num2 = 1;
				}
				ExplodeDamageField.SetValue(__instance, num2);
			}
		}
		catch
		{
			__state = int.MinValue;
		}
	}

	[HarmonyPostfix]
	public static void Postfix(BombCherry __instance, int __state)
	{
		if (__instance == null || __state == int.MinValue || ExplodeDamageField == null)
		{
			return;
		}
		try
		{
			ExplodeDamageField.SetValue(__instance, __state);
		}
		catch
		{
		}
	}

	static BombCherryEnemyDamageHalfPatch()
	{
		BombFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo explodeDamageField;
		if ((explodeDamageField = typeof(BombCherry).GetField("explodeDamage", BombFlags)) == null)
		{
			explodeDamageField = typeof(BombCherry).GetField("<explodeDamage>k__BackingField", BombFlags) ?? typeof(BombCherry).GetField("_explodeDamage", BombFlags);
		}
		ExplodeDamageField = explodeDamageField;
		FieldInfo field;
		if ((field = typeof(BombCherry).GetField("fromEnermy", BombFlags)) == null)
		{
			field = typeof(BombCherry).GetField("fromEnemy", BombFlags);
		}
		FromEnermyField = field;
	}
}
