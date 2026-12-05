using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(MixData), "InitMixData")]
internal static class MixDataInitMixDataPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		try
		{
			int num = 935;
			BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			FieldInfo field = typeof(MixData).GetField("_parentNodes", bindingAttr);
			if (field == null)
			{
				return;
			}
			object value = field.GetValue(null);
			if (value != null)
			{
				PropertyInfo property = value.GetType().GetProperty("Item");
				if (!(property == null))
				{
					property.SetValue(value, ((PlantType)(-1), (PlantType)(-1)), new object[1] { num });
				}
			}
		}
		catch
		{
		}
	}
}
