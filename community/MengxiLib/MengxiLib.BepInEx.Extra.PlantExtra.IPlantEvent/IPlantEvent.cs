using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public interface IPlantEvent
{
	Component? Component
	{
		get
		{
			if (this is Component result)
			{
				return result;
			}
			return null;
		}
	}

	void DieEvent(Plant.DieReason reason, TriggerType trigger)
	{
	}

	void DieEventMustExecute(Plant.DieReason reason, TriggerType trigger)
	{
	}

	bool OnClicked(Mouse mouse, TriggerType trigger)
	{
		return false;
	}

	OnClickData OnClickedConfig(Mouse mouse, bool processOther, TriggerType trigger)
	{
		return new OnClickData();
	}

	void MouseEvent(Mouse mouse, MouseState state, MouseClick click, TriggerType trigger)
	{
	}

	void MouseEventMustExecute(Mouse mouse, MouseState state, MouseClick click, TriggerType trigger)
	{
	}

	void SetTargetByMouse(Mouse mouse, TriggerType trigger)
	{
	}

	bool SetTargetByMouseBool(Mouse mouse, TriggerType trigger)
	{
		return true;
	}

	void OnUpdate(TriggerType trigger)
	{
	}

	void OnUpdateMustExecute(TriggerType trigger)
	{
	}

	void OnFixedUpdate(TriggerType trigger)
	{
	}

	void OnFixedUpdateMustExecute(TriggerType trigger)
	{
	}

	void AttributeEvent(TriggerType trigger)
	{
	}

	void BeforeSerialized(SavePlantData data, TriggerType trigger)
	{
	}

	void AfterDeserialized(SavePlantData data, TriggerType trigger)
	{
	}
}
