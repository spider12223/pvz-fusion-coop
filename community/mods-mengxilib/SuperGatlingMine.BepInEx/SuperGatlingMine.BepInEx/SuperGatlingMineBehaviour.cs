using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperGatlingMine.BepInEx;

public class SuperGatlingMineBehaviour : MonoBehaviour
{
	public float riseTime = 5f;

	public bool active;

	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	public Animator animator => gameObject.GetComponent<Animator>();

	public SuperGatlingMineBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SuperGatlingMineBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperGatlingMineBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	public void Awake()
	{
		Transform transform = base.transform.Find("GatlingPea_head");
		Transform transform2 = ((transform != null) ? transform.Find("Shoot") : null);
		if ((UnityEngine.Object)(object)plant != null && transform2 != null)
		{
			((Plant)plant).shoot = transform2;
		}
	}

	public float GetDistClosestZombie()
	{
		float num = float.MaxValue;
		Board instance = Board.Instance;
		if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) == null || (UnityEngine.Object)(object)plant == null)
		{
			return num;
		}
		List<Zombie> zombieArray = instance.zombieArray;
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying && val.theZombieRow == ((Plant)plant).thePlantRow)
			{
				float num2 = Vector3.Distance(transform.position, ((Component)(object)val).transform.position);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public void Update()
	{
		riseTime -= Time.deltaTime;
		if (!(riseTime > 0f) && !(animator == null))
		{
			animator.SetTrigger("rise");
			animator.ResetTrigger("mashed");
		}
	}

	public void AnimShoot()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			float num = Mathf.Clamp(GetDistClosestZombie() / 10f, 0f, 1f);
			((Plant)plant).thePlantAttackInterval = 1.5f - (1.4f - num * 1.4f);
		}
	}

	public void AnimRiseOver()
	{
		active = true;
	}

	public void OnTriggerEnter2D(Collider2D other)
	{
		if (!active || (UnityEngine.Object)(object)plant == null || animator == null || other == null || !other.TryGetComponent<Zombie>(out var component) || (UnityEngine.Object)(object)component == null)
		{
			return;
		}
		active = false;
		try
		{
			component.BodyTakeDamage(1800);
		}
		catch
		{
		}
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(15, transform.position, ((Plant)plant).thePlantRow, true);
		}
		catch
		{
		}
		Vector3 position = ((Component)(object)plant).transform.position;
		try
		{
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y + 0.8f), 1f))
			{
				if (!(item == null) && item.TryGetComponent<Zombie>(out var component2) && !((UnityEngine.Object)(object)component2 == null) && component2.theZombieRow == ((Plant)plant).thePlantRow)
				{
					try
					{
						component2.BodyTakeDamage(1800);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		animator.SetTrigger("mashed");
		animator.ResetTrigger("rise");
		riseTime = 5f;
	}
}
