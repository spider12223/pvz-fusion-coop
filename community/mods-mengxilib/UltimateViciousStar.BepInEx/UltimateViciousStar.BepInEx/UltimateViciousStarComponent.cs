using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateViciousStar.BepInEx;

public class UltimateViciousStarComponent : MonoBehaviour
{
	private static UltimateViciousStarComponent _master;

	private UltimateStar _plant;

	private const float BaseAttackInterval = 1.5f;

	private float _attackTimer;

	private float _currentAttackInterval = 1.5f;

	private float _lastTraitCheckTime;

	private const float TraitCheckInterval = 0.2f;

	private bool _hasSacrificeLv2;

	private bool _hasSacrificeAny;

	private int _magnetCap = 60;

	private int _blood50Cap = 200;

	private bool _hasFreneticFury;

	private bool _hasBoneSynergy;

	private int _blood50Damage;

	private int _blood100TempDamage;

	private Animator _cachedAnimator;

	public UltimateStar Plant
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

	public UltimateViciousStarComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateViciousStarComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateViciousStarComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			if (_master == null)
			{
				_master = this;
			}
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).attackDamage = 120;
				((Plant)Plant).thePlantAttackInterval = 1.5f;
			}
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		try
		{
			if (Il2CppSystem.Object.ReferenceEquals(this, _master))
			{
				_master = null;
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
			_currentAttackInterval = (_hasFreneticFury ? UnityEngine.Random.Range(0.1f, 1f) : 1.5f);
		}
		catch
		{
		}
	}

	public void Update()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		try
		{
			if (_master == null)
			{
				_master = this;
			}
			float time = Time.time;
			if (time - _lastTraitCheckTime >= 0.2f)
			{
				_lastTraitCheckTime = time;
				RefreshTraits();
			}
			_attackTimer += Time.deltaTime;
			if (_hasFreneticFury)
			{
				if (_currentAttackInterval <= 0f)
				{
					_currentAttackInterval = UnityEngine.Random.Range(0.1f, 1f);
				}
			}
			else
			{
				_currentAttackInterval = 1.5f;
			}
			if (_attackTimer >= _currentAttackInterval)
			{
				_attackTimer = 0f;
				PerformAttack();
				if (_hasFreneticFury)
				{
					_currentAttackInterval = UnityEngine.Random.Range(0.1f, 1f);
				}
			}
			TickGlobalBombCooldownAndMaybeTrigger();
		}
		catch
		{
		}
	}

	private void RefreshTraits()
	{
		_hasBoneSynergy = Core.IsBoneSynergyUnlocked();
		_hasFreneticFury = Core.BuffFreneticFury >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffFreneticFury);
		_hasSacrificeLv2 = Core.IsSacrificeLv2Unlocked();
		_hasSacrificeAny = Core.IsSacrificeUnlocked();
		_blood50Cap = Core.GetBlood50Cap();
		if (_hasSacrificeLv2)
		{
			_magnetCap = int.MaxValue;
		}
		else if (_hasSacrificeAny)
		{
			_magnetCap = 120;
		}
		else
		{
			_magnetCap = 60;
		}
	}

	private void TickGlobalBombCooldownAndMaybeTrigger()
	{
		if (Core.GlobalBombCooldown > 0f)
		{
			Core.GlobalBombCooldown -= Time.deltaTime;
			if (Core.GlobalBombCooldown < 0f)
			{
				Core.GlobalBombCooldown = 0f;
			}
		}
		if (!(Core.GlobalBombCooldown > 0f) && Il2CppSystem.Object.ReferenceEquals(this, _master) && Core.LastGlobalBombFrame != Time.frameCount)
		{
			Core.LastGlobalBombFrame = Time.frameCount;
			PlaySummonAnimationOnAllPlants();
			SummonViciousStarBomb();
			Core.GlobalBombCooldown = GetNextGlobalBombCooldown();
		}
	}

	private float GetNextGlobalBombCooldown()
	{
		float num = 30f;
		if (_hasBoneSynergy)
		{
			try
			{
				int boneSynergyCooldownReductionSeconds = Core.GetBoneSynergyCooldownReductionSeconds((Plant)(object)Plant);
				num = Mathf.Max(1f, num - (float)boneSynergyCooldownReductionSeconds);
			}
			catch
			{
			}
		}
		return num;
	}

	private void SummonViciousStarBomb()
	{
		if (Core.BombPrefab == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		Vector2 targetPos;
		try
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null && Board.Instance.columnNum > 0 && Board.Instance.rowNum > 0)
			{
				int num = Mathf.Clamp(Mouse.Instance.GetRowFromY(-9.5f, 6.5f) + 2, 0, Board.Instance.rowNum - 1);
				int num2 = Mathf.Clamp(Mathf.RoundToInt((float)Board.Instance.columnNum * 0.65f) + 1, 0, Board.Instance.columnNum - 1);
				float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(num2);
				float boxYFromRow = Mouse.Instance.GetBoxYFromRow(num);
				targetPos = new Vector2(boxXFromColumn, boxYFromRow);
			}
			else
			{
				targetPos = new Vector2(-9.5f, 6.5f);
			}
		}
		catch
		{
			targetPos = new Vector3(-9.5f, 6.5f);
		}
		Vector2 startPos = new Vector3(-5f, 15f);
		int explosionDamage = 1800;
		int splitBulletDamage = 100;
		if (_hasBoneSynergy)
		{
			try
			{
				int num3 = Core.ComputeHighestBulletDamageInChain((Plant)(object)Plant);
				(int, int) tuple = Core.CountEvilAndEmperorInSameChain((Plant)(object)Plant);
				var (num4, _) = tuple;
				if (tuple.Item2 > 0 && num4 > 0)
				{
					explosionDamage = num3 * 10;
					splitBulletDamage = num3;
				}
			}
			catch
			{
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(Core.BombPrefab, ((Component)(object)Board.Instance).transform);
		gameObject.transform.position = new Vector3(startPos.x, startPos.y, 0f);
		gameObject.transform.localScale = gameObject.transform.localScale * 2f;
		(gameObject.GetComponent<ViciousStarBombBehaviour>() ?? gameObject.AddComponent<ViciousStarBombBehaviour>()).Init(this, startPos, targetPos, explosionDamage, splitBulletDamage);
	}

	private void PlaySummonAnimationOnAllPlants()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if ((UnityEngine.Object)(object)val == null || !((Component)(object)val).gameObject.activeInHierarchy || (int)val.thePlantType != 5116)
				{
					continue;
				}
				try
				{
					Animator component = ((Component)(object)val).gameObject.GetComponent<Animator>();
					if (!(component == null))
					{
						int num = 1;
						component.SetLayerWeight(num, 1f);
						component.Play("summon", num, 0f);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void PerformAttack()
	{
		if ((UnityEngine.Object)(object)Plant == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		_blood100TempDamage = 0;
		PlayShootAnimation();
		bool flag = TrySiphonFromHighestHealthPlant(out var targetPlant);
		int currentBulletDamage = GetCurrentBulletDamage();
		System.Collections.Generic.List<Transform> shootPoints = GetShootPoints((Plant)(object)Plant);
		if (shootPoints.Count == 0)
		{
			shootPoints.Add(((Entity)Plant).axis);
		}
		for (int i = 0; i < 5; i++)
		{
			Transform transform = shootPoints[i % shootPoints.Count];
			CreateOneStar(transform.position, ((Plant)Plant).thePlantRow, currentBulletDamage);
		}
		if ((_hasFreneticFury & flag) && (UnityEngine.Object)(object)targetPlant != null)
		{
			try
			{
				int damageForShooter = GetDamageForShooter(targetPlant);
				System.Collections.Generic.List<Transform> shootPoints2 = GetShootPoints(targetPlant);
				if (shootPoints2.Count == 0 && ((Entity)targetPlant).axis != null)
				{
					shootPoints2.Add(((Entity)targetPlant).axis);
				}
				for (int j = 0; j < 3; j++)
				{
					Transform transform2 = shootPoints2[j % shootPoints2.Count];
					CreateOneStar(transform2.position, targetPlant.thePlantRow, damageForShooter);
				}
			}
			catch
			{
			}
		}
		_blood100TempDamage = 0;
	}

	private void CreateOneStar(Vector3 pos, int row, int damage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)CreateBullet.Instance == null || damage <= 0)
		{
			return;
		}
		Bullet val = CreateBullet.Instance.SetBullet(pos.x, pos.y, row, Core.GetBulletType(), (BulletMoveWay)3, false);
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		val.Damage = damage;
		val.fromType = Core.GetPlantType();
		val.from = (Plant)(object)Plant;
		try
		{
			Patches.SafeInitBullet(val);
		}
		catch
		{
		}
	}

	private bool TrySiphonFromHighestHealthPlant(out Plant targetPlant)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		targetPlant = null;
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return false;
		}
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null || allPlants.Count == 0)
		{
			return false;
		}
		Plant val = null;
		int num = int.MinValue;
		for (int i = 0; i < allPlants.Count; i++)
		{
			Plant val2 = allPlants[i];
			if (!((UnityEngine.Object)(object)val2 == null) && !(((Component)(object)val2).gameObject == null) && ((Component)(object)val2).gameObject.activeInHierarchy && !val2.isCrashed && !val2.dying && ((int)val2.thePlantType != 5116 || !Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val2, (Il2CppSystem.Object)(object)Plant)))
			{
				int thePlantHealth = val2.thePlantHealth;
				if (thePlantHealth > num)
				{
					num = thePlantHealth;
					val = val2;
				}
			}
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return false;
		}
		targetPlant = val;
		int num2 = Mathf.Max(1, Mathf.RoundToInt((float)val.thePlantHealth * 0.1f));
		if (_blood50Damage < _blood50Cap)
		{
			ApplyPlantHealthLoss(val, num2);
			long val3 = (long)_blood50Damage + 50L;
			_blood50Damage = (int)System.Math.Min(_blood50Cap, val3);
			return true;
		}
		if (UnityEngine.Random.value <= 0.5f)
		{
			int loss = Mathf.Max(1, Mathf.RoundToInt((float)num2 * 0.5f));
			ApplyPlantHealthLoss(val, loss);
			_blood100TempDamage = 100;
			return true;
		}
		return false;
	}

	private void ApplyPlantHealthLoss(Plant target, int loss)
	{
		if ((UnityEngine.Object)(object)target == null || loss <= 0)
		{
			return;
		}
		try
		{
			int num = target.thePlantHealth - loss;
			if (num < 1)
			{
				num = 1;
			}
			target.thePlantHealth = num;
			try
			{
				target.UpdateText();
			}
			catch
			{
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
			if (!((UnityEngine.Object)(object)Plant == null) && !(((Component)(object)Plant).gameObject == null))
			{
				if (_cachedAnimator == null)
				{
					_cachedAnimator = ((Component)(object)Plant).gameObject.GetComponent<Animator>();
				}
				if (!(_cachedAnimator == null))
				{
					int num = 2;
					_cachedAnimator.SetLayerWeight(num, 1f);
					_cachedAnimator.Play("shoot", num, 0f);
				}
			}
		}
		catch
		{
		}
	}

	private static System.Collections.Generic.List<Transform> GetShootPoints(Plant plant)
	{
		System.Collections.Generic.List<Transform> list = new System.Collections.Generic.List<Transform>();
		if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null)
		{
			return list;
		}
		for (int i = 1; i <= 5; i++)
		{
			try
			{
				Transform transform = ((Component)(object)plant).transform.Find($"Shoot{i}");
				if (transform != null)
				{
					list.Add(transform);
				}
			}
			catch
			{
			}
		}
		if (list.Count == 0)
		{
			try
			{
				if (((Entity)plant).axis != null)
				{
					list.Add(((Entity)plant).axis);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private int GetDamageForShooter(Plant shooter)
	{
		if ((UnityEngine.Object)(object)shooter == null)
		{
			return 0;
		}
		int num = ComputeMagnetBonusDamage(shooter);
		int num2 = _blood50Damage + _blood100TempDamage;
		return 120 + num + num2;
	}

	public int GetCurrentBulletDamage()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return 120;
		}
		int num = ComputeMagnetBonusDamage((Plant)(object)Plant);
		int num2 = _blood50Damage + _blood100TempDamage;
		return 120 + num + num2;
	}

	private int ComputeMagnetBonusDamage(Plant shooter)
	{
		int num = 0;
		try
		{
			num = shooter.magnetCount;
		}
		catch
		{
		}
		if (num <= 0)
		{
			return 0;
		}
		int b = Mathf.RoundToInt((float)(120 * num) * 0.05f);
		if (_magnetCap == int.MaxValue)
		{
			return Mathf.Max(0, b);
		}
		return Mathf.Min(_magnetCap, Mathf.Max(0, b));
	}
}
