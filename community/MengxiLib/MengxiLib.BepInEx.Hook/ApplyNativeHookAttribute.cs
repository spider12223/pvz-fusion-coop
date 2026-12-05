using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Hook;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class ApplyNativeHookAttribute(string targetMethod = "ApplyHook") : Attribute
{
	public string TargetMethod = targetMethod;
}
