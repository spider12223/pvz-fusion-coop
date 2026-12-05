using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIronGargantuarMod;

[BepInPlugin("com.mod.UltimateIronGargantuar", "UltimateIronGargantuar", "1.0.0")]
public class Plugin : BasePlugin
{
	public new static ManualLogSource Log;

	public HarmonyLib.Harmony _harmony;

	public static ZombieType theNewZombieType_a;

	public static ZombieType theNewZombieType_b;

	public static GameObject prefab_a;

	public static GameObject prefab_b;

	public static Sprite sprite_a;

	public static Sprite sprite_b;

	public static GameObject flag1Prefab;

	public static GameObject flag2Prefab;

	public static GameObject lightningPrefab;

	public static GameObject laserFirePrefab;

	public static GameObject shieldPrefab;

	public static AudioClip laserVoice1;

	public static AudioClip laserVoice2;

	public static GameObject detachedFlag1;

	public static GameObject detachedFlag2;

	public static GameObject shadowPrefab;

	public static Zombie ironZombie = null;

	public static GameObject laserPrefab;

	public static Material laserMaterial;

	public static Material flameMaterial;

	public static string name_a = "终极铁甲机械巨人";

	public static string introduce_a = "<color=#ff6600>终极铁甲机械巨人</color>\n\n<color=#4488ff>代码/动画：不爱染发的赛亚人</color>\n<color=#4488ff>画师：尘埃_Enai、爱吃席的小白white</color>\n<color=#ffff00>【基础属性】</color>\n<color=#ffffff>血量：64000 | 伤害上限：1000 | 激光技能期间受伤冷却：1.5秒 ｜ 只生成在中间行，不会移动\n免疫冰冻、减速、魅惑、黄油、传送门、中毒、余烬等效果; 非激光技能释放过程中免疫伤害；</color>\n\n<color=#ffff00>状态：正常模式、狂暴模式I（旗帜1阶段）、狂暴模式II（旗帜2阶段）</color>\n<color=#ffff00>【激光扫射】</color>\n<color=#ffffff>发射红色激光束，冷却55秒（狂暴模式40秒）；正常模式对路径上第一个植物造成每0.5秒600伤害并周围产生溅射伤害；对被魅惑的僵尸也会造成伤害；\n激光命中路径上的僵尸时，为其提供攻击力加成（120秒内每次+30%～40%，上限+100%）；大部分子弹触碰到激光会销毁；\n狂暴模式I/狂暴模式II：激光可穿透所有植物，攻击力大幅提升，造成1200伤害，但是会被被僵尸阻挡，但是攻击力加成100%的僵尸可穿透；</color>\n\n<color=#4488ff>【蓝色激光】</color>\n<color=#ffffff>狂暴模式下，攻击激光触碰有攻击力加成的僵尸后，激光整体变为蓝色，攻击力翻倍，直至本次激光结束后重置。</color>\n\n<color=#00ff88>【治疗激光】</color>\n<color=#ffffff>发射绿色治疗激光，冷却55秒（狂暴模式40秒）；扫描左侧僵尸，命中后锁定目标持续回血（每0.5秒回复5%最大血量），持续5秒后继续扫描；溅射治疗每0.5秒回复1%最大血量，也可以回复自身血量;\n狂暴模式I/狂暴模式II下，治疗激光触碰攻击力已加成的僵尸时，激光变为金黄绿色，治疗量翻倍，直至本次激光结束后重置。大部分子弹触碰到激光会销毁；</color>\n\n<color=#ffff00>【踢飞攻击】</color>\n<color=#ffffff>冷却10秒；将当前行前方僵尸（狂暴模式II包含boss和领袖类型）踢向植物阵地，僵尸增加20%攻击力和20%速度；如果魅惑僵尸在当前行时，执行踢飞攻击致死；\n狂暴模式II：被踢僵尸飞行距离更远，增加100%攻击力和100%速度；有50%概率升级为黑橄榄副将。</color>\n\n<color=#ffff00>【抓取投掷（右手）】</color>\n<color=#ffffff>冷却10秒；抓取右手侧位置的飞行类僵尸，投向植物位置造成伤害和伤害减半的小范围伤害并死亡，投掷距离越远伤害越高，附加僵尸自身血量的40%的伤害，狂暴模式II是自身血量的50%。</color>\n\n<color=#ffff00>【抓取投掷（双手）】</color>\n<color=#ffffff>冷却10秒；抓取周围的地面非飞行类僵尸（不包含boss和领袖类型），投向植物位置造成伤害和伤害减半的小范围伤害并死亡，投掷距离越远伤害越高，附加僵尸自身血量的40%的伤害，狂暴模式II是自身血量的50%。</color>\n\n<color=#ffff00>【碾压攻击】</color>\n<color=#ffffff>攻击当前行前方附近的植物，造成碾压效果。</color>\n\n<color=#00ff88>【旗帜召唤·阶段I】</color>\n<color=#ffffff>血量降至1/2时投掷旗帜，进入狂暴模式I，激光技能期间受伤冷却：2秒，在当前行召唤铁甲守卫机械巨人；每30秒每行召唤随机僵尸；\n旗帜落地后，旗帜范围内僵尸随机获得体型/速度/伤害强化。</color>\n\n<color=#00ff88>【旗帜召唤·阶段II】</color>\n<color=#ffffff>血量降至1/3时投掷第二面旗帜，进入狂暴模式II；\n立刻将场上低阶僵尸升级为3级僵尸，附近3×3范围内僵尸随机转化为黑橄榄类僵尸。铁甲守卫机械巨人存活期间受伤冷却：3秒，限制伤害5000；激光触发伤害：0.5秒改为0.3f；立刻每行召唤随机僵尸；</color>\n\n<color=#00ff88>【旗帜强化】</color>\n<color=#ffffff>经过旗帜附近的僵尸会获得1.2～2.2倍血量/速度/攻击力强化；\n狂暴模式II后旗帜强化范围扩大。</color>\n\n<color=#ff44ff>【死亡形态】</color>\n<color=#ffffff>血量归零后头部脱离身体，持续间歇性发射激光（持续时间逐次增加），每次发射伤害衰减10%；\n此期间若有铁甲守卫机械巨人触碰旗帜有50%概率，立即复活。</color>\n\n<color=#ff6600>【铁器回复】</color>\n<color=#ffffff>铁器消失时回复500血量；\n";

