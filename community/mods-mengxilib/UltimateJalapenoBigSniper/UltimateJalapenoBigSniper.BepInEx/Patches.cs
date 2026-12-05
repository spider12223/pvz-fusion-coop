using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoBigSniper.BepInEx;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch(typeof(Zombie), "Die")]
	private static class ZombieDiePatch
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return;
				}
				IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
				float time = Time.time;
				if (_countedZombieDeathByPtr.TryGetValue(pointer, out var value) && !(time - value >= 120f))
				{
					return;
				}
				_countedZombieDeathByPtr[pointer] = time;
				if (_countedZombieDeathByPtr.Count > 4096)
				{
					System.Collections.Generic.List<IntPtr> list = new System.Collections.Generic.List<IntPtr>();
					foreach (System.Collections.Generic.KeyValuePair<IntPtr, float> item in _countedZombieDeathByPtr)
					{
						if (time - item.Value > 120f)
						{
							list.Add(item.Key);
						}
					}
					foreach (IntPtr item2 in list)
					{
						_countedZombieDeathByPtr.Remove(item2);
					}
				}
				_zombieDeathCounter++;
				if (_zombieDeathCounter < 300)
				{
					return;
				}
				_zombieDeathCounter = 0;
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return;
				}
				foreach (Plant item3 in allPlants)
				{
					if (!((UnityEngine.Object)(object)item3 == null) && !item3.isCrashed && (int)item3.thePlantType == 5124)
					{
						UltimateJalapenoBigSniperComponent component = ((Component)(object)item3).GetComponent<UltimateJalapenoBigSniperComponent>();
						if (component != null)
						{
							component.AddEnergy(1);
						}
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	private static class PlantTakeDamageTrait1Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int damage, DamageType damageType, out int __state)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Invalid comparison between Unknown and I4
			__state = -1;
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed || damage <= 0)
				{
					return;
				}
				int thePlantHealth = __instance.thePlantHealth;
				bool flag = (int)__instance.thePlantType == 5124;
				if (flag)
				{
					__state = thePlantHealth;
				}
				UltimateBigSniper sourcePlant;
				if (UltimateJalapenoBigSniperComponent.IsEmergencyProtectionActive(__instance))
				{
					damage = 0;
				}
				else if (thePlantHealth > 0 && damage >= thePlantHealth && (!flag || !IsTrait1InvincibleActive(((Il2CppObjectBase)(object)__instance).Pointer)) && UltimateJalapenoBigSniperComponent.TryConsumeOneEnergyForEmergencyRescue(out sourcePlant))
				{
					damage = ((thePlantHealth > 1) ? (thePlantHealth - 1) : 0);
					UltimateJalapenoBigSniperComponent.QueueEmergencyRescueCast(sourcePlant);
				}
				else if ((int)__instance.thePlantType == 5124)
				{
					if (IsTrait1InvincibleActive(((Il2CppObjectBase)(object)__instance).Pointer))
					{
						damage = 0;
					}
					else
					{
						damage = 1;
					}
				}
			}
			catch
			{
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance, int __state)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Invalid comparison between Unknown and I4
			try
			{
				if (__state < 0 || (UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
				{
					return;
				}
				bool flag = UltimateJalapenoBigSniperComponent.IsEmergencyProtectionActive(__instance);
				bool flag2 = (int)__instance.thePlantType == 5124 && IsTrait1InvincibleActive(((Il2CppObjectBase)(object)__instance).Pointer);
				if (flag | flag2)
				{
					if (__instance.thePlantHealth != __state)
					{
						__instance.thePlantHealth = __state;
						try
						{
							__instance.UpdateText();
							return;
						}
						catch
						{
							return;
						}
					}
				}
				else
				{
					if ((int)__instance.thePlantType != 5124)
					{
						return;
					}
					int thePlantHealth = __instance.thePlantHealth;
					int num = __state - thePlantHealth;
					if (num <= 0)
					{
						return;
					}
					int frameCount = Time.frameCount;
					IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
					if (!_perFrameHpLossTakenByPlant.TryGetValue(pointer, out var value) || value.Item1 != frameCount)
					{
						value = (frameCount, 0);
					}
					int num2 = 1 - value.Item2;
					if (num2 <= 0)
					{
						__instance.thePlantHealth = __state;
						try
						{
							__instance.UpdateText();
							return;
						}
						catch
						{
							return;
						}
					}
					int num3 = Mathf.Min(num, num2);
					int num4 = __state - num3;
					if (__instance.thePlantHealth < num4)
					{
						__instance.thePlantHealth = num4;
						try
						{
							__instance.UpdateText();
						}
						catch
						{
						}
					}
					_perFrameHpLossTakenByPlant[pointer] = (frameCount, value.Item2 + num3);
				}
			}
			catch
			{
			}
			finally
			{
				UltimateJalapenoBigSniperComponent.FlushQueuedEmergencyRescueCast();
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	private static class TypeMgrUncrashablePlantPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(ref Plant plant, ref bool __result)
		{
			try
			{
				if ((UnityEngine.Object)(object)plant == null || plant.isCrashed)
				{
					return true;
				}
				if (UltimateJalapenoBigSniperComponent.IsEmergencyProtectionActive(plant))
				{
					__result = true;
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "ConsumeHealthIfHigh")]
	private static class UltimateBigSniperConsumeHealthPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateBigSniper __instance)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)((Plant)__instance).thePlantType != 5124)
				{
					return true;
				}
				int thePlantHealth = ((Plant)__instance).thePlantHealth;
				if (thePlantHealth > 2000)
				{
					((Plant)__instance).thePlantHealth = thePlantHealth - 1000;
					try
					{
						((Plant)__instance).FlashOnce();
					}
					catch
					{
					}
					try
					{
						((Plant)__instance).UpdateText();
					}
					catch
					{
					}
				}
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "Shoot1")]
	private static class UltimateBigSniperShoot1Patch
	{
		[HarmonyPrefix]
		private static void Prefix(UltimateBigSniper __instance, out int __state)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			__state = -1;
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 5124)
				{
					__state = ((Plant)__instance).thePlantHealth;
					_currentShootPlantPtr = ((Il2CppObjectBase)(object)__instance).Pointer;
					int num = Mathf.Max(1, __state);
					int num2 = Mathf.Max(1, ((Plant)__instance).thePlantMaxHealth);
					float num3 = ((num <= 500) ? 3f : (3f - 2f * (float)num / (float)num2));
					if (num3 <= 0.001f)
					{
						num3 = 0.001f;
					}
					_currentShootDamageScale = ((num <= 2000) ? 4f : (8000f / (float)num)) / num3;
					if (!_loggedShootPatchOnce)
					{
						_loggedShootPatchOnce = true;
					}
				}
			}
			catch
			{
				_currentShootPlantPtr = IntPtr.Zero;
				_currentShootDamageScale = 1f;
			}
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateBigSniper __instance, int __state)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5124)
				{
					return;
				}
				int num = ((__state > 0) ? __state : ((Plant)__instance).thePlantHealth);
				int num2 = ((num > 2000) ? (num - 1000) : num);
				if (((Plant)__instance).thePlantHealth != num2)
				{
					((Plant)__instance).thePlantHealth = num2;
					try
					{
						((Plant)__instance).FlashOnce();
					}
					catch
					{
					}
					try
					{
						((Plant)__instance).UpdateText();
					}
					catch
					{
					}
				}
				if (Core.Trait2ID < 0 || !Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID))
				{
					return;
				}
				try
				{
					if (UnityEngine.Random.Range(0f, 1f) < 0.01f)
					{
						UltimateJalapenoBigSniperComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoBigSniperComponent>();
						if (component != null)
						{
							component.AddEnergy(1);
						}
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			finally
			{
				_currentShootPlantPtr = IntPtr.Zero;
				_currentShootDamageScale = 1f;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "HitZombies")]
	private static class UltimateBigSniperHitZombiesPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateBigSniper __instance, out int __state)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			__state = -1;
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5124)
				{
					return true;
				}
				if (!HasVisibleLaser(__instance))
				{
					return false;
				}
				__state = ((Plant)__instance).thePlantHealth;
				int num = Mathf.Max(1, __state);
				int num2 = Mathf.Max(1, ((Plant)__instance).thePlantMaxHealth);
				float num3 = ((num <= 500) ? 3f : (3f - 2f * (float)num / (float)num2));
				if (num3 <= 0.001f)
				{
					num3 = 0.001f;
				}
				_currentHitDamageScale = ((num <= 2000) ? 4f : (8000f / (float)num)) / num3;
				_hitContextDepth++;
			}
			catch
			{
			}
			return true;
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateBigSniper __instance, int __state)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 5124 && __state > 0 && ((Plant)__instance).thePlantHealth != __state)
				{
					((Plant)__instance).thePlantHealth = __state;
					try
					{
						((Plant)__instance).UpdateText();
						return;
					}
					catch
					{
						return;
					}
				}
			}
			catch
			{
			}
			finally
			{
				_hitContextDepth = Mathf.Max(0, _hitContextDepth - 1);
				if (_hitContextDepth == 0)
				{
					_currentHitDamageScale = 1f;
				}
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "GetDamage")]
	private static class UltimateBigSniperGetDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateBigSniper __instance, int damage, ref int __result)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)((Plant)__instance).thePlantType != 5124)
				{
					return true;
				}
				if (((Plant)__instance).thePlantMaxHealth <= 1000)
				{
					__result = damage;
					return false;
				}
				int thePlantHealth = ((Plant)__instance).thePlantHealth;
				thePlantHealth = Mathf.Max(2000, thePlantHealth);
				float num = 8000f / (float)thePlantHealth;
				float f = (float)damage * num;
				__result = Mathf.Max(1, Mathf.RoundToInt(f));
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	private static class ZombieTakeDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Zombie __instance, DamageType theDamageType, ref int theDamage, PlantType reportType, ref bool fix)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Invalid comparison between Unknown and I4
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if (theDamage <= 0)
				{
					return true;
				}
				if ((int)reportType == -1)
				{
					return true;
				}
				if (_currentShootPlantPtr != IntPtr.Zero && _currentShootDamageScale > 0f && _currentShootDamageScale != 1f)
				{
					theDamage = Mathf.Max(1, Mathf.RoundToInt((float)theDamage * _currentShootDamageScale));
				}
				if (_hitContextDepth > 0 && _currentHitDamageScale > 0f && _currentHitDamageScale != 1f)
				{
					theDamage = Mathf.Max(1, Mathf.RoundToInt((float)theDamage * _currentHitDamageScale));
				}
				bool num = Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID);
				bool flag = (int)reportType == 5124 || _currentShootPlantPtr != IntPtr.Zero || _hitContextDepth > 0;
				if (num & flag)
				{
					try
					{
						__instance.KnockBack(2.2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
				}
				if (UltimateJalapenoBigSniperComponent.Global70_30Until > Time.time && (int)theDamageType != 6)
				{
					int num2 = theDamage;
					int num3 = (int)((float)num2 * 0.7f);
					if (num3 < 1)
					{
						num3 = 1;
					}
					int num4 = num2 - num3;
					theDamage = num3;
					if (num4 > 0)
					{
						try
						{
							((Entity)__instance).TakeDamage(num4, (IDamageMaker)null, (DamageType)6, reportType, true);
						}
						catch
						{
						}
					}
				}
				return true;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "OnClicked")]
	private static class UltimateBigSniperOnClickedPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateBigSniper __instance, Mouse mouse, ref bool __result)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)((Plant)__instance).thePlantType != 5124)
				{
					return true;
				}
				UltimateJalapenoBigSniperComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoBigSniperComponent>();
				if (component == null)
				{
					return true;
				}
				if (component.Energy <= 0)
				{
					return true;
				}
				if (!component.TryCastManualSkillByClick())
				{
					return true;
				}
				__result = true;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateBigSniper), "PlantShootUpdate")]
	private static class UltimateBigSniperPlantShootUpdateBypassAnimPatch
	{
		private static readonly BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private static FieldInfo FindField(Type t, string name)
		{
			while (t != null)
			{
				try
				{
					FieldInfo field = t.GetField(name, FieldFlags);
					if (field != null)
					{
						return field;
					}
				}
				catch
				{
				}
				t = t.BaseType;
			}
			return null;
		}

		[HarmonyPrefix]
		private static bool Prefix(UltimateBigSniper __instance, out object __state)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			__state = null;
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)((Plant)__instance).thePlantType != 5124)
				{
					return true;
				}
				try
				{
					IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
					float value2;
					if (((Plant)__instance).thePlantHealth <= 2000)
					{
						if (!_lowHpOriginalAttackIntervalByPlant.TryGetValue(pointer, out var value))
						{
							value = ((Plant)__instance).thePlantAttackInterval;
							_lowHpOriginalAttackIntervalByPlant[pointer] = value;
						}
						float num = (((Plant)__instance).thePlantAttackInterval = Mathf.Max(0.01f, value / 96f));
						if (((Plant)__instance).thePlantAttackCountDown > num)
						{
							((Plant)__instance).thePlantAttackCountDown = num;
						}
					}
					else if (_lowHpOriginalAttackIntervalByPlant.TryGetValue(pointer, out value2))
					{
						((Plant)__instance).thePlantAttackInterval = value2;
						_lowHpOriginalAttackIntervalByPlant.Remove(pointer);
					}
				}
				catch
				{
				}
				FieldInfo fieldInfo = FindField(((object)__instance).GetType(), "anim");
				if (fieldInfo == null)
				{
					return true;
				}
				object value3 = fieldInfo.GetValue(__instance);
				__state = value3;
				fieldInfo.SetValue(__instance, null);
			}
			catch
			{
			}
			return true;
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateBigSniper __instance, object __state)
		{
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && __state != null)
				{
					FieldInfo fieldInfo = FindField(((object)__instance).GetType(), "anim");
					if (fieldInfo != null)
					{
						fieldInfo.SetValue(__instance, __state);
					}
				}
			}
			catch
			{
			}
		}
	}

	private static int _zombieDeathCounter = 0;

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> _countedZombieDeathByPtr = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, (int, int)> _perFrameHpLossTakenByPlant = new System.Collections.Generic.Dictionary<IntPtr, (int, int)>();

	private static IntPtr _currentShootPlantPtr = IntPtr.Zero;

	private static float _currentShootDamageScale = 1f;

	private static int _hitContextDepth = 0;

	private static float _currentHitDamageScale = 1f;

	private static bool _loggedShootPatchOnce = false;

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> _lowHpOriginalAttackIntervalByPlant = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private static bool IsTrait1InvincibleActive(IntPtr plantPtr)
	{
		try
		{
			if (plantPtr == IntPtr.Zero)
			{
				return false;
			}
			if (!UltimateJalapenoBigSniperComponent.Trait1ReductionUntilByPlant.TryGetValue(plantPtr, out var value))
			{
				return false;
			}
			return Time.time <= value;
		}
		catch
		{
			return false;
		}
	}

	private static bool HasVisibleLaser(UltimateBigSniper plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).isCrashed)
			{
				return false;
			}
			Il2CppSystem.Collections.Generic.List<LineRenderer> allLasers = plant.allLasers;
			if (allLasers == null || allLasers.Count <= 0)
			{
				return false;
			}
			for (int i = 0; i < allLasers.Count; i++)
			{
				LineRenderer lineRenderer = allLasers[i];
				if (!(lineRenderer == null))
				{
					GameObject gameObject = lineRenderer.gameObject;
					if (!(gameObject == null) && gameObject.activeInHierarchy && lineRenderer.positionCount >= 2)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
