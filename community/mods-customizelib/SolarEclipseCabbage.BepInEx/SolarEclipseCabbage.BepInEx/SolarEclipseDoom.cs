using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

public class SolarEclipseDoom : MonoBehaviour
{
	public void Die()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
