using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithSomeThing")]
public static class MouseLeftClickWithSomeThingPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Mouse __instance)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)__instance.theCardOnMouse == null || Camera.main == null)
			{
				return true;
			}
			CardUI component = ((Component)(object)__instance.theCardOnMouse).GetComponent<CardUI>();
			if ((UnityEngine.Object)(object)component == null || component.theSeedType != 3)
			{
				return true;
			}
			foreach (RaycastHit2D item in Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero))
			{
				if (!(item.collider == null))
				{
					Plant component2 = item.collider.GetComponent<Plant>();
					if (!((UnityEngine.Object)(object)component2 == null) && !component2.isCrashed && (int)component2.thePlantType == 5120)
					{
						component2.Recover(32000f, (DamageType)0, true, false);
						component2.UpdateText();
						SummonHypnoLandSubmarine(component2);
						TriggerBothGlobalEffects(component2);
						TryConsumeCard(component, __instance);
						return false;
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			BasePlugin instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(42, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[SuperMachineObsidianJalapeno] 点击坚果卡逻辑失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	private static void SummonHypnoLandSubmarine(Plant plant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)CreateZombie.Instance == null) && !(((Entity)plant).axis == null))
			{
				float x = ((Entity)plant).axis.position.x;
				Zombie val = CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)211, x, true);
				if (!((UnityEngine.Object)(object)val == null))
				{
					val.theHealth = System.Math.Max(1, plant.thePlantHealth / 3);
					val.theMaxHealth = val.theHealth;
				}
			}
		}
		catch
		{
		}
	}

	private static void TriggerBothGlobalEffects(Plant plant)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)((Entity)plant).board == null || ((Entity)plant).axis == null)
		{
			return;
		}
		int num = ((plant.attackDamage > 0) ? plant.attackDamage : 1800);
		Board board = ((Entity)plant).board;
		Vector3 position = ((Entity)plant).axis.position;
		Vector2 vector = new Vector2(position.x, position.y);
		try
		{
			for (int i = 0; i < board.rowNum; i++)
			{
				board.boardAction.CreateFireLine(i, num, false, false, true, (Il2CppSystem.Action<Zombie>)null, plant.thePlantType);
			}
		}
		catch
		{
			for (int j = 0; j < board.rowNum; j++)
			{
				foreach (Zombie item in board.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == j)
					{
						((Entity)item).TakeDamage(num, (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
						item.SetJalaed();
					}
				}
			}
		}
		try
		{
			board.boardAction.CreateFreeze(vector, 4f, true);
		}
		catch
		{
			foreach (Zombie item2 in board.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item2 == null))
				{
					item2.SetFreeze(4f, 0);
				}
			}
		}
	}

	private static void TryConsumeCard(CardUI card, Mouse mouse)
	{
		try
		{
			card.UseOnce();
		}
		catch
		{
		}
		try
		{
			card.PutDown();
		}
		catch
		{
		}
		try
		{
			mouse.theCardOnMouse = null;
		}
		catch
		{
		}
		try
		{
			if (mouse.theItemOnMouse != null)
			{
				UnityEngine.Object.Destroy(mouse.theItemOnMouse);
				mouse.theItemOnMouse = null;
			}
		}
		catch
		{
		}
	}
}
