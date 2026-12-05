using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;

namespace MengxiLib.MelonLoader;

public static class SkinBehaviourMgr
{
	public static void Init()
	{
		ClassInjector.RegisterTypeInIl2Cpp<UltimateWinterMelonSkin>();
	}
}
