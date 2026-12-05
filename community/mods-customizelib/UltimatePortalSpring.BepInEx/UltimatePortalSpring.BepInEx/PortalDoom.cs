using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

public class PortalDoom : MonoBehaviour
{
	public void Die()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
