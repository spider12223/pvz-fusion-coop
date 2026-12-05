using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

internal static class MoonLight
{
	private static IntPtr boardPtr;

	private static int added;

	public static bool NeedsCleanup => added != 0;

	public static void Sync(int target)
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || ((Component)(object)instance).gameObject == null)
			{
				Reset(refund: false);
				return;
			}
			if (boardPtr != IntPtr.Zero && boardPtr != ((Il2CppObjectBase)(object)instance).Pointer)
			{
				added = 0;
			}
			if (target < 0)
			{
				target = 0;
			}
			int num = target - added;
			if (num != 0)
			{
				instance.AddLightLevel(num);
				added = target;
				boardPtr = ((Il2CppObjectBase)(object)instance).Pointer;
			}
		}
		catch (Exception ex)
		{
			Core.Instance?.Log.LogWarning("OblivionLunarCabbage: 调整光照等级失败: " + ex.Message);
		}
	}

	public static void Reset(bool refund)
	{
		try
		{
			if (refund && added != 0)
			{
				Board instance = Board.Instance;
				if ((UnityEngine.Object)(object)instance != null && ((Component)(object)instance).gameObject != null && (boardPtr == IntPtr.Zero || ((Il2CppObjectBase)(object)instance).Pointer == boardPtr))
				{
					instance.AddLightLevel(-added);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			added = 0;
			boardPtr = IntPtr.Zero;
		}
	}
}
