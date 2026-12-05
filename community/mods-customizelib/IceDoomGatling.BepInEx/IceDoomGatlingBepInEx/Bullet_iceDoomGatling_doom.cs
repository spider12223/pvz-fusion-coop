using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace IceDoomGatlingBepInEx;

public class Bullet_iceDoomGatling_doom : MonoBehaviour
{
	public static int Bullet_ID = 1902;

	public Bullet_doom bullet => ((Component)this).gameObject.GetComponent<Bullet_doom>();
}
