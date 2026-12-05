using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ChaosDoom.BepInEx;

[HarmonyPatch]
public static class TheftFireDoomPatches
{
	[HarmonyPatch(typeof(Board), "Update")]
	public static class BoardUpdatePatch
	{
		private const float FreezeRefresh = 1f;

		[HarmonyPostfix]
		public static void Postfix(Board __instance)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return;
				}
				bool flag = false;
				Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
				if (allPlantsSafe != null)
				{
					Plant[] array = allPlantsSafe;
					foreach (Plant val in array)
					{
						if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 1734 && !val.isCrashed)
						{
							TheftFireDoomComponent component = ((Component)(object)val).GetComponent<TheftFireDoomComponent>();
							if (component != null && component.IsOverflowActive())
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					__instance.iceDoomFreezeTime = 1f;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	public static class PlantStartPatch_TheftFireDoom
	{
		private static System.Collections.Generic.Dictionary<Vector2, int> pendingSeedInheritance = new System.Collections.Generic.Dictionary<Vector2, int>();

		[HarmonyPostfix]
		public static void Postfix(Plant __instance)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Invalid comparison between Unknown and I4
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Invalid comparison between Unknown and I4
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)Board.Instance == null || ((int)__instance.thePlantType != 1734 && (int)__instance.thePlantType != 1733))
				{
					return;
				}
				Vector2 key = new Vector2(__instance.thePlantColumn, __instance.thePlantRow);
				if (pendingSeedInheritance.ContainsKey(key))
				{
					int num = pendingSeedInheritance[key];
					pendingSeedInheritance.Remove(key);
					Debug.Log($"[TheftFireDoom] 尝试继承火种数量: {num} 在位置 ({key.x}, {key.y})");
					if ((int)__instance.thePlantType == 1734)
					{
						TheftFireDoomComponent component = ((Component)(object)__instance).GetComponent<TheftFireDoomComponent>();
						if (component != null)
						{
							component.SetSeedCount(num);
							Debug.Log($"[TheftFireDoom] 成功继承火种数量到盗火毁灭菇: {num}");
						}
						else
						{
							Debug.LogWarning("[TheftFireDoom] 找不到TheftFireDoomComponent，延迟继承");
							((MonoBehaviour)(object)__instance).StartCoroutine(DelayedInheritSeed(__instance, num, isTheftFireDoom: true));
						}
					}
					else if ((int)__instance.thePlantType == 1733)
					{
						ChaosDoomComponent component2 = ((Component)(object)__instance).GetComponent<ChaosDoomComponent>();
						if (component2 != null)
						{
							FieldInfo field = typeof(ChaosDoomComponent).GetField("_seedCount", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field != null)
							{
								field.SetValue(component2, num);
								Debug.Log($"[TheftFireDoom] 成功继承火种数量到卡厄斯毁灭菇: {num}");
							}
						}
						else
						{
							Debug.LogWarning("[TheftFireDoom] 找不到ChaosDoomComponent，延迟继承");
							((MonoBehaviour)(object)__instance).StartCoroutine(DelayedInheritSeed(__instance, num, isTheftFireDoom: false));
						}
					}
				}
				if ((int)__instance.thePlantType == 1734 && ((Entity)__instance).anim != null)
				{
					((Entity)__instance).anim.SetTrigger("appear");
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[TheftFireDoom] 继承火种数量失败: " + ex.Message);
			}
		}

