using Il2Cpp;
using MelonLoader;
using System;
using System.IO;
using System.Reflection;

namespace Shrine_BepInEx;

public static class ShrineAssetBundle
{
	public static byte[] GetAssetBundleData()
	{
		Assembly assembly = typeof(ShrineAssetBundle).Assembly;
		using Stream stream = assembly.GetManifestResourceStream("Shrine_BepInEx.shrine");
		if (stream == null)
		{
			string[] manifestResourceNames = assembly.GetManifestResourceNames();
			throw new Exception("Shrine植物BepInEx版本: 内嵌资源缺失 Shrine_BepInEx.shrine；本 DLL 实有 " + manifestResourceNames.Length + " 个: [" + string.Join(", ", manifestResourceNames) + "]");
		}
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}
}
