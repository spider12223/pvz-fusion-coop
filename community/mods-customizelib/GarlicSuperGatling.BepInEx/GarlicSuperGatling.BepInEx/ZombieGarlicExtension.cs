using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Unity;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

public static class ZombieGarlicExtension
{
	public static void AddToxin(this Zombie zombie, int level)
	{
		ExtDataRef<int> data = ExtensionDataUnity.GetData<int>((Component)(object)zombie, "GarlicSuperGatling_Toxin");
		data.val += level;
	}

	public static void SetToxin(this Zombie zombie, int level)
	{
		ExtensionDataUnity.GetData<int>((Component)(object)zombie, "GarlicSuperGatling_Toxin").val = level;
	}

	public static int GetToxin(this Zombie zombie)
	{
		return ExtensionDataUnity.GetData<int>((Component)(object)zombie, "GarlicSuperGatling_Toxin").val;
	}
}
