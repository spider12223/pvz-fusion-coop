using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateHypnoMagnet_BepInEx;

internal static class AndroidAbName
{
	public static string Resolve(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		if (name.EndsWith(".android"))
		{
			return name;
		}
		if (Application.platform != RuntimePlatform.Android)
		{
			return name;
		}
		return name + ".android";
	}
}
