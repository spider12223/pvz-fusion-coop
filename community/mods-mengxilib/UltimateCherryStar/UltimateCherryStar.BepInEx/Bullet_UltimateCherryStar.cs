using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCherryStar.BepInEx;

public class Bullet_UltimateCherryStar : MonoBehaviour
{
	private bool exploded;

	public Bullet_UltimateCherryStar()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_UltimateCherryStar>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_UltimateCherryStar(IntPtr pointer)
		: base(pointer)
	{
	}

	private void OnEnable()
	{
		exploded = false;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (exploded)
		{
			return;
		}
		try
		{
			Zombie val = ((other != null) ? other.GetComponentInParent<Zombie>() : null);
			if ((UnityEngine.Object)(object)val == null && other != null)
			{
				val = other.GetComponent<Zombie>();
			}
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			exploded = true;
			Bullet component = GetComponent<Bullet>();
			int num = (((UnityEngine.Object)(object)component != null) ? component.Damage : 0);
			int num2 = (((UnityEngine.Object)(object)component != null) ? component.theBulletRow : 0);
			Vector3 position = transform.position;
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(11, position, num2, true);
			List<Zombie> list = (((UnityEngine.Object)(object)Board.Instance != null) ? Board.Instance.zombieArray : null);
			if (list != null)
			{
				for (int num3 = list.Count - 1; num3 >= 0; num3--)
				{
					Zombie val2 = list[num3];
					if (!((UnityEngine.Object)(object)val2 == null) && val2.theZombieRow == num2)
					{
						val2.BodyTakeDamage(num);
					}
				}
			}
			if ((UnityEngine.Object)(object)component != null)
			{
				component.Die();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateCherryStar] 爆破星星命中处理失败: " + ex.Message);
		}
	}
}
