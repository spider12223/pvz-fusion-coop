using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class ObjectPinner
{
	private static readonly List<GCHandle> handles = new List<GCHandle>();

	public static IntPtr PinObjectVal(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		GCHandle item = GCHandle.Alloc(value, GCHandleType.Pinned);
		handles.Add(item);
		return item.AddrOfPinnedObject();
	}

	public static IntPtr PinObjectRef(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		GCHandle item = GCHandle.Alloc(value, GCHandleType.Pinned);
		handles.Add(item);
		return item.AddrOfPinnedObject();
	}

	public static void Release()
	{
		foreach (GCHandle handle in handles)
		{
			if (handle.IsAllocated)
			{
				handle.Free();
			}
		}
		handles.Clear();
	}
}
