using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem;
using UnityEngine;

namespace HypnoDoomEmperor.BepInEx;

public class Bullet_PaperDoomZ95_BigDoom : MonoBehaviour
{
	public bool flag;

	public Bullet bullet => gameObject.GetComponent<Bullet>();

	private void Update()
	{
		if (flag || bullet.hitCount <= 0)
		{
			return;
		}
		foreach (Collider2D item in Physics2D.OverlapCircleAll(((Component)(object)bullet).transform.position, 0.5f))
		{
			if (item != null && item.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
			{
				MyExpolde();
				break;
			}
		}
		flag = !flag;
		try
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		catch (System.Exception)
		{
		}
	}

	public void MyExpolde()
	{
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(25, ((Component)(object)bullet).transform.position, bullet.theBulletRow, true);
		Board.Instance.boardAction.CreateCherryExplode((Vector2)((Component)(object)bullet).transform.position, bullet.theBulletRow, (CherryBombType)0, 1800, (PlantType)0, (Il2CppSystem.Action<Zombie>)null, true);
	}
}
