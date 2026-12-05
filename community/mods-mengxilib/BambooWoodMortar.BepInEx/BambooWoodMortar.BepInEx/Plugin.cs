using Il2Cpp;
using MelonLoader;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace BambooWoodMortar.BepInEx;

[BepInPlugin("bamboowoodmortar.bepinex", "BambooWoodMortar", "1.0.0")]
public class Plugin : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Core.Register(this);
	}
}
