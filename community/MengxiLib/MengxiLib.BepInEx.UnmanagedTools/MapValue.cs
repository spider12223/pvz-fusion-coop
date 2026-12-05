using Il2Cpp;
using MelonLoader;
using System;
using System.IO;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader.LibTools;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class MapValue
{
	private static bool Enable = false;

	private static Assembly PatcherAssembly = null;

	private static Action<IntPtr, IntPtr, int> SetMapDelegate = null;

	private static Func<IntPtr, (IntPtr, int)> GetMapDelegate = null;

	private static Action<IntPtr> RemoveMapDelegate = null;

	private static ManualLogSource Logger = new ManualLogSource("LibResetValueLoader");

	internal static void InitDatas()
	{
		if (Enable)
		{
			return;
		}
		string text = Path.Combine(Environment.CurrentDirectory, Strings.PatcherPath);
		if (!File.Exists(text))
		{
			Console.WriteLine("Not found patcher in " + text);
			return;
		}
		PatcherAssembly = System.Reflection.Assembly.LoadFrom(text);
		Type type = PatcherAssembly.GetType(Strings.PatcherCoreName);
		if (type == null)
		{
			ManualLogSource logger = Logger;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("Can't find type ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(Strings.PatcherPath);
			}
			logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		else
		{
			MethodInfo method = type.GetMethod("SetMap", BindingFlags.Static | BindingFlags.Public);
			SetMapDelegate = (Action<IntPtr, IntPtr, int>)Delegate.CreateDelegate(typeof(Action<IntPtr, IntPtr, int>), null, method);
			MethodInfo method2 = type.GetMethod("GetMap", BindingFlags.Static | BindingFlags.Public);
			GetMapDelegate = (Func<IntPtr, (IntPtr, int)>)Delegate.CreateDelegate(typeof(Func<IntPtr, (IntPtr, int)>), null, method2);
			MethodInfo method3 = type.GetMethod("RemoveMap", BindingFlags.Static | BindingFlags.Public);
			RemoveMapDelegate = (Action<IntPtr>)Delegate.CreateDelegate(typeof(Action<IntPtr>), null, method3);
			Enable = true;
		}
	}

	public static void SetMap(IntPtr key, IntPtr value, int size)
	{
		InitDatas();
		SetMapDelegate(key, value, size);
	}

	public static (IntPtr, int) GetMap(IntPtr key)
	{
		InitDatas();
		return GetMapDelegate(key);
	}

	public static void RemoveMap(IntPtr key)
	{
		InitDatas();
		RemoveMapDelegate(key);
	}
}
