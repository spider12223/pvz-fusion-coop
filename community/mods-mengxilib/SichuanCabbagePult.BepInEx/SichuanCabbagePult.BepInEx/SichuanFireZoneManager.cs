using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

internal static class SichuanFireZoneManager
{
	private struct FireZone
	{
		public int Column;

		public int Row;

		public float ExpireAt;
	}

	private static readonly System.Collections.Generic.List<FireZone> ActiveZones = new System.Collections.Generic.List<FireZone>();

	internal static void AddZone(int column, int row, Vector3 worldPos)
	{
		ActiveZones.Add(new FireZone
		{
			Column = column,
			Row = row,
			ExpireAt = Time.time + 1.5f
		});
		SpawnVisual(worldPos);
	}

	internal static void Tick()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveZones.Count == 0)
		{
			return;
		}
		if ((int)GameAPP.theGameStatus != 0)
		{
			ActiveZones.Clear();
			return;
		}
		float time = Time.time;
		for (int num = ActiveZones.Count - 1; num >= 0; num--)
		{
			if (time >= ActiveZones[num].ExpireAt)
			{
				ActiveZones.RemoveAt(num);
			}
		}
		if (ActiveZones.Count == 0)
		{
			return;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			foreach (Zombie item in allZombies)
			{
				if ((Object)(object)item == null || item.isMindControlled || item.theHealth <= 0)
				{
					continue;
				}
				int num2;
				try
				{
					num2 = ((((Entity)item).axis != null) ? Lawnf.GetColumnFromX(((Entity)item).axis.position.x) : (-1));
				}
				catch
				{
					continue;
				}
				int theZombieRow = item.theZombieRow;
				for (int i = 0; i < ActiveZones.Count; i++)
				{
					FireZone fireZone = ActiveZones[i];
					if (fireZone.Row == theZombieRow && fireZone.Column == num2)
					{
						item.BodyTakeDamage(100);
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void SpawnVisual(Vector3 worldPos)
	{
		if (Core.FirePrefabTemplate == null)
		{
			return;
		}
		try
		{
			Transform parent = (((Object)(object)Board.Instance != null) ? ((Component)(object)Board.Instance).transform : null);
			GameObject gameObject = Object.Instantiate(Core.FirePrefabTemplate, worldPos, Quaternion.identity, parent);
			if (gameObject != null)
			{
				Object.Destroy(gameObject, 1.5f);
			}
		}
		catch
		{
		}
	}
}
