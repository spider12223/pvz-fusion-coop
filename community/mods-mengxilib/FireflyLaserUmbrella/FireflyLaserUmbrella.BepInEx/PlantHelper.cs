using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

public static class PlantHelper
{
	public static Plant[] GetAllPlantsSafe()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return Array.Empty<Plant>();
		}
		try
		{
			return ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
		}
		catch
		{
			return Array.Empty<Plant>();
		}
	}
}
