using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader;

public struct CustomClickCardOnPlant
{
	public enum TriggerType
	{
		All,
		CardOnly,
		GloveOnly
	}

	public bool BlockFusion { get; set; }

	public TriggerType Trigger { get; set; }

	public bool SaveOrigin { get; set; }

	public CustomClickCardOnPlant()
	{
		BlockFusion = false;
		Trigger = TriggerType.All;
		SaveOrigin = false;
		BlockFusion = false;
		Trigger = TriggerType.All;
		SaveOrigin = false;
	}
}
