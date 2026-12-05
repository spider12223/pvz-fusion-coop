using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SolarSpruce;

public class Bullet_shulkSolarSpruce : MonoBehaviour
{
	public static int BulletID = 1901;

	public Bullet_shulkLeaf_ultimate bullet => ((Component)this).gameObject.GetComponent<Bullet_shulkLeaf_ultimate>();

	public Bullet_shulkSolarSpruce()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_shulkSolarSpruce>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_shulkSolarSpruce(nint i)
		: base(i)
	{
	}

	public void Start()
	{
		((Bullet)bullet).maxHitCount = int.MaxValue;
	}
}
