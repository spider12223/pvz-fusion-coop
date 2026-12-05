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

namespace NuclearPuffSquash.BepInEx;

[BepInPlugin("inf75.nuclearpuffsquash", "NuclearPuffSquash", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 6001;

	private const float PlantCooldown = 30f;

	private const int PlantSunCost = 50;

	private const int BasePuffId = 6;

	private const int MiniSquashId = 1370;

	private const int NuclearCherryId = 959;

	private const int NuclearSquashId = 965;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<NuclearPuffSquashComponent>();
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "nuclearpuffsquash" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[核爆小窝瓜] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("NuclearPuffSquashPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("NuclearPuffSquashPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[核爆小窝瓜] 无法在 AssetBundle 中找到 NuclearPuffSquashPrefab/NuclearPuffSquashPreview，请确认资源名称。");
			return;
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		try
		{
			CustomCore.RegisterCustomPlant<PuffSquash, NuclearPuffSquashComponent>(6001, asset, asset2, new List<(int, int)>(), 0f, 0f, 500, 300, 30f, 50);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(15, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[核爆小窝瓜] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			CustomCore.AddFusion(6001, 1370, 959);
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 3, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[核爆小窝瓜] 融合配方注册成功：");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1370);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" + ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(959);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" = ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(6001);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			CustomCore.AddFusion(6001, 6, 965);
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 3, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[核爆小窝瓜] 融合配方注册成功：");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(6);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" + ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(965);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" = ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(6001);
			}
			log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex3)
		{
			ManualLogSource log5 = Log;
			bool isEnabled5 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled5);
			if (isEnabled5)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[核爆小窝瓜] 注册融合配方失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
		try
		{
			if (CustomCore.TypeMgrExtra.IsPuff != null && !CustomCore.TypeMgrExtra.IsPuff.Contains((PlantType)6001))
			{
				CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)6001);
				ManualLogSource log6 = Log;
				bool isEnabled6 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(19, 0, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[核爆小窝瓜] 已添加到小喷菇植物列表");
				}
				log6.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[核爆小窝瓜] 设置小喷菇植物属性失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log7.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddPlantAlmanacStrings(6001, "核爆小窝瓜", "<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、光婪窝草</color>\r\n<color=#3D1400>韧性：</color><color=#FF0000>300</color>\r\n<color=#3D1400>伤害：</color><color=#FF0000>500（本格碾压）+ 核爆范围伤害</color>\r\n<color=#3D1400>融合配方：</color><color=#FF0000>小窝瓜（底座）+ 核爆樱桃；小喷菇（底座）+ 核爆窝瓜</color>\r\n<color=#3D1400>特点：</color>\r\n<color=#FF0000>①每坐一次僵尸，造成500本格碾压伤害+在本格触发核爆爆炸</color>\r\n<color=#FF0000>②坐击不再扣除自身血量，可反复多次触发</color>\r\n<color=#FF0000>③其余机制同小窝瓜一致</color>");
		Log.LogInfo("[核爆小窝瓜] 注册完成。");
	}
}