		[HideFromIl2Cpp]
		private static IEnumerator DelayedInheritSeed(Plant plant, int seedCount, bool isTheftFireDoom)
		{
			yield return null;
			try
			{
				if ((UnityEngine.Object)(object)plant == null || plant.isCrashed)
				{
					yield break;
				}
				if (isTheftFireDoom)
				{
					TheftFireDoomComponent component = ((Component)(object)plant).GetComponent<TheftFireDoomComponent>();
					if (component != null)
					{
						component.SetSeedCount(seedCount);
						Debug.Log("[TheftFireDoom] 延迟继承成功：盗火毁灭菇火种数量: " + seedCount);
					}
					yield break;
				}
				ChaosDoomComponent component2 = ((Component)(object)plant).GetComponent<ChaosDoomComponent>();
				if (component2 != null)
				{
					FieldInfo field = typeof(ChaosDoomComponent).GetField("_seedCount", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(component2, seedCount);
						Debug.Log("[TheftFireDoom] 延迟继承成功：卡厄斯毁灭菇火种数量: " + seedCount);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[TheftFireDoom] 延迟继承火种数量失败: " + ex.Message);
			}
		}

		public static void SetPendingSeedInheritance(Vector2 position, int seedCount)
		{
			pendingSeedInheritance[position] = seedCount;
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "CheckMix")]
	public static class CreatePlantCheckMixPatch_TheftFireDoom
	{
		private static int savedSeedCount;

		private static bool shouldInheritSeed;

		[HarmonyPrefix]
		public static void Prefix(int theColumn, int theRow, PlantType theUsedType)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Invalid comparison between Unknown and I4
			try
			{
				savedSeedCount = 0;
				shouldInheritSeed = false;
				if ((int)theUsedType != 1734 && (int)theUsedType != 31)
				{
					return;
				}
				Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(theColumn, theRow);
				if (list == null || list.Count <= 0)
				{
					return;
				}
				foreach (Plant item in list)
				{
					if (!((UnityEngine.Object)(object)item != null) || item.isCrashed || (int)item.thePlantType != 1734)
					{
						continue;
					}
					TheftFireDoomComponent component = ((Component)(object)item).GetComponent<TheftFireDoomComponent>();
					if (component != null)
					{
						int seedCount = component.GetSeedCount();
						if (seedCount > 0)
						{
							savedSeedCount = seedCount;
							shouldInheritSeed = true;
							Debug.Log($"[TheftFireDoom] Prefix: 保存盗火毁灭菇火种数量: {seedCount} 在位置 ({theColumn}, {theRow})");
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[TheftFireDoom] CheckMix Prefix 错误: " + ex.Message);
			}
		}

		[HarmonyPostfix]
		public static void Postfix(int theColumn, int theRow, PlantType theUsedType, ref Plant __result)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Invalid comparison between Unknown and I4
			try
			{
				if (!shouldInheritSeed || savedSeedCount <= 0 || !((UnityEngine.Object)(object)__result != null))
				{
					return;
				}
				Plant val = __result;
				if ((UnityEngine.Object)(object)val != null)
				{
					bool flag = false;
					if ((int)val.thePlantType == 1733 && ((int)theUsedType == 1734 || (int)theUsedType == 31))
					{
						flag = true;
					}
					if (flag)
					{
						Vector2 position = new Vector2(val.thePlantColumn, val.thePlantRow);
						PlantStartPatch_TheftFireDoom.SetPendingSeedInheritance(position, savedSeedCount);
						Debug.Log($"[TheftFireDoom] Postfix: 设置待继承火种数量: {savedSeedCount} 在位置 ({position.x}, {position.y})");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[TheftFireDoom] CheckMix Postfix 错误: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	public static class TypeMgrUncrashablePlantPatch_TheftFireDoom
	{
		[HarmonyPrefix]
		public static bool Prefix(ref Plant plant, ref bool __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 1734)
				{
					__result = true;
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[TheftFireDoom] TypeMgrUncrashablePlantPatch错误: " + ex.Message);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	public static class CreatePlantSetPlantPatch_TheftFireDoom
	{
		[HarmonyPrefix]
		public static void Prefix(int newColumn, int newRow, PlantType theSeedType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Invalid comparison between Unknown and I4
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Invalid comparison between Unknown and I4
			try
			{
				if ((int)theSeedType == 1733)
				{
					Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
					foreach (Plant val in allPlantsSafe)
					{
						if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 1734 && val.thePlantColumn == newColumn && val.thePlantRow == newRow && !val.isCrashed)
						{
							TheftFireDoomComponent component = ((Component)(object)val).GetComponent<TheftFireDoomComponent>();
							int num = ((component != null) ? component.GetSeedCount() : 0);
							Debug.Log($"[TheftFireDoom] 在SetPlant前保存盗火毁灭菇火种数量: {num} 在位置 ({newColumn}, {newRow})");
							PlantStartPatch_TheftFireDoom.SetPendingSeedInheritance(new Vector2(newColumn, newRow), num);
							break;
						}
					}
				}
				else
				{
					if ((int)theSeedType != 1734)
					{
						return;
					}
					Plant[] allPlantsSafe2 = PlantHelper.GetAllPlantsSafe();
					foreach (Plant val2 in allPlantsSafe2)
					{
						if (!((UnityEngine.Object)(object)val2 != null) || (int)val2.thePlantType != 1733 || val2.thePlantColumn != newColumn || val2.thePlantRow != newRow || val2.isCrashed)
						{
							continue;
						}
						ChaosDoomComponent component2 = ((Component)(object)val2).GetComponent<ChaosDoomComponent>();
						if (component2 != null)
						{
							FieldInfo field = typeof(ChaosDoomComponent).GetField("_seedCount", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field != null)
							{
								int num2 = (int)field.GetValue(component2);
								Debug.Log($"[TheftFireDoom] 在SetPlant前保存卡厄斯毁灭菇火种数量: {num2} 在位置 ({newColumn}, {newRow})");
								PlantStartPatch_TheftFireDoom.SetPendingSeedInheritance(new Vector2(newColumn, newRow), num2);
							}
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[TheftFireDoom] SetPlant补丁保存火种失败: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	public static class PlantCrashedPatch_TheftFireDoom
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
				{
					return true;
				}
				if ((int)__instance.thePlantType == 1734 && (UnityEngine.Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[TheftFireDoom] PlantCrashedPatch错误: " + ex.Message);
			}
			return true;
		}
	}

	private const int THEFT_FIRE_DOOM_ID = 1734;

	private const int CHAOS_DOOM_ID = 1733;

	private const int MARIGOLD_ID = 31;
}