	public static string info_a = "<color=#ff6600>终极铁甲机械巨人</color> | <color=#ffffff>血量64000，多阶段战斗形态，拥有激光/治疗/召唤/死亡复活等多种能力，免疫所有控制效果</color>";

	public static string name_b = "铁甲守卫机械巨人";

	public static string introduce_b = "<color=#4488ff>铁甲守卫机械巨人</color>\n\n<color=#ffff00>【基础属性】</color>\n<color=#ffffff>血量：25000; 伤害：500/s；\n免疫冰冻、减速、魅惑、黄油等控制效果，单次伤害上限2000</color>\n\n<color=#ffff00>【持续伤害】</color>\n<color=#ffffff>在场上换行左右来回巡逻，接触植物时造成伤害；\n受到伤害后移动速度降低，速度会随时间缓慢恢复。</color>\n\n<color=#ffff00>【激光加成】</color>\n<color=#ffffff>终极巨人的攻击激光命中守卫巨人时，为其提供攻击力加成（120秒内每次+30%~40%）；治疗激光命中时可回复生命，死亡延迟中则加快复活倒计时。\n<color=#00ff88>【死亡延迟】</color>\n<color=#ffffff>血量降至1时进入死亡延迟状态，停止移动并等待30秒；\n若终极巨人存活，30秒后复活并恢复初始速度，重置攻击力加成，移动到终极铁甲机械巨人前方位置；治疗激光可缩短等待时间；\n若终极巨人已死亡，则直接销毁。</color>\n\n<color=#00ccff>【范围协同】</color>\n<color=#ffffff>在3×3范围内有僵尸时，受到伤害为0，造成伤害为0。</color>";

