using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppCore;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

public class UltimateCannonStarComponent : MonoBehaviour
{
	private UltimateStar _plant;

	private Animator _animator;

	private System.Collections.Generic.List<Transform> _shootPoints;

	private bool _shootPointsReady;

	private float _attackTimer;

	private int _bulletsFiredTotal;

	private bool _rageMode;

	private bool _rageAnnounced;

	private bool _deathHandled;

	private UltimateStar Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<UltimateStar>();
			}
			return _plant;
		}
	}

	private float CurrentAttackInterval
	{
		get
		{
			if (!_rageMode)
			{
				return 1.5f;
			}
			return 0.5f;
		}
	}

	public UltimateCannonStarComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateCannonStarComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateCannonStarComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).attackDamage = 54;
				((Plant)Plant).thePlantAttackInterval = 1.5f;
			}
		}
		catch
		{
		}
	}

	public void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).thePlantAttackInterval = CurrentAttackInterval;
			}
		}
		catch
		{
		}
	}

	public void Update()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Plant == null) && !((UnityEngine.Object)(object)((Entity)Plant).board == null) && (int)GameAPP.theGameStatus == 0)
		{
			_attackTimer += Time.deltaTime;
			if (!(_attackTimer < CurrentAttackInterval) && HasTargetZombies())
			{
				_attackTimer = 0f;
				PerformAttack();
			}
		}
	}

	private bool HasTargetZombies()
	{
		Board instance = Board.Instance;
		Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Zombie val = list[i];
			if (!((UnityEngine.Object)(object)val == null) && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
			{
				return true;
			}
		}
		return false;
	}

	private void PerformAttack()
	{
		if (!((UnityEngine.Object)(object)Plant == null))
		{
			try
			{
				((Plant)Plant).thePlantAttackInterval = CurrentAttackInterval;
			}
			catch
			{
			}
			PlayShootAnimation();
			System.Collections.Generic.List<Transform> shootPoints = GetShootPoints();
			int num = Mathf.Max(1, shootPoints.Count);
			for (int i = 0; i < 5; i++)
			{
				Transform shootPoint = shootPoints[i % num];
				UltimateCannonStarCombat.FireBullet(Plant, shootPoint, 54);
				OnBulletFired();
			}
			if (_rageMode)
			{
				UltimateCannonStarCombat.SpawnMeteor();
			}
		}
	}

	private void OnBulletFired()
	{
		_bulletsFiredTotal++;
		if (!_rageMode && _bulletsFiredTotal >= 300)
		{
			EnterRageMode();
		}
		if (UnityEngine.Random.value < 0.02f)
		{
			UltimateCannonStarCombat.SpawnMeteors(3);
		}
	}

	private void EnterRageMode()
	{
		if (_rageMode)
		{
			return;
		}
		_rageMode = true;
		if (!_rageAnnounced)
		{
			_rageAnnounced = true;
			try
			{
				if ((UnityEngine.Object)(object)InGameText.Instance != null)
				{
					InGameText.Instance.ShowText("Is 300 enough?", 3f, false, -400f);
				}
			}
			catch
			{
			}
		}
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).thePlantAttackInterval = 0.5f;
			}
		}
		catch
		{
		}
	}

	private void PlayShootAnimation()
	{
		try
		{
			if (_animator == null)
			{
				_animator = ((Component)(object)Plant).gameObject.GetComponent<Animator>();
			}
			if (!(_animator == null))
			{
				_animator.SetLayerWeight(2, 1f);
				_animator.Play("shoot", 2, 0f);
			}
		}
		catch
		{
			try
			{
				Animator anim = ((Entity)Plant).anim;
				if (anim != null)
				{
					anim.SetTrigger("shoot");
				}
			}
			catch
			{
			}
		}
	}

	public void PlaySummonAnimatorLayer()
	{
		try
		{
			UltimateStar plant = Plant;
			if ((((UnityEngine.Object)(object)plant != null) ? ((Entity)plant).anim : null) != null)
			{
				((Entity)Plant).anim.SetTrigger("summon");
				return;
			}
		}
		catch
		{
		}
		try
		{
			if (_animator == null)
			{
				_animator = ((Component)(object)Plant).gameObject.GetComponent<Animator>();
			}
			if (!(_animator == null))
			{
				_animator.SetLayerWeight(1, 1f);
				_animator.Play("summon", 1, 0f);
			}
		}
		catch
		{
		}
	}

	private System.Collections.Generic.List<Transform> GetShootPoints()
	{
		if (_shootPointsReady && _shootPoints != null)
		{
			return _shootPoints;
		}
		_shootPoints = new System.Collections.Generic.List<Transform>();
		try
		{
			for (int i = 1; i <= 5; i++)
			{
				Transform transform = ((Component)(object)Plant).transform.Find($"Shoot{i}");
				if (transform != null)
				{
					_shootPoints.Add(transform);
				}
			}
			if (_shootPoints.Count == 0 && ((Entity)Plant).axis != null)
			{
				_shootPoints.Add(((Entity)Plant).axis);
			}
		}
		catch
		{
			if (((Entity)Plant).axis != null)
			{
				_shootPoints.Add(((Entity)Plant).axis);
			}
		}
		_shootPointsReady = true;
		return _shootPoints;
	}

	public void OnPlantDeath()
	{
		if (!_deathHandled)
		{
			_deathHandled = true;
			UltimateCannonStarCombat.HandlePlantDeath(Plant);
		}
	}
}
