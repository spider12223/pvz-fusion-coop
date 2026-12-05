using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class Il2CppMethodArgExt
{
	public static Il2CppMethodArg GetIl2CppArg(this object? obj, bool reference = false)
	{
		return new Il2CppMethodArg(obj, reference);
	}
}
