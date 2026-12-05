using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace WildUltimateMelon.BepInEx;

public class Bullet_UltimateMelon : MonoBehaviour
{
	public static int Bullet_ID = 1667;

	public Bullet_ultimateMelon bullet => gameObject.GetComponent<Bullet_ultimateMelon>();
}
