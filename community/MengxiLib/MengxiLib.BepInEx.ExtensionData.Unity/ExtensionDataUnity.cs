using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MengxiLib.MelonLoader.ExtensionData.Unity;

public static class ExtensionDataUnity
{
	public static ExtDataRef<T> GetOrInitData<T>(this Object obj, string name, T defaultValue = default(T))
	{
		ExtDataRef<T> data = obj.GetData<T>(name);
		if (data.val == null)
		{
			obj.SetData(name, defaultValue);
		}
		return data;
	}

	public static ExtDataRef<T> GetData<T>(this Object obj, string name)
	{
		if (obj is GameObject obj2)
		{
			return obj2.GetData<T>(name);
		}
		if (obj is Component obj3)
		{
			return obj3.GetData<T>(name);
		}
		return null;
	}

	public static ExtDataRef<T> GetOrInitData<T>(this GameObject obj, string name, T defaultValue = default(T))
	{
		ExtDataRef<T> data = obj.GetData<T>(name);
		if (data.val == null)
		{
			obj.SetData(name, defaultValue);
		}
		return data;
	}

	public static ExtDataRef<T> GetData<T>(this GameObject obj, string name)
	{
		return new ExtDataRef<T>(obj, name);
	}

	public static ExtDataRef<T> GetOrInitData<T>(this Component obj, string name, T defaultValue = default(T))
	{
		ExtDataRef<T> data = obj.GetData<T>(name);
		if (data.val == null)
		{
			obj.SetData(name, defaultValue);
		}
		return data;
	}

	public static ExtDataRef<T> GetData<T>(this Component obj, string name)
	{
		return new ExtDataRef<T>(obj, name);
	}

	public static void SetData(this Object obj, string name, object value)
	{
		if (obj is GameObject obj2)
		{
			obj2.SetData(name, value);
		}
		if (obj is Component obj3)
		{
			obj3.SetData(name, value);
		}
	}

	public static void SetData(this GameObject obj, string name, object value)
	{
		obj.GetOrAddComponent<DataComponent>().SetData(name, value);
	}

	public static void SetData(this Component obj, string name, object value)
	{
		obj.gameObject.GetOrAddComponent<DataComponent>().SetData(name, value);
	}
}
