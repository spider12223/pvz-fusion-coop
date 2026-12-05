using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateSunChomper.BepInEx;

public class SunCherrySplashComponent : MonoBehaviour
{
	private bool _splashed;

	private const float SplashRadius = 1.5f;

	public SunCherrySplashComponent()
		: base(ClassInjector.DerivedConstructorPointer<SunCherrySplashComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SunCherrySplashComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnDestroy()
	{
		if (_splashed)
		{
			return;
		}
		_splashed = true;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Vector3 position = transform.position;
			int num = 0;
			try
			{
				num = Mathf.RoundToInt((float)Board.Instance.theSun * 0.3f);
			}
			catch
			{
			}
			if (num < 0)
			{
				num = 0;
			}
			List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			float num2 = 2.25f;
			int count = allZombies.Count;
			int num3 = 0;
			for (int i = 0; i < count; i++)
			{
				Zombie val = null;
				try
				{
					if (i < allZombies.Count)
					{
						val = allZombies[i];
					}
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)val == null)
				{
					continue;
				}
				try
				{
					if (val.beforeDying || val.isMindControlled)
					{
						continue;
					}
					goto IL_00c4;
				}
				catch
				{
				}
				continue;
				IL_00c4:
				Vector3 vector;
				try
				{
					vector = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
				}
				catch
				{
					continue;
				}
				float num4 = vector.x - position.x;
				float num5 = vector.y - position.y;
				if (num4 * num4 + num5 * num5 > num2)
				{
					continue;
				}
				try
				{
					val.BodyTakeDamage(9000);
				}
				catch
				{
				}
				if (num > 0)
				{
					try
					{
						((Entity)val).TakeDamage(num, (IDamageMaker)null, (DamageType)6, (PlantType)5247, false);
					}
					catch
					{
						try
						{
							val.BodyTakeDamage(num);
						}
						catch
						{
						}
					}
				}
				num3++;
			}
			if (num3 > 0)
			{
				Core.LogV("[圣樱战神] 圣光樱桃溅射：命中 " + num3 + " 只（附加真伤 " + num + "）");
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 圣光樱桃溅射失败: " + ex.Message);
		}
	}
}
