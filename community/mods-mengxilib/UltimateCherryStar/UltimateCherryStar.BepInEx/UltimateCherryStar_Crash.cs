using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCherryStar.BepInEx;

[HarmonyPatch(typeof(BigStar), "Crash")]
public class UltimateCherryStar_Crash
{
	[HarmonyPrefix]
	private static bool Prefix(BigStar __instance)
	{
		if (!((Component)(object)__instance).gameObject.name.Contains("UltimateCherryStartMeteorite"))
		{
			return true;
		}
		try
		{
			Vector3 position = ((Component)(object)__instance).gameObject.transform.position;
			int rowFromY = Mouse.Instance.GetRowFromY(position.x, position.y);
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(49, position, rowFromY, true);
			DamageAllZombies(1800);
			CreateScatterBullets(position, rowFromY);
			UnityEngine.Object.Destroy(((Component)(object)__instance).gameObject);
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateCherryStar] 大流星坠落处理失败: " + ex.Message);
			if ((UnityEngine.Object)(object)__instance != null && ((Component)(object)__instance).gameObject != null)
			{
				UnityEngine.Object.Destroy(((Component)(object)__instance).gameObject);
			}
		}
		return false;
	}

	private static void CreateScatterBullets(Vector3 centerPos, int centerRow)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				Debug.LogError("[UltimateCherryStar] Board.Instance 或 CreateBullet.Instance 为空");
				return;
			}
			for (int i = 0; i < 5; i++)
			{
				float num = (float)(i + 1) * 0.5f;
				for (int j = 0; j < 360; j += 10)
				{
					float f = (float)j * ((float)Math.PI / 180f);
					Vector3 vector = new Vector3(centerPos.x + Mathf.Cos(f) * num, centerPos.y + Mathf.Sin(f) * num, 0f);
					Bullet val = CreateBullet.Instance.SetBullet(vector.x, vector.y, centerRow, (BulletType)UltimateCherryStar.BulletID, (BulletMoveWay)3, false);
					if ((UnityEngine.Object)(object)val != null)
					{
						((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, j);
						val.Damage = 20;
						val.fromType = (PlantType)UltimateCherryStar.PlantID;
						continue;
					}
					Debug.LogWarning($"[UltimateCherryStar] 创建子弹失败: 位置=({vector.x}, {vector.y}), 子弹ID={UltimateCherryStar.BulletID}");
				}
			}
			Debug.Log($"[UltimateCherryStar] 成功创建 {180} 个散射子弹");
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateCherryStar] 创建散射子弹失败: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private static void DamageAllZombies(int damage)
	{
		Board instance = Board.Instance;
		List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			Zombie val = list[num];
			if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
			{
				try
				{
					val.BodyTakeDamage(damage);
				}
				catch (Exception ex)
				{
					Debug.LogError("[UltimateCherryStar] 对僵尸造成伤害失败: " + ex.Message);
				}
			}
		}
	}
}
