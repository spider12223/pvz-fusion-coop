using Il2Cpp;
using MelonLoader;
using MengxiLib.MelonLoader.Hook;
using MengxiLib.MelonLoader.ToolInterfaces;

namespace MengxiLib.MelonLoader.LoadEvent;

internal static class CoreOnLoad
{
	public static void OnLoad()
	{
		EventListenr.AddListener(ListenerType.OnGameLaunch, ApplyNativeHookTools.RunAll);
	}
}
