using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace JalaFireGatling;

public class JalaFireGatlingBulletMover(nint ptr) : MonoBehaviour(ptr)
{
	private Bullet _bullet;

	private Rigidbody2D _rb;

	private Zombie _currentTarget;

	private Vector3 _flyDirection = Vector3.right;

	private Vector3 _targetDirection = Vector3.right;

	private float _lastTargetCheckTime;

	private const float TARGET_CHECK_INTERVAL = 0.1f;

	private const float TURN_SPEED = 8f;

	private const float FLY_SPEED = 15f;

	private void Awake()
	{
		try
		{
			_bullet = GetComponent<Bullet>();
			_rb = GetComponent<Rigidbody2D>();
		}
		catch
		{
		}
	}

	private void Start()
	{
		try
		{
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
		catch
		{
		}
	}

	private void Update()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((Object)(object)_bullet == null) && !(_rb == null) && !(transform == null))
			{
				_ = GameAPP.theGameStatus;
			}
		}
		catch
		{
		}
	}

	private void UpdateTarget()
	{
		try
		{
			Board instance = Board.Instance;
			if ((Object)(object)instance == null || instance.zombieArray == null || transform == null)
			{
				_currentTarget = null;
				return;
			}
			List<Zombie> zombieArray = instance.zombieArray;
			int count = zombieArray.Count;
			if (count == 0)
			{
				_currentTarget = null;
			}
			else
			{
				if ((Object)(object)_currentTarget != null && _currentTarget.theHealth > 0 && ((Component)(object)_currentTarget).transform != null)
				{
					return;
				}
				Zombie currentTarget = null;
				float num = float.MaxValue;
				Vector3 position = transform.position;
				for (int i = 0; i < count; i++)
				{
					try
					{
						Zombie val = zombieArray[i];
						if (!((Object)(object)val == null) && val.theHealth > 0 && !(((Component)(object)val).transform == null))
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
}
