using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Unity;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

public class PoisonMiasma : MonoBehaviour
{
	public static GameObject MiasmaObj = null;

	public static List<PoisonMiasma> miasmas = new List<PoisonMiasma>();

	public float range = 1f;

	public float dmgMultiplier = 1f;

	public LayerMask zombieLayer;

	public float attackTimer = 1f;

	public float liveTimer = 0f;

	public int damage = 30;

	public Vector3 randomVector = ((Vector2)(Vector2.zero));

	public void Awake()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		zombieLayer = ((LayerMask)(LayerMask.GetMask(new string[1] { "Zombie" })));
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus > 0)
		{
			return;
		}
		attackTimer -= Time.deltaTime;
		if (attackTimer <= 0f)
		{
			attackTimer = 1f;
			Zombie val = default;
			foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)this).transform.position)), range, ((LayerMask)(zombieLayer))))
			{
				if (CoreTools.IsObjExist((Component)(object)item) && ((Component)item).TryGetComponent<Zombie>(out val) && CoreTools.IsObjExist((Component)(object)val) && Lawnf.InLandStatus(val.theStatus))
				{
					val.AddPoisonLevel();
					if (val.poisonLevel > 0)
					{
						((Entity)val).TakeDamage((int)((float)(damage * val.poisonLevel / 4) * dmgMultiplier), (IDamageMaker)null, (DamageType)4, ((ID)(GarlicSuperGatling.PlantID)), false);
					}
					else
					{
						((Entity)val).TakeDamage((int)(300f * dmgMultiplier), (IDamageMaker)null, (DamageType)4, ((ID)(GarlicSuperGatling.PlantID)), false);
					}
					if (Lawnf.TravelAdvanced(((BuffID)(ExtensionDataUnity.GetData<BuffID>((Component)(object)GameAPP.Instance, "MegaSuperGatling_BuffID").val))))
					{
						val.SetPoison(10f);
					}
				}
			}
		}
		Vector3 val2 = randomVector * Time.deltaTime * 0.2f;
		Transform transform = ((Component)this).transform;
		transform.position += val2;
		liveTimer += Time.deltaTime;
		if (liveTimer >= 15f)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void OnDestroy()
	{
		if (miasmas.Contains(this))
		{
			miasmas.Remove(this);
		}
	}

	public static PoisonMiasma SetMiasma(Vector2 pos, int damage, int row, Board board)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (miasmas.Count > 30)
		{
			PoisonMiasma poisonMiasma = miasmas.OrderBy((PoisonMiasma m) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				return Vector2.Distance(pos, ((Vector2)(((Component)m).transform.position)));
			}).FirstOrDefault();
			int num = ((!Lawnf.TravelAdvanced(((BuffID)(ExtensionDataUnity.GetData<BuffID>((Component)(object)GameAPP.Instance, "MegaSuperGatling_BuffID").val)))) ? 1 : 5);
			if ((Object)(object)poisonMiasma != (Object)null)
			{
				poisonMiasma.dmgMultiplier += 0.05f * (float)num;
				poisonMiasma.range += 0.01f * (float)num;
				return poisonMiasma;
			}
		}
		PoisonMiasma component = Object.Instantiate<GameObject>(MiasmaObj, ((Vector2)(pos)), Quaternion.identity, ((Component)board).transform).GetComponent<PoisonMiasma>();
		miasmas.Add(component);
		component.randomVector = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
		return component;
	}

	public PoisonMiasma()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
	}
}
