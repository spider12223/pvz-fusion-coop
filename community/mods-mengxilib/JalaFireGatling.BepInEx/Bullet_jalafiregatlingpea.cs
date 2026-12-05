using Il2Cpp;
using MelonLoader;
using Il2CppSystem;
using JalaFireGatling;
using UnityEngine;

public class Bullet_jalafiregatlingpea : Bullet_superCherry
{
	private const float BurnDuration = 10f;

	private const int BurnDamagePerSecond = 100;

	private Rigidbody2D _rb;

	private Transform _head;

	private bool _headInitialized;

	public Bullet_jalafiregatlingpea(nint ptr)
		: base(ptr)
	{
	}

	public override void HitZombie(Zombie zombie)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)((Bullet)this).board == null)
		{
			return;
		}
		try
		{
			try
			{
				zombie.SetJalaed();
			}
			catch
			{
			}
			try
			{
				zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
			}
			catch
			{
			}
			try
			{
				Vector3 position = ((Component)this).transform.position;
				((Bullet)this).board.boardAction.CreateCherryExplode((Vector2)position, zombie.theZombieRow, (CherryBombType)2, ((Bullet)this).Damage, ((Bullet)this).fromType, (Action<Zombie>)null, true);
			}
			catch
			{
			}
			try
			{
				BurningStatus burningStatus = ((Component)(object)zombie).gameObject.GetComponent<BurningStatus>();
				if (burningStatus == null)
				{
					burningStatus = ((Component)(object)zombie).gameObject.AddComponent<BurningStatus>();
				}
				int num = 100;
				try
				{
					if (Core.BuffRageId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffRageId))
					{
						num *= 2;
					}
				}
				catch
				{
				}
				burningStatus.ResetBurn(num, 10f);
			}
			catch
			{
			}
		}
		finally
		{
			try
			{
				((Bullet)this).Die();
			}
			catch
			{
			}
		}
	}

	public override void HitLand()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)((Bullet)this).board == null)
		{
			((Bullet_superCherry)this).HitLand();
			return;
		}
		try
		{
			((Bullet)this).board.boardAction.CreateCherryExplode((Vector2)((Component)this).transform.position, ((Bullet)this).theBulletRow, (CherryBombType)2, ((Bullet)this).Damage, ((Bullet)this).fromType, (Action<Zombie>)null, true);
		}
		catch
		{
		}
		finally
		{
			try
			{
				((Bullet)this).Die();
			}
			catch
			{
			}
		}
	}

	private void LateUpdate()
	{
		try
		{
			if (_rb == null)
			{
				_rb = ((Component)this).GetComponent<Rigidbody2D>();
			}
			if (!_headInitialized)
			{
				_headInitialized = true;
				_head = ((((Component)this).transform.childCount > 0) ? ((Component)this).transform.GetChild(0) : ((Component)this).transform);
			}
			if (!(_rb == null) && !(_head == null))
			{
				Vector2 velocity = _rb.velocity;
				if (velocity.sqrMagnitude >= 0.0001f)
				{
					float angle = Mathf.Atan2(velocity.y, velocity.x) * 57.29578f;
					_head.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
				}
			}
		}
		catch
		{
		}
	}
}
