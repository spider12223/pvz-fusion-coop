using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MengxiLib.MelonLoader.Extra.Attributes;

public static class AttributesTools
{
	public static List<object?> GetMethodExtResults(Delegate box)
	{
		MethodInfo method = box.Method;
		List<object> list = new List<object>();
		object[] customAttributes = method.GetCustomAttributes(typeof(ResultAttribute), inherit: false);
		foreach (object obj in customAttributes)
		{
			list.Add(((ResultAttribute)obj).Result);
		}
		return list;
	}

	public static object? GetFieldValue(Type type, string name, object? obj)
	{
		FieldInfo field = type.GetField(name);
		if (field == null)
		{
			return null;
		}
		return field.GetValue(obj);
	}

	public static object? GetPropertyValue(Type type, string name, object? obj)
	{
		PropertyInfo property = type.GetProperty(name);
		if (property == null)
		{
			return null;
		}
		if (!property.CanRead)
		{
			throw new InvalidOperationException($"Property {name} on type {type} is not readable");
		}
		return property.GetValue(obj);
	}

	public static object? GetMethodValue(Type type, string name, object? obj, Access access)
	{
		BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
		switch (access)
		{
		case Access.Instance:
			bindingFlags |= BindingFlags.Instance;
			break;
		case Access.Static:
			bindingFlags |= BindingFlags.Static;
			break;
		}
		MethodInfo? method = type.GetMethod(name, bindingFlags);
		if (method == null)
		{
			throw new InvalidOperationException($"Can't find method {name} on type {type}");
		}
		return method.Invoke(obj, Array.Empty<object>());
	}

	public static object? GetValue(Type type, string name, object? obj, GetterType getter, Access access)
	{
		return getter switch
		{
			GetterType.Field => GetFieldValue(type, name, obj), 
			GetterType.Property => GetPropertyValue(type, name, obj), 
			GetterType.Method => GetMethodValue(type, name, obj, access), 
			_ => null, 
		};
	}
}
