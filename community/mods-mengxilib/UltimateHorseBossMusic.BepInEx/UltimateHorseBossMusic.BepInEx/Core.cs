using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateHorseBossMusic.BepInEx;

[BepInPlugin("UltimateHorseBossMusic.BepInEx", "UltimateHorseBossMusic(黑橄榄大帅专属BGM)", "1.0.0")]
public class Core : BasePlugin
{
	public new static ManualLogSource Log { get; private set; }

	public override void Load()
	{
		Log = base.Log;
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatehorsebossmusic" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			BossMusicManager.Clip = ((assetBundle != null) ? assetBundle.GetAsset<AudioClip>("ultimatehorsebossmusic") : null);
			if (BossMusicManager.Clip == null)
			{
				Log.LogError("[UltimateHorseBossMusic] 无法从资源包加载 AudioClip: ultimatehorsebossmusic");
				return;
			}
			try
			{
				BossMusicManager.Clip.LoadAudioData();
			}
			catch
			{
			}
			Log.LogInfo("[UltimateHorseBossMusic] 黑橄榄大帅专属BGM 加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateHorseBossMusic] 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
