using Il2Cpp;
using MelonLoader;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Umbrellaleaf), "BlockOver")]
public static class FireflyUmbrellaBlockOverPatch
{
	public static bool Prefix(Umbrellaleaf __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null && (int)((Plant)__instance).thePlantType != 573)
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
			FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && !(field.GetValue(__instance) is SortingGroup))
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
				if (!(sortingGroup != null))
				{
					return false;
				}
				bool flag = false;
				for (int i = 0; i < 10; i++)
				{
					try
					{
						field.SetValue(__instance, sortingGroup);
						if (field.GetValue(__instance) is SortingGroup)
						{
							flag = true;
							break;
						}
					}
					catch
					{
						if (i < 9)
						{
							Thread.Sleep(5);
						}
					}
				}
				if (!flag)
				{
					try
					{
						sortingGroup.sortingLayerName = "Default";
						sortingGroup.sortAtRoot = false;
						return false;
					}
					catch
					{
						return false;
					}
				}
			}
			bool flag2 = false;
			if (field != null)
			{
				if (!(field.GetValue(__instance) is SortingGroup))
				{
					SortingGroup sortingGroup2 = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
					if (sortingGroup2 == null)
					{
						try
						{
							sortingGroup2 = ((Component)(object)__instance).gameObject.AddComponent<SortingGroup>();
						}
						catch
						{
							sortingGroup2 = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
						}
					}
					if (!(sortingGroup2 != null))
					{
						return false;
					}
					for (int j = 0; j < 10; j++)
					{
						try
						{
							field.SetValue(__instance, sortingGroup2);
							if (field.GetValue(__instance) is SortingGroup)
							{
								flag2 = true;
								break;
							}
						}
						catch
						{
							if (j < 9)
							{
								Thread.Sleep(5);
							}
						}
					}
					if (!flag2)
					{
						try
						{
							sortingGroup2.sortingLayerName = "Default";
							sortingGroup2.sortAtRoot = false;
							return false;
						}
						catch
						{
							return false;
						}
					}
				}
				else
				{
					flag2 = true;
				}
				if (!flag2)
				{
					return false;
				}
				if ((Object)(object)__instance != null)
				{
					try
					{
						if (((Entity)__instance).axis == null)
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
					}
					catch
					{
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
				}
				return true;
			}
			return false;
		}
		catch
		{
			try
			{
				GameObject gameObject = ((Component)(object)__instance).gameObject;
				SortingGroup sortingGroup3 = ((gameObject != null) ? gameObject.GetComponent<SortingGroup>() : null);
				if (sortingGroup3 == null && ((Component)(object)__instance).gameObject != null)
				{
					try
					{
						sortingGroup3 = ((Component)(object)__instance).gameObject.AddComponent<SortingGroup>();
					}
					catch
					{
					}
				}
				if (sortingGroup3 != null)
				{
					try
					{
						sortingGroup3.sortAtRoot = false;
						return false;
					}
					catch
					{
						return false;
					}
				}
			}
			catch
			{
			}
			return false;
		}
	}

	public static void Postfix(Umbrellaleaf __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null && (int)((Plant)__instance).thePlantType != 573)
		{
			return;
		}
		try
		{
			FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field != null))
			{
				return;
			}
			object value = field.GetValue(__instance);
			if (value != null && value is SortingGroup)
			{
				return;
			}
			SortingGroup sortingGroup = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				try
				{
					sortingGroup = ((Component)(object)__instance).gameObject.AddComponent<SortingGroup>();
				}
				catch
				{
					return;
				}
			}
			if (!(sortingGroup != null))
			{
				return;
			}
			for (int i = 0; i < 5; i++)
			{
				try
				{
					field.SetValue(__instance, sortingGroup);
					if (field.GetValue(__instance) is SortingGroup)
					{
						break;
					}
				}
				catch
				{
					if (i < 4)
					{
						Thread.Sleep(10);
					}
				}
			}
			try
			{
				if (!(field.GetValue(__instance) is SortingGroup))
				{
					try
					{
						field.SetValue(__instance, sortingGroup);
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
		catch
		{
		}
	}
}
