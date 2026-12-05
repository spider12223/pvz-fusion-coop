using Il2Cpp;
using MelonLoader;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace StarSwordKnight;

[BepInPlugin("xingchen.marshaldump", "大帅节点导出", "1.0")]
public class MarshalDump : BasePlugin
{
	public static MarshalDump Instance;

	public override void Load()
	{
		Instance = this;
		if (!ClassInjector.IsTypeRegisteredInIl2Cpp<MarshalDumpBehaviour>())
			ClassInjector.RegisterTypeInIl2Cpp<MarshalDumpBehaviour>();
		var go = new GameObject(typeof(MarshalDumpBehaviour).Name);
		UnityEngine.Object.DontDestroyOnLoad(go);
		go.hideFlags = HideFlags.HideAndDontSave;
		go.AddComponent<MarshalDumpBehaviour>();
	}

	public static void Info(string msg)
	{
		Instance?.Log?.LogInfo("[大帅导出] " + msg);
	}

	public static void Err(string msg)
	{
		Instance?.Log?.LogError("[大帅导出] " + msg);
	}
}
