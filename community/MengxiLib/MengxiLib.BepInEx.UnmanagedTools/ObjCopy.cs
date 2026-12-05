using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MengxiLib.MelonLoader.UnmanagedTools;

public static class ObjCopy
{
	public static void CopyFieldAndProp(object source, object target, IEnumerable<Type>? skipTypes = null, IEnumerable<string>? skipStrs = null)
	{
		if (source == null || target == null)
		{
			throw new ArgumentNullException("源对象和目标对象均不可为空。");
		}
		if (skipTypes == null)
		{
			skipTypes = new List<Type>();
		}
		if (skipStrs == null)
		{
			skipStrs = new List<string>();
		}
		Type type = source.GetType();
		Type type2 = target.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			FieldInfo field = type2.GetField(fieldInfo.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field.FieldType == fieldInfo.FieldType && !skipTypes.Contains(field.FieldType) && !skipStrs.Contains(field.Name) && !skipTypes.Contains(fieldInfo.FieldType) && !skipStrs.Contains(fieldInfo.Name))
			{
				object value = fieldInfo.GetValue(source);
				field.SetValue(target, value);
			}
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetIndexParameters().Length == 0 && propertyInfo.CanRead)
			{
				PropertyInfo property = type2.GetProperty(propertyInfo.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null && property.CanWrite && property.PropertyType == propertyInfo.PropertyType && !skipTypes.Contains(property.PropertyType) && !skipStrs.Contains(property.Name) && !skipTypes.Contains(propertyInfo.PropertyType) && !skipStrs.Contains(propertyInfo.Name))
				{
					object value2 = propertyInfo.GetValue(source);
					property.SetValue(target, value2);
				}
			}
		}
	}

	public static void CopyFieldAndPropTo(this object source, object target, IEnumerable<Type>? skipTypes = null, IEnumerable<string>? skipStrs = null)
	{
		CopyFieldAndProp(source, target, skipTypes, skipStrs);
	}
}
