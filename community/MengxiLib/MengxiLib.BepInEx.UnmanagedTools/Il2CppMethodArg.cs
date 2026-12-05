using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader.UnmanagedTools;

public struct Il2CppMethodArg
{
	public object? value;

	public bool reference;

	public Il2CppMethodArg(object? value, bool reference = false)
	{
		this.value = null;
		this.reference = false;
		this.value = value;
		this.reference = reference;
	}
}
