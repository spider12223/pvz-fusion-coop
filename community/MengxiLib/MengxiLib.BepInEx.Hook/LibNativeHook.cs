using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using MelonLoader.NativeUtils;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using MengxiLib.MelonLoader.Coexist;

namespace MengxiLib.MelonLoader.Hook;

public static class LibNativeHook
{
	private static List<object> Detours { get; set; } = new List<object>(); // hooks and their detour delegates, kept alive

	public static object? CreateAndApply<T>(nint from, T to, out T original) where T : Delegate
	{
		return CreateAndApply(from, to, out original, "未命名钩子");
	}

	public static object? CreateAndApply<T>(nint from, T to, out T original, string owner, string? targetMethod = null) where T : Delegate
	{
		original = null;
		if (!CoexistMode.AllowNativeHook(owner, targetMethod))
		{
			return null;
		}
		NativeHook<T> val = new NativeHook<T>((IntPtr)from, Marshal.GetFunctionPointerForDelegate(to));
		val.Attach();
		original = val.Trampoline;
		Detours.Add(val);
		Detours.Add(to);
		return val;
	}

	public static IntPtr GetAndInitMethod(string asmName, string namespaze, string className, bool isGeneric, string methodName, string returnTypeName, params string[] argsTypes)
	{
		IntPtr il2CppClass = IL2CPP.GetIl2CppClass(asmName, namespaze, className);
		IL2CPP.il2cpp_runtime_class_init(il2CppClass);
		return IL2CPP.GetIl2CppMethod(il2CppClass, isGeneric, methodName, returnTypeName, argsTypes);
	}

	public static IntPtr GetAndInitMethodAddr(string asmName, string namespaze, string className, bool isGeneric, string methodName, string returnTypeName, params string[] argsTypes)
	{
		return GetMethodAddr(GetAndInitMethod(asmName, namespaze, className, isGeneric, methodName, returnTypeName, argsTypes));
	}

	public static IntPtr GetAndInitMethodAddr(Type target, MethodBase method)
	{
		List<string> list = new List<string>();
		ParameterInfo[] parameters = method.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters)
		{
			bool addr = parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef;
			Type t = (parameterInfo.ParameterType.IsByRef ? parameterInfo.ParameterType.GetElementType() : parameterInfo.ParameterType);
			list.Add(GetTypeName(t, addr));
		}
		string returnTypeName = ((method is MethodInfo methodInfo) ? GetTypeName(methodInfo.ReturnType) : "System.Void");
		return GetAndInitMethodAddr(target.Assembly.GetName().Name + ".dll", target.Namespace ?? "", target.Name, method.IsGenericMethod, method.Name, returnTypeName, list.ToArray());
	}

	public static IntPtr GetAndInitMethodAddr(Type target, string name)
	{
		return GetAndInitMethodAddr(target, target.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
	}

	public static string GetTypeName<T>(bool addr = false)
	{
		return IL2CPP.RenderTypeName<T>(addr);
	}

	public static string GetTypeName(Type t, bool addr = false)
	{
		return IL2CPP.RenderTypeName(t, addr);
	}

	public unsafe static IntPtr GetMethodAddr(Il2CppMethodInfo* methodInfo)
	{
		return UnityVersionHandler.Wrap(methodInfo).MethodPointer;
	}

	public unsafe static IntPtr GetMethodAddr(IntPtr methodInfo)
	{
		return GetMethodAddr((Il2CppMethodInfo*)(void*)methodInfo);
	}
}
