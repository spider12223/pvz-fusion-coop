using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace UltimateMachineStar;

public static class MachineStarBulletUtil
{
	public static void SafeInitBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				bullet.board = Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			bullet.InitData();
		}
		catch
		{
		}
		try
		{
			MachineStarBulletMover machineStarBulletMover = ((Component)(object)bullet).gameObject.GetComponent<MachineStarBulletMover>() ?? ((Component)(object)bullet).gameObject.AddComponent<MachineStarBulletMover>();
			machineStarBulletMover.bullet = bullet;
			float z = ((Component)(object)bullet).transform.eulerAngles.z;
			if (Mathf.Abs(z) < 0.01f || Mathf.Abs(z - 360f) < 0.01f)
			{
				machineStarBulletMover.velocity = Vector2.right * machineStarBulletMover.speed;
				return;
			}
			float f = (z - 90f) * ((float)Math.PI / 180f);
			machineStarBulletMover.velocity = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * machineStarBulletMover.speed;
		}
		catch
		{
		}
	}
}
