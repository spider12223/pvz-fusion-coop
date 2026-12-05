using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperGarlicFume.BepInEx;

public class SuperGarlicFume : MonoBehaviour
{
	private const float AttackInterval = 0.5f;

	private float attackTimer;

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public static int Buff3 { get; set; } = -1;

	public UltimateFume plant => gameObject.GetComponent<UltimateFume>();

	public SuperGarlicFume()
		: base(ClassInjector.DerivedConstructorPointer<SuperGarlicFume>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperGarlicFume(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)plant == null))
			{
				plant.emission.enabled = false;
				((Plant)(object)plant).DisableDisMix();
				Plant.PlantTag plantTag = ((Plant)plant).plantTag;
				plantTag.icePlant = true;
				((Plant)plant).plantTag = plantTag;
				attackTimer = 0f;
			}
		}
		catch
		{
		}
	}

	public void Update()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((UnityEngine.Object)(object)plant).IsDestroyed() || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			if (((Plant)plant).thePlantHealth <= 0)
			{
				try
				{
					((Plant)plant).Die((Plant.DieReason)0);
					return;
				}
				catch
				{
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
			}
			attackTimer += Time.deltaTime;
			if (attackTimer < 0.5f)
			{
				return;
			}
			attackTimer = 0f;
			bool flag = false;
			if (Board.Instance.zombieArray != null)
			{
				foreach (Zombie item in Board.Instance.zombieArray)
				{
					if ((UnityEngine.Object)(object)item != null && !((UnityEngine.Object)(object)item).IsDestroyed() && !item.isMindControlled && !TypeMgr.IsAirZombie(item.theZombieType) && item.theZombieRow == ((Plant)plant).thePlantRow && ((Entity)item).axis.position.x > ((Entity)plant).axis.position.x)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				SuperAttackZombie();
			}
		}
		catch
		{
		}
	}

	public void StartShoot()
	{
		try
		{
			if ((UnityEngine.Object)(object)plant != null)
			{
				plant.emission.enabled = true;
			}
		}
		catch
		{
		}
	}

	public void StopShoot()
	{
		try
		{
			if ((UnityEngine.Object)(object)plant != null)
			{
				plant.emission.enabled = false;
			}
		}
		catch
		{
		}
	}

	public void SuperAttackZombie()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).zombieList.Clear();
		foreach (Zombie item in Board.Instance.zombieArray)
		{
			if ((UnityEngine.Object)(object)item != null && !((UnityEngine.Object)(object)item).IsDestroyed() && !item.isMindControlled && !TypeMgr.IsAirZombie(item.theZombieType) && item.theZombieRow == ((Plant)plant).thePlantRow && ((Entity)item).axis.position.x > ((Entity)plant).axis.position.x)
			{
				((Plant)plant).zombieList.Add(item);
			}
		}
		GameAPP.PlaySound(58, 0.5f, 1f);
		foreach (Zombie zombie in ((Plant)plant).zombieList)
		{
			if ((UnityEngine.Object)(object)zombie == null || ((UnityEngine.Object)(object)zombie).IsDestroyed() || zombie.isMindControlled)
			{
				continue;
			}
			int theDamage = (int)((150 + zombie.poisonLevel * 20 + zombie.theMaxHealth * (Lawnf.TravelAdvanced((AdvBuff)Buff2) ? (zombie.poisonLevel / 100) : 0)) * ((!Lawnf.TravelUltimate((UltiBuff)4)) ? 1 : 3));
			zombie.TakeDamage(DmgType.IceAll, theDamage, (PlantType)(-1));
			GameAPP.PlaySound(UnityEngine.Random.Range(0, 3), 0.5f, 1f);
			if (Lawnf.TravelAdvanced((AdvBuff)Buff2))
			{
				zombie.TakeDamage(DmgType.IceAll, (int)(zombie.theMaxHealth * zombie.poisonLevel / 100), (PlantType)(-1), fix: true);
			}
			if (Lawnf.TravelAdvanced((AdvBuff)Buff1))
			{
				zombie.SetPoison(10f);
			}
			else
			{
				zombie.AddPoisonLevel();
			}
			zombie.SetCold(10f, 0, false);
			zombie.AddfreezeLevel(10 * ((!Lawnf.TravelUltimate((UltiBuff)5)) ? 1 : 5), 0);
			if (zombie.poisonLevel > 1000000 || !Lawnf.TravelAdvanced((AdvBuff)Buff3))
			{
				continue;
			}
			double num = 1.0;
			foreach (Plant item2 in Board.Instance.boardEntity.plants)
			{
				if ((UnityEngine.Object)(object)item2 != null && item2.thePlantRow == ((Plant)plant).thePlantRow && (UnityEngine.Object)(object)((Il2CppObjectBase)(object)item2).TryCast<UltimateMelon>() != null)
				{
					num++;
				}
			}
			double num2 = (double)zombie.poisonLevel + Math.Pow(Math.E, num);
			if (num2 > 1073741823.0)
			{
				num2 = 1073741823.0;
			}
			zombie.poisonLevel = (int)num2;
			zombie.BodyTakeDamage((int)(num * num * num * (double)zombie.poisonLevel));
		}
	}

	public void SuperAttackZombie2()
	{
		SuperAttackZombie();
	}
}
