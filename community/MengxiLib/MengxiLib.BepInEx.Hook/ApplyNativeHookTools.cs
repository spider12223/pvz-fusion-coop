using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;

namespace MengxiLib.MelonLoader.Hook;

internal static class ApplyNativeHookTools
{
	public static void RunAll()
	{
		Type[] allTypes = SystemTools.GetAllTypes();
		foreach (Type type in allTypes)
		{
			foreach (ApplyNativeHookAttribute customAttribute in type.GetCustomAttributes<ApplyNativeHookAttribute>())
			{
				MethodInfo method = type.GetMethod(customAttribute.TargetMethod, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method == null)
				{
					ManualLogSource cLogger = CustomCore.CLogger;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Not found method ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(customAttribute.TargetMethod);
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" on type ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(type);
					}
					cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				else
				{
					method.Invoke(null, Array.Empty<object>());
				}
			}
		}
	}
}
