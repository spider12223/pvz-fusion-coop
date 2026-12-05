using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader.Utility;

public struct ResetSig(bool start = false)
{
	private bool sig = start;

	public bool Reset()
	{
		bool result = sig;
		sig = false;
		return result;
	}

	public void Set(bool val = true)
	{
		sig = val;
	}

	public static implicit operator ResetSig(bool val)
	{
		return new ResetSig(val);
	}
}
