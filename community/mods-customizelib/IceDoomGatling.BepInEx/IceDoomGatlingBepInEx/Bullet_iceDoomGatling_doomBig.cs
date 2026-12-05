using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace IceDoomGatlingBepInEx;

public class Bullet_iceDoomGatling_doomBig : MonoBehaviour
{
	public static int Bullet_ID = 1903;

	public Bullet_doom bullet => ((Component)this).gameObject.GetComponent<Bullet_doom>();
}
