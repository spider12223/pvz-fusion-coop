using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace PuffHypnoSuperGatling.BepInEx;

public class Bullet_puffHypnoPea : MonoBehaviour
{
	public static int BulletID = 1922;

	public static int ParticleID = 800;

	public Bullet_puffPea bullet => ((Component)this).gameObject.GetComponent<Bullet_puffPea>();
}
