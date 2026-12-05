using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

public class SuperDoomSqualour : MonoBehaviour
{
	public static int Buff { get; set; } = -1;

	public Squalour plant => gameObject.GetComponent<Squalour>();

	public SuperDoomSqualour()
		: base(ClassInjector.DerivedConstructorPointer<SuperDoomSqualour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperDoomSqualour(System.IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		((Plant)(object)plant).DisableDisMix();
	}

	public void SuperAttackZombie()
	{
		for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
		{
			Zombie val = Board.Instance.zombieArray[num];
			if (val != null && !val.isMindControlled)
			{
				if (Lawnf.TravelAdvanced((AdvBuff)Buff))
				{
					if (val != null && !((UnityEngine.Object)(object)val).IsDestroyed())
					{
						Board.Instance.boardAction.SetDoom(Mouse.Instance.GetColumnFromX(((UnityEngine.Object)(object)val).GameObject().transform.position.x), val.theZombieRow, false, default(Vector2), 1, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
						val.Die(2);
					}
				}
				else
				{
					if (val != null && !((UnityEngine.Object)(object)val).IsDestroyed())
					{
						val.TakeDamage((DamageType)10, 3600, (PlantType)(-1));
					}
					if (val != null && !((UnityEngine.Object)(object)val).IsDestroyed())
					{
						val.isDoom = true;
						val.doomWithPit = false;
						val.UpdateColor((Zombie.ZombieColor)4);
					}
				}
			}
		}
		Board.Instance.boardAction.SetDoom(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow, false, default(Vector2), 0, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
	}
}
