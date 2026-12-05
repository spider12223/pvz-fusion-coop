using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

[BepInPlugin("cassidy.obsidianzilla", "Obsidianzilla", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5134;

	public const int DamageShareCap = 8000;

	public const int ShareDamageMinHealth = 1;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianzillaBehaviour>();
		AssetBundle assetBundle = TryLoadBundle(System.Reflection.Assembly.GetExecutingAssembly());
		if (assetBundle == null)
		{
			Log.LogError("[Obsidianzilla] 无法加载资源包 obsidianzilla：请将 M 版「Mods/Cassidy's Garden/obsidianzilla」复制为本项目内嵌文件，或放在 DLL 同目录。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ObsidianChomperPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ObsidianChomperPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[Obsidianzilla] AssetBundle 中缺少 ObsidianChomperPrefab / ObsidianChomperPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<UltimateChomper, ObsidianzillaBehaviour>(5134, asset, asset2, new List<(int, int)>
		{
			(1013, 1173),
			(1173, 1013)
		}, 0f, 0f, 1000, 32000, 7.5f, 1000);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5134);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5134);
		string name = "究极黑曜石战神";
		string text = "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>花费：</color><color=red>1000</color>\n<color=#3D1400>冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>韧性：</color><color=red>32000</color>\n\n<color=#3D1400>融合配方：</color><color=red>超级大嘴花 + 黑曜石辣椒菇</color>\n\n<color=#3D1400>特点：</color><color=red>";
		CustomCore.AddPlantAlmanacStrings(5134, name, text + $"自身防碾压，为全场植物承伤，其他植物受伤时记录此次伤害（最多 {8000} 点），由场上究极黑曜石战神共同承担（血量到{1}时不再帮忙承担），每15秒回复1500，其余特性同究极樱桃战神，喷吐冰锥子弹。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(64, 4, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5134);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("；分摊与自身挨打单次伤害封顶 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(8000);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("；生命>");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 参与分摊；仅余 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 血则不再承伤。");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static AssetBundle TryLoadBundle(Assembly asm)
	{
		string directoryName = Path.GetDirectoryName(asm.Location);
		if (!string.IsNullOrEmpty(directoryName))
		{
			string path = Path.Combine(directoryName, "obsidianzilla");
			if (File.Exists(path))
			{
				AssetBundle assetBundle = AssetBundle.LoadFromFile(path);
				if (assetBundle != null)
				{
					return assetBundle;
				}
			}
		}
		return TryLoadEmbeddedAssetBundle(asm, "obsidianzilla");
	}

	private static AssetBundle TryLoadEmbeddedAssetBundle(Assembly asm, string name)
	{
		try
		{
			string name2 = asm.GetName().Name;
			Stream stream = asm.GetManifestResourceStream(name2 + "." + name) ?? asm.GetManifestResourceStream(name);
			if (stream == null)
			{
				string[] manifestResourceNames = asm.GetManifestResourceNames();
				foreach (string text in manifestResourceNames)
				{
					if (text.EndsWith(name, StringComparison.OrdinalIgnoreCase))
					{
						stream = asm.GetManifestResourceStream(text);
						if (stream != null)
						{
							break;
						}
					}
				}
			}
			if (stream == null)
			{
				return null;
			}
			using (stream)
			{
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				return AssetBundle.LoadFromMemory(memoryStream.ToArray());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] 嵌入资源 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(name);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 读取失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}
}
