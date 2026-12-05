using Il2Cpp;
using MelonLoader;
using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class MethodInvoke
{
	public static IntPtr GetBaseMethodPtr(Type baseType, string methodName, Type returnType, params Type[] paramTypes)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(baseType);
		if (nativeClassPointer == IntPtr.Zero)
		{
			throw new ArgumentException($"Base type {baseType} is not registered in Il2Cpp");
		}
		string returnTypeName = IL2CPP.RenderTypeName(returnType);
		string[] array = new string[paramTypes.Length];
		for (int i = 0; i < paramTypes.Length; i++)
		{
			array[i] = IL2CPP.RenderTypeName(paramTypes[i]);
		}
		return IL2CPP.GetIl2CppMethod(nativeClassPointer, isGeneric: false, methodName, returnTypeName, array);
	}

	public static IntPtr GetBaseGenericMethodPtr(Type baseType, string methodName, Type returnType, params Type[] paramTypes)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(baseType);
		if (nativeClassPointer == IntPtr.Zero)
		{
			throw new ArgumentException($"Base type {baseType} is not registered in Il2Cpp");
		}
		string returnTypeName = IL2CPP.RenderTypeName(returnType);
		string[] array = new string[paramTypes.Length];
		for (int i = 0; i < paramTypes.Length; i++)
		{
			array[i] = IL2CPP.RenderTypeName(paramTypes[i]);
		}
		return IL2CPP.GetIl2CppMethod(nativeClassPointer, isGeneric: true, methodName, returnTypeName, array);
	}

	public static IntPtr GetBaseMethodPtr(Type baseType, string methodName, string returnTypeName, params string[] paramTypeNames)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(baseType);
		if (nativeClassPointer == IntPtr.Zero)
		{
			throw new ArgumentException($"Base type {baseType} is not registered in Il2Cpp");
		}
		return IL2CPP.GetIl2CppMethod(nativeClassPointer, isGeneric: false, methodName, returnTypeName, paramTypeNames);
	}

	public static IntPtr GetBaseGenericMethodPtr(Type baseType, string methodName, string returnTypeName, params string[] paramTypeNames)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(baseType);
		if (nativeClassPointer == IntPtr.Zero)
		{
			throw new ArgumentException($"Base type {baseType} is not registered in Il2Cpp");
		}
		return IL2CPP.GetIl2CppMethod(nativeClassPointer, isGeneric: true, methodName, returnTypeName, paramTypeNames);
	}

	public static T InvokeBase<T>(IntPtr methodPtr, Il2CppObjectBase instance, Type returnType, object[] args)
	{
		return InvokeBase<T>(methodPtr, instance, returnType, args, new bool[args.Length]);
	}

	public static T InvokeBase<T>(IntPtr methodPtr, Il2CppObjectBase instance, Type returnType)
	{
		return InvokeBase<T>(methodPtr, instance, returnType, new object[0], new bool[0]);
	}

	public static void InvokeBase(IntPtr methodPtr, Il2CppObjectBase instance, object[] args)
	{
		InvokeBase<object>(methodPtr, instance, typeof(void), args, new bool[args.Length]);
	}

	public static void InvokeBase(IntPtr methodPtr, Il2CppObjectBase instance)
	{
		InvokeBase<object>(methodPtr, instance, typeof(void), new object[0], new bool[0]);
	}

	public static void InvokeBase(IntPtr methodPtr, Il2CppObjectBase instance, object[] args, bool[] isRefOrOut)
	{
		InvokeBase<object>(methodPtr, instance, typeof(void), args, isRefOrOut);
	}

	public unsafe static T InvokeBase<T>(IntPtr methodPtr, Il2CppObjectBase instance, Type returnType, object[] args, bool[] isRefOrOut)
	{
		void** ptr = null;
		IntPtr[] array = null;
		GCHandle[] array2 = null;
		try
		{
			if (args != null && args.Length != 0)
			{
				ptr = (void**)(void*)Marshal.AllocHGlobal(args.Length * IntPtr.Size);
				array = new IntPtr[args.Length];
				array2 = new GCHandle[args.Length];
				for (int i = 0; i < args.Length; i++)
				{
					if (args[i] == null)
					{
						ptr[i] = (void*)IntPtr.Zero;
						continue;
					}
					Type type = args[i].GetType();
					if (isRefOrOut != null && i < isRefOrOut.Length && isRefOrOut[i])
					{
						if (type.IsValueType)
						{
							array2[i] = GCHandle.Alloc(args[i], GCHandleType.Pinned);
							ptr[i] = (void*)array2[i].AddrOfPinnedObject();
							continue;
						}
						array[i] = Marshal.AllocHGlobal(IntPtr.Size);
						IntPtr val = IntPtr.Zero;
						if (type == typeof(string))
						{
							val = IL2CPP.ManagedStringToIl2Cpp((string)args[i]);
						}
						else if (typeof(Il2CppObjectBase).IsAssignableFrom(type))
						{
							val = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)args[i]);
						}
						Marshal.WriteIntPtr(array[i], val);
						ptr[i] = (void*)array[i];
					}
					else if (type == typeof(string))
					{
						ptr[i] = (void*)(array[i] = IL2CPP.ManagedStringToIl2Cpp((string)args[i]));
					}
					else if (typeof(Il2CppObjectBase).IsAssignableFrom(type))
					{
						ptr[i] = (void*)(array[i] = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)args[i]));
					}
					else if (type.IsValueType)
					{
						array2[i] = GCHandle.Alloc(args[i], GCHandleType.Pinned);
						IntPtr intPtr = array2[i].AddrOfPinnedObject();
						ptr[i] = (void*)intPtr;
					}
					else
					{
						ptr[i] = (void*)IntPtr.Zero;
					}
				}
			}
			IntPtr exc = IntPtr.Zero;
			IntPtr objectPointer = IL2CPP.il2cpp_runtime_invoke(methodPtr, instance?.Pointer ?? IntPtr.Zero, ptr, ref exc);
			if (exc != IntPtr.Zero)
			{
				Il2CppException.RaiseExceptionIfNecessary(exc);
			}
			if (isRefOrOut != null && args != null)
			{
				for (int j = 0; j < args.Length && j < isRefOrOut.Length; j++)
				{
					if (!isRefOrOut[j] || !(array[j] != IntPtr.Zero))
					{
						continue;
					}
					Type type2 = args[j].GetType();
					if (!type2.IsValueType)
					{
						IntPtr intPtr2 = Marshal.ReadIntPtr(array[j]);
						if (type2 == typeof(string))
						{
							args[j] = IL2CPP.Il2CppStringToManaged(intPtr2);
						}
						else if (typeof(Il2CppObjectBase).IsAssignableFrom(type2))
						{
							args[j] = IL2CPP.PointerToValueGeneric<object>(intPtr2, isFieldPointer: false, valueTypeWouldBeBoxed: false);
						}
					}
					else if (array2[j].IsAllocated)
					{
						args[j] = Marshal.PtrToStructure(array2[j].AddrOfPinnedObject(), type2);
					}
				}
			}
			if (returnType != null && returnType != typeof(void))
			{
				return IL2CPP.PointerToValueGeneric<T>(objectPointer, isFieldPointer: false, valueTypeWouldBeBoxed: false);
			}
			return default;
		}
		finally
		{
			if (array != null)
			{
				IntPtr[] array3 = array;
				foreach (IntPtr intPtr3 in array3)
				{
					if (intPtr3 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr3);
					}
				}
			}
			if (array2 != null)
			{
				GCHandle[] array4 = array2;
				for (int k = 0; k < array4.Length; k++)
				{
					GCHandle gCHandle = array4[k];
					if (gCHandle.IsAllocated)
					{
						gCHandle.Free();
					}
				}
			}
			if (ptr != null)
			{
				Marshal.FreeHGlobal((IntPtr)ptr);
			}
		}
	}

	public static string MakeRef(this string str)
	{
		return str + "&";
	}

	public static string MakeOut(this string str)
	{
		return str + "&";
	}
}
