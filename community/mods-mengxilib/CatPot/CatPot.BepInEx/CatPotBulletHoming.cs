using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace CatPot.BepInEx;

internal static class CatPotBulletHoming
{
	private static readonly HashSet<IntPtr> Applied = new HashSet<IntPtr>();

	internal static void TryApplyHoming(Bullet bullet)
	{
		try
		{
			if (!((UnityEngine.Object)(object)bullet == null) && !(((Il2CppObjectBase)(object)bullet).Pointer == IntPtr.Zero) && (UnityEngine.Object)(object)bullet.from != null && !Applied.Contains(((Il2CppObjectBase)(object)bullet).Pointer))
			{
				Plant val = bullet.from;
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && CatPotGrid.ShooterOnCatPot(val))
				{
					bullet.MoveWay = (BulletMoveWay)3;
					Applied.Add(((Il2CppObjectBase)(object)bullet).Pointer);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] 子弹追踪: " + ex.Message);
		}
	}

	internal static void ForgetBullet(IntPtr ptr)
	{
		if (ptr != IntPtr.Zero)
		{
			Applied.Remove(ptr);
		}
	}
}
