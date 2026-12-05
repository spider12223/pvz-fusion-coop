using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ZhongLi.BepInEx;

[BepInPlugin("zhongli.bepinex", "ZhongLi", "1.0.0")]
public class Core : BasePlugin
{
	public const int PLANT_ID = 5081;

	public static AssetBundle? NuclearAssetBundle;

	public static AssetBundle? ZhongLiAssetBundle;

	public static GameObject? DoomFireBigPrefab;

	public static GameObject? DoomNuclear2Prefab;

	public static GameObject? DoomSuperPrefab;

	public static GameObject? IceDoomPrefab;

	public static GameObject? ExplosionPowiePrefab;

	public static GameObject? ZhongLiTargetFirePrefab;

	public static GameObject? ZhongLiBoomPrefab;

	public static GameObject? ZhongLiShieldPrefab;

	public static AudioClip? DoomMusicClip;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ZhongLiComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<ZhongLiBoomBehaviour>();
		try
		{
			NuclearAssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "nulclear" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			ZhongLiAssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "zhongli" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 加载 AssetBundle 失败: " + ex.Message);
			Console.WriteLine("[ZhongLi] 堆栈跟踪: " + ex.StackTrace);
			return;
		}
		if (NuclearAssetBundle == null || ZhongLiAssetBundle == null)
		{
			Console.WriteLine("[ZhongLi] AssetBundle 加载失败，资源包为 null");
			return;
		}
		try
		{
			DoomFireBigPrefab = NuclearAssetBundle.GetAsset<GameObject>("Doom_fire_big");
			DoomNuclear2Prefab = NuclearAssetBundle.GetAsset<GameObject>("Doom_nuclear2");
			DoomSuperPrefab = NuclearAssetBundle.GetAsset<GameObject>("Doom_Super");
			IceDoomPrefab = NuclearAssetBundle.GetAsset<GameObject>("IceDoom");
			ExplosionPowiePrefab = NuclearAssetBundle.GetAsset<GameObject>("BombCloud_vision_Super");
			ZhongLiTargetFirePrefab = ZhongLiAssetBundle.GetAsset<GameObject>("zhongli_target_fire");
			ZhongLiBoomPrefab = ZhongLiAssetBundle.GetAsset<GameObject>("ZhongLiBoom");
			ZhongLiShieldPrefab = ZhongLiAssetBundle.GetAsset<GameObject>("ZhongLiShield");
			DoomMusicClip = ZhongLiAssetBundle.GetAsset<AudioClip>("doomlmusic");
		}
		catch (Exception ex2)
		{
			Console.WriteLine("[ZhongLi] 从 AssetBundle 读取资源失败: " + ex2.Message);
			Console.WriteLine("[ZhongLi] 堆栈跟踪: " + ex2.StackTrace);
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			gameObject = ZhongLiAssetBundle.GetAsset<GameObject>("ZhongLiPrefab");
			gameObject2 = ZhongLiAssetBundle.GetAsset<GameObject>("ZhongLiPreview");
			if (gameObject != null)
			{
				gameObject.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
			}
			if (gameObject2 != null)
			{
				gameObject2.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
			}
		}
		catch (Exception ex3)
		{
			Console.WriteLine("[ZhongLi] 从 AssetBundle 读取预制体失败: " + ex3.Message);
			Console.WriteLine("[ZhongLi] 堆栈跟踪: " + ex3.StackTrace);
			return;
		}
		if (gameObject == null || gameObject2 == null)
		{
			Console.WriteLine("[ZhongLi] 预制体 ZhongLiPrefab / ZhongLiPreview 加载失败");
			return;
		}
		if (ZhongLiBoomPrefab != null && ZhongLiBoomPrefab.GetComponent<ZhongLiBoomBehaviour>() == null)
		{
			ZhongLiBoomPrefab.AddComponent<ZhongLiBoomBehaviour>();
		}
		try
		{
			CustomCore.RegisterCustomPlant<BigGatling, ZhongLiComponent>(5081, gameObject, gameObject2, new List<(int, int)>(), 0f, 0f, 0, 32000, 20f, 2000);
			if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5081))
			{
				CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5081);
			}
			if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5081))
			{
				CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5081);
			}
			CustomCore.AddPlantAlmanacStrings(5081, "钟离", "作者：梧萱梦汐X\n<color=#3D1400>韧性：</color><color=red>32000</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①免疫碾压并击退</color>\n<color=red>②高墙类植物</color>\n\n石者，八荒韫玉而明：\n每12秒为全场所有在场植物提供一次钟离最大生命值的27.2%护盾值的玉璋护盾\n\n圭璋，瞑仍不移其晖：\n①30秒冷却\n②左键点击进入瞄准状态，在场上任意位置点击放置靶点，随后在该位置降下一颗天星\n③天星出现时，在全屏随机位置生成150次光爆（不产生阳光），持续3秒\n④天星坠落瞬间，对全屏所有僵尸造成一次1800点真伤（无视减伤）\n⑤随后在接下来的4秒内，每0.5秒对全屏所有僵尸追加一次1800点普通爆炸伤害\n⑥天星对靶点附近 3×3 范围的僵尸造成的伤害*3\n⑦全场僵尸石化12秒（灰色状态），期间完全停止前进和攻击，12秒后恢复\n⑧每个钟离独立计算天星冷却，场上存在多个钟离时可分别释放天星，护盾可以独立给予叠加\n\n苍璧，驱之长昭天理：\n释放天星时，如果玩家拥有99999金钱或者大于等于50000的阳光，优先消耗全部金钱或阳光（优先扣除金钱）\n对靶点 1.5 半径范围内的僵尸造成2147483647点真伤（秒杀），并额外在该格子附近触发一次光爆\n\n欲买桂花同载酒，只可惜故人，何日再见呢...");
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5081);
		}
		catch (Exception ex4)
		{
			Console.WriteLine("[ZhongLi] 注册植物失败: " + ex4.Message);
			Console.WriteLine("[ZhongLi] 堆栈跟踪: " + ex4.StackTrace);
		}
	}
}
