using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace WaterPot.BepInEx;

internal static class WaterPotRemovalHelper
{
	public static bool TryHandleShovelFallback()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		Mouse instance = Mouse.Instance;
		if ((UnityEngine.Object)(object)instance == null)
		{
			return false;
		}
		GameObject theItemOnMouse = instance.theItemOnMouse;
		if (theItemOnMouse == null || theItemOnMouse.name != "Shovel")
		{
			return false;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return false;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Plant val = null;
		Plant val2 = null;
		RaycastHit2D[] array2 = array;
		foreach (RaycastHit2D raycastHit2D in array2)
		{
			Collider2D collider = raycastHit2D.collider;
			if (collider == null || !collider.TryGetComponent<Plant>(out var component) || (UnityEngine.Object)(object)component == null)
			{
				continue;
			}
			if ((int)component.thePlantType == 2012)
			{
				if ((UnityEngine.Object)(object)val == null)
				{
					val = component;
				}
			}
			else if ((UnityEngine.Object)(object)val2 == null)
			{
				val2 = component;
			}
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return false;
		}
		try
		{
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val2.Die((Plant.DieReason)7);
			}
			else
			{
				val.Die((Plant.DieReason)7);
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("[WaterPot] Shovel fallback failed: " + ex.ToString());
			return false;
		}
	}
}
