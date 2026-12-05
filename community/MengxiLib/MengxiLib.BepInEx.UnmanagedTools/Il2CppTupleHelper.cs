using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class Il2CppTupleHelper
{
	private static Lazy<MethodInfo> ReadGeneric = new Lazy<MethodInfo>(() => typeof(Unsafe).GetMethod("Read", BindingFlags.Static | BindingFlags.Public));

	private static Lazy<MethodInfo> PointerToValueGeneric = new Lazy<MethodInfo>(() => typeof(IL2CPP).GetMethod("PointerToValueGeneric", BindingFlags.Static | BindingFlags.Public));

	public static IntPtr CreateTuple(Type tupleType, params object[] items)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(tupleType);
		uint align = 0u;
		IntPtr intPtr = IL2CPP.il2cpp_alloc((uint)IL2CPP.il2cpp_class_value_size(nativeClassPointer, ref align));
		for (int i = 0; i < items.Length; i++)
		{
			object obj = items[i];
			IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(nativeClassPointer, $"Item{i + 1}");
			SetFieldValue(intPtr, field, obj, obj.GetType());
		}
		return intPtr;
	}

	public unsafe static void SetFieldValue(IntPtr tuple, IntPtr field, object value, Type type)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr? intPtr2 = null;
		if (type == typeof(string))
		{
			intPtr = IL2CPP.il2cpp_string_new((string)value);
		}
		else if (type.IsEnum)
		{
			long num = Convert.ToInt64(value);
			intPtr = (IntPtr)(&num);
		}
		else if (type.IsValueType)
		{
			intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(type));
			Marshal.StructureToPtr(value, intPtr2.Value, fDeleteOld: false);
			intPtr = intPtr2.Value;
		}
		else if (value is Il2CppObjectBase il2CppObjectBase)
		{
			intPtr = il2CppObjectBase.Pointer;
		}
		IL2CPP.il2cpp_field_set_value(tuple, field, (void*)intPtr);
		if (intPtr2.HasValue)
		{
			Marshal.FreeHGlobal(intPtr2.Value);
		}
	}

	public static object[] GetTupleValues(IntPtr tuple, Type tupleType, params Type[] itemTypes)
	{
		IntPtr nativeClassPointer = Il2CppClassPointerStore.GetNativeClassPointer(tupleType);
		object[] array = new object[itemTypes.Length];
		for (int i = 0; i < itemTypes.Length; i++)
		{
			IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(nativeClassPointer, $"Item{i + 1}");
			Type type = itemTypes[i];
			uint offset = IL2CPP.il2cpp_field_get_offset(field);
			array[i] = GetFieldValue(tuple, offset, type);
		}
		return array;
	}

	public unsafe static object GetFieldValue(IntPtr tuple, uint offset, Type type)
	{
		IntPtr intPtr = tuple + (int)offset;
		if (type == typeof(string))
		{
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)(void*)intPtr);
		}
		if (type.IsValueType)
		{
			return ReadGeneric.Value.MakeGenericMethod(type).Invoke(null, new object[1] { intPtr });
		}
		return PointerToValueGeneric.Value.MakeGenericMethod(type).Invoke(null, new object[3]
		{
			*(IntPtr*)(void*)intPtr,
			false,
			false
		});
	}
}
