using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

public class IceDoublePuff : MonoBehaviour
{
	private PeaShooter _plant;

	public static int PlantID = 5085;

	public PeaShooter plant => _plant ?? (_plant = gameObject.GetComponent<PeaShooter>());

	public void Awake()
	{
		if ((Object)(object)plant != null)
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.Find("Shoot");
			if (transform != null)
			{
				((Plant)plant).shoot = transform;
			}
			((Plant)plant).isShort = true;
		}
	}
}
