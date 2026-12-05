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

namespace UltimateFireHypno.BepInEx;

[BepInPlugin("com.ultimatefirehypno.bepinex", "浴火魅惑菇射手 UltimateFireHypno", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5190;

	public const int BulletID = 51901;

	public const int FusionPlantA = 919;

	public const int FusionPlantB = 924;

	public const int DropCardPlantId = 919;

	public const int BaseDamage = 250;

	public const float AttackInterval = 1.5f;

	public const int MaxCharge = 5;

	public static int BuffYinHuoId = -1;

	public static AssetBundle AssetBundle;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateFireHypnoComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_firepuffLove>();
		AssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatefirehypno" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (AssetBundle == null)
		{
			Log.LogError("UltimateFireHypno: 无法加载资源包 ultimatefirehypno");
			return;
		}
		GameObject asset = AssetBundle.GetAsset<GameObject>("UltimateFireHypnoPrefab");
		GameObject asset2 = AssetBundle.GetAsset<GameObject>("UltimateFireHypnoPreview");
		GameObject asset3 = AssetBundle.GetAsset<GameObject>("Bullet_firepuffLove");
		if (asset == null || asset2 == null)
		{
			Log.LogError("UltimateFireHypno: 未找到 UltimateFireHypnoPrefab 或 UltimateFireHypnoPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(919, 924),
			(924, 919)
		};
		CustomCore.RegisterCustomPlant<UltimateHypno, UltimateFireHypnoComponent>(5190, asset, asset2, fusions, 1.5f, 0f, 300, 300, 50f, 250);
		CustomCore.AddFusion(5190, 919, 924);
		CustomCore.AddFusion(5190, 924, 919);
		if (asset3 != null)
		{
			CustomCore.RegisterCustomBullet<Bullet_puffLove, Bullet_firepuffLove>((BulletType)51901, asset3);
		}
		else
		{
			Log.LogWarning("UltimateFireHypno: 未找到 Bullet_firepuffLove 预制体");
		}
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5190);
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5190))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5190);
			}
		}
		catch
		{
		}
		RegisterBuffs();
		RegisterAlmanac();
		Log.LogInfo("UltimateFireHypno: 浴火魅惑菇射手加载完成 (PlantID=" + 5190 + ")");
	}

	private static void RegisterBuffs()
	{
		try
		{
			BuffYinHuoId = CustomCore.RegisterCustomBuff("引火上身：每只僵尸出场时都有5%的概率被魅惑，魅惑成功后转移到所在行最左一格并减慢25%的移速", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5190, Board.Instance) > 0, 0, (PlantType)5190, 1, 0);
		}
		catch
		{
			BuffYinHuoId = -1;
		}
	}

	private static void RegisterAlmanac()
	{
		string description = "从欲望之中诞生的真火！\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>配方：</color><color=red>浴火三线射手+究极魅惑菇射手</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>攻击：</color><color=red>250×3/1.5秒</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①火系植物，被啃咬时，免疫该伤害并魅惑该僵尸（领袖与Boss僵尸除外）</color>\n<color=red>②磁力系统每株植物使伤害增加5%</color>\n<color=red>③手动给予铁器，释放一次全屏火爆辣椒爆炸，为自身提供1层充能，充能上限为5层</color>\n<color=red>④充能层数不为0时，每轮攻击的子弹数为充能级数的2倍</color>\n<color=red>⑤发射的欲火魅惑爆破子弹半径一格无衰减溅射，赋予红温效果，概率魅惑僵尸且无限穿透（领袖与Boss僵尸除外）</color>\n<color=red>⑥充能不低于5层时，每魅惑10只僵尸释放一次全屏火爆辣椒效果</color>\n<color=red>⑦出场时在自身上中下三行各召唤三只随机魅惑僵尸，死亡时魅惑自身附近3×3范围内所有僵尸（领袖与Boss僵尸除外），再释放一次全屏火焰，并掉落一张浴火三线射手的种子包</color>\n\n<color=#3D1400>词条</color>\n<color=red>引火上身：每只僵尸出场时都有5%的概率被魅惑，魅惑成功后转移到所在行最左一格并减慢25%的移速（领袖与Boss僵尸除外）</color>\n\n<color=#3D1400>宝开语</color>\n<color=red>浴火魅惑菇射手还只是一株小小的魅惑菇的时候，十分喜欢拿着火柴点来点去，直到有一天他点燃了自己，等到从漫天灰尘之中醒来，他，已经变成了她……</color>";
		CustomCore.AddPlantAlmanacStrings(5190, "欲火魅惑菇射手(" + 5190 + ")", description);
	}
}
