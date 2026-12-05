using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

public class BigPortalSunNutComponent : MonoBehaviour
{
	public static int PlantID => 5088;

	public BigWallNut plant => gameObject.GetComponent<BigWallNut>();

	public BigPortalSunNutComponent(nint ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
	}
}
