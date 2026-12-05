using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateMachineStar;

public class MachineStarBulletMover : MonoBehaviour
{
	public Bullet bullet;

	public Vector2 velocity;

	public float speed = 24f;

	public float lifeTime = 6f;

	private float timeAlive;

	private bool triedOnce;

	public MachineStarBulletMover()
		: base(ClassInjector.DerivedConstructorPointer<MachineStarBulletMover>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public MachineStarBulletMover(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)bullet == null)
			{
				bullet = GetComponent<Bullet>();
			}
		}
		catch
		{
		}
	}

	private void OnEnable()
	{
		timeAlive = 0f;
		triedOnce = false;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		_ = GameAPP.theGameStatus;
	}
}
