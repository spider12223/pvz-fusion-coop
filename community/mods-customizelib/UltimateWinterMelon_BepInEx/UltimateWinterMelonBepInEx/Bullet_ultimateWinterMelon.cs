using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

public class Bullet_ultimateWinterMelon : MonoBehaviour
{
	public static int Bullet_ID = 1905;

	public Bullet_winterMelon bullet => ((Component)this).gameObject.GetComponent<Bullet_winterMelon>();
}
