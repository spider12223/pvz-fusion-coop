using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SniperHypno_BepInEx;

public class SniperHypno : MonoBehaviour
{
	private float _attackTimer;

	public SniperPea Plant => gameObject.GetComponent<SniperPea>();

	public SniperHypno()
		: base(ClassInjector.DerivedConstructorPointer<SniperHypno>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SniperHypno(IntPtr ptr)
		: base(ptr)
	{
	}

	public void AnimShoot()
	{
		SniperPea plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null))
		{
			GameObject gameObject = ((Plant)plant).SearchZombie();
			if (gameObject != null && gameObject.gameObject.TryGetComponent<Zombie>(out var component))
			{
				component.SetMindControl(0);
			}
		}
	}

	public void Update()
	{
		try
		{
			SniperPea plant = Plant;
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			_attackTimer += Time.deltaTime;
			if (_attackTimer < 1.5f)
			{
				return;
			}
			_attackTimer = 0f;
			GameObject gameObject = ((Plant)plant).SearchZombie();
			if (gameObject == null || !gameObject.gameObject.TryGetComponent<Zombie>(out var component))
			{
				return;
			}
			component.SetMindControl(0);
			try
			{
				component.BodyTakeDamage(300);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			if (Core.Instance != null)
			{
				Core.Instance.Log.LogError("SniperHypno_BepInEx: SniperHypno.Update 失败: " + ex.Message);
			}
		}
	}
}
