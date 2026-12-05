using Il2Cpp;
using MelonLoader;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperUmbrellasExtra.BepInEx;

[BepInPlugin("inf75.superumbrellasextra", "SuperUmbrellasExtra", "1.0")]
public class Core : BasePlugin
{
	public static int Buff1 { get; set; }

	public static int Buff2 { get; set; }

	public override void Load()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superumbrellasextra" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperCornUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperHypnoUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperChomperUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperDoomUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperGarlicUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperIceUmbrella>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperJalapenoUmbrella>();
		SuperCornUmbrella.Register(assetBundle);
		SuperHypnoUmbrella.Register(assetBundle);
		SuperChomperUmbrella.Register(assetBundle);
		SuperDoomUmbrella.Register(assetBundle);
		SuperGarlicUmbrella.Register(assetBundle);
		SuperIceUmbrella.Register(assetBundle);
		SuperJalapenoUmbrella.Register(assetBundle);
		for (int i = 170; i <= 176; i++)
		{
			CustomCore.AddFusion(916, i, 26);
			CustomCore.AddFusion(923, i, 32);
		}
		Buff1 = CustomCore.RegisterCustomBuff("彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500", (BuffType)1, () => Board.Instance.ObjectExist<SuperChomperUmbrella>() && Board.Instance.ObjectExist<SuperHypnoUmbrella>() && Board.Instance.ObjectExist<SuperCornUmbrella>() && Board.Instance.ObjectExist<SuperDoomUmbrella>() && Board.Instance.ObjectExist<SuperGarlicUmbrella>() && Board.Instance.ObjectExist<SuperIceUmbrella>() && Board.Instance.ObjectExist<SuperJalapenoUmbrella>() && Board.Instance.ObjectExist<EmeraldUmbrella>() && Board.Instance.ObjectExist<RedEmeraldUmbrella>(), 36100, (PlantType)176);
		Buff2 = CustomCore.RegisterCustomBuff("保护保护伞：紫、黑、魅宝石伞触发被动时受伤大幅减少且可被替伤", (BuffType)1, () => Board.Instance.ObjectExist<SuperHypnoUmbrella>() || Board.Instance.ObjectExist<SuperChomperUmbrella>() || Board.Instance.ObjectExist<SuperDoomUmbrella>(), 10700, (PlantType)171);
	}
}
