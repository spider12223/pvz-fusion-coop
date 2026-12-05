using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace IceSniperBepInEx;

public class IceSniper : MonoBehaviour
{
	public static int PlantID = 1902;

	public SniperPea plant => ((Component)this).gameObject.GetComponent<SniperPea>();

	public IceSniper()
		: base(ClassInjector.DerivedConstructorPointer<IceSniper>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public IceSniper(nint i)
		: base(i)
	{
	}

	public void FixedUpdate()
	{
		try
		{
			if ((Object)(object)((Plant)plant).targetZombie != (Object)null && ((Plant)plant).targetZombie.isMindControlled)
			{
				SearchZombie();
			}
		}
		catch (Exception)
		{
		}
	}

	public void AttackZombie(Zombie zombie, int damage)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)zombie == (Object)null))
		{
			if (ZombieExtensions.GetAttrTimers(zombie).freezeTimer > 0f)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, damage * 4, (PlantType)(-1), false);
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, damage, (PlantType)(-1), false);
			}
			zombie.SetCold(10f, 0, false);
			zombie.AddfreezeLevel(75, 0);
			Vector3 position = plant.ac.transform.position;
			Transform transform = ((Component)((Entity)plant).board).transform;
			ParticleManager.Instance.SetParticle((ParticleType)28, (Vector2)position, ((Plant)plant).targetZombie.theZombieRow, true, 0f);
		}
	}

	public void AnimShoot_IceSniper()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		GameAPP.PlaySound(40, 0.2f, 1f);
		Zombie targetZombie = ((Plant)plant).targetZombie;
		if (!((Object)(object)targetZombie == (Object)null) && SearchUniqueZombie(targetZombie))
		{
			SniperPea val = plant;
			int attackCount = val.attackCount;
			val.attackCount = attackCount + 1;
			int damage = ((Plant)plant).attackDamage;
			if (plant.attackCount % 6 == 0)
			{
				damage = 1000000;
			}
			AttackZombie(targetZombie, damage);
			if ((int)targetZombie.theStatus == 1 || targetZombie.beforeDying)
			{
				((Plant)plant).targetZombie = null;
			}
		}
	}

	public bool SearchUniqueZombie(Zombie zombie)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		if ((Object)(object)zombie == (Object)null)
		{
			return false;
		}
		if (zombie.isMindControlled || zombie.beforeDying)
		{
			return false;
		}
		int num = (int)zombie.theStatus;
		if (num <= 7)
		{
			if (num == 1 || num == 7)
			{
				return false;
			}
		}
		else if (num == 12 || (num >= 20 && num <= 24))
		{
			return false;
		}
		return true;
	}

	public GameObject SearchZombie()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).zombieList.Clear();
		float num = float.MaxValue;
		GameObject val = null;
		if ((Object)(object)((Entity)plant).board != (Object)null)
		{
			var enumerator = ((Entity)plant).board.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current == (Object)null)
				{
					continue;
				}
				Transform transform = ((Component)current).transform;
				if ((Object)(object)transform == (Object)null || ((Plant)plant).vision < transform.position.x)
				{
					continue;
				}
				Transform axis = ((Entity)plant).axis;
				if (!((Object)(object)axis == (Object)null) && transform.position.x > axis.position.x && SearchUniqueZombie(current))
				{
					float num2 = Vector3.Distance(transform.position, axis.position);
					if (num2 < num)
					{
						num = num2;
						val = ((Component)current).gameObject;
					}
				}
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			((Plant)plant).targetZombie = val.GetComponent<Zombie>();
			return val;
		}
		return null;
	}
}
