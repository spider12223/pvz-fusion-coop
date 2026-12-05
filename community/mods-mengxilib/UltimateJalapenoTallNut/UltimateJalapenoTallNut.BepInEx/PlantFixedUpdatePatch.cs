using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

public static class PlantFixedUpdatePatch
{
	private const float AirCheckInterval = 0.2f;

	private static readonly Dictionary<IntPtr, float> NextAirCheckTimeByPlant = new Dictionary<IntPtr, float>();

	public static void Postfix(Plant __instance)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed || (int)__instance.thePlantType != 5111 || (UnityEngine.Object)(object)Board.Instance == null || ((Entity)__instance).axis == null)
			{
				return;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (NextAirCheckTimeByPlant.TryGetValue(pointer, out var value) && !(realtimeSinceStartup >= value))
			{
				return;
			}
			NextAirCheckTimeByPlant[pointer] = realtimeSinceStartup + 0.2f;
			Vector3 position = ((Entity)__instance).axis.position;
			Vector2 point = new Vector2(position.x, position.y + 0.5f);
			float radius = 1f;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(point, radius, ((Entity)__instance).zombieLayer.m_Mask);
			if (il2CppReferenceArray == null)
			{
				return;
			}
			bool flag = false;
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if (item == null)
				{
					continue;
				}
				Zombie component = item.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled && TypeMgr.IsAirZombie(component.theZombieType) && Math.Abs(component.theZombieRow - __instance.thePlantRow) <= 1)
				{
					flag = true;
					try
					{
						component.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
				}
			}
			if (flag)
			{
				UltimateJalapenoTallNutComponent component2 = ((Component)(object)__instance).GetComponent<UltimateJalapenoTallNutComponent>();
				if (component2 != null)
				{
					component2.AddEnergy(1);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] PlantFixedUpdatePatch错误: " + ex.Message);
		}
	}
}
