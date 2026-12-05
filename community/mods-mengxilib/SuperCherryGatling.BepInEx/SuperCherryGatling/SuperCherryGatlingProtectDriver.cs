using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SuperCherryGatling;

internal class SuperCherryGatlingProtectDriver : MonoBehaviour
{
	private SuperSnowGatling Plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<SuperSnowGatling>();
			}
			catch
			{
				return null;
			}
		}
	}

	private void Update()
	{
		if (!SuperCherryGatlingExtra.EnableRightProtect)
		{
			return;
		}
		try
		{
			SuperSnowGatling plant = Plant;
			if (SuperCherryGatlingExtra.IsSuperActive(plant))
			{
				SuperCherryGatlingExtra.RestoreHealthToMax(SuperCherryGatlingExtra.FindRightNeighbour((Plant)(object)plant));
			}
		}
		catch
		{
		}
	}
}
