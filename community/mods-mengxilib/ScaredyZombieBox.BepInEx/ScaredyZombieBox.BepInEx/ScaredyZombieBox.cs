using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace ScaredyZombieBox.BepInEx;

public class ScaredyZombieBox : MonoBehaviour
{
	public ScaredyShroom plant => gameObject.GetComponent<ScaredyShroom>();

	public ScaredyZombieBox()
		: base(ClassInjector.DerivedConstructorPointer<ScaredyZombieBox>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public ScaredyZombieBox(IntPtr i)
		: base(i)
	{
	}

	public void AnimScared()
	{
		CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)110, transform.position.x, false);
		UnityEngine.Object.Instantiate(GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(11)], transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, ((Component)(object)((Entity)plant).board).transform);
	}
}
