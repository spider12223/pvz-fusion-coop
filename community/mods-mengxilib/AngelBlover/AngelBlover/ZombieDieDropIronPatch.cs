using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace AngelBlover;

[HarmonyPatch(typeof(Zombie), "Die")]
public class ZombieDieDropIronPatch
{
	private static readonly System.Collections.Generic.HashSet<int> DroppedZombies = new System.Collections.Generic.HashSet<int>();

	[HarmonyPostfix]
	public static void Postfix(Zombie __instance, int reason)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
			if (DroppedZombies.Contains(instanceID) || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			bool flag = false;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null))
				{
					GameObject gameObject = ((Component)(object)item).gameObject;
					if (!(gameObject == null) && gameObject.activeInHierarchy && (int)item.thePlantType == 2014)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag && UnityEngine.Random.Range(0f, 1f) < 0.5f)
			{
				DropRandomIronItem(__instance);
				DroppedZombies.Add(instanceID);
				if (DroppedZombies.Count > 2048)
				{
					DroppedZombies.Clear();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[AngelBlover] 僵尸死亡掉落铁器时发生错误: " + ex.Message);
		}
	}

	private static void DropRandomIronItem(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int> { 4, 6, 7, 8, 41, 712 };
		int index = UnityEngine.Random.Range(0, list.Count);
		int num = list[index];
		Vector3 vector = ((((Component)(object)zombie).transform != null) ? ((Component)(object)zombie).transform.position : Vector3.zero);
		if (num == 712)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Items/PortalHeart"));
			if (gameObject != null && GameAPP.board != null)
			{
				gameObject.transform.SetParent(GameAPP.board.transform);
				gameObject.transform.position = vector;
			}
		}
		else
		{
			CreateItem.Instance.SetCoin(0, 0, num, 0, vector, false);
		}
	}
}
