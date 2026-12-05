using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace OverloadCherryShooter_BepInEx;

public class OverloadCherryBullet : MonoBehaviour
{
	private Bullet bullet;

	private bool hasExploded;

	public OverloadCherryBullet()
		: base(ClassInjector.DerivedConstructorPointer<OverloadCherryBullet>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public OverloadCherryBullet(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		ResetState();
	}

	public void Start()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bullet = gameObject.GetComponent<Bullet>();
		if ((UnityEngine.Object)(object)bullet != null && bullet.theBulletType != OverloadCherryShooter.BulletID)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public void ResetState()
	{
		hasExploded = false;
		bullet = null;
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null)
		{
			bullet = gameObject.GetComponent<Bullet>();
		}
		if (!((UnityEngine.Object)(object)bullet == null) && !hasExploded && bullet.theBulletType == OverloadCherryShooter.BulletID && IsInGame() && !(collision == null) && !(collision.gameObject == null) && collision.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled)
		{
			Explode();
		}
	}

	public void OnTriggerStay2D(Collider2D collision)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null)
		{
			bullet = gameObject.GetComponent<Bullet>();
		}
		if (!((UnityEngine.Object)(object)bullet == null) && !hasExploded && bullet.theBulletType == OverloadCherryShooter.BulletID && IsInGame() && !(collision == null) && !(collision.gameObject == null) && collision.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled)
		{
			Explode();
		}
	}

	public void Update()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || hasExploded)
		{
			if ((UnityEngine.Object)(object)bullet == null && gameObject != null)
			{
				bullet = gameObject.GetComponent<Bullet>();
			}
			if ((UnityEngine.Object)(object)bullet == null)
			{
				return;
			}
		}
		if (!IsInGame() || ((Component)(object)bullet).gameObject == null || bullet.theBulletType != OverloadCherryShooter.BulletID)
		{
			return;
		}
		Vector3 position = ((Component)(object)bullet).transform.position;
		LayerMask layerMask = bullet.zombieLayer.m_Mask;
		foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 1.5f, layerMask))
		{
			if (item != null && item.gameObject != null && item.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled)
			{
				Explode();
				break;
			}
		}
	}

	private static bool IsInGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)GameAPP.theGameStatus == 0;
	}

	private void Explode()
	{
		if (hasExploded || (UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)Board.Instance == null || Board.Instance.boardAction == null)
		{
			return;
		}
		Board.Instance.boardAction.CreateCherryExplode(new Vector2(((Component)(object)bullet).transform.position.x, ((Component)(object)bullet).transform.position.y), bullet.theBulletRow, (CherryBombType)0, 1800, (PlantType)(-1), (Il2CppSystem.Action<Zombie>)null, true);
		Vector2 vector = new Vector2(((Component)(object)bullet).transform.position.x, ((Component)(object)bullet).transform.position.y);
		Vector2 pointA = vector - new Vector2(1.5f, 1.5f);
		Vector2 pointB = vector + new Vector2(1.5f, 1.5f);
		foreach (Collider2D item in Physics2D.OverlapAreaAll(pointA, pointB))
		{
			if (item != null && item.gameObject != null && item.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled)
			{
				component.BodyTakeDamage(1800);
				component.SetJalaed();
			}
		}
		hasExploded = true;
		if ((UnityEngine.Object)(object)bullet != null && ((Component)(object)bullet).gameObject != null)
		{
			bullet.Die();
		}
	}
}
