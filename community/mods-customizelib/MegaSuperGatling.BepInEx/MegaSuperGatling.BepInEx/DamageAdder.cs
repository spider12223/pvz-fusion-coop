using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

public class DamageAdder : MonoBehaviour
{
	public Plant plant;

	public int oriDamage = 20;

	public void Update()
	{
		plant.attackDamage = oriDamage * 10;
	}
}
