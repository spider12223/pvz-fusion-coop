using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(EffectManager))]
public static class EffectManagerPatch
{
	[HarmonyPatch("SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	[HarmonyPrefix]
	public static bool PreSetEffectPlant(ref Plant plant, ref EffectType effectType, ref float duration, ref float value, ref bool __result)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (CustomCore.CustomEffects.TryGetValue(effectType, out Func<Entity, float, float, object> value2))
		{
			BaseEffect val = (BaseEffect)value2((Entity)(object)plant, duration, value);
			((Entity)plant).effects[effectType] = val;
			if (val.first)
			{
				val.OnStart();
			}
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPatch("SetEffect", new Type[]
	{
		typeof(Zombie),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	[HarmonyPrefix]
	public static bool PreSetEffectZombie(ref Zombie zombie, ref EffectType effectType, ref float duration, ref float value, ref bool __result)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (CustomCore.CustomEffects.TryGetValue(effectType, out Func<Entity, float, float, object> value2))
		{
			BaseEffect val = (BaseEffect)value2((Entity)(object)zombie, duration, value);
			((Entity)zombie).effects[effectType] = val;
			if (val.first)
			{
				val.OnStart();
			}
			__result = true;
			return false;
		}
		return true;
	}
}
