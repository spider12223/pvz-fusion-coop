using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateViciousStar.BepInEx;

public class ViciousStarBulletMover : MonoBehaviour
{
	public Bullet bullet;

	public Vector2 velocity;

	public float speed = 30f;

	public float lifeTime = 6f;

	private float _time;

	private float _lastTargetSearchTime = -1f;

	private const float TARGET_SEARCH_INTERVAL = 0.15f;

	private Zombie _cachedTarget;

	private Zombie _lastStuckTarget;

	private float _stuckTargetStartTime;

	private const float STUCK_TARGET_MAX_TIME = 0.6f;

	private Vector3 _lastPosition;

	private float _lastPositionCheckTime;

	private const float POSITION_CHECK_INTERVAL = 0.5f;

	private const float MIN_POSITION_CHANGE = 0.08f;

	private Rigidbody2D _cachedRigidbody;

	private bool _rigidbodyChecked;

	public ViciousStarBulletMover()
		: base(ClassInjector.DerivedConstructorPointer<ViciousStarBulletMover>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ViciousStarBulletMover(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)bullet == null)
			{
				bullet = gameObject.GetComponent<Bullet>();
			}
		}
		catch
		{
		}
	}

	private void OnEnable()
	{
		_time = 0f;
		_lastTargetSearchTime = -1f;
		_cachedTarget = null;
		_lastStuckTarget = null;
		_stuckTargetStartTime = 0f;
		_lastPosition = transform.position;
		_lastPositionCheckTime = Time.time;
		_cachedRigidbody = null;
		_rigidbodyChecked = false;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus != 0 || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)bullet == null)
		{
			bullet = gameObject.GetComponent<Bullet>();
			if ((UnityEngine.Object)(object)bullet == null)
			{
				return;
			}
		}
		float deltaTime = Time.deltaTime;
		float time = Time.time;
		Vector3 position = transform.position;
		if (position.x > 30f || position.x < -15f || position.y > 15f || position.y < -15f)
		{
			try
			{
				bullet.Die();
				return;
			}
			catch
			{
				return;
			}
		}
		if (time - _lastPositionCheckTime >= 0.5f)
		{
			float num = position.x - _lastPosition.x;
			float num2 = position.y - _lastPosition.y;
			if (num * num + num2 * num2 < 0.0064f)
			{
				try
				{
					bullet.Die();
					return;
				}
				catch
				{
					return;
				}
			}
			_lastPosition = position;
			_lastPositionCheckTime = time;
		}
		bool flag = (UnityEngine.Object)(object)_cachedTarget == null || ((Component)(object)_cachedTarget).gameObject == null || !((Component)(object)_cachedTarget).gameObject.activeInHierarchy || _cachedTarget.beforeDying || _cachedTarget.isMindControlled;
		float num3 = 0.15f * (flag ? 0.8f : 1f);
		if (flag || time - _lastTargetSearchTime >= num3)
		{
			_lastTargetSearchTime = time;
			Zombie val = null;
			float num4 = float.MaxValue;
			try
			{
				List<Zombie> zombieArray = Board.Instance.zombieArray;
				if (zombieArray != null)
				{
					for (int i = 0; i < zombieArray.Count; i++)
					{
						Zombie val2 = zombieArray[i];
						if (!((UnityEngine.Object)(object)val2 == null) && !val2.beforeDying && !val2.isMindControlled && !(((Component)(object)val2).gameObject == null) && ((Component)(object)val2).gameObject.activeInHierarchy)
						{
							Vector3 position2 = ((Component)(object)val2).transform.position;
							float num5 = position2.x - position.x;
							float num6 = position2.y - position.y;
							float num7 = num5 * num5 + num6 * num6;
							if (num7 < num4)
							{
								num4 = num7;
								val = val2;
							}
						}
					}
				}
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				_cachedTarget = val;
				if ((UnityEngine.Object)(object)_lastStuckTarget == (UnityEngine.Object)(object)val)
				{
					if (time - _stuckTargetStartTime >= 0.6f)
					{
						try
						{
							bullet.Die();
							return;
						}
						catch
						{
							return;
						}
					}
				}
				else
				{
					_lastStuckTarget = val;
					_stuckTargetStartTime = time;
				}
			}
			else
			{
				_cachedTarget = null;
				_lastStuckTarget = null;
				_stuckTargetStartTime = 0f;
			}
		}
		Vector2 normalized;
		if ((UnityEngine.Object)(object)_cachedTarget != null)
		{
			Vector3 position3 = ((Component)(object)_cachedTarget).transform.position;
			Vector2 vector = new Vector2(position3.x - position.x, position3.y - position.y);
			if (vector.sqrMagnitude > 0.0001f)
			{
				vector.Normalize();
				velocity = vector * speed;
				float z = Mathf.Atan2(vector.y, vector.x) * 57.29578f - 90f;
				transform.rotation = Quaternion.Euler(0f, 0f, z);
			}
			normalized = velocity.normalized;
		}
		else
		{
			if (velocity.sqrMagnitude < 0.0001f)
			{
				velocity = Vector2.right * speed;
			}
			normalized = velocity.normalized;
		}
		Vector2 vector2 = normalized * speed * deltaTime;
		try
		{
			if (!_rigidbodyChecked)
			{
				_cachedRigidbody = gameObject.GetComponent<Rigidbody2D>();
				_rigidbodyChecked = true;
			}
			if (_cachedRigidbody != null)
			{
				_cachedRigidbody.MovePosition(_cachedRigidbody.position + vector2);
			}
			else
			{
				transform.position += (Vector3)vector2;
			}
		}
		catch
		{
			transform.position += (Vector3)vector2;
		}
		_time += deltaTime;
		if (!(lifeTime > 0f) || !(_time >= lifeTime))
		{
			return;
		}
		try
		{
			bullet.Die();
		}
		catch
		{
		}
	}
}
