using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public struct CustomPlantData
{
	public int ID { get; set; }

	public PlantDataManager.PlantData PlantData { get; set; }

	public GameObject Prefab { get; set; }

	public GameObject Preview { get; set; }

	public List<(BulletType, List<GameObject?>)>? BulletList { get; set; }
}
