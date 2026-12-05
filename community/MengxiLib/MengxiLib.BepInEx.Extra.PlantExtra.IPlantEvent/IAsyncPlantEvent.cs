using Il2Cpp;
using MelonLoader;
using System.Threading.Tasks;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public interface IAsyncPlantEvent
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

	async Task DieEvent(Plant.DieReason reason, TriggerType trigger)
	{
	}

	async Task DieEventMustExecute(Plant.DieReason reason, TriggerType trigger)
	{
	}

	async Task OnClicked(Mouse mouse, TriggerType trigger)
	{
	}

	async Task OnClickedConfig(Mouse mouse, bool processOther, TriggerType trigger)
	{
	}

	async Task MouseEvent(Mouse mouse, MouseState state, MouseClick click, TriggerType trigger)
	{
	}

	async Task MouseEventMustExecute(Mouse mouse, MouseState state, MouseClick click, TriggerType trigger)
	{
	}

	async Task SetTargetByMouse(Mouse mouse, TriggerType trigger)
	{
	}

	async Task SetTargetByMouseBool(Mouse mouse, TriggerType trigger)
	{
	}

	async Task OnUpdate(TriggerType trigger)
	{
	}

	async Task OnUpdateMustExecute(TriggerType trigger)
	{
	}

	async Task OnFixedUpdate(TriggerType trigger)
	{
	}

	async Task OnFixedUpdateMustExecute(TriggerType trigger)
	{
	}

	async Task AttributeEvent(TriggerType trigger)
	{
	}

	async Task BeforeSerialized(SavePlantData data, TriggerType trigger)
	{
	}

	async Task AfterDeserialized(SavePlantData data, TriggerType trigger)
	{
	}
}
