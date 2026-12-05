using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Extra.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class ResultAttribute : Attribute
{
	public Type Type { get; set; }

	public string Name { get; set; } = string.Empty;

	public GetterType Getter { get; set; } = GetterType.Property;

	public object? Instance { get; set; }

	public Access Access { get; set; } = Access.Static;

	public object? Result => AttributesTools.GetValue(Type, Name, Instance, Getter, Access);

	public ResultAttribute(TypeStruct.TypeEnum type, string name, GetterType getter = GetterType.Property)
		: this(GetTypeFromEnum(type), name, null, getter, Access.Static)
	{
	}

	public ResultAttribute(Type type, string name, GetterType getter = GetterType.Property)
		: this(type, name, null, getter, Access.Static)
	{
	}

	public ResultAttribute(Type type, string name, object? obj, GetterType getter = GetterType.Property)
		: this(type, name, obj, getter, Access.Instance)
	{
	}

	public ResultAttribute(Type type, string name, object? obj, GetterType getter, Access access)
	{
		Type = type;
		Name = name;
		Getter = getter;
		Instance = obj;
		Access = access;
	}

	public static Type GetTypeFromEnum(TypeStruct.TypeEnum typeEnum)
	{
		return TypeEnumTools.GetTypeFromEnum(typeEnum);
	}

	public static void AddOrUpdateEnumMap(TypeStruct.TypeEnum typeEnum, Type type)
	{
		TypeEnumTools.AddOrUpdateEnumMap(typeEnum, type);
	}
}
