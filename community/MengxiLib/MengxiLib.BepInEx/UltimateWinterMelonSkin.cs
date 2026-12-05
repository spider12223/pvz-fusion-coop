using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public class UltimateWinterMelonSkin : MonoBehaviour
{
	public UltimateWinterMelon plant;

	public void ResetSummon()
	{
		plant.summoning = false;
	}
}
