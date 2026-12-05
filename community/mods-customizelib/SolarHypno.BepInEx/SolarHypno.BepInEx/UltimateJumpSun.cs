using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace SolarHypno.BepInEx;

public class UltimateJumpSun : MonoBehaviour
{
	public Board board;

	public int live = 15;

	public int damage = 300;

	public List<Zombie> list;

	public float speed = 4f;

	public bool dying = false;

	public void Start()
	{
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		list = (from z in Il2CppExtensions.ToSystemList<Zombie>(board.zombieArray)
			where (Object)(object)z != (Object)null
			orderby z.isMindControlled descending
			select z).ToList();
		((Component)this).gameObject.GetComponent<Animator>().SetFloat("Speed", 2f);
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus > 0)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if ((Object)(object)list[num] == (Object)null)
			{
				list.RemoveAt(num);
			}
		}
		if (list.Count <= 0)
		{
			Die();
			return;
		}
		Zombie val = list[0];
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Vector3 val2 = ((Component)((Entity)val).axis).transform.position + new Vector3(0f, 0.5f, 0f) - ((Component)this).transform.position;
		Vector3 normalized = val2.normalized;
		Transform transform = ((Component)this).transform;
		transform.position += normalized * speed * Time.deltaTime;
		if (Vector3.Distance(((Component)this).transform.position, ((Component)((Entity)val).axis).transform.position + new Vector3(0f, 0.5f, 0f)) < 0.1f)
		{
			AttackZombie(val);
			list.RemoveAt(0);
			live--;
			if (live <= 0)
			{
				Die();
			}
		}
	}

	public void AttackZombie(Zombie zombie)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)zombie == (Object)null))
		{
			if (zombie.isMindControlled)
			{
				CreateItem.Instance.SetCoin(0, 0, 1, 0, ((Component)((Entity)zombie).axis).transform.position + new Vector3(0f, 0.5f, 0f), false);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 200, (PlantType)(-1), false);
			}
			else
			{
				CreateItem.Instance.SetCoin(0, 0, 0, 0, ((Component)((Entity)zombie).axis).transform.position + new Vector3(0f, 0.5f, 0f), false);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, damage, (PlantType)(-1), false);
			}
			ParticleManager.Instance.SetParticle((ParticleType)84, new Vector2(((Component)this).transform.position.x, ((Component)this).transform.position.y), zombie.theZombieRow, true, 0f);
		}
	}

	public void Die()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!dying)
		{
			dying = true;
			CreateItem.Instance.SetCoin(0, 0, 0, 0, ((Component)this).transform.position, false);
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}
}
