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
using Il2CppCore;
using CustomizeLib.MelonLoader;
using Il2CppSystem;
using UnityEngine;

namespace WildWater;

public class WildWater : MonoBehaviour
{
	public static int PlantID = -2031;

	public static int aaa;

	public ObsidianWallNut plant => ((Component)this).gameObject.GetComponent<ObsidianWallNut>();

	private void Start()
	{
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.isEveStart)
		{
			int num = Random.Range(0, 1000);
			if (num == 11 || num == 33 || num == 55 || num == 77 || num == 99 || num == 111 || num == 133 || num == 155 || num == 177 || num == 199 || num == 211 || num == 233 || num == 255 || num == 277 || num == 299 || num == 311 || num == 333 || num == 355 || num == 377 || num == 399 || num == 411 || num == 433 || num == 455 || num == 477 || num == 499 || num == 511 || num == 533 || num == 555 || num == 577 || num == 599 || num == 611 || num == 633 || num == 655 || num == 677 || num == 699 || num == 711 || num == 733 || num == 755 || num == 777 || num == 799 || num == 811 || num == 833 || num == 855 || num == 877 || num == 899 || num == 911 || num == 933 || num == 955 || num == 977 || num == 999 || num == 22 || num == 44 || num == 66 || num == 88 || num == 0 || num == 122 || num == 144 || num == 166 || num == 188 || num == 100 || num == 222 || num == 244 || num == 266 || num == 288 || num == 200 || num == 322 || num == 344 || num == 366 || num == 388 || num == 300 || num == 422 || num == 444 || num == 466 || num == 488 || num == 400 || num == 522 || num == 544 || num == 566 || num == 588 || num == 500 || num == 622 || num == 644 || num == 666 || num == 688 || num == 600 || num == 722 || num == 744 || num == 766 || num == 788 || num == 700 || num == 822 || num == 844 || num == 866 || num == 888 || num == 800 || num == 922 || num == 944 || num == 966 || num == 988 || num == 900)
			{
				((Plant)plant).starUp = true;
				((Plant)plant).UpdateStarIcon();
			}
		}
	}

	public void Update()
	{
		try
		{
			if (((Object)((Object)(object)Board.Instance)) && Board.Instance.isEveStart)
			{
				Object.Destroy((Object)(object)this);
			}
		}
		catch (Exception)
		{
		}
	}

	public static int i()
	{
		int num = 0;
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff1))
		{
			return 4;
		}
		return 9;
	}

	public static void CleanAllZombies()
	{
		CleanZombiesFromBoard();
	}

	private static void CleanZombiesFromBoard()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie2(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void Buff()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie1(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void GetShield()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant1(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void Recover()
	{
		for (int num = Lawnf.GetAllPlants().Count - 1; num >= 0; num--)
		{
			ProcessPlant(Lawnf.GetAllPlants()[num]);
		}
	}

	private static void ProcessZombie1(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)6, 200, (PlantType)(-1), true);
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)6, 200, (PlantType)(-1), true);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void ProcessZombie2(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)6, 500, (PlantType)(-1), true);
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)6, 500, (PlantType)(-1), true);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void ProcessPlant(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			int num = plant.thePlantMaxHealth - plant.thePlantHealth;
			if (num > 0)
			{
				plant.Recover((float)num, (DamageType)0, true, false);
			}
			plant.UpdateText();
		}
	}

	private static void ProcessPlant1(Plant plant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)((Component)plant).gameObject)))
		{
			PlantType thePlantType = plant.thePlantType;
			plant.GetShield(1000f);
			plant.UpdateText();
		}
	}

	private static void doom()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		int num = Random.RandomRange(1, Board.Instance.columnNum - 1);
		int num2 = Random.RandomRange(1, Board.Instance.rowNum - 1);
		Board.Instance.boardAction.SetDoom(num, num2, true, default(Vector2), 383240, null, true, (PlantType)(-1), (ParticleType)25);
		Board.Instance.boardAction.SetPit(num - 1, num2 - 1);
		Board.Instance.boardAction.SetPit(num - 1, num2 + 1);
		Board.Instance.boardAction.SetPit(num + 1, num2 - 1);
		Board.Instance.boardAction.SetPit(num + 1, num2 + 1);
		Board.Instance.boardAction.SetPit(num, num2);
	}

	private static void Cold()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie000(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie000(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetCold(10f, 0, false);
			}
			else
			{
				zombie.SetCold(10f, 0, false);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Freeze()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie111(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie111(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetFreeze(5f, 0);
			}
			else
			{
				zombie.SetFreeze(5f, 0);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Jala()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie222(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie222(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetJalaed();
			}
			else
			{
				zombie.SetJalaed();
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Hypno()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie333(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie333(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetMindControl(0);
			}
			else
			{
				zombie.SetMindControl(0);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Poison()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie444(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie444(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetPoison(10f);
			}
			else
			{
				zombie.SetPoison(10f);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Portal()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie555(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie555(Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.SetPortaled(5f);
			}
			else
			{
				zombie.SetPortaled(5f);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	private static void Garlic()
	{
		Board instance = Board.Instance;
		if (((instance != null) ? instance.zombieArray : null) != null)
		{
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				ProcessZombie666(Board.Instance.zombieArray[num]);
			}
		}
	}

	private static void ProcessZombie666(Zombie zombie)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if ((Object)(object)zombie == (Object)null || !((Object)((Object)(object)((Component)zombie).gameObject)))
		{
			return;
		}
		try
		{
			int num = Random.Range(0, Board.Instance.rowNum);
			ZombieType theZombieType = zombie.theZombieType;
			if ((int)theZombieType != 44 && (int)theZombieType != 46)
			{
				zombie.ChangeRow(num, false);
			}
			else
			{
				zombie.ChangeRow(num, false);
			}
		}
		catch (Exception ex)
		{
			InGameText.Instance.ShowText("Error while handling zombie: " + ex.Message, 4f, false, -400f);
		}
	}

	public static void A(Plant plant)
	{
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			Buff();
		}
		if (aaa < i())
		{
			aaa++;
			int num = i() - aaa + 1;
			string text = aaa.ToString();
			string text2 = num.ToString();
			InGameText.Instance.ShowText("Collected " + text + " materials\nNeed to collect " + text2 + " more materials to finish the experiment", 3f, false, -400f);
			return;
		}
		aaa = 0;
		int num2 = Random.Range(0, 1000);
		if (num2 < 99)
		{
			CleanAllZombies();
			InGameText.Instance.ShowText("Experiment succeeded\nBreakthrough Potion: all zombies on the field take 500 true damage", 3f, false, -400f);
		}
		if (num2 >= 99 && num2 < 198)
		{
			GetShield();
			InGameText.Instance.ShowText("Experiment succeeded\nGuard Potion: all plants on the field gain 1000 shield", 3f, false, -400f);
		}
		if (num2 >= 198 && num2 < 297)
		{
			Recover();
			InGameText.Instance.ShowText("Experiment succeeded\nSaturation Potion: restore HP of all plants on the field to their max toughness", 3f, false, -400f);
		}
		if (num2 >= 297 && num2 < 396)
		{
			Cold();
			InGameText.Instance.ShowText("Experiment succeeded\nSlow Potion: slow all zombies on the field for 10 s", 3f, false, -400f);
		}
		if (num2 >= 396 && num2 < 495)
		{
			Freeze();
			InGameText.Instance.ShowText("Experiment succeeded\nFreeze Potion: freeze all zombies on the field for 5 s", 3f, false, -400f);
		}
		if (num2 >= 495 && num2 < 594)
		{
			Jala();
			InGameText.Instance.ShowText("Experiment succeeded\nFragility Potion: make all zombies on the field overheat", 3f, false, -400f);
		}
		if (num2 >= 594 && num2 < 693)
		{
			Hypno();
			InGameText.Instance.ShowText("Experiment succeeded\nHallucinogen Potion: charm all charmable zombies on the field", 3f, false, -400f);
		}
		if (num2 >= 693 && num2 < 792)
		{
			Poison();
			InGameText.Instance.ShowText("Experiment succeeded\nToxin Potion: poison all zombies on the field for 10 s", 3f, false, -400f);
		}
		if (num2 >= 792 && num2 < 891)
		{
			Portal();
			InGameText.Instance.ShowText("Experiment succeeded\nRestraint Potion: all non-leader zombies on the field stop acting for 5 s", 3f, false, -400f);
		}
		if (num2 >= 891 && num2 < 990)
		{
			Garlic();
			InGameText.Instance.ShowText("Experiment succeeded\nNausea Potion: all zombies on the field change lanes", 3f, false, -400f);
		}
		if (num2 >= 990)
		{
			doom();
			InGameText.Instance.ShowText("Experiment failed\nCauses a huge explosion; leaked materials destroy part of the ground", 3f, false, -400f);
		}
	}

	public static void B()
	{
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			Buff();
		}
		if (aaa < i())
		{
			aaa++;
			int num = i() - aaa + 1;
			string text = aaa.ToString();
			string text2 = num.ToString();
			InGameText.Instance.ShowText("Collected " + text + " materials\nNeed to collect " + text2 + " more materials to finish the experiment", 3f, false, -400f);
			return;
		}
		aaa = 0;
		int num2 = Random.Range(0, 1000);
		if (num2 < 99)
		{
			CleanAllZombies();
			InGameText.Instance.ShowText("Experiment succeeded\nBreakthrough Potion: all zombies on the field take 500 true damage", 3f, false, -400f);
		}
		if (num2 >= 99 && num2 < 198)
		{
			GetShield();
			InGameText.Instance.ShowText("Experiment succeeded\nGuard Potion: all plants on the field gain 1000 shield", 3f, false, -400f);
		}
		if (num2 >= 198 && num2 < 297)
		{
			Recover();
			InGameText.Instance.ShowText("Experiment succeeded\nSaturation Potion: restore HP of all plants on the field to their max toughness", 3f, false, -400f);
		}
		if (num2 >= 297 && num2 < 396)
		{
			Cold();
			InGameText.Instance.ShowText("Experiment succeeded\nSlow Potion: slow all zombies on the field for 10 s", 3f, false, -400f);
		}
		if (num2 >= 396 && num2 < 495)
		{
			Freeze();
			InGameText.Instance.ShowText("Experiment succeeded\nFreeze Potion: freeze all zombies on the field for 5 s", 3f, false, -400f);
		}
		if (num2 >= 495 && num2 < 594)
		{
			Jala();
			InGameText.Instance.ShowText("Experiment succeeded\nFragility Potion: make all zombies on the field overheat", 3f, false, -400f);
		}
		if (num2 >= 594 && num2 < 693)
		{
			Hypno();
			InGameText.Instance.ShowText("Experiment succeeded\nHallucinogen Potion: charm all charmable zombies on the field", 3f, false, -400f);
		}
		if (num2 >= 693 && num2 < 792)
		{
			Poison();
			InGameText.Instance.ShowText("Experiment succeeded\nToxin Potion: poison all zombies on the field for 10 s", 3f, false, -400f);
		}
		if (num2 >= 792 && num2 < 891)
		{
			Portal();
			InGameText.Instance.ShowText("Experiment succeeded\nRestraint Potion: all non-leader zombies on the field stop acting for 5 s", 3f, false, -400f);
		}
		if (num2 >= 891 && num2 < 990)
		{
			Garlic();
			InGameText.Instance.ShowText("Experiment succeeded\nNausea Potion: all zombies on the field change lanes", 3f, false, -400f);
		}
		if (num2 >= 990)
		{
			doom();
			InGameText.Instance.ShowText("Experiment failed\nCauses a huge explosion; leaked materials destroy part of the ground", 3f, false, -400f);
		}
	}
}
