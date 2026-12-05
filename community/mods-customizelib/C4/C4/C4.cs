using Lawnf = Il2Cpp.Lawnf;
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
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace C4;

public class C4 : MonoBehaviour
{
	public static int PlantID = -2003;

	public float Timer = 0f;

	public float Timers = 0f;

	public float Interval = 5f;

	public float Intervals = 10f;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	private void Start()
	{
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.isEveStart)
		{
			ComponentHolderProtocol.GetOrAddComponent<TravelMgr>((Object)(object)GameAPP.Instance);
			Timer = 0f;
			Timers = 0f;
			Interval = 5f;
			Intervals = 10f;
			InGameText.Instance.ShowText("Installing C4", 3f, false, -400f);
		}
	}

	public void Update()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			Timer += Time.deltaTime;
			Timers += Time.deltaTime;
			if (Timer >= Interval)
			{
				InGameText.Instance.ShowText("C4 installed\nDetonating in 10 s", 4f, false, -400f);
				Timer = 0f;
				Timers = 0f;
				Interval = 9999f;
			}
			if (Timers >= Intervals)
			{
				((Plant)plant).Die((Plant.DieReason)0);
				A();
			}
		}
	}

	public static void A()
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		int num = Random.Range(0, Board.Instance.columnNum);
		int num2 = Random.Range(0, Board.Instance.rowNum);
		int num3 = num + 1;
		string text = (num2 + 1).ToString();
		string text2 = num3.ToString();
		if (Lawnf.Get1x1Plants(num, num2).Count != 0)
		{
			var enumerator = Lawnf.Get3x3Plants(num, num2).GetEnumerator();
			while (enumerator.MoveNext())
			{
				Plant current = enumerator.Current;
				if ((Object)(object)current == (Object)null || !((Object)((Object)(object)((Component)current).gameObject)))
				{
					return;
				}
				if ((int)current.thePlantType == 2007 || (int)current.thePlantType == 2008 || (int)current.thePlantType == 2009 || (int)current.thePlantType == 945 || (int)current.thePlantType == 1351 || (int)current.thePlantType == 977 || (int)current.thePlantType == 905)
				{
					Object.Destroy((Object)(object)((Component)current).gameObject);
					continue;
				}
				current.Die((Plant.DieReason)0);
				Object.Destroy((Object)(object)((Component)current).gameObject);
			}
			Board.Instance.boardAction.SetDoom(num, num2, false, default(Vector2), 0, null, true, (PlantType)(-1), (ParticleType)25);
			Board.Instance.boardAction.SetPit(num, num2);
			InGameText.Instance.ShowText("Blast site (" + text + "," + text2 + ")\nC4 defuse failed, detonating", 2f, false, -400f);
			return;
		}
		int num4 = Random.Range(0, 1000);
		if (num4 < 50)
		{
			var enumerator2 = Lawnf.Get3x3Plants(num, num2).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				Plant current2 = enumerator2.Current;
				if ((Object)(object)current2 == (Object)null || !((Object)((Object)(object)((Component)current2).gameObject)))
				{
					return;
				}
				current2.thePlantMaxHealth *= 100;
				current2.thePlantHealth = current2.thePlantMaxHealth;
			}
		}
		if (num4 >= 50 && num4 < 100)
		{
			if (TravelMgr.Instance.data.advBuffs.Contains((AdvBuff)10016))
			{
				TravelMgr.Instance.data.advBuffs.Remove((AdvBuff)10016);
				TravelMgr.Instance.GetNormalBuff((AdvBuff)10016);
			}
			else
			{
				TravelMgr.Instance.GetNormalBuff((AdvBuff)10016);
				TravelMgr.Instance.data.advBuffs.Remove((AdvBuff)10016);
			}
		}
		if (num4 >= 100 && num4 < 200)
		{
			if (TravelMgr.Instance.data.advBuffs.Contains((AdvBuff)10001))
			{
				TravelMgr.Instance.data.advBuffs.Remove((AdvBuff)10001);
				TravelMgr.Instance.GetNormalBuff((AdvBuff)10001);
			}
			else
			{
				TravelMgr.Instance.GetNormalBuff((AdvBuff)10001);
				TravelMgr.Instance.data.advBuffs.Remove((AdvBuff)10001);
			}
		}
		if (num4 >= 200 && num4 < 400)
		{
			System.Collections.Generic.List<PlantType> list = ((System.Collections.Generic.IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Invalid comparison between Unknown and I4
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Invalid comparison between Unknown and I4
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Invalid comparison between Unknown and I4
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Invalid comparison between Unknown and I4
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Invalid comparison between Unknown and I4
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Invalid comparison between Unknown and I4
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 938 && (int)x != 246 && (int)x != 247 && (int)x != 257 && (int)x != 258 && (int)x != 259 && (int)x != 260;
			}).ToList();
			Vector2 val = new Vector2
			{
				x = Mouse.Instance.GetBoxXFromColumn(num),
				y = Mouse.Instance.GetBoxYFromRow(num2) + 1f
			};
			PlantType val2 = list[Random.Range(0, list.Count)];
			DroppedCard val3 = Lawnf.SetDroppedCard(val, val2, 0);
			((CardUI)val3).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
			{
				plant.Upgrade(1, true, false);
				plant.UpgradeEvent(1);
			})));
		}
		if (num4 >= 400 && num4 < 500)
		{
			System.Collections.Generic.List<PlantType> list2 = ((System.Collections.Generic.IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Invalid comparison between Unknown and I4
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Invalid comparison between Unknown and I4
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Invalid comparison between Unknown and I4
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Invalid comparison between Unknown and I4
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Invalid comparison between Unknown and I4
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Invalid comparison between Unknown and I4
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 938 && (int)x != 246 && (int)x != 247 && (int)x != 257 && (int)x != 258 && (int)x != 259 && (int)x != 260;
			}).ToList();
			Vector2 val4 = new Vector2
			{
				x = Mouse.Instance.GetBoxXFromColumn(num),
				y = Mouse.Instance.GetBoxYFromRow(num2) + 1f
			};
			PlantType val5 = list2[Random.Range(0, list2.Count)];
			DroppedCard val6 = Lawnf.SetDroppedCard(val4, val5, 0);
			((CardUI)val6).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
			{
				plant.Upgrade(2, true, false);
				plant.UpgradeEvent(2);
			})));
		}
		if (num4 >= 500 && num4 < 550)
		{
			System.Collections.Generic.List<PlantType> list3 = ((System.Collections.Generic.IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Invalid comparison between Unknown and I4
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Invalid comparison between Unknown and I4
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Invalid comparison between Unknown and I4
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Invalid comparison between Unknown and I4
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Invalid comparison between Unknown and I4
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Invalid comparison between Unknown and I4
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 938 && (int)x != 246 && (int)x != 247 && (int)x != 257 && (int)x != 258 && (int)x != 259 && (int)x != 260;
			}).ToList();
			Vector2 val7 = new Vector2
			{
				x = Mouse.Instance.GetBoxXFromColumn(num),
				y = Mouse.Instance.GetBoxYFromRow(num2) + 1f
			};
			PlantType val8 = list3[Random.Range(0, list3.Count)];
			DroppedCard val9 = Lawnf.SetDroppedCard(val7, val8, 0);
			((CardUI)val9).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
			{
				plant.Upgrade(3, true, false);
				plant.UpgradeEvent(3);
			})));
		}
		if (num4 >= 550 && num4 < 700)
		{
			System.Collections.Generic.List<PlantType> list4 = ((System.Collections.Generic.IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Invalid comparison between Unknown and I4
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Invalid comparison between Unknown and I4
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Invalid comparison between Unknown and I4
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Invalid comparison between Unknown and I4
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Invalid comparison between Unknown and I4
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Invalid comparison between Unknown and I4
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 938 && (int)x != 246 && (int)x != 247 && (int)x != 257 && (int)x != 258 && (int)x != 259 && (int)x != 260;
			}).ToList();
			Vector2 val10 = new Vector2
			{
				x = Mouse.Instance.GetBoxXFromColumn(num),
				y = Mouse.Instance.GetBoxYFromRow(num2) + 1f
			};
			PlantType val11 = list4[Random.Range(0, list4.Count)];
			DroppedCard val12 = Lawnf.SetDroppedCard(val10, val11, 0);
			((CardUI)val12).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant plant) =>
			{
				plant.GetShield(1000f);
			})));
		}
		if (num4 >= 700 && num4 < 800)
		{
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 1, 0, default(Vector3), true);
		}
		if (num4 >= 800 && num4 < 900)
		{
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
			CreateItem.Instance.SetCoin(num, num2, 36, 0, default(Vector3), true);
		}
		if (num4 >= 900 && num4 < 1000)
		{
			System.Collections.Generic.List<ZombieType> list5 = ((System.Collections.Generic.IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Invalid comparison between Unknown and I4
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Invalid comparison between Unknown and I4
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Invalid comparison between Unknown and I4
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Invalid comparison between Unknown and I4
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Invalid comparison between Unknown and I4
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Invalid comparison between Unknown and I4
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54 && (int)x != 247;
			}).ToList();
			ZombieType val13 = list5[Random.Range(0, list5.Count)];
			IZECard ize = Lawnf.CreateZombieCardCard(val13, new Vector2
			{
				x = Mouse.Instance.GetBoxXFromColumn(num),
				y = Mouse.Instance.GetBoxYFromRow(num2) + 1f
			});
			((CardUI)ize).theSeedCost = 0;
			ize.onSetZombie = ((System.Action<Zombie>)((System.Action<Zombie>)((Zombie zombie) =>
			{
				((CardUI)ize).Die();
			})));
		}
		InGameText.Instance.ShowText("Blast site (" + text + "," + text2 + ")\nC4 defused, reward gained", 2f, false, -400f);
	}
}
