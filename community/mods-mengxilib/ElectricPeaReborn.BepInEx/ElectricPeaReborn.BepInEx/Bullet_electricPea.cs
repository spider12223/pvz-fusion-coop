using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace ElectricPeaReborn.BepInEx;

public class Bullet_electricPea : MonoBehaviour
{
	public Bullet bullet => gameObject.GetComponent<Bullet>();

	public Bullet_electricPea()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_electricPea>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_electricPea(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		gameObject.GetComponent<BoxCollider2D>().enabled = false;
	}

	public void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0)
		{
			bullet.normalSpeed = 3f;
			Vector3 position = ((Component)(object)bullet).transform.position;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 1.5f))
			{
				if ((object)item != null && !item.IsDestroyed() && item.TryGetComponent<Zombie>(out var component) && component != null && !component.isMindControlled && !((UnityEngine.Object)(object)component).IsDestroyed())
				{
					component.TakeDamage(DmgType.Normal, bullet.Damage, (PlantType)(-1));
					GameAPP.PlaySound(UnityEngine.Random.RandomRange(0, 3), 0.5f, 1f);
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(53, new Vector3(((Entity)component).axis.position.x, ((Entity)component).axis.position.y + 0.5f, ((Entity)component).axis.position.z), component.theZombieRow, true);
					if (Lawnf.TravelAdvanced((AdvBuff)ElectricPea.Buff))
					{
						component.BodyTakeDamage((int)(0.05 * (double)(component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth)));
					}
				}
			}
		}
		gameObject.GetComponent<BoxCollider2D>().enabled = false;
	}
}
