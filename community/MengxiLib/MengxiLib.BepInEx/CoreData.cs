using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Logging;
using HarmonyLib;

namespace MengxiLib.MelonLoader;

public class CoreData
{
	public static Lazy<CustomCore>? Instance = new Lazy<CustomCore>(() => new CustomCore());

	public static Lazy<ManualLogSource>? Logger = new Lazy<ManualLogSource>(() => Instance.Value.Log);

	public static Lazy<HarmonyLib.Harmony>? Harmony = new Lazy<HarmonyLib.Harmony>(() => new HarmonyLib.Harmony("mengxi.pvz.lib"));
}
