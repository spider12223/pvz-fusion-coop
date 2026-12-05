using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class Il2CppHelper
{
	public static List<IntPtr> GetAllMethods(Type type)
	{
		List<IntPtr> list = new List<IntPtr>();
		IntPtr iter = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(type);
		while ((zero = IL2CPP.il2cpp_class_get_methods(nativeClassPointer, ref iter)) != IntPtr.Zero)
		{
			list.Add(zero);
		}
		return list;
	}
}
