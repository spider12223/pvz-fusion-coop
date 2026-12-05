using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;

namespace MengxiLib.MelonLoader;

public static class SkinMgr
{
	public static Dictionary<(PlantType pt, int index), Assembly> SkinScripts = new Dictionary<(PlantType, int), Assembly>();

	public static bool IsPlantSkinEnable(PlantType plantType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.EnableSkin.ContainsKey(plantType))
		{
			return CustomCore.EnableSkin[plantType];
		}
		CustomCore.EnableSkin.Add(plantType, value: false);
		return false;
	}

	public static void AddScript(PlantType pt, int index, string script)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Assembly cSharpScript = null; // skin scripts are not compiled in this port
		if (cSharpScript != null)
		{
			SkinScripts[(pt, index)] = cSharpScript;
		}
	}

	public static void RunScript(PlantType pt, int index, string name)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (SkinScripts.TryGetValue((pt, index), out Assembly value))
		{
			// skin scripts are not run in this port
		}
	}
}
