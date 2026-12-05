using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateViciousStar.BepInEx;

public class ViciousStarBombBehaviour : MonoBehaviour
{
	public UltimateViciousStarComponent owner;

	private Vector2 _startPos;

	private Vector2 _targetPos;

	private float _maxTime = 1f;

	private float _timer;

	private bool _crashed;

	private int _explosionDamage;

	private int _splitBulletDamage;

	public ViciousStarBombBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ViciousStarBombBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ViciousStarBombBehaviour(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Init(UltimateViciousStarComponent owner, Vector2 startPos, Vector2 targetPos, int explosionDamage, int splitBulletDamage)
	{
		this.owner = owner;
		_startPos = startPos;
		_targetPos = targetPos;
		_maxTime = 1f;
		_timer = 0f;
		_crashed = false;
		_explosionDamage = explosionDamage;
		_splitBulletDamage = splitBulletDamage;
		transform.position = new Vector3(_startPos.x, _startPos.y, 0f);
	}

	private void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0 && !_crashed)
		{
			_timer += Time.deltaTime;
			float t = Mathf.Clamp01(_timer / _maxTime);
			Vector3 position = Vector3.Lerp(new Vector3(_startPos.x, _startPos.y, 0f), new Vector3(_targetPos.x, _targetPos.y, 0f), t);
			transform.position = position;
			transform.Rotate(0f, 0f, -180f * Time.deltaTime);
			if (Vector2.Distance(new Vector2(transform.position.x, transform.position.y), _targetPos) < 0.1f)
			{
				_crashed = true;
				Crash();
			}
		}
	}

	private void Crash()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			try
			{
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			catch
			{
			}
			List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray != null)
			{
				for (int i = 0; i < zombieArray.Count; i++)
				{
					Zombie val = zombieArray[i];
					if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying)
					{
						val.BodyTakeDamage(_explosionDamage);
					}
				}
			}
			CreateSplitBullets(_targetPos, _splitBulletDamage);
			try
			{
				UltimateViciousStarComponent ultimateViciousStarComponent = owner;
				if (!((UnityEngine.Object)(object)((ultimateViciousStarComponent != null) ? ultimateViciousStarComponent.Plant : null) != null) || !Core.IsBoneSynergyUnlocked())
				{
					return;
				}
				var (num, num2) = Core.CountEvilAndEmperorInSameChain((Plant)(object)owner.Plant);
				if (num > 0 && num2 > 0)
				{
					try
					{
						Board.Instance.CreateUltimateMateorite();
						return;
					}
					catch
					{
						return;
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			catch
			{
			}
		}
	}

	private void CreateSplitBullets(Vector2 centerPos, int bulletDamage)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)CreateBullet.Instance == null || bulletDamage <= 0)
			{
				return;
			}
			int rowFromY = Mouse.Instance.GetRowFromY(centerPos.x, centerPos.y);
			for (int i = 0; i < 3; i++)
			{
				float num = 0.8f + (float)i * 0.6f;
				float num2 = 6f;
				for (int j = 0; j < 60; j++)
				{
					float num3 = num2 * (float)j + (float)i * 2f;
					float f = num3 * ((float)Math.PI / 180f);
					Vector3 vector = new Vector3(centerPos.x + Mathf.Cos(f) * num, centerPos.y + Mathf.Sin(f) * num, 0f);
					Bullet val = CreateBullet.Instance.SetBullet(vector.x, vector.y, rowFromY, Core.GetBulletType(), (BulletMoveWay)3, false);
					if (!((UnityEngine.Object)(object)val == null))
					{
						val.fromType = Core.GetPlantType();
						val.Damage = bulletDamage;
						UltimateViciousStarComponent ultimateViciousStarComponent = owner;
						if ((UnityEngine.Object)(object)((ultimateViciousStarComponent != null) ? ultimateViciousStarComponent.Plant : null) != null)
						{
							val.from = (Plant)(object)owner.Plant;
						}
						((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, num3);
						try
						{
							Patches.SafeInitBullet(val);
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
	}
}
