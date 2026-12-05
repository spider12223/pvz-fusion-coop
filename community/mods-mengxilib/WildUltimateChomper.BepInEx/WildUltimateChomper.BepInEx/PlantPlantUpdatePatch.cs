using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(Plant), "PlantUpdate")]
public static class PlantPlantUpdatePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || ((Component)(object)__instance).gameObject == null)
		{
			return true;
		}
		try
		{
			try
			{
				if (((Component)(object)__instance).gameObject.tag == "Preview")
				{
					return true;
				}
			}
			catch
			{
			}
			PlantType thePlantType;
			try
			{
				thePlantType = __instance.thePlantType;
			}
			catch
			{
				return true;
			}
			if ((int)thePlantType == 5187)
			{
				try
				{
					UltimateChomper component = ((Component)(object)__instance).GetComponent<UltimateChomper>();
					if ((Object)(object)component != null)
					{
						if (((Plant)component).shoot == null)
						{
							Transform transform = ((Component)(object)component).transform.FindChild("Shoot");
							if (transform == null)
							{
								transform = ((Component)(object)component).transform.FindChild("shoot");
							}
							if (transform != null)
							{
								((Plant)component).shoot = transform;
							}
							else
							{
								GameObject gameObject = new GameObject("Shoot");
								gameObject.transform.SetParent(((Component)(object)component).transform);
								gameObject.transform.localPosition = Vector3.zero;
								((Plant)component).shoot = gameObject.transform;
							}
						}
						if (((Entity)component).axis == null)
						{
							Transform transform2 = ((Component)(object)component).transform.FindChild("Axis");
							if (transform2 == null)
							{
								transform2 = ((Component)(object)component).transform.FindChild("axis");
							}
							if (transform2 != null)
							{
								((Entity)component).axis = transform2;
							}
							else
							{
								((Entity)component).axis = ((((Plant)component).shoot != null) ? ((Plant)component).shoot : ((Component)(object)component).transform);
							}
						}
						if (((Entity)component).axis == null)
						{
							((Entity)component).axis = ((((Plant)component).shoot != null) ? ((Plant)component).shoot : ((Component)(object)component).transform);
						}
					}
				}
				catch
				{
				}
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
