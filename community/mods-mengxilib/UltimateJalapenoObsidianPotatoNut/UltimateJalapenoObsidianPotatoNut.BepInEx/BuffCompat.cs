using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using MengxiLib.MelonLoader;

namespace UltimateJalapenoObsidianPotatoNut.BepInEx;

internal static class BuffCompat
{
	public static int RegisterCustomBuff(string text, BuffType buffType, Func<bool> canUnlock, int cost, PlantType icon, int level, BuffBgType bgType, ZombieType zombieType, int buffID, PlantType plantType, bool addProbability)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		MethodInfo[] methods = typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public);
		for (int i = 0; i < 2; i++)
		{
			MethodInfo[] array = methods;
			foreach (MethodInfo methodInfo in array)
			{
				if (methodInfo.Name != "RegisterCustomBuff")
				{
					continue;
				}
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == ((i == 0) ? 12 : 11))
				{
					object[] array2 = new object[parameters.Length];
					array2[0] = text;
					array2[1] = buffType;
					array2[2] = canUnlock;
					array2[3] = cost;
					array2[4] = icon;
					array2[5] = level;
					array2[6] = bgType;
					array2[7] = zombieType;
					array2[8] = buffID;
					array2[9] = plantType;
					array2[10] = addProbability;
					if (parameters.Length == 12)
					{
						Type parameterType = parameters[11].ParameterType;
						ref object reference = ref array2[11];
						object? obj;
						if (parameterType.IsEnum)
						{
							obj = Enum.ToObject(parameterType, 0);
						}
						else
						{
							obj = (parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null);
						}
						reference = obj;
					}
					try
					{
						return (int)methodInfo.Invoke(null, array2);
					}
					catch (TargetInvocationException)
					{
						throw;
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}
		throw new MissingMethodException("找不到兼容的 RegisterCustomBuff 重载");
	}
}
