using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace ZombieImitater.BepInEx;

public class ZombieImitater : MonoBehaviour
{
	public static ID PlantID = ((ID)(1960));

	public static ID PlantIDRed = ((ID)(1961));

	public Imitater plant => ((Component)this).gameObject.GetComponent<Imitater>();

	public void Start()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		GameConfig config = GameAPP.config;
		if (config.levelZombieInRandom)
		{
			num += 2;
		}
		if (config.strongUltiZombieInRandom)
		{
			num += 2;
		}
		if (config.leaderInRandom)
		{
			num += 6;
		}
		if ((int)GameAPP.theGameStatus == 0 && (Object)(object)plant != (Object)null && Random.Range(1, 101) <= num && (Object)(object)((Entity)plant).board != (Object)null && (((Entity)plant).board.boardTag.isSuperRandom || ((Entity)plant).board.boardTag.isIZ))
		{
			((Plant)plant).StarUp();
			((Plant)plant).starUp = true;
			((Plant)plant).UpdateStarIcon();
		}
	}

	public void AnimSpawn()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)plant).axis).transform.position)), ((Plant)plant).thePlantRow, true, 0f);
		int thePlantRow = ((Plant)plant).thePlantRow;
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		Vector3 position = ((Component)((Entity)plant).axis).transform.position;
		float x = position.x;
		((Plant)plant).Die((Plant.DieReason)0);
		int num = Random.Range(1, 101);
		System.Collections.Generic.List<ZombieType> allowZombies = GetAllowZombies();
		if (num <= 60)
		{
			allowZombies = allowZombies.Where((ZombieType t) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return !TypeMgr.UltimateZombie(t) && !TypeMgr.IsBossZombie(t);
			}).ToList();
			SetZombie(allowZombies[Random.Range(0, allowZombies.Count)], x, thePlantRow);
		}
		else if (num <= 80)
		{
			allowZombies = allowZombies.Where((ZombieType t) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return TypeMgr.UltimateZombie(t) && !TypeMgr.IsBossZombie(t);
			}).ToList();
			SetZombie(allowZombies[Random.Range(0, allowZombies.Count)], x, thePlantRow);
		}
		else if (num <= 90)
		{
			allowZombies = allowZombies.Where((ZombieType t) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return TypeMgr.IsBossZombie(t);
			}).ToList();
			SetZombie(allowZombies[Random.Range(0, allowZombies.Count)], x, thePlantRow);
		}
		else if (num <= 95)
		{
			TriggerEvent(thePlantRow, thePlantColumn);
		}
		else
		{
			CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)227, (Plant)null, default(Vector2), true, true, (Plant)null);
		}
	}

	public void TriggerEvent(int row, int column)
	{
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (Random.Range(0, 2) == 0)
		{
			int num = Random.Range(1, 101);
			TravelMgr orAddComponent = Extensions.GetOrAddComponent<TravelMgr>((Component)(object)GameAPP.Instance);
			TravelData data = orAddComponent.data;
			if (num <= 80)
			{
				System.Collections.Generic.List<TravelDebuff> list = new System.Collections.Generic.List<TravelDebuff>();
				var enumerator = TravelDictionary.debuffData.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Il2CppSystem.Collections.Generic.KeyValuePair<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>> current = enumerator.Current;
					if (!data.travelDebuffs.Contains(current.Key))
					{
						list.Add(current.Key);
					}
				}
				TravelDebuff val = list[Random.Range(0, list.Count)];
				data.travelDebuffs.Add(val);
				InGameText.Instance.ShowText("Drew zombie trait: " + TravelDictionary.debuffData[val].Item1, 5f, false, -400f);
				return;
			}
			string text = default;
			if (num <= 90)
			{
				System.Collections.Generic.List<UltiBuff> list2 = new System.Collections.Generic.List<UltiBuff>();
				var enumerator2 = TravelDictionary.ultimateBuffsText.GetEnumerator();
				UltiBuff val2 = default;
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.Deconstruct(out val2, out text);
					UltiBuff val3 = val2;
					if (!data.ultiBuffs.Contains(val3) && !data.ultiBuffs.Contains(val3))
					{
						list2.Add(val3);
					}
				}
				UltiBuff val4 = list2[Random.Range(0, list2.Count)];
				data.ultiBuffs.Add(val4);
				InGameText.Instance.ShowText("Drew Strong-Ultimate trait: " + TravelDictionary.ultimateBuffsText[val4], 5f, false, -400f);
				return;
			}
			System.Collections.Generic.List<AdvBuff> list3 = new System.Collections.Generic.List<AdvBuff>();
			var enumerator3 = TravelDictionary.advancedBuffsText.GetEnumerator();
			AdvBuff val5 = default;
			while (enumerator3.MoveNext())
			{
				enumerator3.Current.Deconstruct(out val5, out text);
				AdvBuff val6 = val5;
				if (!data.advBuffs.Contains(val6))
				{
					list3.Add(val6);
				}
			}
			AdvBuff val7 = list3[Random.Range(0, list3.Count)];
			data.advBuffs.Add(val7);
			InGameText.Instance.ShowText("Drew normal trait: " + TravelDictionary.advancedBuffsText[val7], 5f, false, -400f);
		}
		else
		{
			CreatePlant.Instance.SetPlant(column, row, (PlantType)227, (Plant)null, default(Vector2), true, true, (Plant)null);
		}
	}

	public void SetZombie(ZombieType type, float x, int row)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Invalid comparison between Unknown and I4
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Invalid comparison between Unknown and I4
		int num = row;
		if ((int)type == 44 || (int)type == 46)
		{
			num = 0;
		}
		if ((int)type == 44)
		{
			GameAPP.Instance.PlayMusic((MusicType)17);
		}
		if ((int)type == 46)
		{
			GameAPP.Instance.PlayMusic((MusicType)18);
		}
		bool isEveStarted = Board.Instance.isEveStarted;
		Board.Instance.isEveStarted = true;
		try
		{
			Zombie component = ((Component)CreateZombie.Instance.SetZombie(num, type, x, false)).GetComponent<Zombie>();
			Board.Instance.isEveStarted = isEveStarted;
			if (!((Object)(object)component == (Object)null))
			{
				if ((int)type == 44 || (int)type == 46)
				{
					ComponentHolderProtocol.AddComponent<ClearCold>((Object)(object)component).zombie = component;
				}
				float num2 = 1f;
				switch (Random.Range(0, 3))
				{
				case 0:
					num2 = 0.8f;
					break;
				case 1:
					num2 = 1.2f;
					break;
				}
				int num3 = 100;
				bool flag = (int)type == 44 || (int)type == 46;
				if (flag && ((Entity)plant).board.boardTag.isSuperRandom)
				{
					num3 = 10;
				}
				if (((Plant)plant).starUp)
				{
					num3 *= 10;
				}
				if (flag)
				{
					component.theHealth *= num3;
					component.theMaxHealth *= num3;
					ExtensionData.SetData((Component)(object)component, "ZombieImitater_SpawnByZombie", (object)true);
				}
				if ((int)type == 231 || (int)type == 260 || (int)type == 261)
				{
					component.theHealth *= 15;
					component.theMaxHealth *= 15;
				}
				component.theHealth = (int)((float)component.theHealth * num2);
				component.theMaxHealth = (int)((float)component.theMaxHealth * num2);
				component.theFirstArmorHealth = (int)((float)component.theFirstArmorHealth * num2);
				component.theFirstArmorMaxHealth = (int)((float)component.theFirstArmorMaxHealth * num2);
				component.theSecondArmorHealth = (int)((float)component.theSecondArmorHealth * num2);
				component.theSecondArmorMaxHealth = (int)((float)component.theSecondArmorMaxHealth * num2);
			}
		}
		catch (Exception)
		{
		}
	}

	public System.Collections.Generic.List<ZombieType> GetAllowZombies()
	{
		return Il2CppExtensions.ToSystemList<ZombieType>(GameAPP.resourcesManager.allZombieTypes).Where((ZombieType t) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)t != 54 && (int)t != 60;
		}).ToList();
	}

	static ZombieImitater()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
