using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;

namespace MengxiLib.MelonLoader;

public class JsonSkinObject
{
	public Dictionary<int, int> CustomBulletType { get; set; } = new Dictionary<int, int>();

	public CustomPlantData CustomPlantData { get; set; }

	public CustomPlantAlmanac PlantAlmanac { get; set; }

	public CustomTypeMgrExtraSkin TypeMgrExtraSkin { get; set; }
}
