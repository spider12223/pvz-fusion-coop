using Lawnf = Il2Cpp.Lawnf;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace Changes;

public class Changes : MonoBehaviour
{
	public static int PlantID = -2004;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart)
		{
			InGameUI.Instance.MoneyBank.SetActive(true);
		}
	}

	public static void Changecard()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<PlantType> list = ((IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			return (int)x != -1;
		}).ToList();
		for (int num = 0; num < ((Il2CppArrayBase<CardUI>)(object)InGameUI.Instance.CardSlotManager._cardOnBank).Count; num++)
		{
			try
			{
				int num2 = Random.Range(15, 61);
				int index = Random.RandomRangeInt(0, list.Count);
				CardUI val = ((Il2CppArrayBase<CardUI>)(object)InGameUI.Instance.CardSlotManager._cardOnBank)[num];
				val.thePlantType = list[index];
				val.fullCD = num2;
				val.CD = val.fullCD;
				val.CDUpdate();
				val.ChangeCardSprite();
			}
			catch
			{
			}
		}
	}

	public static void CleanAllZombies()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie2(Board.Instance.zombieArray[num]);
			}
			for (int num2 = Board.Instance.zombieArray.Count - 1; num2 >= 0; num2--)
			{
				ProcessZombie2(Board.Instance.zombieArray[num2]);
			}
			for (int num3 = Board.Instance.zombieArray.Count - 1; num3 >= 0; num3--)
			{
				ProcessZombie2(Board.Instance.zombieArray[num3]);
			}
			for (int num4 = Board.Instance.zombieArray.Count - 1; num4 >= 0; num4--)
			{
				ProcessZombie2(Board.Instance.zombieArray[num4]);
			}
		}
	}

	private static void HealZombies()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie3(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void CleanZombiesFromBoard()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie3(Zombie zombie)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		List<ZombieType> list = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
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
			return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54;
		}).ToList();
		ZombieType val = list[Random.Range(0, list.Count)];
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				if ((int)theZombieType == 105 || (int)theZombieType == 110 || (int)theZombieType == 215 || (int)theZombieType == 121 || (int)theZombieType == 23 || (int)theZombieType == 22 || (int)theZombieType == 21)
				{
					zombie.theFirstArmorHealth = Random.Range(1, 50000);
					zombie.theFirstArmorMaxHealth = zombie.theFirstArmorHealth;
					zombie.UpdateHealthText();
					return;
				}
				zombie.theHealth = Random.Range(1, 50000);
				zombie.theMaxHealth = zombie.theHealth;
				zombie.theFirstArmorHealth = 500;
				zombie.theFirstArmorMaxHealth = zombie.theFirstArmorHealth;
				zombie.theSecondArmorHealth = 500;
				zombie.theSecondArmorMaxHealth = zombie.theSecondArmorHealth;
				zombie.UpdateHealthText();
			}
			else
			{
				long num = zombie.theMaxHealth - zombie.theHealth;
				zombie.theMaxHealth = Random.Range(5000000, 25000000);
				if (num >= zombie.theMaxHealth)
				{
					zombie.theHealth = 1000000L;
				}
				else
				{
					zombie.theHealth = zombie.theMaxHealth - num;
				}
				zombie.UpdateHealthText();
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void ProcessZombie2(Zombie zombie)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		List<ZombieType> list = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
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
			return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54;
		}).ToList();
		ZombieType val = list[Random.Range(0, list.Count)];
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				if ((int)theZombieType == 243)
				{
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.Die(0);
					return;
				}
				zombie.Die(1);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
				zombie.BodyTakeDamage(999999999);
				zombie.theHealth = 0L;
				zombie.Die(0);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
				zombie.BodyTakeDamage(999999999);
				zombie.theHealth = 0L;
				zombie.Die(0);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
				zombie.BodyTakeDamage(999999999);
				zombie.theHealth = 0L;
				zombie.Die(0);
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
				zombie.BodyTakeDamage(999999999);
				zombie.theHealth = 0L;
				zombie.Die(0);
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
				zombie.BodyTakeDamage(999999999);
				zombie.theHealth = 0L;
				zombie.Die(0);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void ProcessZombie(Zombie zombie)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		List<ZombieType> list = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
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
			return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54 && (int)x != 243;
		}).ToList();
		ZombieType val = list[Random.Range(0, list.Count)];
		List<ZombieType> list2 = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Invalid comparison between Unknown and I4
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Invalid comparison between Unknown and I4
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and I4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Invalid comparison between Unknown and I4
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Invalid comparison between Unknown and I4
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Invalid comparison between Unknown and I4
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Invalid comparison between Unknown and I4
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Invalid comparison between Unknown and I4
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Invalid comparison between Unknown and I4
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Invalid comparison between Unknown and I4
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Invalid comparison between Unknown and I4
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Invalid comparison between Unknown and I4
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Invalid comparison between Unknown and I4
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Invalid comparison between Unknown and I4
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Invalid comparison between Unknown and I4
			return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54 && (int)x != 212 && (int)x != 243 && (int)x != 218 && (int)x != 220 && (int)x != 241 && (int)x != 229 && (int)x != 234 && (int)x != 224 && (int)x != 222 && (int)x != 221 && (int)x != 219 && (int)x != 223 && (int)x != 228 && (int)x != 244 && (int)x != 240;
		}).ToList();
		ZombieType val2 = list[Random.Range(0, list2.Count)];
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				if ((int)theZombieType == 243)
				{
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.Die(0);
					CreateZombie.Instance.SetZombie(zombie.theZombieRow, val2, zombie.ColliderPosition.x, false);
					return;
				}
				int num = Random.Range(0, 100);
				if (num < 35)
				{
					zombie.Die(1);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					CreateZombie.Instance.SetZombie(zombie.theZombieRow, val2, zombie.ColliderPosition.x, false);
				}
				else
				{
					zombie.Die(1);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					PlantExtensions.TakeDamage(zombie, (DmgType)0, 999999999, (PlantType)(-1), true);
					zombie.BodyTakeDamage(999999999);
					zombie.theHealth = 0L;
					zombie.Die(0);
					CreateZombie.Instance.SetZombie(zombie.theZombieRow, val, zombie.ColliderPosition.x, false);
				}
			}
			else if (zombie.theMaxHealth <= 5000000)
			{
				long num2 = zombie.theMaxHealth - zombie.theHealth;
				zombie.theMaxHealth = 5000000L;
				if (num2 >= zombie.theMaxHealth)
				{
					zombie.theHealth = 1000000L;
				}
				else
				{
					zombie.theHealth = zombie.theMaxHealth - num2;
				}
				zombie.UpdateHealthText();
			}
			else
			{
				if (zombie.theHealth >= 5000000)
				{
					zombie.theHealth = 5000000L;
				}
				else
				{
					zombie.theHealth = zombie.theHealth;
				}
				zombie.UpdateHealthText();
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void CleanPlantFromBoard()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void Upgradeplant3()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant4(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void Upgradeplants()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant5(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void ResetPlant()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant6(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void WeakPlant()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant7(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void KillPlant()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant8(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void GetShield()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant2(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void Upgrade()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant3(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void ProcessPlant(Plant plant)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		List<PlantType> list = ((IEnumerable<PlantType>)GameAPP.resourcesManager.allPlants.ToArray()).ToList().Where((PlantType x) =>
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
		PlantType val = list[Random.Range(0, list.Count)];
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			if ((int)plant.thePlantType == -2018 || (int)plant.thePlantType == -2019 || (int)plant.thePlantType == -2020 || (int)plant.thePlantType == 945)
			{
				Object.Destroy((Object)(object)((Component)plant).gameObject);
			}
			plant.Die((Plant.DieReason)0);
			Object.Destroy((Object)(object)((Component)plant).gameObject);
			CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, val, (Plant)null, default(Vector2), true, true, (Plant)null);
		}
	}

	private static void ProcessPlant4(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.Upgrade(3, true, false);
			plant.UpgradeEvent(3);
			if (plant.starUp)
			{
				plant.UpdateStarIcon();
			}
		}
	}

	private static void ProcessPlant5(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.starUp = true;
			plant.UpdateStarIcon();
		}
	}

	private static void ProcessPlant6(Plant plant)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			if ((int)plant.thePlantType == -2018 || (int)plant.thePlantType == -2019 || (int)plant.thePlantType == -2020 || (int)plant.thePlantType == 945 || (int)plant.thePlantType == 1351 || (int)plant.thePlantType == 977 || (int)plant.thePlantType == 905)
			{
				Object.Destroy((Object)(object)((Component)plant).gameObject);
			}
			else
			{
				plant.Die((Plant.DieReason)0);
				Object.Destroy((Object)(object)((Component)plant).gameObject);
			}
			CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, thePlantType, (Plant)null, default(Vector2), true, true, (Plant)null);
		}
	}

	private static void ProcessPlant7(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.attackDamage /= 10;
			PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
			plant.thePlantMaxHealth /= 5;
			plant.thePlantHealth = plant.thePlantMaxHealth;
			plant.SetColor(Color.cyan);
			plant.UpdateText();
		}
	}

	private static void ProcessPlant8(Plant plant)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == (Object)null || !((Object)((Object)(object)((Component)plant).gameObject)))
		{
			return;
		}
		if ((int)plant.thePlantType == -2018 || (int)plant.thePlantType == -2019 || (int)plant.thePlantType == -2020 || (int)plant.thePlantType == 945 || (int)plant.thePlantType == 1351 || (int)plant.thePlantType == 977 || (int)plant.thePlantType == 905)
		{
			int num = Random.Range(0, 4);
			if (num == 2)
			{
				Object.Destroy((Object)(object)((Component)plant).gameObject);
			}
			return;
		}
		int num2 = Random.Range(0, 4);
		if (num2 == 2)
		{
			plant.Die((Plant.DieReason)0);
			Object.Destroy((Object)(object)((Component)plant).gameObject);
		}
	}

	private static void ProcessPlant2(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.GetShield(2000f);
		}
	}

	private static void ProcessPlant3(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.attackDamage *= 5;
			PlantExtensions.TakeDamage(plant, plant.attackDamage, 0);
			plant.thePlantMaxHealth *= 3;
			plant.thePlantHealth = plant.thePlantMaxHealth;
			plant.SetColor(Color.magenta);
			plant.UpdateText();
		}
	}

	private void Update()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == (Object)null)
		{
			return;
		}
		if (((Object)((Object)(object)Board.Instance)) && Board.Instance.boardTag.isIZ)
		{
			((Plant)plant).Die((Plant.DieReason)0);
			int num = Random.Range(0, 1000);
			if (num < 20)
			{
				InGameText.Instance.ShowText("Plants on the field gain 2000 shield", 4f, false, -400f);
				GetShield();
			}
			if (num >= 20 && num < 40)
			{
				InGameText.Instance.ShowText("All plants on the field enraged\n(HP x3, ATK x5)", 4f, false, -400f);
				Upgrade();
			}
			if (num >= 40 && num < 50)
			{
				InGameText.Instance.ShowText("All plants on the field reach level 3", 4f, false, -400f);
				Upgradeplant3();
			}
			if (num >= 50 && num < 60)
			{
				InGameText.Instance.ShowText("All plants on the field become Starlight", 4f, false, -400f);
				Upgradeplants();
			}
			if (num >= 60 && num < 100)
			{
				InGameText.Instance.ShowText("All plants on the field reset", 4f, false, -400f);
				ResetPlant();
			}
			if (num >= 100 && num < 120)
			{
				InGameText.Instance.ShowText("All plants on the field weakened\n(HP /5, ATK /10)", 4f, false, -400f);
				WeakPlant();
			}
			if (num >= 120 && num < 130)
			{
				InGameText.Instance.ShowText("Each plant on the field has a 1/4 chance to be removed", 4f, false, -400f);
				KillPlant();
			}
			if (num >= 130 && num < 230)
			{
				InGameText.Instance.ShowText("Randomly transform zombies on the field\n(Zomboss unaffected; zombies with max HP under 5M become 5M; max HP above 5M sets HP to 5M; HP under 5M unchanged)", 4f, false, -400f);
				CleanZombiesFromBoard();
			}
			if (num >= 230 && num < 300)
			{
				InGameText.Instance.ShowText("Randomly change zombie HP on the field", 4f, false, -400f);
				HealZombies();
			}
			if (num >= 300 && num < 900)
			{
				InGameText.Instance.ShowText("Nothing happens", 4f, false, -400f);
			}
			if (num >= 900 && num < 949)
			{
				InGameText.Instance.ShowText("Random sun amount", 4f, false, -400f);
				Board.Instance.SetSun(Random.Range(0, 1501));
			}
			if (num >= 949 && num < 950)
			{
				InGameText.Instance.ShowText("Slay zombies on the field", 4f, false, -400f);
				CleanAllZombies();
			}
			if (num >= 950 && num < 999)
			{
				InGameText.Instance.ShowText("Random money amount", 4f, false, -400f);
				Board.Instance.theMoney = Random.Range(0, 20001);
			}
			if (num >= 999)
			{
				InGameText.Instance.ShowText("You caught Dr. Zomboss's attention", 4f, false, -400f);
				Zombie component = ((Component)CreateZombie.Instance.SetZombie(3, (ZombieType)46, 9f, false)).GetComponent<Zombie>();
				component.theMaxHealth = 4500000L;
				component.theHealth = 4500000L;
				component.UpdateHealthText();
			}
		}
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.isEveStart && !Board.Instance.boardTag.isIZ)
		{
			((Plant)plant).Die((Plant.DieReason)0);
			int num2 = Random.Range(0, 1000);
			if (num2 < 20)
			{
				InGameText.Instance.ShowText("Plants on the field gain 2000 shield", 4f, false, -400f);
				GetShield();
			}
			if (num2 >= 20 && num2 < 40)
			{
				InGameText.Instance.ShowText("All plants on the field enraged\n(HP x3, ATK x5)", 4f, false, -400f);
				Upgrade();
			}
			if (num2 >= 40 && num2 < 50)
			{
				InGameText.Instance.ShowText("All plants on the field reach level 3", 4f, false, -400f);
				Upgradeplant3();
			}
			if (num2 >= 50 && num2 < 60)
			{
				InGameText.Instance.ShowText("All plants on the field become Starlight", 4f, false, -400f);
				Upgradeplants();
			}
			if (num2 >= 60 && num2 < 100)
			{
				InGameText.Instance.ShowText("All plants on the field reset", 4f, false, -400f);
				ResetPlant();
			}
			if (num2 >= 100 && num2 < 120)
			{
				InGameText.Instance.ShowText("All plants on the field weakened\n(HP /5, ATK /10)", 4f, false, -400f);
				WeakPlant();
			}
			if (num2 >= 120 && num2 < 130)
			{
				InGameText.Instance.ShowText("Each plant on the field has a 1/4 chance to be removed", 4f, false, -400f);
				KillPlant();
			}
			if (num2 >= 130 && num2 < 230)
			{
				InGameText.Instance.ShowText("Randomly transform zombies on the field\n(Zomboss unaffected; zombies with max HP under 5M become 5M; max HP above 5M sets HP to 5M; HP under 5M unchanged)", 4f, false, -400f);
				CleanZombiesFromBoard();
			}
			if (num2 >= 230 && num2 < 300)
			{
				InGameText.Instance.ShowText("Randomly change zombie HP on the field", 4f, false, -400f);
				HealZombies();
			}
			if (num2 >= 300 && num2 < 900)
			{
				InGameText.Instance.ShowText("Nothing happens", 4f, false, -400f);
			}
			if (num2 >= 900 && num2 < 949)
			{
				InGameText.Instance.ShowText("Random sun amount", 4f, false, -400f);
				Board.Instance.SetSun(Random.Range(0, 1501));
			}
			if (num2 >= 949 && num2 < 950)
			{
				InGameText.Instance.ShowText("Slay zombies on the field", 4f, false, -400f);
				CleanAllZombies();
			}
			if (num2 >= 950 && num2 < 999)
			{
				InGameText.Instance.ShowText("Random money amount", 4f, false, -400f);
				Board.Instance.theMoney = Random.Range(0, 20001);
			}
			if (num2 >= 999)
			{
				InGameText.Instance.ShowText("You caught Dr. Zomboss's attention", 4f, false, -400f);
				Zombie component2 = ((Component)CreateZombie.Instance.SetZombie(3, (ZombieType)46, 9f, false)).GetComponent<Zombie>();
				component2.theMaxHealth = 4500000L;
				component2.theHealth = 4500000L;
				component2.UpdateHealthText();
			}
		}
	}

	public void a()
	{
	}
}
