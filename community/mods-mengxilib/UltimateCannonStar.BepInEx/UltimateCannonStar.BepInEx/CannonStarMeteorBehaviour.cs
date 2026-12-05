using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

public class CannonStarMeteorBehaviour : MonoBehaviour
{
	public const float FallDuration = 1.2f;

	public const float SkyHeightOffset = 11f;

	private Vector2 _startPos;

	private Vector2 _targetPos;

	private float _timer;

	private bool _crashed;

	private Zombie _targetZombie;

	public CannonStarMeteorBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<CannonStarMeteorBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CannonStarMeteorBehaviour(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Init(Vector2 targetPos, Zombie targetZombie = null)
	{
		_targetZombie = targetZombie;
		_targetPos = targetPos;
		_startPos = new Vector2(targetPos.x, targetPos.y + 11f);
		_timer = 0f;
		_crashed = false;
		transform.position = new Vector3(_startPos.x, _startPos.y, 0f);
	}

	public void Init(Vector2 startPos, Vector2 targetPos, Zombie targetZombie = null)
	{
		_targetZombie = targetZombie;
		_startPos = startPos;
		_targetPos = targetPos;
		_timer = 0f;
		_crashed = false;
		transform.position = new Vector3(_startPos.x, _startPos.y, 0f);
	}

	private void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (_crashed)
		{
			return;
		}
		if ((UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
		{
			SafeDestroy();
			return;
		}
		_timer += Time.deltaTime;
		float num = Mathf.Clamp01(_timer / 1.2f);
		Vector3 position = Vector3.Lerp(new Vector3(_startPos.x, _startPos.y, 0f), new Vector3(_targetPos.x, _targetPos.y, 0f), num);
		transform.position = position;
		try
		{
			transform.Rotate(0f, 0f, -240f * Time.deltaTime);
		}
		catch
		{
		}
		if (num >= 1f || Vector2.Distance(new Vector2(position.x, position.y), _targetPos) < 0.15f)
		{
			_crashed = true;
			Crash();
		}
	}

	private void Crash()
	{
		try
		{
			try
			{
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			catch
			{
			}
			UltimateCannonStarCombat.OnMeteorCrash(transform.position, _targetZombie);
		}
		catch
		{
		}
		finally
		{
			SafeDestroy();
		}
	}

	private void SafeDestroy()
	{
		try
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		catch
		{
		}
	}
}
