using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader.ExtensionData.Basic;

public static class ExtensionData
{
	public static Dictionary<Type, Dictionary<string, object>> staticData { get; set; } = new Dictionary<Type, Dictionary<string, object>>();

	public static Dictionary<Type, Dictionary<object, Dictionary<string, object>>> instanceData { get; set; } = new Dictionary<Type, Dictionary<object, Dictionary<string, object>>>();

	public static object GetData(this Component component, string name)
	{
		if (component == null)
		{
			return null;
		}
		return component.gameObject.GetData(name);
	}

	public static T GetData<T>(this Component component, string name)
	{
		if (component == null)
		{
			return default;
		}
		try
		{
			object data = component.gameObject.GetData(name);
			return (data == null) ? default(T) : ((T)data);
		}
		catch (Exception ex)
		{
			CustomCore.CLogger.LogInfo("Error on convert type (at Get Extension Data), \nMessage   : " + ex.Message + "\nStackTrace: " + ex.StackTrace + "\n");
			return default;
		}
	}

	public static void SetData(this Component component, string name, object data)
	{
		if (!(component == null))
		{
			component.gameObject.SetData(name, data);
		}
	}

	public static object GetData(this GameObject gameObject, string name)
	{
		if (gameObject == null)
		{
			return null;
		}
		if (gameObject.TryGetComponent<ExtensionDataComponent>(out var component))
		{
			return component.GetData(name);
		}
		gameObject.AddComponent<ExtensionDataComponent>();
		return null;
	}

	public static T GetData<T>(this GameObject gameObject, string name)
	{
		if (gameObject == null)
		{
			return default;
		}
		try
		{
			object data = gameObject.GetData(name);
			return (data == null) ? default(T) : ((T)data);
		}
		catch (Exception ex)
		{
			CustomCore.CLogger.LogInfo("Error on convert type (at Get Extension Data), \nMessage   : " + ex.Message + "\nStackTrace: " + ex.StackTrace + "\n");
			return default;
		}
	}

	public static void SetData(this GameObject gameObject, string name, object data)
	{
		if (!(gameObject == null))
		{
			if (gameObject.TryGetComponent<ExtensionDataComponent>(out var component))
			{
				component.SetData(name, data);
			}
			else
			{
				gameObject.AddComponent<ExtensionDataComponent>().SetData(name, data);
			}
		}
	}

	public static object GetData<T>(string name)
	{
		return GetData(typeof(T), name);
	}

	public static TData GetData<TClass, TData>(string name)
	{
		return GetData<TData>(typeof(TClass), name);
	}

	public static object GetData(Type type, string name)
	{
		if (staticData.ContainsKey(type))
		{
			if (staticData[type].ContainsKey(name))
			{
				return staticData[type][name];
			}
			return null;
		}
		return null;
	}

	public static TData GetData<TData>(Type type, string name)
	{
		if (staticData.ContainsKey(type))
		{
			if (staticData[type].ContainsKey(name))
			{
				return (TData)staticData[type][name];
			}
			return default;
		}
		return default;
	}

	public static void SetData<T>(string name, object data)
	{
		SetData(typeof(T), name, data);
	}

	public static void SetData(Type type, string name, object data)
	{
		if (staticData.ContainsKey(type))
		{
			if (staticData[type].ContainsKey(name))
			{
				staticData[type][name] = data;
			}
			else
			{
				staticData[type].Add(name, data);
			}
		}
		else
		{
			staticData.Add(type, new Dictionary<string, object> { { name, data } });
		}
	}

	public static object GetData(this object obj, string name)
	{
		if (obj == null)
		{
			return null;
		}
		if (instanceData.ContainsKey(obj.GetType()) && instanceData[obj.GetType()].ContainsKey(obj) && instanceData[obj.GetType()][obj].ContainsKey(name))
		{
			return instanceData[obj.GetType()][obj][name];
		}
		return null;
	}

	public static T GetData<T>(this object obj, string name)
	{
		if (obj == null)
		{
			return default;
		}
		if (instanceData.ContainsKey(obj.GetType()) && instanceData[obj.GetType()].ContainsKey(obj) && instanceData[obj.GetType()][obj].ContainsKey(name))
		{
			return (T)instanceData[obj.GetType()][obj][name];
		}
		return default;
	}

	public static void SetData(this object obj, string name, object data)
	{
		if (obj == null)
		{
			return;
		}
		if (instanceData.ContainsKey(obj.GetType()))
		{
			if (instanceData[obj.GetType()].ContainsKey(obj))
			{
				if (instanceData[obj.GetType()][obj].ContainsKey(name))
				{
					instanceData[obj.GetType()][obj][name] = data;
				}
				else
				{
					instanceData[obj.GetType()][obj].Add(name, data);
				}
			}
			else
			{
				instanceData[obj.GetType()].Add(obj, new Dictionary<string, object> { { name, data } });
			}
		}
		else
		{
			instanceData.Add(obj.GetType(), new Dictionary<object, Dictionary<string, object>> { 
			{
				obj,
				new Dictionary<string, object> { { name, data } }
			} });
		}
	}

	public static void WriteMethod<T>(this T comp, string name, Action<T> action) where T : Component
	{
		comp.SetData(name, action);
	}

	public static void InvokeMethod<T>(this T comp, string name) where T : Component
	{
		comp.GetData<Action<T>>(name)(comp);
	}

	public static void WriteMethod(this GameObject comp, string name, Action<GameObject> action)
	{
		comp.SetData(name, action);
	}

	public static void InvokeMethod(this GameObject comp, string name)
	{
		comp.GetData<Action<GameObject>>(name)(comp);
	}
}
