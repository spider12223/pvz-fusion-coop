using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

public class GarlicSuperGatling : MonoBehaviour
{
	public static ID ParticleID = ((ID)(1918));

	public static ID PlantID = ((ID)(1918));

	public SuperSnowGatling plant => ((Component)this).gameObject.GetComponent<SuperSnowGatling>();

	public void Awake()
	{
		if (!((Object)((Component)plant).gameObject).name.StartsWith("GarlicSuperGatlingPrefabSkin2"))
		{
			((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
		}
		else
		{
			((Plant)plant).shoot = ((Component)plant).gameObject.transform.FindChild("GatlingPea_head/Shoot");
		}
	}

	static GarlicSuperGatling()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
