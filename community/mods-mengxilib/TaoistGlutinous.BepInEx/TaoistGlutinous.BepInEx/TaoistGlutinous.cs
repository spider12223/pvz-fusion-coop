using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace TaoistGlutinous.BepInEx;

public class TaoistGlutinous : MonoBehaviour
{
	private static readonly Dictionary<IntPtr, float> _lastAttackTime = new Dictionary<IntPtr, float>();

	public Cabbage plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<Cabbage>();
			}
			catch
			{
				return null;
			}
		}
	}

	public TaoistGlutinous()
		: base(ClassInjector.DerivedConstructorPointer<TaoistGlutinous>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TaoistGlutinous(IntPtr pointer)
		: base(pointer)
	{
	}

	public Bullet Shoot()
	{
		Attack();
		return null;
	}

	[HideFromIl2Cpp]
	public void Attack()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Cabbage val = plant;
			if ((UnityEngine.Object)(object)val == null || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			float time = Time.time;
			if (!_lastAttackTime.TryGetValue(((Il2CppObjectBase)(object)val).Pointer, out var value) || !(time - value < 0.15f))
			{
				_lastAttackTime[((Il2CppObjectBase)(object)val).Pointer] = time;
				Zombie val2 = FindNearestAhead(val);
				if (!((UnityEngine.Object)(object)val2 == null))
				{
					StickyRiceDebuff.AttachOrRefresh(val2, (Plant)(object)val);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] Attack 异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	[HideFromIl2Cpp]
	public static Zombie FindNearestAhead(Cabbage plant)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null || ((Entity)plant).board.zombieArray == null)
		{
			return null;
		}
		Zombie result = null;
		float num = float.MaxValue;
		int thePlantRow = ((Plant)plant).thePlantRow;
		float num2;
		try
		{
			num2 = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position.x : ((Component)(object)plant).transform.position.x);
		}
		catch
		{
			num2 = ((Component)(object)plant).transform.position.x;
		}
		try
		{
			foreach (Zombie item in ((Entity)plant).board.zombieArray)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				try
				{
					if (item.beforeDying || !item.Alive || item.theHealth <= 0 || item.isMindControlled || !Lawnf.InLandStatus(item.theStatus) || Math.Abs(item.theZombieRow - thePlantRow) > 0)
					{
						continue;
					}
					float x = ((Component)(object)item).transform.position.x;
					if (!(x < num2 - 0.3f))
					{
						float num3 = x - num2;
						if (num3 < num)
						{
							num = num3;
							result = item;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return result;
	}
}
