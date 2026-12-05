using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace PuffSuperGatling.BepInEx;

public class PuffSuperGatling : MonoBehaviour
{
	public static int PlantID = 1907;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0);
		((Plant)plant).isShort = true;
	}
}
