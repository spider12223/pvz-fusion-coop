using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TallGarlicNut.BepInEx;

public class TallGarlicNut : MonoBehaviour
{
	private struct HealthThreshold(int minHealth, int maxHealth, int minZombieId, int maxZombieId)
	{
		public int MinHealth = minHealth;

		public int MaxHealth = maxHealth;

		public int MinZombieId = minZombieId;

		public int MaxZombieId = maxZombieId;
	}

	private const float ATTACK_INTERVAL = 0.5f;

	private const float GARLIC_POISON_DURATION = 10f;

	private const float GARLIC_VALUE = 2f;

	private const int SYMPATHY_DAMAGE = 15;

	private const int SUMMON_CHANCE = 10;

	private const int MAX_HEALTH = 8000;

	private static readonly HealthThreshold[] HealthThresholds = new HealthThreshold[8]
	{
		new HealthThreshold(7000, 8000, 0, 43),
		new HealthThreshold(6000, 7000, 47, 72),
		new HealthThreshold(5000, 6000, 100, 125),
		new HealthThreshold(4000, 5000, 200, 217),
		new HealthThreshold(3000, 4000, 218, 230),
		new HealthThreshold(2000, 3000, 300, 335),
		new HealthThreshold(1000, 2000, 0, 999),
		new HealthThreshold(0, 1000, -1, -1)
	};

	private float attackTimer;

	private bool hasTriggeredAnnihilation;

	public static int PlantID = 2032;

	public Garlic Plant => gameObject.GetComponent<Garlic>();

	public TallGarlicNut()
		: base(ClassInjector.DerivedConstructorPointer<TallGarlicNut>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TallGarlicNut(IntPtr i)
		: base(i)
	{
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)Plant == null))
		{
			attackTimer += Time.deltaTime;
			if (attackTimer >= 0.5f)
			{
				attackTimer = 0f;
				ExecuteGarlicFumeAttack();
			}
		}
	}

	public void ExecuteGarlicFumeAttack()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			Debug.LogWarning("TallGarlicNut: 植物或游戏板实例为空，无法执行攻击");
			return;
		}
		try
		{
			ProcessZombies();
			ProcessHealthThresholdSkills();
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 执行攻击时发生错误: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void ProcessZombies()
	{
		Board instance = Board.Instance;
		if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) == null)
		{
			return;
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if (!((UnityEngine.Object)(object)allZombie == null) && allZombie.isAttacking)
			{
				ApplyGarlicEffect(allZombie);
			}
		}
	}

	private void ApplyGarlicEffect(Zombie zombie)
	{
		try
		{
			zombie.EatGarlic((Plant)(object)Plant, 0.5f, true);
			zombie.SetPoison(10f);
			zombie.Garliced(false, false);
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 应用大蒜效果时发生错误: " + ex.Message);
		}
	}

	private void ProcessHealthThresholdSkills()
	{
		int thePlantHealth = ((Plant)Plant).thePlantHealth;
		HealthThreshold[] healthThresholds = HealthThresholds;
		for (int i = 0; i < healthThresholds.Length; i++)
		{
			HealthThreshold threshold = healthThresholds[i];
			if (thePlantHealth <= threshold.MaxHealth && thePlantHealth > threshold.MinHealth)
			{
				if (ShouldTriggerSkill())
				{
					ExecuteThresholdSkill(threshold, thePlantHealth);
				}
				break;
			}
		}
	}

	private bool ShouldTriggerSkill()
	{
		return UnityEngine.Random.Range(1, 101) <= 10;
	}

	private void ExecuteThresholdSkill(HealthThreshold threshold, int currentHealth)
	{
		if (threshold.MinHealth == 0 && threshold.MaxHealth == 1000)
		{
			TriggerAnnihilationSkill();
		}
		else if (threshold.MinZombieId >= 0 && threshold.MaxZombieId >= 0)
		{
			SummonRandomZombie(threshold.MinZombieId, threshold.MaxZombieId);
		}
	}

	private void SummonRandomZombie(int minId, int maxId)
	{
		try
		{
			int num = UnityEngine.Random.Range(0, Board.Instance.rowNum);
			int num2 = UnityEngine.Random.Range(minId, maxId + 1);
			CreateZombie.Instance.SetZombie(num, (ZombieType)num2, 9.9f, false);
			Debug.Log($"TallGarlicNut: 召唤了僵尸 ID:{num2} 在行:{num}");
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 召唤僵尸时发生错误: " + ex.Message);
		}
	}

	private void TriggerAnnihilationSkill()
	{
		if (hasTriggeredAnnihilation)
		{
			return;
		}
		hasTriggeredAnnihilation = true;
		try
		{
			((Plant)Plant).Die((Plant.DieReason)0);
			for (int i = 0; i < Board.Instance.rowNum; i++)
			{
				CreateZombie.Instance.SetZombie(i, (ZombieType)229, 9.9f, false);
			}
			Debug.Log("TallGarlicNut: 触发片甲不留技能，召唤了一列究极黑橄榄大帅");
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 触发片甲不留技能时发生错误: " + ex.Message);
		}
	}
}
