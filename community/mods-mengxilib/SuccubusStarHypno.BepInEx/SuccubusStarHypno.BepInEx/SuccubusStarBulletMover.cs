using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

public class SuccubusStarBulletMover : MonoBehaviour
{
	public Bullet bullet;

	public Vector2 velocity;

	public float speed = 6f;

	public float lifeTime = 5f;

	private float _time;

	public SuccubusStarBulletMover()
		: base(ClassInjector.DerivedConstructorPointer<SuccubusStarBulletMover>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuccubusStarBulletMover(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			bullet = gameObject.GetComponent<Bullet>();
		}
	}

	private void OnEnable()
	{
		_time = 0f;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		_ = GameAPP.theGameStatus;
	}
}
