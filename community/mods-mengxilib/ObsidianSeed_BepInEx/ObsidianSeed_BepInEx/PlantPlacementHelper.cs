using Il2Cpp;
using MelonLoader;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace ObsidianSeed_BepInEx;

internal static class PlantPlacementHelper
{
	internal static bool TrySetPlant(int col, int row, PlantType plantType)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CreatePlant instance = CreatePlant.Instance;
			if ((Object)(object)instance == null)
			{
				return false;
			}
			MethodInfo[] array = (from m in typeof(CreatePlant).GetMethods(BindingFlags.Instance | BindingFlags.Public)
				where m.Name == "SetPlant"
				orderby m.GetParameters().Length descending
				select m).ToArray();
			if (array.Length == 0)
			{
				return false;
			}
			MethodInfo[] array2 = array;
			foreach (MethodInfo method in array2)
			{
				if (TryInvokeSetPlant(instance, method, col, row, plantType))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool TryInvokeSetPlant(CreatePlant instance, MethodInfo method, int col, int row, PlantType plantType)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ParameterInfo[] parameters = method.GetParameters();
		object[] parameters2;
		switch (parameters.Length)
		{
		case 8:
			if (!MatchesSetPlant8(parameters))
			{
				return false;
			}
			parameters2 = new object[8]
			{
				col,
				row,
				plantType,
				null,
				default(Vector2),
				false,
				true,
				null
			};
			break;
		case 7:
			if (!MatchesSetPlant7(parameters))
			{
				return false;
			}
			parameters2 = new object[7]
			{
				col,
				row,
				plantType,
				null,
				default(Vector2),
				false,
				true
			};
			break;
		case 4:
			if (!MatchesSetPlant4(parameters))
			{
				return false;
			}
			parameters2 = new object[4] { col, row, plantType, true };
			break;
		case 3:
			if (!MatchesSetPlant3(parameters))
			{
				return false;
			}
			parameters2 = new object[3] { col, row, plantType };
			break;
		default:
			return false;
		}
		method.Invoke(instance, parameters2);
		return true;
	}

	private static bool MatchesSetPlant3(ParameterInfo[] parameters)
	{
		if (parameters[0].ParameterType == typeof(int) && parameters[1].ParameterType == typeof(int))
		{
			return parameters[2].ParameterType == typeof(PlantType);
		}
		return false;
	}

	private static bool MatchesSetPlant4(ParameterInfo[] parameters)
	{
		if (MatchesSetPlant3(parameters))
		{
			return parameters[3].ParameterType == typeof(bool);
		}
		return false;
	}

	private static bool MatchesSetPlant7(ParameterInfo[] parameters)
	{
		if (parameters[0].ParameterType == typeof(int) && parameters[1].ParameterType == typeof(int) && parameters[2].ParameterType == typeof(PlantType) && parameters[3].ParameterType == typeof(Plant) && parameters[4].ParameterType == typeof(Vector2) && parameters[5].ParameterType == typeof(bool))
		{
			return parameters[6].ParameterType == typeof(bool);
		}
		return false;
	}

	private static bool MatchesSetPlant8(ParameterInfo[] parameters)
	{
		if (MatchesSetPlant7(parameters))
		{
			return parameters[7].ParameterType == typeof(Plant);
		}
		return false;
	}
}
