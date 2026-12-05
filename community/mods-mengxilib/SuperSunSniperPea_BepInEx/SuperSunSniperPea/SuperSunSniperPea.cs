using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SuperSunSniperPea;

public class SuperSunSniperPea : MonoBehaviour
{
	private float damageBoostTimer;

	private float damageBoostDuration;

	private bool isDamageBoosted;

	private const float DAMAGE_BOOST_MULTIPLIER = 50f;

	private const float DAMAGE_BOOST_DURATION = 5f;

	private const float DAMAGE_BOOST_INTERVAL = 3f;

	private const float DAMAGE_BOOST_CHANCE = 0.5f;

	public static int PlantID = 1651;

	public SniperPea plant => gameObject.GetComponent<SniperPea>();

	public SuperSunSniperPea()
		: base(ClassInjector.DerivedConstructorPointer<SuperSunSniperPea>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperSunSniperPea(IntPtr i)
		: base(i)
	{
	}

	public void UpdateDamageBoost()
	{
		if (isDamageBoosted)
		{
			damageBoostDuration -= Time.deltaTime;
			if (damageBoostDuration <= 0f)
			{
				isDamageBoosted = false;
				Debug.Log("SuperSunSniperPea: 伤害提升效果结束");
			}
			return;
		}
		damageBoostTimer += Time.deltaTime;
		if (damageBoostTimer >= 3f)
		{
			damageBoostTimer = 0f;
			if (UnityEngine.Random.Range(0f, 1f) < 0.5f)
			{
				TriggerDamageBoost();
			}
		}
	}

	private void TriggerDamageBoost()
	{
		isDamageBoosted = true;
		damageBoostDuration = 5f;
		GameAPP.PlaySound(40, 0.5f, 1f);
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(28, plant.ac.transform.position, ((Plant)plant).thePlantRow, true);
		Debug.Log("SuperSunSniperPea: 伤害提升效果触发！持续5秒");
	}

	public bool IsDamageBoosted()
	{
		return isDamageBoosted;
	}

	public void AttackZombie(Zombie zombie, int damage)
	{
		if ((bool)(UnityEngine.Object)(object)zombie)
		{
			zombie.BodyTakeDamage(damage);
			_ = plant.attackCount % 12;
			UnityEngine.Random.Range(0, 3);
			Vector3 position = plant.ac.transform.position;
			_ = ((Component)(object)((Entity)plant).board).transform;
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(28, position, ((Plant)plant).targetZombie.theZombieRow, true);
		}
	}

	public void AnimShoot_IceDoom()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		GameAPP.PlaySound(40, 0.2f, 1f);
		Zombie targetZombie = ((Plant)plant).targetZombie;
		if ((UnityEngine.Object)(object)targetZombie == null || !SearchUniqueZombie(targetZombie))
		{
			return;
		}
		SniperPea val = plant;
		int attackCount = val.attackCount;
		val.attackCount = attackCount + 1;
		int num = ((Plant)plant).attackDamage;
		if (isDamageBoosted)
		{
			num = (int)((float)num * 50f);
		}
		Zombie targetZombie2 = ((Plant)plant).targetZombie;
		float num2 = (float)targetZombie2.theHealth + (float)targetZombie2.theFirstArmorHealth + (float)targetZombie2.theSecondArmorHealth;
		long num3 = targetZombie2.theMaxHealth + targetZombie2.theFirstArmorMaxHealth + targetZombie2.theSecondArmorMaxHealth;
		CreateItem.Instance.SetCoin(0, 0, 13, 0, ((Component)(object)((Plant)val).targetZombie).transform.position, false);
		if (num2 <= (float)num)
		{
			int num4 = (int)((double)num3 * 0.1 / 25.0);
			for (int i = 0; i < num4 / 2; i++)
			{
				Vector3 position = ((Component)(object)((Plant)val).targetZombie).transform.position;
				position.y += 2f;
				position.x += UnityEngine.Random.Range(-0.15f, 0.15f);
				position.y += UnityEngine.Random.Range(-0.15f, 0.15f);
				CreateItem.Instance.SetCoin(0, 0, 0, 0, position, false);
			}
			if (num4 % 2 == 1)
			{
				CreateItem.Instance.SetCoin(0, 0, 13, 0, ((Component)(object)((Plant)val).targetZombie).transform.position, false);
			}
		}
		if ((UnityEngine.Object)(object)targetZombie != null)
		{
			AttackZombie(targetZombie, num);
			if ((int)targetZombie.theStatus == 1 || targetZombie.beforeDying)
			{
				((Plant)plant).targetZombie = null;
			}
		}
	}

	public bool SearchUniqueZombie(Zombie zombie)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (zombie.isMindControlled || zombie.beforeDying)
		{
			return false;
		}
		ZombieStatus theStatus = zombie.theStatus;
		if ((int)theStatus <= 1)
		{
			if ((int)theStatus == 1 || (int)theStatus == 7)
			{
				return false;
			}
		}
		else if ((int)theStatus == 12 || ((int)theStatus >= 20 && (int)theStatus <= 24))
		{
			return false;
		}
		return true;
	}

	public GameObject SearchZombie()
	{
		((Plant)plant).zombieList.Clear();
		float num = float.MaxValue;
		GameObject gameObject = null;
		if ((UnityEngine.Object)(object)((Entity)plant).board != null)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((UnityEngine.Object)(object)allZombie == null)
				{
					continue;
				}
				Transform transform = ((Component)(object)allZombie).transform;
				if (transform == null || !(((Plant)plant).vision >= transform.position.x))
				{
					continue;
				}
				Transform axis = ((Entity)plant).axis;
				if (!(axis == null) && transform.position.x > axis.position.x && SearchUniqueZombie(allZombie))
				{
					float num2 = Vector3.Distance(transform.position, axis.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = ((Component)(object)allZombie).gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			((Plant)plant).targetZombie = gameObject.GetComponent<Zombie>();
			return gameObject;
		}
		return null;
	}
}
