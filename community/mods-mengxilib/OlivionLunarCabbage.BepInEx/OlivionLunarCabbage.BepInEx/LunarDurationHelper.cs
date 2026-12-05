using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

public static class LunarDurationHelper
{
	private static FieldInfo _mouseColliderField;

	private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	public static void ExtendLunarDuration(Lunar lunar)
	{
		if ((UnityEngine.Object)(object)lunar == null)
		{
			return;
		}
		try
		{
			if (_mouseColliderField == null)
			{
				_mouseColliderField = typeof(Lunar).GetField("mouseCollider", Flags);
			}
			if (_mouseColliderField != null)
			{
				object value = _mouseColliderField.GetValue(lunar);
				if (value is int)
				{
					_mouseColliderField.SetValue(lunar, 900);
				}
				else if (value is float)
				{
					_mouseColliderField.SetValue(lunar, 15f);
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 延长月亮持续时间失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
