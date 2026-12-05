using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine;

namespace UltimateChomperSpike.BepInEx;

public static class Combat
{
	public const float AttackRadius = 0.9f;

	internal static bool IsOurs(Plant plant)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (plant != null)
		{
			return (int)plant.thePlantType == 5246;
		}
		return false;
	}

	public static void DoAttack(Plant plant, UltimateChomperSpikeComponent comp)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (plant == null || ((Entity)plant).axis == null || (UnityEngine.Object)(object)Board.Instance == null || Board.Instance.boardAction == null)
		{
			return;
		}
		int num = ((!(comp != null)) ? 1 : comp.ExplodeTimes);
		int num2 = ((comp != null) ? comp.ConsumeLegendBonus() : 0);
		int num3 = 1800 + num2;
		if (num2 > 0)
		{
			Core.Log?.LogInfo("[战神刺] 「我是传奇」附加攻击力 +" + num2 + "（本次爆炸伤害 " + num3 + "）");
		}
		for (int i = 0; i < num; i++)
		{
			try
			{
				Board.Instance.boardAction.CreateCherryExplode((Vector2)((Entity)plant).axis.transform.position, plant.thePlantRow, (CherryBombType)0, num3, plant.thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
			}
			catch (System.Exception ex)
			{
				Core.Log?.LogWarning("[战神刺] 樱桃爆炸失败: " + ex.Message);
			}
		}
		try
		{
			ScreenShake.shakeDuration = 0.15f;
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(40, 0.5f, 1f);
		}
		catch
		{
		}
		if (comp != null)
		{
			CountSpecialHits(plant, comp);
		}
	}

	public static void CountSpecialHits(Plant plant, UltimateChomperSpikeComponent comp)
	{
		try
		{
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(((Entity)plant).axis.position.x, ((Entity)plant).axis.position.y), 0.9f);
			if (il2CppReferenceArray == null)
			{
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if ((object)item == null)
				{
					continue;
				}
				Zombie component = item.GetComponent<Zombie>();
				if (component == null || component.theZombieRow != plant.thePlantRow || !hashSet.Add(((UnityEngine.Object)(object)component).GetInstanceID()))
				{
					continue;
				}
				bool flag = CarUtil.IsCarZombie(component);
				bool flag2 = HealthUtil.IsBelowHalfHealth(component);
				if (!flag && !flag2)
				{
					continue;
				}
				comp.SwallowHitCount++;
				Core.Log?.LogInfo("[战神刺] 特殊命中 " + comp.SwallowHitCount + "/" + comp.RequiredSwallowHits + "（车类=" + flag + " 半血=" + flag2 + "）");
				if (comp.SwallowHitCount >= comp.RequiredSwallowHits)
				{
					if (SwallowUtil.TrySwallow(plant, comp, component))
					{
						comp.SwallowHitCount = 0;
					}
					else
					{
						Core.Log?.LogInfo("[战神刺] 计数已满，但该目标不可吞（Boss/巨人/领袖/车/我方僵尸），保留计数等待可吞目标（B 方案：车只计数不吞）");
					}
					break;
				}
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] 命中统计失败: " + ex.Message);
		}
	}
}
