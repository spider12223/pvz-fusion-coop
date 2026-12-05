using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateHypnoMagnet.BepInEx;

public class UltimateHypnoMagnet : MonoBehaviour
{
	public static System.Collections.Generic.List<ZombieType> types = null;

	public static ID PlantID = ((ID)(1915));

	public UltimateMagnet plant => ((Component)this).gameObject.GetComponent<UltimateMagnet>();

	public UltimateHypnoMagnet()
		: base(ClassInjector.DerivedConstructorPointer<UltimateHypnoMagnet>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public UltimateHypnoMagnet(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		if (types != null)
		{
			return;
		}
		types = new System.Collections.Generic.List<ZombieType>();
		var enumerator = GameAPP.resourcesManager.allZombieTypes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ZombieType current = enumerator.Current;
			if (TypeMgr.UltimateZombie(current))
			{
				types.Add(current);
			}
		}
		var enumerator2 = TypeMgr.UltiZombie_level_a.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			ZombieType current2 = enumerator2.Current;
			if (!types.Contains(current2))
			{
				types.Add(current2);
			}
		}
		var enumerator3 = TypeMgr.UltiZombie_level_b.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			ZombieType current3 = enumerator3.Current;
			if (!types.Contains(current3))
			{
				types.Add(current3);
			}
		}
		var enumerator4 = TypeMgr.UltiZombie_level_c.GetEnumerator();
		while (enumerator4.MoveNext())
		{
			ZombieType current4 = enumerator4.Current;
			if (!types.Contains(current4))
			{
				types.Add(current4);
			}
		}
		if (types.Contains((ZombieType)320))
		{
			types.Remove((ZombieType)320);
		}
		if (types.Contains((ZombieType)319))
		{
			types.Remove((ZombieType)319);
		}
		if (types.Contains((ZombieType)318))
		{
			types.Remove((ZombieType)318);
		}
		if (types.Contains((ZombieType)28))
		{
			types.Remove((ZombieType)28);
		}
		if (types.Contains((ZombieType)226))
		{
			types.Remove((ZombieType)226);
		}
		if (types.Contains((ZombieType)43))
		{
			types.Remove((ZombieType)43);
		}
		for (int i = 0; i < types.Count; i++)
		{
			if (TypeMgr.IsBossZombie(types[i]))
			{
				types.RemoveAt(i);
				i--;
			}
		}
	}

	public void SpawnZombie(BucketType bucket, UltimateMagnet.AttrackedBucket item = null)
	{
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		if (!Lawnf.TravelAdvanced((AdvBuff)1))
		{
			Zombie val = null;
			switch ((int)bucket)
			{
			case 0:
				val = Random.Range(0, 3) switch
				{
					0 => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)4, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
					1 => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)106, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
					_ => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)114, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
				};
				break;
			case 1:
				val = Random.Range(0, 3) switch
				{
					0 => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)9, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
					1 => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)109, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
					_ => ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)118, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>(), 
				};
				break;
			case 2:
				val = ((Random.Range(0, 2) != 0) ? ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)30, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>() : ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)24, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>());
				break;
			case 3:
			{
				MinerZombie component2 = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)28, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<MinerZombie>();
				((Zombie)component2).theStatus = (ZombieStatus)13;
				component2.Rise();
				val = (Zombie)(object)component2;
				break;
			}
			case 4:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)40, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			case 5:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)210, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			case 6:
			{
				PogoZombie component = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)32, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<PogoZombie>();
				component.LoseJumper(0);
				val = (Zombie)(object)component;
				break;
			}
			case 7:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)33, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			case 8:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)38, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			case 9:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)39, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			case 10:
				val = ((Random.Range(0, 2) != 0) ? ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)114, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>() : ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)8, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>());
				break;
			case 11:
				val = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)52, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
				break;
			}
			if ((Object)(object)val != (Object)null && Lawnf.TravelAdvanced((AdvBuff)53))
			{
				Zombie val2 = val;
				val2.theAttackDamage *= 4;
				Zombie val3 = val;
				val3.theMaxHealth *= 4;
				val.theHealth = val.theMaxHealth;
				Zombie val4 = val;
				val4.theFirstArmorMaxHealth *= 4;
				val.theFirstArmorHealth = val.theFirstArmorMaxHealth;
				Zombie val5 = val;
				val5.theSecondArmorMaxHealth *= 4;
				val.theSecondArmorHealth = val.theSecondArmorMaxHealth;
				val.UpdateHealthText();
			}
		}
		else
		{
			ZombieType val6 = types[Random.Range(0, types.Count)];
			Zombie component3 = ((Component)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, val6, ((Component)((Entity)plant).axis).transform.position.x, false)).GetComponent<Zombie>();
			if (Lawnf.TravelAdvanced((AdvBuff)53))
			{
				component3.theAttackDamage *= 4;
				component3.theMaxHealth *= 4;
				component3.theHealth = component3.theMaxHealth;
				component3.theFirstArmorMaxHealth *= 4;
				component3.theFirstArmorHealth = component3.theFirstArmorMaxHealth;
				component3.theSecondArmorMaxHealth *= 4;
				component3.theSecondArmorHealth = component3.theSecondArmorMaxHealth;
				component3.UpdateHealthText();
			}
		}
		if (item != null)
		{
			item.die = true;
		}
		if ((Object)(object)ParticleManager.Instance != (Object)null)
		{
			ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)plant).axis).transform.position)), ((Plant)plant).thePlantRow, true, 0f);
		}
	}

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("Shoot");
	}

	static UltimateHypnoMagnet()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
