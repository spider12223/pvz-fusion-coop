using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public class MouseBehaviour : MonoBehaviour
{
	public static MouseBehaviour Instance;

	public Mouse mouse;

	public void Awake()
	{
		Instance = this;
		mouse = Mouse.Instance;
	}

	[HideFromIl2Cpp]
	public void ProcMouse(TriggerType trigger)
	{
		List<Plant> allPlants = Lawnf.GetAllPlants();
		MouseClick[] values = Enum.GetValues<MouseClick>();
		foreach (MouseClick click in values)
		{
			ProcState(allPlants, click, trigger);
		}
	}

	[HideFromIl2Cpp]
	public void ProcState(List<Plant> plants, MouseClick click, TriggerType trigger)
	{
		if (Input.GetMouseButtonUp((int)click))
		{
			foreach (Plant plant in plants)
			{
				PlantEvent.MouseEvent((Component)(object)plant, mouse, MouseState.Up, click, trigger);
			}
		}
		if (Input.GetMouseButton((int)click))
		{
			foreach (Plant plant2 in plants)
			{
				PlantEvent.MouseEvent((Component)(object)plant2, mouse, MouseState.Hold, click, trigger);
			}
		}
		if (Input.GetMouseButtonDown((int)click))
		{
			foreach (Plant plant3 in plants)
			{
				PlantEvent.MouseEvent((Component)(object)plant3, mouse, MouseState.Down, click, trigger);
			}
		}
	}
}
