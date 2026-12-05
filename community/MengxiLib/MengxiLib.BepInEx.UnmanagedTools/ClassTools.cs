using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class ClassTools
{
	public const string Void = "System.Void";

	public unsafe static IntPtr Call(IntPtr method, IntPtr obj, params Il2CppMethodArg[] args)
	{
		void** ptr = null;
		GCHandle[] array = new GCHandle[args.Length];
		try
		{
			List<int> list = new List<int>();
			if (args != null && args.Length != 0)
			{
				ptr = (void**)(void*)Marshal.AllocHGlobal(args.Length * IntPtr.Size);
				for (int i = 0; i < args.Length; i++)
				{
					ptr[i] = (void*)PinObject(args[i].value, out var handle);
					if (handle.HasValue)
					{
						array[i] = handle.Value;
					}
					if (args[i].reference)
					{
						list.Add(i);
					}
				}
			}
			IntPtr exc = IntPtr.Zero;
			IntPtr result = IL2CPP.il2cpp_runtime_invoke(method, obj, ptr, ref exc);
			if (args != null && args.Length != 0)
			{
				foreach (int item in list)
				{
					if (item < args.Length)
					{
						Type type = args[item].GetType();
						if (type.IsValueType && array.Length < item && array[item].IsAllocated)
						{
							args[item].value = Marshal.PtrToStructure(array[item].AddrOfPinnedObject(), type);
						}
						else if (type == typeof(string))
						{
							args[item].value = IL2CPP.Il2CppStringToManaged((IntPtr)ptr[item]);
						}
						else if (typeof(Il2CppObjectBase).IsAssignableFrom(type))
						{
							args[item].value = IL2CPP.PointerToValueGeneric<object>((IntPtr)ptr[item], isFieldPointer: false, valueTypeWouldBeBoxed: false);
						}
					}
				}
			}
			if (exc != IntPtr.Zero)
			{
				Il2CppException.RaiseExceptionIfNecessary(exc);
			}
			return result;
		}
		finally
		{
			if (ptr != null)
			{
				Marshal.FreeHGlobal((IntPtr)ptr);
			}
			GCHandle[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				GCHandle gCHandle = array2[j];
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}
	}

	private static IntPtr PinObject(object? obj, out GCHandle? handle)
	{
		handle = null;
		if (obj == null)
		{
			return IntPtr.Zero;
		}
		Type type = obj.GetType();
		if (type.IsValueType)
		{
			handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
			return handle.Value.AddrOfPinnedObject();
		}
		if (type == typeof(string))
		{
			return IL2CPP.ManagedStringToIl2Cpp((string)obj);
		}
		if (typeof(Il2CppObjectBase).IsAssignableFrom(type))
		{
			return IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)obj);
		}
		return IntPtr.Zero;
	}

	private static object UnboxPtrToObject(IntPtr ptr)
	{
		return null;
	}
}
