using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class Il2CppDictionaryHelper
{
	public unsafe static void DictionarySetItem<TKey, TValue>(this Dictionary<TKey, TValue> dic, TKey key, TValue value) where TKey : unmanaged where TValue : Il2CppObjectBase
	{
		if (dic == null)
		{
			throw new ArgumentNullException("dic");
		}
		IntPtr il2CppMethod = IL2CPP.GetIl2CppMethod(IL2CPP.il2cpp_object_get_class(dic.Pointer), false, "set_Item", "System.Void", IL2CPP.RenderTypeName<TKey>(), IL2CPP.RenderTypeName<TValue>());
		if (il2CppMethod == IntPtr.Zero)
		{
			throw new MissingMethodException("methodPtr");
		}
		IntPtr intPtr = IL2CPP.il2cpp_object_unbox(value.Pointer);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (IntPtr)(&key);
		ptr[1] = intPtr;
		IntPtr exc = IntPtr.Zero;
		IL2CPP.il2cpp_runtime_invoke(il2CppMethod, dic.Pointer, (void**)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			Il2CppInterop.Runtime.Il2CppException.RaiseExceptionIfNecessary(exc);
		}
	}

	public unsafe static TValue DictionaryGetItem<TKey, TValue>(this Dictionary<TKey, TValue> dic, TKey key) where TKey : unmanaged where TValue : Il2CppObjectBase
	{
		if (dic == null)
		{
			throw new ArgumentNullException("dic");
		}
		IntPtr il2CppMethod = IL2CPP.GetIl2CppMethod(IL2CPP.il2cpp_object_get_class(dic.Pointer), false, "get_Item", IL2CPP.RenderTypeName<TValue>(), IL2CPP.RenderTypeName<TKey>());
		if (il2CppMethod == IntPtr.Zero)
		{
			throw new MissingMethodException("methodPtr");
		}
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&key);
		IntPtr exc = IntPtr.Zero;
		IntPtr ptr2 = IL2CPP.il2cpp_runtime_invoke(il2CppMethod, dic.Pointer, (void**)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			Il2CppInterop.Runtime.Il2CppException.RaiseExceptionIfNecessary(exc);
		}
		return Il2CppObjectPool.Get<TValue>(ptr2);
	}

	public static bool DictionaryTryGetValue<TKey, TValue>(this Dictionary<TKey, TValue> dic, TKey key, out TValue value) where TKey : unmanaged where TValue : Il2CppObjectBase
	{
		try
		{
			value = dic.DictionaryGetItem(key);
			return true;
		}
		catch (Exception)
		{
			value = null;
			return false;
		}
	}

	public static bool DictionaryContainsKey<TKey, TValue>(this Dictionary<TKey, TValue> dic, TKey key) where TKey : unmanaged where TValue : Il2CppObjectBase
	{
		try
		{
			dic.DictionaryGetItem(key);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
