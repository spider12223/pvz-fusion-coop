using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace ThunderCreeper;

public class ThunderCreeper : MonoBehaviour
{
	public static int PlantID = -2030;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	private void Update()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			((Plant)plant).Die((Plant.DieReason)0);
		}
	}
}
