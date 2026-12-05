using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace DoroCatBepInEx;

public class Bullet_doroCat : MonoBehaviour
{
	public static int BulletID = 1900;

	public Bullet_cactus bullet => ((Component)this).gameObject.GetComponent<Bullet_cactus>();

	public Bullet_doroCat()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_doroCat>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_doroCat(nint i)
		: base(i)
	{
	}
}
