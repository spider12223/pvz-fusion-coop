using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

[BepInPlugin("inf75.ultimatecannonstar", "UltimateCannonStar", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5160;

	public const int BulletId = 51601;

	public const int RecipeSuperStar = 1104;

	public const int RecipeBucketStar = 1096;

	public const int MaxHealth = 4000;

	public const int BulletDamage = 54;

	public const int BulletsPerAttack = 5;

	public const float BaseAttackInterval = 1.5f;

	public const float RageAttackInterval = 0.5f;

	public const float MeteorProcChance = 0.02f;

	public const int MeteorProcCount = 3;

	public const int MeteorDamage = 2000;

	public const int RageBulletThreshold = 300;

	public const int DeathMoneyCost = 591601;

	public const int DeathSunCost = 53;

	public const float Buff2MeteorInterval = 3f;

	public const string MeteorObjectName = "UltimateCannonStarMeteorite";

	public static GameObject MeteorPrefab;

	public static int BuffBossId = -1;

	public static int BuffEzBlessingId = -1;

	public static float Buff2MeteorCooldown;

	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateCannonStarComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<CannonStarBulletDriver>();
		ClassInjector.RegisterTypeInIl2Cpp<CannonStarMeteorBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatecannonstar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateCannonStar] 无法加载内嵌 AssetBundle：ultimatecannonstar");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateCannonStarPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateCannonStarPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_ultimatecannonStar");
		MeteorPrefab = assetBundle.GetAsset<GameObject>("BigStar_ultimatecannonstar");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateCannonStar] 缺少 UltimateCannonStarPrefab / UltimateCannonStarPreview");
			return;
		}
		if (asset3 == null)
		{
			Log.LogError("[UltimateCannonStar] 缺少 Bullet_ultimatecannonStar");
			return;
		}
		if (MeteorPrefab == null)
		{
			Log.LogWarning("[UltimateCannonStar] 缺少 BigStar_ultimatecannonstar，坠星相关功能将不可用");
		}
		CustomCore.RegisterCustomPlant<UltimateStar, UltimateCannonStarComponent>(5160, asset, asset2, new List<(int, int)>
		{
			(1104, 1096),
			(1096, 1104)
		}, 1.5f, 0f, 54, 4000, 20f, 700);
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5160))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5160);
			}
		}
		catch
		{
		}
		CustomCore.RegisterCustomBullet<Bullet_ultimateStar>((BulletType)51601, asset3);
		RegisterBuffs();
		RegisterAlmanac();
		Log.LogInfo("[UltimateCannonStar] 究极星星炮杨桃加载完成");
	}

	private static void RegisterBuffs()
	{
		BuffBossId = BuffCompat.RegisterCustomBuff("Ugh, this obnoxious boss: +20% damage to all Ultimate zombies, +150% damage to Leader zombies", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5160, Board.Instance) > 0, 0, (PlantType)5160, 1, BuffBgType.Day, (ZombieType)(-1), 421160, (PlantType)(-1), addProbability: false);
		BuffEzBlessingId = BuffCompat.RegisterCustomBuff("ez's Blessing: drops 1 falling star every 3 s; each Ultimate Star Cannon Lime on the field adds 1 more falling star", (BuffType)1, () => true, 0, (PlantType)5160, 1, BuffBgType.Day, (ZombieType)(-1), 421161, (PlantType)(-1), addProbability: false);
	}

	private static void RegisterAlmanac()
	{
		CustomCore.AddPlantAlmanacStrings(5160, "Ultimate Star Cannon Lime", "\r\n<color=#3D1400>Author:</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\r\n<color=#3D1400>Fusion recipe:</color><color=red>Super Starfruit + Buckethead Starfruit</color>\r\n<color=#3D1400>Toughness:</color><color=red>4000</color>\r\n<color=#3D1400>Damage:</color><color=red>54×5 / 1.5 s</color>\r\n<color=#3D1400>Traits:</color>\r\n<color=red>① Falling-star bullets spin continuously; hits don't disappear, pierce and damage zombies along the path; can hit air</color>\r\n<color=red>② Each bullet has a 2% chance to summon 3 falling stars, each dealing 2000 damage to a random zombie</color>\r\n<color=red>③ After 300 shots, shows \"Is 300 enough?\"; attack interval becomes 0.5 s, and every attack always summons 1 falling star (does not stack)</color>\r\n<color=red>④ On death, costs 591601 money and 53 sun, shows \"Oops, I don't have any slime ang!\", and deals 10% damage to all secondary armor on the field; instantly kills the mounts of zombies that have one</color>\r\n<color=#3D1400>Buffs:</color>\r\n<color=red>① This obnoxious boss: +20% damage to Ultimate zombies, +150% damage to Leader zombies</color>\r\n<color=red>② ez's Blessing: drops 1 falling star every 3 s; each extra copy of this plant on the field adds +1 falling star</color>");
	}
}
