using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class LunarStarBulletMover : MonoBehaviour
{
	public Bullet bullet;

	public Vector2 velocity;

	public float speed = 30f;

	public float lifeTime = 5f;

	private float _time;

	private float _lastTargetSearchTime = -1f;

	private const float TARGET_SEARCH_INTERVAL = 0.2f;

	private Zombie _cachedTarget;

	private Zombie _lastStuckTarget;

	private float _stuckTargetStartTime;

	private const float STUCK_TARGET_MAX_TIME = 0.5f;

	private Vector3 _lastPosition;

	private float _lastPositionCheckTime;

	private const float POSITION_CHECK_INTERVAL = 0.5f;

	private const float MIN_POSITION_CHANGE = 0.1f;

	private Rigidbody2D _cachedRigidbody;

	private bool _rigidbodyChecked;

	public LunarStarBulletMover()
		: base(ClassInjector.DerivedConstructorPointer<LunarStarBulletMover>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LunarStarBulletMover(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			Component component = gameObject.GetComponent(Il2CppType.Of<Bullet>());
			bullet = ((component != null) ? ((Il2CppObjectBase)component).TryCast<Bullet>() : null);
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
			Component component = gameObject.GetComponent(Il2CppType.Of<Bullet>());
			bullet = ((component != null) ? ((Il2CppObjectBase)component).TryCast<Bullet>() : null);
		}
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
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
			float num3 = num * num + num2 * num2;
			float num4 = 0.010000001f;
			if (num3 < num4)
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
		Zombie val = _cachedTarget;
		object obj3 = (UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy && !val.beforeDying && !val.isMindControlled;
		bool flag = false;
		if (obj3 == null)
		{
			val = null;
			_cachedTarget = null;
			flag = true;
		}
		float num5 = ((obj3 != null) ? 0.4f : 0.2f);
		if (flag || Time.time - _lastTargetSearchTime >= num5)
		{
			_lastTargetSearchTime = Time.time;
			float num6 = 1000f;
			Zombie val2 = null;
			try
			{
				Board instance = Board.Instance;
				List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
				if (list != null)
				{
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						Zombie val3 = list[i];
						if (!((UnityEngine.Object)(object)val3 == null) && !val3.beforeDying && !(((Component)(object)val3).gameObject == null) && ((Component)(object)val3).gameObject.activeInHierarchy && !val3.isMindControlled)
						{
							Vector3 position2 = ((Component)(object)val3).transform.position;
							float num7 = position2.x - position.x;
							float num8 = position2.y - position.y;
							float num9 = num7 * num7 + num8 * num8;
							if (num9 < num6)
							{
								num6 = num9;
								val2 = val3;
							}
						}
					}
				}
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val = val2;
				_cachedTarget = val2;
				if ((UnityEngine.Object)(object)_lastStuckTarget == (UnityEngine.Object)(object)val2)
				{
					if (time - _stuckTargetStartTime >= 0.5f)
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
					_lastStuckTarget = val2;
					_stuckTargetStartTime = time;
				}
			}
			else
			{
				val = null;
				_cachedTarget = null;
				_lastStuckTarget = null;
				_stuckTargetStartTime = 0f;
			}
		}
		else if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_lastStuckTarget && time - _stuckTargetStartTime >= 0.5f)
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
		Vector2 normalized;
		if ((UnityEngine.Object)(object)val != null)
		{
			Vector3 position3 = ((Component)(object)val).transform.position;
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
				Component component2 = gameObject.GetComponent(Il2CppType.Of<Rigidbody2D>());
				_cachedRigidbody = ((component2 != null) ? component2.TryCast<Rigidbody2D>() : null);
				_rigidbodyChecked = true;
			}
			if (_cachedRigidbody != null)
			{
				_cachedRigidbody.MovePosition(_cachedRigidbody.position + vector2);
			}
			else
			{
				transform.position += new Vector3(vector2.x, vector2.y, 0f);
			}
		}
		catch
		{
			transform.position += new Vector3(vector2.x, vector2.y, 0f);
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
