using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(LaserUmbrella), "DieEventMustExecute")]
public static class FireflyUmbrellaDieEventPatch
{
	public static bool Prefix(LaserUmbrella __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType != 573)
		{
			return true;
		}
		try
		{
			if (((Component)(object)__instance).gameObject == null || !((Component)(object)__instance).gameObject.activeInHierarchy)
			{
				return false;
			}
			if (((Component)(object)__instance).transform == null)
			{
				return false;
			}
			if ((UnityEngine.Object)(object)__instance != null)
			{
				try
				{
					if (((Entity)__instance).axis == null && ((Component)(object)__instance).transform != null)
					{
						try
						{
							Transform transform = ((Component)(object)__instance).transform.Find("axis");
							if (transform == null)
							{
								((Entity)__instance).axis = ((Component)(object)__instance).transform;
							}
							else
							{
								((Entity)__instance).axis = transform;
							}
						}
						catch
						{
							if (((Component)(object)__instance).transform != null)
							{
								((Entity)__instance).axis = ((Component)(object)__instance).transform;
							}
						}
					}
					if (((Entity)__instance).axis == null && ((Component)(object)__instance).transform != null)
					{
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
					if (((Entity)__instance).axis == null)
					{
						return false;
					}
					if ((UnityEngine.Object)(object)((Entity)__instance).board == null && (UnityEngine.Object)(object)Board.Instance != null)
					{
						((Entity)__instance).board = Board.Instance;
					}
					if (((Plant)__instance).shoot == null && ((Component)(object)__instance).transform != null)
					{
						try
						{
							((Plant)(object)__instance).FindShoot(((Component)(object)__instance).transform);
						}
						catch
						{
						}
					}
				}
				catch
				{
					if ((UnityEngine.Object)(object)__instance != null && (((Entity)__instance).axis == null || ((Component)(object)__instance).transform == null))
					{
						return false;
					}
				}
			}
			try
			{
				FieldInfo field = typeof(LaserUmbrella).GetField("theLight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					object value = field.GetValue(__instance);
					if (value == null)
					{
						Array value2 = Array.CreateInstance(typeof(LineRenderer), 0);
						try
						{
							field.SetValue(__instance, value2);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void Postfix(LaserUmbrella __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance != null) || (int)((Plant)__instance).thePlantType != 573)
		{
			return;
		}
		try
		{
			if (((Plant)__instance).thePlantHealth > 0)
			{
				((Plant)__instance).thePlantHealth = 0;
			}
			if (((Component)(object)__instance).gameObject != null)
			{
				_ = ((Component)(object)__instance).gameObject.activeInHierarchy;
			}
		}
		catch
		{
		}
	}
}
