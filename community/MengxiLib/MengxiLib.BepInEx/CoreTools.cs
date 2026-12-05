using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public static class CoreTools
{
	public static System.Collections.Generic.Dictionary<string, AdvBuff> AdvBuffPair = new System.Collections.Generic.Dictionary<string, AdvBuff>();

	public static System.Collections.Generic.Dictionary<string, UltiBuff> UltiBuffPair = new System.Collections.Generic.Dictionary<string, UltiBuff>();

	public static System.Collections.Generic.Dictionary<string, TravelDebuff> DebuffBuffPair = new System.Collections.Generic.Dictionary<string, TravelDebuff>();

	public static float ColumnX
	{
		get
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null && !((UnityEngine.Object)(object)Mouse.Instance).IsDestroyed())
			{
				return Mouse.Instance.GetBoxXFromColumn(1) - Mouse.Instance.GetBoxXFromColumn(0);
			}
			return 1.35f;
		}
	}

	public static float RowY
	{
		get
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null && !((UnityEngine.Object)(object)Mouse.Instance).IsDestroyed())
			{
				return Mouse.Instance.GetBoxYFromRow(1) - Mouse.Instance.GetBoxYFromRow(0);
			}
			return 1.67f;
		}
	}

	public static void InitBuffDic()
	{
		TravelDictionary.advancedBuffsText = new Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string>();
		TravelDictionary.AdvBuffPlantPairs = new Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, PlantType>();
		TravelDictionary.allStrongUltimtePlant = new Il2CppSystem.Collections.Generic.List<PlantType>();
		TravelDictionary.CurseBuffs = new Il2CppSystem.Collections.Generic.HashSet<AdvBuff>();
		TravelDictionary.debuffData = new Il2CppSystem.Collections.Generic.Dictionary<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>>();
		TravelDictionary.PlantInfo = new Il2CppSystem.Collections.Generic.Dictionary<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>();
		TravelDictionary.RandomBuffs = new Il2CppSystem.Collections.Generic.HashSet<AdvBuff>();
		TravelDictionary.ultimateBuffsText = new Il2CppSystem.Collections.Generic.Dictionary<UltiBuff, string>();
		TravelDictionary.unlocksText = new Il2CppSystem.Collections.Generic.Dictionary<TravelUnlocks, string>();
	}

	public static IEnumerator Init()
	{
		while (TravelDictionary.advancedBuffsText.Count < System.Enum.GetValues<AdvBuff>().Length)
		{
			yield return new WaitForSeconds(1f);
		}
		string value;
		foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, string> item2 in TravelDictionary.advancedBuffsText)
		{
			item2.Deconstruct(out var key, out value);
			AdvBuff value2 = key;
			string text = value;
			int num = text.IndexOf('：');
			if (num == -1)
			{
				num = text.IndexOf(":");
			}
			if (num != -1 && !AdvBuffPair.ContainsKey(text.Substring(0, num)))
			{
				AdvBuffPair.Add(text.Substring(0, num), value2);
			}
		}
		while (TravelDictionary.ultimateBuffsText.Count < System.Enum.GetValues<UltiBuff>().Length)
		{
			yield return new WaitForSeconds(1f);
		}
		foreach (Il2CppSystem.Collections.Generic.KeyValuePair<UltiBuff, string> item3 in TravelDictionary.ultimateBuffsText)
		{
			item3.Deconstruct(out var key2, out value);
			UltiBuff value3 = key2;
			string text2 = value;
			int num2 = text2.IndexOf('：');
			if (num2 == -1)
			{
				num2 = text2.IndexOf(":");
			}
			if (num2 != -1 && !UltiBuffPair.ContainsKey(text2.Substring(0, num2)))
			{
				UltiBuffPair.Add(text2.Substring(0, num2), value3);
			}
		}
		while (TravelDictionary.ultimateBuffsText.Count < System.Enum.GetValues<TravelDebuff>().Length)
		{
			yield return new WaitForSeconds(1f);
		}
		foreach (var (value4, valueTuple2) in TravelDictionary.debuffData)
		{
			string item = valueTuple2.Item1;
			int num3 = item.IndexOf('：');
			if (num3 == -1)
			{
				num3 = item.IndexOf(":");
			}
			if (num3 != -1 && !DebuffBuffPair.ContainsKey(item.Substring(0, num3)))
			{
				DebuffBuffPair.Add(item.Substring(0, num3), value4);
			}
		}
	}

	public static AdvBuff GetAdvBuffByString(string name)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (AdvBuffPair.ContainsKey(name))
		{
			return AdvBuffPair[name];
		}
		return (AdvBuff)(-1);
	}

	public static UltiBuff GetUltiBuffByString(string name)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (UltiBuffPair.ContainsKey(name))
		{
			return UltiBuffPair[name];
		}
		return (UltiBuff)(-1);
	}

	public static TravelDebuff GetTravelDebuffByString(string name)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (DebuffBuffPair.ContainsKey(name))
		{
			return DebuffBuffPair[name];
		}
		return (TravelDebuff)(-1);
	}

	public static TravelUnlocks GetTravelUnlocksByString(string name)
	{
		int num = -1;
		switch (name)
		{
		case "UltimateChomper":
			num = 0;
			break;
		case "UltimateGatling":
			num = 1;
			break;
		case "UltimateFume":
			num = 2;
			break;
		case "UltimateTorch":
			num = 3;
			break;
		case "UltimateStar":
			num = 4;
			break;
		case "UltimateGloom":
			num = 5;
			break;
		case "UltimateMelon":
			num = 6;
			break;
		case "UltimateCannon":
			num = 7;
			break;
		case "UltimateTallNut":
			num = 8;
			break;
		case "UltimateHypno":
			num = 9;
			break;
		case "UltimateBigGatling":
			num = 10;
			break;
		case "UltimateCabbage":
			num = 11;
			break;
		case "UltimatePumpkin":
			num = 12;
			break;
		case "UltimateSpring":
			num = 13;
			break;
		case "UltimateKelp":
			num = 14;
			break;
		case "UltimateCorn":
			num = 15;
			break;
		case "UltimateSpruce":
			num = 16;
			break;
		case "UltimateBigChomper":
			num = 17;
			break;
		case "UltimateExplodeCannon":
			num = 18;
			break;
		case "UltimateSunflower":
			num = 19;
			break;
		case "UltimateWinterMelon":
			num = 20;
			break;
		case "UltimateCattail":
			num = 21;
			break;
		case "UltimateSeaShroom":
			num = 22;
			break;
		case "UltimateJalapeno":
			num = 23;
			break;
		}
		return (TravelUnlocks)num;
	}

	public static bool TravelAdvanced(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Lawnf.TravelAdvanced(GetAdvBuffByString(name));
	}

	public static bool TravelUltimate(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Lawnf.TravelUltimate(GetUltiBuffByString(name));
	}

	public static int TravelUltimateLevel(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Lawnf.TravelUltimateLevel(GetUltiBuffByString(name));
	}

	public static bool TravelDebuff(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Lawnf.TravelDebuff(GetTravelDebuffByString(name));
	}

	public static GameObject CreateCherryExplodeCustom(Vector2 v, int theRow, CherryBombType bombType = (CherryBombType)0, int damage = 1800, PlantType fromType = (PlantType)(-1), Il2CppSystem.Action<Zombie> action = null, bool immediately = true, bool shake = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		GameObject result = ParticleBridge.Spawn((ParticleType)(int)(CustomCore.CustomCherryStartID + bombType), (Vector3)v, 11, true);
		if (shake)
		{
			ScreenShake.TriggerShake(0.15f);
		}
		GameAPP.PlaySound(40, 0.5f, 1f);
		BombCherry val = new BombCherry();
		val.board = Board.Instance;
		val.damageToZombie = damage;
		val.bombRow = theRow;
		val.bombType = bombType;
		val.zombieAction = action;
		val.bombPosition = v;
		val.fromType = fromType;
		val.targetPlant = null;
		if (immediately)
		{
			val.Explode(CustomDamageMaker.DamageMaker);
		}
		return result;
	}

	public static (BombCherry, GameObject) CreateCherryExplode(Vector2 v, int theRow, CherryBombType bombType = (CherryBombType)0, int damage = 1800, PlantType fromType = (PlantType)(-1), Il2CppSystem.Action<Zombie> action = null, bool immediately = true, bool shake = true, int soundID = 40, float volume = 0.5f, float pitch = 1f)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Board.Instance == null || ((UnityEngine.Object)(object)Board.Instance).IsDestroyed())
		{
			return (null, null);
		}
		GameObject gameObject = null;
		if (CustomCore.CustomCherrys.ContainsKey(bombType))
		{
			gameObject = ParticleBridge.Spawn((ParticleType)(int)(CustomCore.CustomCherryStartID + bombType), (Vector3)v, 11, true);
			GameAPP.PlaySound(soundID, volume, pitch);
		}
		else
		{
			if ((int)bombType == 1)
			{
				gameObject = ParticleBridge.SpawnLegacy(3, (Vector3)v, 11, true).gameObject;
			}
			else if ((int)bombType == 2 || (int)bombType == 5)
			{
				gameObject = ParticleBridge.SpawnLegacy(14, (Vector3)v, 11, true).gameObject;
			}
			else
			{
				gameObject = (((int)bombType != 3) ? ParticleBridge.SpawnLegacy(2, (Vector3)v, 11, true).gameObject : ParticleBridge.SpawnLegacy(100, (Vector3)v, 11, true).gameObject);
			}
			GameAPP.PlaySound(soundID, volume, pitch);
		}
		if (shake)
		{
			ScreenShake.TriggerShake(0.15f);
		}
		BombCherry val = new BombCherry();
		val.board = Board.Instance;
		val.damageToZombie = damage;
		val.bombRow = theRow;
		val.bombType = bombType;
		val.zombieAction = action;
		val.bombPosition = v;
		val.fromType = fromType;
		val.targetPlant = null;
		if (immediately)
		{
			val.Explode(CustomDamageMaker.DamageMaker);
		}
		return (val, gameObject);
	}

	public static bool IsObjExist(this Component component)
	{
		if (!(component == null) && !component.IsDestroyed() && !(component.gameObject == null))
		{
			return !component.gameObject.IsDestroyed();
		}
		return false;
	}

	public static bool IsObjExist(this GameObject gameObject)
	{
		if (!(gameObject == null))
		{
			return !gameObject.IsDestroyed();
		}
		return false;
	}

	public static int GetStarProbability()
	{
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
		return num;
	}

	public static string FormatAlmanac(string input)
	{
		return StringFormatter.Format(input);
	}

	public static Il2CppSystem.Collections.Generic.List<Zombie> GetAllZombies(bool mindControl)
	{
		if (mindControl)
		{
			Board instance = Board.Instance;
			if (instance == null)
			{
				return null;
			}
			return instance.zombieArray;
		}
		return Lawnf.GetAllZombies(false);
	}
}