	public static string info_b = "<color=#4488ff>铁甲守卫机械巨人</color> | <color=#ffffff>血量25000，快速左右巡逻碾压植物，受伤减速，可被终极巨人攻击激光加强攻击力，治疗激光可回血或缩短死亡延迟，死亡后延迟30秒等待复活</color>";

	private static Coroutine flag1DestroyCoroutine = null;

	private static Coroutine flag2DestroyCoroutine = null;

	public static Plugin Instance { get; private set; }

	public override void Load()
	{
		if (Log == null)
		{
			Log = new ManualLogSource("UltimateIronGargantuar Mod");
		}
		_harmony = new HarmonyLib.Harmony("com.UltimateIronGargantuar.mod");
		_harmony.UnpatchSelf();
		_harmony.PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("终极黑橄榄机械巨人 Mod loaded");
		ClassInjector.RegisterTypeInIl2Cpp<UltimateIronGargantuar>();
		ClassInjector.RegisterTypeInIl2Cpp<KickedZombieBoostComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<PlantCrushDamageComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<GodzillaLaserComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<LaserBeamVisual>();
		ClassInjector.RegisterTypeInIl2Cpp<LaserBulletKiller>();
		ClassInjector.RegisterTypeInIl2Cpp<LaserBulletKillerTrigger>();
		ClassInjector.RegisterTypeInIl2Cpp<IronGuardGargantuar>();
		ClassInjector.RegisterTypeInIl2Cpp<LaserSweepController>();
		ClassInjector.RegisterTypeInIl2Cpp<GodzillaBeamWaveEffect>();
		ClassInjector.RegisterTypeInIl2Cpp<FlameZoneVisual>();
		ClassInjector.RegisterTypeInIl2Cpp<FlameZone>();
		ClassInjector.RegisterTypeInIl2Cpp<TurtleShieldComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<TurtleShieldComponent.ShieldTriggerHelper>();
		ClassInjector.RegisterTypeInIl2Cpp<FlagTriggerComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<AttackBoostTextTracker>();
		RegisterNewZombieType();
		LoadZombieResources.LoadResources();
		GameObject asset = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "lightning" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("Lightning");
		bool isEnabled = true;
		if (asset == null)
		{
			ManualLogSource log = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 Lightning");
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		lightningPrefab = asset;
		if (CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "laserfire" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("flame") == null)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 LaserFire");
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		laserFirePrefab = laserFirePrefab;
		GameObject asset2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "shield" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("HexShield");
		if (asset2 == null)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 HexShield");
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		shieldPrefab = asset2;
		laserVoice1 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "laservoice1" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<AudioClip>("laser3");
		if (laserVoice1 == null)
		{
			ManualLogSource log4 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 laserVoice1");
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		laserVoice2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "laservoice2" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<AudioClip>("laser4");
		if (laserVoice2 == null)
		{
			ManualLogSource log5 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 laserVoice2");
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		shadowPrefab = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "damageshadow" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("Shadow");
		if (shadowPrefab == null)
		{
			ManualLogSource log6 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 shadowPrefab");
			}
			log6.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		laserPrefab = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ironlaser" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("Laser");
		if (laserPrefab == null)
		{
			ManualLogSource log7 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 无法获取预制体 laserPrefab");
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void RegisterNewZombieType()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Array values = Enum.GetValues(typeof(ZombieType));
		int num = 0;
		foreach (ZombieType item in values)
		{
			if ((int)item > num)
			{
				num = (int)item;
			}
		}
		theNewZombieType_a = (ZombieType)(num + 78);
		theNewZombieType_b = (ZombieType)(num + 77);
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("RegisterNewZombieType: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(theNewZombieType_a);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	public static float[] CalculateProjectileParameters(Vector2 startPosition, float t1, Vector2 firstPlace, float t2, Vector2 secondPlace, float flightTime)
	{
		float num = t2 - t1;
		if (Time.deltaTime > num)
		{
			num = Time.deltaTime;
		}
		Vector2 targetVelocity = new Vector2((secondPlace.x - firstPlace.x) / num, (secondPlace.y - firstPlace.y) / num);
		return CalculateProjectileWithSpeed(startPosition, targetVelocity, secondPlace, flightTime);
	}

	public static float[] CalculateProjectileWithSpeed(Vector2 projectilePosition, Vector2 targetVelocity, Vector2 targetCurrentPosition, float flightTime)
	{
		float num = Physics2D.gravity.y * 1.5f;
		return new float[4]
		{
			UnityEngine.Random.Range(0f, 360f),
			(targetVelocity.x * flightTime + targetCurrentPosition.x - projectilePosition.x) / flightTime,
			(targetVelocity.y * flightTime + targetCurrentPosition.y - projectilePosition.y - num * 0.5f * flightTime * flightTime) / flightTime,
			num
		};
	}

	public static float GetRandomWithMean(float min, float max, float targetMean)
	{
		if (min >= targetMean)
		{
			return min;
		}
		if (targetMean >= max)
		{
			return max;
		}
		float num = (max - targetMean) / (max - min);
		if (UnityEngine.Random.value <= num || min > 0f)
		{
			float num2 = UnityEngine.Random.Range(min, max);
			float num3 = UnityEngine.Random.Range(min, max);
			return (num2 + num3) * 0.5f;
		}
		return UnityEngine.Random.Range(min, targetMean);
	}

	private void LoadLaserAssets()
	{
		try
		{
			Shader shader = Shader.Find("Sprites/Default");
			if (shader != null)
			{
				laserMaterial = new Material(shader);
				laserMaterial.color = new Color(1f, 0.3f, 0f, 0.9f);
				flameMaterial = new Material(shader);
				flameMaterial.color = new Color(1f, 0.5f, 0f, 0.95f);
				Log.LogInfo("Materials created successfully");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("LoadAssets error: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	public static void Recover(Zombie zombie, float value, string msg, bool isBoss = true)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		int num = (int)value;
		if (!isBoss && zombie.theFirstArmor != null)
		{
			zombie.theFirstArmorHealth += num;
			if (zombie.theFirstArmorHealth > zombie.theFirstArmorMaxHealth)
			{
				zombie.theFirstArmorHealth = zombie.theFirstArmorMaxHealth;
			}
			zombie.FirstArmorBroken();
		}
		else
		{
			long num2 = zombie.theHealth + num;
			if (num2 > zombie.theMaxHealth)
			{
				num2 = zombie.theMaxHealth;
			}
			zombie.theHealth = num2;
		}
		zombie.UpdateHealthText();
	}

	public static void FlagDestory()
	{
		if (detachedFlag1 != null && flag1DestroyCoroutine == null)
		{
			flag1DestroyCoroutine = MonoBehaviourExtensions.StartCoroutine((MonoBehaviour)(object)Board.Instance, FlagDestroyCoroutine(1));
		}
		if (detachedFlag2 != null && flag2DestroyCoroutine == null)
		{
			flag2DestroyCoroutine = MonoBehaviourExtensions.StartCoroutine((MonoBehaviour)(object)Board.Instance, FlagDestroyCoroutine(2));
		}
	}

	public static IEnumerator FlagDestroyCoroutine(int flagIndex)
	{
		float elapsed = 0f;
		while (elapsed < 30f)
		{
			yield return new WaitForSeconds(1f);
			elapsed++;
			if (((flagIndex == 1) ? detachedFlag1 : detachedFlag2) == null)
			{
				if (flagIndex == 1)
				{
					flag1DestroyCoroutine = null;
				}
				else
				{
					flag2DestroyCoroutine = null;
				}
				yield break;
			}
		}
		GameObject gameObject = ((flagIndex == 1) ? detachedFlag1 : detachedFlag2);
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
			if (flagIndex == 1)
			{
				detachedFlag1 = null;
			}
			else
			{
				detachedFlag2 = null;
			}
		}
		if (flagIndex == 1)
		{
			flag1DestroyCoroutine = null;
		}
		else
		{
			flag2DestroyCoroutine = null;
		}
	}
}
