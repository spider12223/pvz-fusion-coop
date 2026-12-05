using Il2Cpp;
using MelonLoader;
using System;
using Il2CppTMPro;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

internal static class CustomTabLabel
{
	internal static void MarkPlants(GameObject tab)
	{
		try
		{
			Transform transform = tab.transform.FindChild("TextShadow");
			if (transform != null)
			{
				((TMP_Text)transform.gameObject.GetComponent<TextMeshProUGUI>()).text = "梦汐植物";
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void MarkZombies(GameObject tab)
	{
		try
		{
			foreach (TextMeshProUGUI componentsInChild in tab.GetComponentsInChildren<TextMeshProUGUI>())
			{
				if ((UnityEngine.Object)(object)componentsInChild != null)
				{
					((TMP_Text)componentsInChild).text = "梦汐僵尸";
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void MarkSelect(GameObject button)
	{
		try
		{
			Transform child = button.transform.GetChild(0);
			if (child != null)
			{
				((TMP_Text)child.gameObject.GetComponent<TextMeshProUGUI>()).text = "梦汐植物";
			}
		}
		catch (Exception)
		{
		}
	}
}
