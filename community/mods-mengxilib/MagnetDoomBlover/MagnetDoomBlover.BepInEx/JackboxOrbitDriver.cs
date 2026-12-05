using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

public class JackboxOrbitDriver : MonoBehaviour
{
	public float OrbitDuration = 2f;

	public float OrbitRadius = 0.85f;

	public float OrbitDegreesPerSecond = 220f;

	public float ThrowSpeed = 6.5f;

	public float ThrowTimeout = 6f;

	private Plant _owner;

	private Transform _ownerTransform;

	private float _orbitPhase;

	private float _elapsed;

	private float _throwElapsed;

	private bool _throwing;

	private bool _done;

	private Vector3 _velocity;

	public JackboxOrbitDriver()
		: base(ClassInjector.DerivedConstructorPointer<JackboxOrbitDriver>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public JackboxOrbitDriver(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Bind(Plant owner)
	{
		_owner = owner;
		try
		{
			_ownerTransform = (((UnityEngine.Object)(object)owner != null) ? ((Component)(object)owner).transform : null);
		}
		catch
		{
			_ownerTransform = null;
		}
	}

	private void Start()
	{
		try
		{
			if (_ownerTransform != null)
			{
				transform.SetParent(_ownerTransform, worldPositionStays: true);
			}
			_orbitPhase = 0f;
			_elapsed = 0f;
			_throwing = false;
			_done = false;
		}
		catch (Exception ex)
		{
			Core.LogV("[毁灭三叶草] 小丑盒子初始化失败: " + ex.Message);
			Explode();
		}
	}

	private void Update()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (_done)
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus == 0)
			{
				float deltaTime = Time.deltaTime;
				if (!_throwing)
				{
					TickOrbit(deltaTime);
				}
				else
				{
					TickThrow(deltaTime);
				}
			}
		}
		catch
		{
		}
	}

	private void TickOrbit(float dt)
	{
		if (_ownerTransform == null || (UnityEngine.Object)(object)_owner == null)
		{
			Explode();
			return;
		}
		_elapsed += dt;
		_orbitPhase += OrbitDegreesPerSecond * dt;
		if (_orbitPhase >= 360f)
		{
			_orbitPhase -= 360f;
		}
		Vector3 position = _ownerTransform.position;
		position.y += 0.75f;
		float f = _orbitPhase * ((float)Math.PI / 180f);
		Vector3 vector = position;
		vector.x += Mathf.Cos(f) * OrbitRadius;
		vector.y += Mathf.Sin(f) * OrbitRadius * 0.45f;
		Vector3 position2 = transform.position;
		transform.position = vector;
		if (dt > 0.0001f)
		{
			_velocity = (vector - position2) / dt;
		}
		if (_elapsed >= OrbitDuration)
		{
			BeginThrow();
		}
	}

	private void BeginThrow()
	{
		try
		{
			transform.SetParent(null, worldPositionStays: true);
		}
		catch
		{
		}
		_throwing = true;
		_throwElapsed = 0f;
	}

	private void TickThrow(float dt)
	{
		_throwElapsed += dt;
		if (_throwElapsed >= ThrowTimeout)
		{
			Explode();
			return;
		}
		Zombie val = FamilyConst.LeftmostZombie();
		if ((UnityEngine.Object)(object)val == null)
		{
			Explode();
			return;
		}
		Vector3 position = transform.position;
		Vector3 vector = TargetPoint(val);
		Vector3 vector2 = vector - position;
		float magnitude = vector2.magnitude;
		bool flag = _throwElapsed >= 0.28f;
		if (flag && magnitude <= 0.45f)
		{
			try
			{
				transform.position = vector;
			}
			catch
			{
			}
			Explode();
			return;
		}
		Vector3 vector3 = vector2 / magnitude;
		float magnitude2 = _velocity.magnitude;
		Vector3 vector4;
		if (magnitude2 < 0.01f)
		{
			vector4 = vector3;
		}
		else
		{
			Vector3 vector5 = _velocity / magnitude2;
			float num = 7.330383f * dt;
			float num2 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(vector5, vector3), -1f, 1f));
			if (num2 <= num || num2 < 0.0001f)
			{
				vector4 = vector3;
			}
			else
			{
				float t = num / num2;
				vector4 = Vector3.Slerp(vector5, vector3, t).normalized;
			}
		}
		float num3 = Mathf.MoveTowards(magnitude2, ThrowSpeed, 14f * dt);
		_velocity = vector4 * num3;
		Vector3 vector6 = position + _velocity * dt;
		if (flag && (vector - vector6).magnitude >= magnitude)
		{
			transform.position = vector;
			Explode();
		}
		else
		{
			transform.position = vector6;
		}
	}

	private static Vector3 TargetPoint(Zombie z)
	{
		try
		{
			return ((Component)(object)z).transform.position;
		}
		catch
		{
			return Vector3.zero;
		}
	}

	private void Explode()
	{
		if (_done)
		{
			return;
		}
		_done = true;
		try
		{
			Vector3 position = transform.position;
			int row = 0;
			try
			{
				if ((UnityEngine.Object)(object)_owner != null)
				{
					row = _owner.thePlantRow;
				}
			}
			catch
			{
			}
			FamilyConst.JackboxExplosionAt(row, new Vector2(position.x, position.y + 0.5f));
		}
		catch (Exception ex)
		{
			Core.LogV("[毁灭三叶草] 小丑盒子引爆失败: " + ex.Message);
		}
		try
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		catch
		{
		}
	}
}
