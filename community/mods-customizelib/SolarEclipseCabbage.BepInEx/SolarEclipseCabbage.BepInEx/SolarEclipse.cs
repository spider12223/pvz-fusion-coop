using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

public class SolarEclipse : MonoBehaviour
{
	public static SolarEclipse Instance;

	public Board board = null;

	public float deathTime = 31f;

	public float timer = 0.5f;

	public float starTimer = 10f;

	public float bombTimer = 0.5f;

	public float godTimer = 3f;

	public bool arrived = false;

	public Vector3 targetPosition = default;

	public void Awake()
	{
		if ((Object)(object)Instance != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			Instance.deathTime += 15f;
			return;
		}
		Instance = this;
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if (GameAPP.config.disableSolarStarEffect)
		{
			((Component)((Component)this).transform.GetChild(0)).gameObject.SetActive(false);
			((Component)((Component)this).transform.GetChild(1)).gameObject.SetActive(false);
			((Component)((Component)this).transform.GetChild(2)).gameObject.SetActive(false);
			((Component)((Component)this).transform.GetChild(3)).gameObject.SetActive(true);
		}
		if ((Object)(object)Solar.Instance != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)Solar.Instance).gameObject);
		}
	}

	public void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Invalid comparison between Unknown and I4
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = Vector3.Lerp(((Component)this).transform.position, targetPosition, Mathf.Clamp(deathTime * 5f, 0f, 1f));
		position.z = 0f;
		((Component)this).transform.position = position;
		if (Vector3.Distance(((Component)this).transform.position, new Vector3(targetPosition.x, targetPosition.y, 0f)) < 0.5f)
		{
			arrived = true;
		}
		if (!arrived || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		timer -= Time.deltaTime;
		if (timer <= 0f)
		{
			timer = 0.5f;
			bool flag = false;
			bool flag2 = false;
			if (Lawnf.TravelUltimate((UltiBuff)23))
			{
				flag2 = true;
			}
			var enumerator = board.boardEntity.plants.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Plant current = enumerator.Current;
				float num = 1f;
				if ((Object)(object)current == (Object)null)
				{
					continue;
				}
				bool flag3 = false;
				if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_base") == null)
				{
					goto IL_0184;
				}
				if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_base") != null)
				{
					object data = ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_base");
					if (data is bool && !(bool)data)
					{
						goto IL_0184;
					}
				}
				goto IL_01a6;
				IL_01a6:
				if (board.theSun > 15000)
				{
					if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_extra") == null)
					{
						goto IL_020b;
					}
					if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_extra") != null)
					{
						object data = ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_extra");
						if (data is bool && !(bool)data)
						{
							goto IL_020b;
						}
					}
				}
				goto IL_0231;
				IL_020b:
				num += 2f;
				flag3 = true;
				ExtensionData.SetData((Component)(object)current, "SolarEclipse_addedDamage_extra", (object)true);
				flag = true;
				goto IL_0231;
				IL_0231:
				if (flag2)
				{
					if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_buff") == null)
					{
						goto IL_0286;
					}
					if (ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_buff") != null)
					{
						object data = ExtensionData.GetData((Component)(object)current, "SolarEclipse_addedDamage_buff");
						if (data is bool && !(bool)data)
						{
							goto IL_0286;
						}
					}
				}
				goto IL_02a9;
				IL_0286:
				num += 2f;
				flag3 = true;
				ExtensionData.SetData((Component)(object)current, "SolarEclipse_addedDamage_buff", (object)true);
				goto IL_02a9;
				IL_02a9:
				if ((Lawnf.GetPlantCount((PlantType)302, board) > 0 && Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, board) > 0 && Lawnf.TravelAdvanced(((BuffID)(SolarEclipseCabbage.BuffID)))) & flag3)
				{
					num += 2f;
				}
				if (num != 1f)
				{
					current.ModifyDamage((PlantDamageAdder)1944, num, false, Il2CppExtensions.GetNullable<float>(float.MaxValue));
				}
				continue;
				IL_0184:
				num += 0.5f;
				flag3 = true;
				ExtensionData.SetData((Component)(object)current, "SolarEclipse_addedDamage_base", (object)true);
				goto IL_01a6;
			}
			if (flag && board.theSun > 15000)
			{
				board.UseSun(200f);
			}
		}
		deathTime -= Time.deltaTime;
		if (deathTime < 7f)
		{
			if (Lawnf.GetPlantCount((PlantType)302, board) > 0 && Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, board) > 0 && Lawnf.TravelAdvanced(((BuffID)(SolarEclipseCabbage.BuffID))))
			{
				deathTime += 15f;
			}
			if (deathTime < 0f)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
				Instance = null;
			}
		}
		if (Lawnf.TravelAdvanced(((BuffID)(SolarEclipseCabbage.BuffID))) && Lawnf.GetPlantCount((PlantType)302, board) > 0 && Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, board) > 0)
		{
			starTimer -= Time.deltaTime;
			if (starTimer <= 0f)
			{
				SolarEclipseStar.SetStar();
				starTimer = 10f;
				for (int i = 0; i < 10; i++)
				{
					SolarEclipseBomb.SetBomb();
				}
			}
			bombTimer -= Time.deltaTime;
			if (bombTimer <= 0f)
			{
				for (int j = 0; j < Random.Range(2, 5); j++)
				{
					SolarEclipseBomb.SetBomb();
				}
				bombTimer = 0.5f;
			}
		}
		if ((Object)(object)Solar.Instance != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)Solar.Instance).gameObject);
		}
		if ((Object)(object)Instance != (Object)(object)this)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if ((int)GameAPP.theGameStatus == 0)
		{
			godTimer -= Time.deltaTime;
		}
		if (godTimer <= 0f && Lawnf.TravelAdvanced((AdvBuff)45) && !((Object)(object)board == (Object)null))
		{
			if (Lawnf.GetPlantCount((PlantType)909, board) + Lawnf.GetPlantCount((PlantType)920, board) >= 10 && Lawnf.GetPlantCount((PlantType)934, board) >= 10)
			{
				GameObject val = Object.Instantiate<GameObject>(((Il2CppArrayBase<GameObject>)(object)GameAPP.itemPrefab)[47], ((Component)board).transform);
			}
			godTimer = 3f;
		}
	}

	public SolarEclipse()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
	}
}
