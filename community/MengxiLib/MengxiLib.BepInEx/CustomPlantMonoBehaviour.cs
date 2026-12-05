using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public class CustomPlantMonoBehaviour : MonoBehaviour
{
	public static Dictionary<PlantType, Dictionary<int, int>> BulletTypes = new Dictionary<PlantType, Dictionary<int, int>>();

	public Plant ThisPlant => gameObject.GetComponent<Plant>();

	public void CustomAnimHeal(float num)
	{
		if (ThisPlant.thePlantHealth < ThisPlant.thePlantMaxHealth)
		{
			try
			{
				ThisPlant.Recover((float)(int)((float)ThisPlant.thePlantMaxHealth * num), (DamageType)0, true, false);
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
	}

	public void CustomAnimShoot()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		Dictionary<int, int> dictionary = BulletTypes[ThisPlant.thePlantType];
		List<int> list = dictionary.Keys.ToList();
		BulletType val = (BulletType)list[new System.Random().Next(0, list.Count)];
		BulletMoveWay val2 = (BulletMoveWay)dictionary[(int)val];
		Bullet val3 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(ThisPlant.shoot.position.x + 0.1f, ThisPlant.shoot.position.y, ThisPlant.thePlantRow, val, val2, false);
		val3.Damage = ThisPlant.attackDamage;
		if ((int)val2 == 8)
		{
			val3.targetPlant = ThisPlant;
			val3.targetZombie = SearchZombieInSameRow(ThisPlant);
			if ((UnityEngine.Object)(object)val3.targetZombie != null)
			{
				new Vector2(((Component)(object)ThisPlant).transform.position.x, ((Component)(object)ThisPlant).transform.position.y);
				_ = Time.time;
				new Vector2(((Component)(object)val3.targetZombie).transform.position.x, ((Component)(object)val3.targetZombie).transform.position.y);
				_ = Time.time;
			}
			else
			{
				val3.Die();
			}
		}
		if ((int)val2 == 9)
		{
			val3.targetZombie = SearchZombieInSameRow(ThisPlant);
			if ((UnityEngine.Object)(object)val3.targetZombie != null)
			{
				val3.cannonPos = ((Component)(object)val3.targetZombie).transform.position;
			}
			else
			{
				val3.Die();
			}
		}
	}

	public void CustomAnimSuperShoot()
	{
	}

	public Zombie? SearchZombieInSameRow(Plant plant)
	{
		foreach (Zombie item in Board.Instance.zombieArray)
		{
			if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject.activeInHierarchy && item.theZombieRow == plant.thePlantRow && plant.vision > ((Component)(object)item).transform.position.x && ((Component)(object)item).transform.position.x > ((Component)(object)plant).transform.position.x && plant.SearchUniqueZombie(item) && !item.isMindControlled)
			{
				return item;
			}
		}
		return null;
	}
}
