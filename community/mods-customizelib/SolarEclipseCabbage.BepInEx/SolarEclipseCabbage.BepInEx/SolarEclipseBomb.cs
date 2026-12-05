using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.VisualScripting;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

public class SolarEclipseBomb : MonoBehaviour
{
	public static ParticleType bombType = (ParticleType)1945;

	public Vector2 target = Vector2.zero;

	public Vector2 start = Vector2.zero;

	public Board board;

	public float maxTime = 0.8f;

	public float timer = 0f;

	public bool crash = false;

	public int damage = 7200;

	public void Start()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		SetStartPosition();
		maxTime = Random.Range(1.8f, 2.1f);
		damage += (Lawnf.GetPlantCount((PlantType)302, board) + Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, board)) * 3600;
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0)
		{
			timer += Time.deltaTime;
		}
		((Component)this).transform.position = Vector3.Lerp(((Vector2)(start)), ((Vector2)(target)), timer / maxTime);
		((Component)this).transform.Rotate(0f, 0f, -180f * Time.deltaTime);
		if (Vector3.Distance(((Component)this).transform.position, ((Vector2)(target))) < 0.1f && !crash)
		{
			crash = true;
			Bomb();
		}
	}

	public void SetStartPosition()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		List<Zombie> list = (from z in ((IEnumerable<Zombie>)board.zombieArray.ToArray()).ToList()
			where (Object)(object)z != (Object)null && !z.isMindControlled
			select z).ToList();
		if (list.Count <= 0)
		{
			target = new Vector2(Random.Range(-5f, 7f), Random.Range(2.7f, -4f));
		}
		else
		{
			int num = -1;
			Zombie val = null;
			foreach (Zombie item in list)
			{
				if (item.theMaxHealth + item.theFirstArmorMaxHealth + item.theSecondArmorMaxHealth > num)
				{
					val = item;
					num = (int)System.Math.Clamp(System.Convert.ToInt64((object)(item.theMaxHealth + item.theFirstArmorMaxHealth + item.theSecondArmorMaxHealth)), int.MinValue, int.MaxValue);
				}
			}
			val = ((Random.Range(1, 101) <= 80) ? val : list[Random.Range(0, list.Count)]);
			target = new Vector2(((Component)((Entity)val).axis).transform.position.x, ((Component)((Entity)val).axis).transform.position.y + 0.5f);
		}
		float num2 = Random.Range(63f, 75f) * ((float)Math.PI / 180f);
		Vector2 val2 = new Vector2(0f - Mathf.Cos(num2), Mathf.Sin(num2));
		float num3 = 1.8f;
		float num4 = 2.1f;
		float num5 = 4.7f;
		float num6 = 7.5f;
		float num7 = Mathf.Min(num5 * num4 / Mathf.Abs(val2.x), num6 * num4 / Mathf.Abs(val2.y));
		float num8 = Mathf.Min(num5 * num3 / Mathf.Abs(val2.x), num6 * num3 / Mathf.Abs(val2.y));
		float num9 = (num8 + num7) * 0.5f;
		start = target + val2 * num9;
		((Component)this).transform.position = ((Vector2)(start));
	}

	public void Bomb()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected I4, but got Unknown
		Il2CppReferenceArray<Collider2D> val = Physics2D.OverlapCircleAll(new Vector2(((Component)this).transform.position.x, ((Component)this).transform.position.y), 2.5f, LayerMask.GetMask(new string[1] { "Zombie" }));
		Zombie val3 = default;
		for (int num = ((Il2CppArrayBase<Collider2D>)(object)val).Count - 1; num >= 0; num--)
		{
			Collider2D val2 = ((Il2CppArrayBase<Collider2D>)(object)val)[num];
			if ((Object)(object)val2 != (Object)null && !UnityObjectUtility.IsDestroyed((Object)(object)val2) && ((Component)val2).TryGetComponent<Zombie>(out val3) && (Object)(object)val3 != (Object)null && !UnityObjectUtility.IsDestroyed((Object)(object)val3) && !val3.beforeDying && !val3.isMindControlled)
			{
				PlantExtensions.TakeDamage(val3, (DmgType)6, damage, (PlantType)(-1), false);
			}
		}
		GameAPP.PlaySound(41, 0.5f, 1f);
		ParticleManager.Instance.SetParticle(bombType, (Vector2)((Component)this).transform.position, 11, true);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	public static void SetBomb()
	{
		if (!((Object)(object)Board.Instance == (Object)null))
		{
			GameObject val = Object.Instantiate<GameObject>(Core.SolarBomb, ((Component)Board.Instance).transform);
		}
	}

	public SolarEclipseBomb()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}

	static SolarEclipseBomb()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
