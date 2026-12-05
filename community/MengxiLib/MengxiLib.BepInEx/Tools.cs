using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;

namespace MengxiLib.MelonLoader;

public static class Tools
{
	public static Assembly Assembly => System.Reflection.Assembly.GetCallingAssembly();

	public static Assembly GetAssembly()
	{
		return System.Reflection.Assembly.GetCallingAssembly();
	}

	public static void InitMod(bool skipRegister = false)
	{
		InitMod(System.Reflection.Assembly.GetCallingAssembly(), skipRegister);
	}

	public static void InitMod(Assembly assembly, bool skipRegister = false)
	{
		System.Console.OutputEncoding = Encoding.UTF8;
		if (!skipRegister)
		{
			System.Type[] allDerivedTypes = SystemTools.GetAllDerivedTypes<Il2CppSystem.Object>(assembly, containBase: false);
			foreach (System.Type type in allDerivedTypes)
			{
				if (!ClassInjector.IsTypeRegisteredInIl2Cpp(type))
				{
					ClassInjector.RegisterTypeInIl2Cpp(type);
				}
			}
		}
		HarmonyLib.Harmony.CreateAndPatchAll(assembly);
	}
}
