using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace IceDoomScaredyShroom.BepInEx;

public class IceDoomScaredyShroom : MonoBehaviour
{
	public IceScaredyShroom plant => gameObject.GetComponent<IceScaredyShroom>();

	public IceDoomScaredyShroom()
		: base(ClassInjector.DerivedConstructorPointer<IceDoomScaredyShroom>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public IceDoomScaredyShroom(System.IntPtr i)
		: base(i)
	{
	}

	public void AnimDoom()
	{
		Board.Instance.boardAction.SetDoom(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
		((Plant)plant).thePlantHealth = (int)((float)((Plant)plant).thePlantHealth / 3f);
		((Plant)plant).UpdateText();
	}

	public void SuperAnimShoot()
	{
		Transform transform = ((Component)(object)plant).transform.Find("Shoot");
		CreateBullet.Instance.SetBullet(transform.position.x + 0.1f, transform.position.y, ((Plant)plant).thePlantRow, (BulletType)24, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
		GameAPP.PlaySound(68, 0.5f, 1f);
	}
}
