using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace FireSuperGatling_BepInEx;

public class FireSuperGatling : MonoBehaviour
{
	public static int PlantID = 1901;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.FindChild("GatlingPea_head/Shoot");
	}
}
