using Il2Cpp;
using MelonLoader;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class Bullet_jalafiregatlingpea1(nint ptr) : Bullet_ultimateCattail(ptr)
{
	private const float BurnDuration = 10f;

	private const int BurnDamagePerSecond = 100;

	private Rigidbody2D _rb;

	private Zombie _currentTarget;

	private Vector3 _flyDirection = Vector3.right;

	private Vector3 _targetDirection = Vector3.right;

	private float _lastTargetCheckTime;

	private const float TARGET_CHECK_INTERVAL = 0.1f;

	private const float TURN_SPEED = 8f;

	private const float FLY_SPEED = 15f;

	public void Update()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_rb == null)
			{
				_rb = ((Component)this).GetComponent<Rigidbody2D>();
				if (_rb != null && _rb.velocity.sqrMagnitude > 0.01f)
				{
					_flyDirection = _rb.velocity.normalized;
					_targetDirection = _flyDirection;
				}
				else
				{
					_flyDirection = Vector3.right;
					_targetDirection = Vector3.right;
				}
			}
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private void UpdateTargetInternal()
	{
		try
		{
			Board board = ((Bullet)this).board;
			if ((UnityEngine.Object)(object)board == null || board.zombieArray == null || ((Component)this).transform == null)
			{
				_currentTarget = null;
				return;
			}
			List<Zombie> zombieArray = board.zombieArray;
			int count = zombieArray.Count;
			if (count == 0)
			{
				_currentTarget = null;
			}
			else
			{
				if ((UnityEngine.Object)(object)_currentTarget != null && _currentTarget.theHealth > 0 && ((Component)(object)_currentTarget).transform != null)
				{
					return;
				}
				Zombie currentTarget = null;
				float num = float.MaxValue;
				Vector3 position = ((Component)this).transform.position;
				for (int i = 0; i < count; i++)
				{
					try
					{
						Zombie val = zombieArray[i];
						if (!((UnityEngine.Object)(object)val == null) && val.theHealth > 0 && !(((Component)(object)val).transform == null))
						{
							float num2 = Vector3.Distance(position, ((Component)(object)val).transform.position);
							if (num2 < num)
							{
								num = num2;
								currentTarget = val;
							}
						}
					}
					catch
					{
					}
				}
				_currentTarget = currentTarget;
			}
		}
		catch
		{
			_currentTarget = null;
		}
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
				burningStatus.ResetBurn(100, 10f);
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
			((Bullet_ultimateCattail)this).HitLand();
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
}
