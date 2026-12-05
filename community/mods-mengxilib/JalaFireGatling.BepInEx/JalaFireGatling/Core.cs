using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace JalaFireGatling;

[BepInPlugin("JalaFireGatling", "JalaFireGatling", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5089;

	public const int BulletID = 950;

	public const int AttackDamagePerBullet = 300;

	public const float AttackInterval = 1.5f;

	public static int BuffRageId = -1;

	public static int BuffStarFireId = -1;

	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		try
		{
			Log.LogInfo("JalaFireGatling: 开始加载");
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<JalaFireGatlingComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<Bullet_jalafiregatlingpea>();
			ClassInjector.RegisterTypeInIl2Cpp<BurningStatus>();
			ClassInjector.RegisterTypeInIl2Cpp<JalaFireGatlingBulletMover>();
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "jalafiregatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("JalaFireGatling: 加载 AssetBundle 失败（jalafiregatling 为 null）");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("JalaFireGatlingPeaPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("JalaFireGatlingPeaPreview");
			GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_jalafiregatlingpea");
			if (asset == null || asset2 == null)
			{
				Log.LogError("JalaFireGatling: 植物预制体或预览预制体为空");
				return;
			}
			if (asset3 == null)
			{
				Log.LogWarning("JalaFireGatling: 未找到 Bullet_jalafiregatlingpea 预制体，子弹将无法正常注册");
			}
			List<(int, int)> fusions = new List<(int, int)>
			{
				(958, 1322),
				(1322, 958)
			};
			CustomCore.RegisterCustomPlant<SnowPeaShooter, JalaFireGatlingComponent>(5089, asset, asset2, fusions, 1.5f, 0f, 300, 300, 20f, 250);
			if (asset3 != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_jalafiregatlingpea>((BulletType)950, asset3);
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling: 主炮子弹注册成功，BulletID=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(950);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			CustomCore.AddPlantAlmanacStrings(5089, $"终极炙火机枪射手({5089})", "一次发射 4 颗炙火豌豆，副炮同时发射全场锁敌炙火子弹。\n\n<color=#3D1400>作者:</color><color=red>梧萱梦汐X、cat_spring</color>\n<color=#3D1400>伤害:</color><color=red>300×4/1.5秒（主炮），300×4/1.5秒（副炮）</color>\n<color=#3D1400>特点:</color><color=red>子弹附带红温与击退效果，并在命中后产生樱桃爆炸；对命中的僵尸施加每秒 100 点无视防具的灼烧效果，持续 10 秒。</color>\n<color=#3D1400>融合配方:</color><color=red>究极爆焱猫尾草+火辣机枪射手</color>\n\n<color=#3D1400>词条①:</color><color=red>怒火中烧：所有伤害×2。</color>\n<color=#3D1400>词条②:</color><color=red>星火燎原：副炮的子弹数×2。</color>\n");
			RegisterBuffs();
			Log.LogInfo("JalaFireGatling: 加载完成");
		}
		catch (Exception t)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling: 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void RegisterBuffs()
	{
		try
		{
			BuffRageId = CustomCore.RegisterCustomBuff("怒火中烧：所有伤害×2", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5089, Board.Instance) > 0, 0, (PlantType)5089, 1, 0);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling: 词条1（怒火中烧）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(BuffRageId);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			BuffStarFireId = CustomCore.RegisterCustomBuff("星火燎原：副炮的子弹数×2", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5089, Board.Instance) > 0, 0, (PlantType)5089, 1, 0);
			ManualLogSource log2 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling: 词条2（星火燎原）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(BuffStarFireId);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log3 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling: 注册词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
