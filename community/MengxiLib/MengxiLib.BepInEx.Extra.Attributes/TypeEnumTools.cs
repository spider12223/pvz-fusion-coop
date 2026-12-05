using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

namespace MengxiLib.MelonLoader.Extra.Attributes;

public static class TypeEnumTools
{
	public static Dictionary<TypeStruct.TypeEnum, Type> TypeMaps { get; set; } = new Dictionary<TypeStruct.TypeEnum, Type>
	{
		[TypeStruct.TypeEnum.OnClickData] = typeof(OnClickData),
		[TypeStruct.TypeEnum.SystemTypes] = typeof(SystemTypes)
	};

	public static Type GetTypeFromEnum(TypeStruct.TypeEnum typeEnum)
	{
		if (TypeMaps.TryGetValue(typeEnum, out Type value))
		{
			return value;
		}
		throw new KeyNotFoundException($"Not found type map of enum value {typeEnum}");
	}

	public static void AddOrUpdateEnumMap(TypeStruct.TypeEnum typeEnum, Type type)
	{
		TypeMaps[typeEnum] = type;
	}
}
