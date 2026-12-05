using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

public class IceSplitPuff : MonoBehaviour
{
	private SplitPuff _plant;

	public static int PlantID = 5086;

	public SplitPuff plant => _plant ?? (_plant = gameObject.GetComponent<SplitPuff>());

	public void Awake()
	{
		if ((Object)(object)plant != null)
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.Find("Shoot");
			Transform transform2 = ((Component)(object)plant).gameObject.transform.Find("Shoot2");
			if (transform != null)
			{
				((Plant)plant).shoot = transform;
			}
			if (transform2 != null)
			{
				((Plant)plant).shoot2 = transform2;
			}
			((Plant)plant).isShort = true;
		}
	}
}
