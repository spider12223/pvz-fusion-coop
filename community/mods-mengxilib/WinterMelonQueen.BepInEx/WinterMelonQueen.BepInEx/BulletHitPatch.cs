using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace WinterMelonQueen.BepInEx;

[HarmonyPatch]
public static class BulletHitPatch
{
	[HarmonyPostfix]
	[HarmonyPatch(typeof(Bullet), "HitZombie", new Type[] { typeof(Zombie) })]
	public static void PostHitZombie(Bullet __instance, Zombie zombie)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && (int)__instance.theBulletType == 60 && !((UnityEngine.Object)(object)__instance.from == null) && (int)__instance.from.thePlantType == 1770)
			{
				AddFreezeValue(zombie, 10);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 子弹命中处理失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void AddFreezeValue(Zombie zombie, int value)
	{
		try
		{
			FieldInfo field = typeof(Zombie).GetField("freezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field.GetValue(zombie) is int num)
			{
				field.SetValue(zombie, num + value);
				return;
			}
			MethodInfo method = typeof(Zombie).GetMethod("AddFreezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(zombie, new object[1] { value });
				return;
			}
			MethodInfo method2 = typeof(Zombie).GetMethod("SetFreezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				int freezeValue = GetFreezeValue(zombie);
				method2.Invoke(zombie, new object[1] { freezeValue + value });
				return;
			}
			PropertyInfo property = typeof(Zombie).GetProperty("FreezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null && property.CanRead && property.CanWrite)
			{
				object value2 = property.GetValue(zombie);
				if (value2 != null)
				{
					int num2 = (int)value2;
					property.SetValue(zombie, num2 + value);
					return;
				}
			}
			Core.PluginLog?.LogWarning("[冰瓜女王] 无法找到添加冻结值的方法，冻结效果可能无法生效。");
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(15, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 添加冻结值失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static int GetFreezeValue(Zombie zombie)
	{
		try
		{
			FieldInfo field = typeof(Zombie).GetField("freezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field.GetValue(zombie) is int result)
			{
				return result;
			}
			PropertyInfo property = typeof(Zombie).GetProperty("FreezeValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null && property.CanRead && property.GetValue(zombie) is int result2)
			{
				return result2;
			}
		}
		catch
		{
		}
		return 0;
	}
}
