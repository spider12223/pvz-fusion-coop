using Il2Cpp;
using MelonLoader;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class FireflyUmbrellaStartPatch
{
	public static bool Prefix(Plant __instance)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return false;
		}
		try
		{
			if (((Component)(object)__instance).gameObject == null || ((Component)(object)__instance).transform == null)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		if ((Object)(object)Board.Instance == null)
		{
			try
			{
				if ((int)__instance.thePlantType == 573)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
			return true;
		}
		try
		{
			if ((int)__instance.thePlantType != 573)
			{
				return true;
			}
		}
		catch
		{
			return false;
		}
		try
		{
			if (((Component)(object)__instance).gameObject == null || ((Component)(object)__instance).transform == null)
			{
				return false;
			}
			try
			{
				if (((Entity)__instance).axis == null)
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
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
				}
			}
			catch
			{
				try
				{
					((Entity)__instance).axis = ((Component)(object)__instance).transform;
				}
				catch
				{
					return false;
				}
			}
			if (__instance.shoot == null)
			{
				try
				{
					__instance.FindShoot(((Component)(object)__instance).transform);
				}
				catch
				{
				}
			}
			if ((Object)(object)((Entity)__instance).board == null && (Object)(object)Board.Instance != null)
			{
				((Entity)__instance).board = Board.Instance;
			}
			Umbrellaleaf val = (Umbrellaleaf)(object)((__instance is Umbrellaleaf) ? __instance : null);
			if ((Object)(object)val != null)
			{
				try
				{
					FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null && !(field.GetValue(val) is SortingGroup))
					{
						SortingGroup sortingGroup = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
						if (sortingGroup == null)
						{
							try
							{
								sortingGroup = ((Component)(object)__instance).gameObject.AddComponent<SortingGroup>();
							}
							catch
							{
								sortingGroup = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
							}
						}
						if (sortingGroup != null)
						{
							for (int i = 0; i < 3; i++)
							{
								try
								{
									field.SetValue(val, sortingGroup);
									if (field.GetValue(val) is SortingGroup)
									{
										break;
									}
								}
								catch
								{
									if (i < 2)
									{
										Thread.Sleep(10);
									}
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				__instance.invincible = false;
			}
			catch
			{
			}
			try
			{
				__instance.thePlantHealth = __instance.thePlantMaxHealth;
				try
				{
					__instance.UpdateText();
				}
				catch
				{
				}
			}
			catch
			{
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void Postfix(Plant __instance)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || ((Component)(object)__instance).gameObject == null || (Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			if ((int)__instance.thePlantType != 573)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		try
		{
			if (__instance.thePlantMaxHealth != 4000)
			{
				__instance.thePlantMaxHealth = 4000;
			}
			if (__instance.thePlantMaxHealth > 0)
			{
				__instance.thePlantHealth = __instance.thePlantMaxHealth;
				try
				{
					__instance.UpdateText();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
