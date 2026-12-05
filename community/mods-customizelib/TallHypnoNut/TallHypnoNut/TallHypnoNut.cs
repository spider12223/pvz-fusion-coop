using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TallHypnoNut;

public class TallHypnoNut : MonoBehaviour
{
	public static int PlantID = -2029;

	public HypnoNut plant => ((Component)this).gameObject.GetComponent<HypnoNut>();

	public static void summonAbyssal(Plant plant)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)212, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)38, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonBowling(Plant plant)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)219, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)40, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonGramps(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)223, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)8, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)50, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)114, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonHypnodancer(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)222, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)33, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)72, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonJack(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)224, ((Component)plant).transform.position.x, false);
		}
		else if (num < 167)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)24, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)30, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)209, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)239, ((Component)plant).transform.position.x, false);
		}
		else if (num < 831)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)324, ((Component)plant).transform.position.x, false);
		}
		else if (num < 914)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)325, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)326, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonSpider(Plant plant)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)221, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)210, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonStriker(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)220, ((Component)plant).transform.position.x, false);
		}
		else if (num < 167)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)9, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)66, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)109, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)204, ((Component)plant).transform.position.x, false);
		}
		else if (num < 831)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)303, ((Component)plant).transform.position.x, false);
		}
		else if (num < 914)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)304, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)305, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonTrident(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)314, ((Component)plant).transform.position.x, false);
		}
		else if (num < 167)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)4, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)29, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)106, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)108, ((Component)plant).transform.position.x, false);
		}
		else if (num < 831)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)114, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)119, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonHorse(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)229, ((Component)plant).transform.position.x, false);
		}
		else if (num < 167)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)28, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)58, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)75, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)318, ((Component)plant).transform.position.x, false);
		}
		else if (num < 831)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)319, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)320, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonSnow(Plant plant)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)228, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)52, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonKing(Plant plant)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)234, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)39, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonRider(Plant plant)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff3);
		int num = Random.Range(1, 1001);
		if ((num < 5) | flag)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)231, ((Component)plant).transform.position.x, false);
		}
		else if (num < 167)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)32, ((Component)plant).transform.position.x, false);
		}
		else if (num < 333)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)34, ((Component)plant).transform.position.x, false);
		}
		else if (num < 499)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)209, ((Component)plant).transform.position.x, false);
		}
		else if (num < 665)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)324, ((Component)plant).transform.position.x, false);
		}
		else if (num < 831)
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)325, ((Component)plant).transform.position.x, false);
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)326, ((Component)plant).transform.position.x, false);
		}
	}

	public static void summonGold(Plant plant)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				current.SetMindControl(0);
			}
		}
		else
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)71, ((Component)plant).transform.position.x, false);
		}
	}

	public static int i()
	{
		int num = 0;
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null && !current.beforeDying && !current.isMindControlled)
				{
					num++;
				}
			}
		}
		else
		{
			num = 50;
		}
		return num;
	}
}
