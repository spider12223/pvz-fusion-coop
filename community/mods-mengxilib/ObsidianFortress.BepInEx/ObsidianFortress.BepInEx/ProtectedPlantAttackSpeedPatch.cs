using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

[HarmonyPatch]
public static class ProtectedPlantAttackSpeedPatch
{
	private class PlantBoostTimer
	{
		public float timer;

		public bool isBoosted;
	}

	private class PlantOriginalState
	{
		public float originalAnimSpeed = 1f;

		public float? originalAttackInterval;

		public float? originalPlantAttackInterval;

		public float? originalShooterAttackInterval;

		public Dictionary<string, float> originalFieldValues = new Dictionary<string, float>();
	}

	private const float BoostInterval = 10f;

	private const float BoostDuration = 5f;

	private static Dictionary<Plant, PlantBoostTimer> plantBoostTimers = new Dictionary<Plant, PlantBoostTimer>();

	private static Dictionary<Plant, PlantOriginalState> plantOriginalStates = new Dictionary<Plant, PlantOriginalState>();

	private static bool cachedHasObsidianFortress = false;

	private static int lastCheckFrame = -1;

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "Start")]
	public static void PlantStartPostfix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType != 2029 && IsProtectedByObsidianFortress(__instance) && !plantBoostTimers.ContainsKey(__instance))
			{
				plantBoostTimers[__instance] = new PlantBoostTimer();
				plantBoostTimers[__instance].timer = 0f;
				plantBoostTimers[__instance].isBoosted = true;
				RecordOriginalState(__instance);
				ApplyComprehensiveAttackSpeed(__instance);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] PlantStartPostfix 执行失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private static Plant[] GetAllPlantsOnBoard()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return Array.Empty<Plant>();
		}
		try
		{
			return ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
		}
		catch
		{
			return Array.Empty<Plant>();
		}
	}

	public static void PlantUpdatePostfix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType == 2029)
			{
				return;
			}
			if (IsProtectedByObsidianFortress(__instance))
			{
				if (!plantBoostTimers.ContainsKey(__instance))
				{
					plantBoostTimers[__instance] = new PlantBoostTimer();
					plantBoostTimers[__instance].timer = 0f;
					plantBoostTimers[__instance].isBoosted = true;
					if (!plantOriginalStates.ContainsKey(__instance))
					{
						RecordOriginalState(__instance);
					}
					ApplyComprehensiveAttackSpeed(__instance);
				}
				PlantBoostTimer plantBoostTimer = plantBoostTimers[__instance];
				plantBoostTimer.timer += Time.deltaTime;
				bool flag = plantBoostTimer.timer % 10f < 5f;
				if (plantBoostTimer.isBoosted != flag)
				{
					plantBoostTimer.isBoosted = flag;
					if (flag)
					{
						if (!plantOriginalStates.ContainsKey(__instance))
						{
							RecordOriginalState(__instance);
						}
						ApplyComprehensiveAttackSpeed(__instance);
					}
					else
					{
						RestorePlantOriginalState(__instance);
					}
				}
				if (plantBoostTimer.isBoosted)
				{
					FieldInfo field = ((object)__instance).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(__instance, 0f);
					}
					FieldInfo field2 = ((object)__instance).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field2 != null)
					{
						field2.SetValue(__instance, 0f);
					}
					ModifyAllAttackIntervalFields(__instance);
					EnsureAttackSpeedBoost(__instance);
				}
				return;
			}
			if (plantBoostTimers.ContainsKey(__instance))
			{
				if (plantBoostTimers[__instance].isBoosted)
				{
					RestorePlantOriginalState(__instance);
				}
				plantBoostTimers.Remove(__instance);
			}
			if (plantOriginalStates.ContainsKey(__instance))
			{
				plantOriginalStates.Remove(__instance);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] PlantUpdatePostfix 执行失败：" + ex.Message);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "Die")]
	public static void PlantDiePostfix(Plant __instance, Plant.DieReason reason)
	{
		try
		{
			if (plantBoostTimers.ContainsKey(__instance))
			{
				plantBoostTimers.Remove(__instance);
			}
			if (plantOriginalStates.ContainsKey(__instance))
			{
				plantOriginalStates.Remove(__instance);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] PlantDiePostfix 执行失败：" + ex.Message);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "UpdateAttackCountDown")]
	public static void PlantUpdateAttackCountDownPostfix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType == 2029 || !IsProtectedByObsidianFortress(__instance) || !plantBoostTimers.ContainsKey(__instance) || !plantBoostTimers[__instance].isBoosted)
			{
				return;
			}
			try
			{
				__instance.thePlantAttackCountDown = -1f;
			}
			catch
			{
				FieldInfo field = ((object)__instance).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					field.SetValue(__instance, -1f);
				}
			}
			FieldInfo field2 = ((object)__instance).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(__instance, 0f);
			}
			FieldInfo field3 = ((object)__instance).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field3 != null)
			{
				field3.SetValue(__instance, 0f);
			}
			Shooter val = (Shooter)(object)((__instance is Shooter) ? __instance : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				FieldInfo field4 = ((object)val).GetType().GetField("theAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field4 != null)
				{
					field4.SetValue(val, 0f);
				}
			}
			ModifyAllAttackIntervalFields(__instance);
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] PlantUpdateAttackCountDownPostfix 执行失败：" + ex.Message);
		}
	}

	private static bool CheckObsidianFortressOnField()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		try
		{
			if (Time.frameCount != lastCheckFrame)
			{
				lastCheckFrame = Time.frameCount;
				cachedHasObsidianFortress = false;
				if ((UnityEngine.Object)(object)Board.Instance == null)
				{
					return false;
				}
				Plant[] allPlantsOnBoard = GetAllPlantsOnBoard();
				if (allPlantsOnBoard == null || allPlantsOnBoard.Length == 0)
				{
					return false;
				}
				Plant[] array = allPlantsOnBoard;
				foreach (Plant val in array)
				{
					if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 2029 && ((Component)(object)val).gameObject.GetComponent<ObsidianFortressComponent>() != null && val.thePlantHealth > 0)
					{
						cachedHasObsidianFortress = true;
						break;
					}
				}
			}
			return cachedHasObsidianFortress;
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] CheckObsidianFortressOnField 执行失败：" + ex.Message);
			return false;
		}
	}

	private static bool IsProtectedByObsidianFortress(Plant plant)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || !CheckObsidianFortressOnField())
		{
			return false;
		}
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		Plant[] allPlantsOnBoard = GetAllPlantsOnBoard();
		if (allPlantsOnBoard == null || allPlantsOnBoard.Length == 0)
		{
			return false;
		}
		Plant[] array = allPlantsOnBoard;
		foreach (Plant val in array)
		{
			if (!((UnityEngine.Object)(object)val == null) && (int)val.thePlantType == 2029 && IsInProtectionRange(val, plant) && ((Component)(object)val).gameObject.GetComponent<ObsidianFortressComponent>() != null && val.thePlantHealth > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsInProtectionRange(Plant protector, Plant target)
	{
		if (protector.thePlantRow != target.thePlantRow)
		{
			return false;
		}
		int thePlantColumn = protector.thePlantColumn;
		int num = target.thePlantColumn - thePlantColumn;
		if (num != 2)
		{
			return num == -1;
		}
		return true;
	}

	private static void RecordOriginalState(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plantOriginalStates.ContainsKey(plant))
		{
			return;
		}
		try
		{
			PlantOriginalState plantOriginalState = new PlantOriginalState();
			try
			{
				Type type = Type.GetType("UnityEngine.Animator, UnityEngine.AnimationModule");
				if (type != null)
				{
					MethodInfo method = typeof(GameObject).GetMethod("GetComponent", new Type[0]);
					if (method != null && method.IsGenericMethod)
					{
						object obj = method.MakeGenericMethod(type).Invoke(((Component)(object)plant).gameObject, null);
						if (obj != null)
						{
							PropertyInfo property = type.GetProperty("speed");
							if (property != null && property.CanRead)
							{
								object value = property.GetValue(obj);
								if (value != null)
								{
									plantOriginalState.originalAnimSpeed = (float)value;
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			FieldInfo field = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				object value2 = field.GetValue(plant);
				if (value2 != null)
				{
					plantOriginalState.originalAttackInterval = (float)value2;
				}
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				object value3 = field2.GetValue(plant);
				if (value3 != null)
				{
					plantOriginalState.originalPlantAttackInterval = (float)value3;
				}
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				FieldInfo field3 = ((object)val).GetType().GetField("theAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field3 != null)
				{
					object value4 = field3.GetValue(val);
					if (value4 != null)
					{
						plantOriginalState.originalShooterAttackInterval = (float)value4;
					}
				}
			}
			string[] array = new string[8] { "thePlantAttackInterval", "attackInterval", "theAttackInterval", "shootInterval", "fireInterval", "cd", "field_Public_Single_1", "field_Public_Single_2" };
			foreach (string text in array)
			{
				FieldInfo field4 = ((object)plant).GetType().GetField(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field4 != null && field4.FieldType == typeof(float))
				{
					object value5 = field4.GetValue(plant);
					if (value5 != null)
					{
						plantOriginalState.originalFieldValues[text] = (float)value5;
					}
				}
			}
			plantOriginalStates[plant] = plantOriginalState;
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] RecordOriginalState 执行失败：" + ex.Message);
		}
	}

	private static void ApplyComprehensiveAttackSpeed(Plant plant)
	{
		try
		{
			if (!plantOriginalStates.ContainsKey(plant))
			{
				RecordOriginalState(plant);
			}
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				float num = (float)field.GetValue(plant);
				field.SetValue(plant, Math.Max(0f, num - 0.5f));
			}
			try
			{
				Type type = Type.GetType("UnityEngine.Animator, UnityEngine.AnimationModule");
				if (type != null)
				{
					MethodInfo method = typeof(GameObject).GetMethod("GetComponent", new Type[0]);
					if (method != null && method.IsGenericMethod)
					{
						object obj = method.MakeGenericMethod(type).Invoke(((Component)(object)plant).gameObject, null);
						if (obj != null)
						{
							PropertyInfo property = type.GetProperty("speed");
							if (property != null && property.CanRead && property.CanWrite)
							{
								property.SetValue(obj, 3f);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[黑曜石堡垒] 设置动画速度失败：" + ex.Message);
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(plant, 0f);
			}
			FieldInfo field3 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field3 != null)
			{
				field3.SetValue(plant, 0f);
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				FieldInfo field4 = ((object)val).GetType().GetField("theAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field4 != null)
				{
					field4.SetValue(val, 0f);
				}
			}
			ModifyAllAttackIntervalFields(plant);
		}
		catch (Exception ex2)
		{
			Debug.LogError("[黑曜石堡垒] ApplyComprehensiveAttackSpeed 执行失败：" + ex2.Message);
		}
	}

	private static void EnsureAttackSpeedBoost(Plant plant)
	{
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(plant, -1f);
			}
			try
			{
				Type type = Type.GetType("UnityEngine.Animator, UnityEngine.AnimationModule");
				if (type != null)
				{
					MethodInfo method = typeof(GameObject).GetMethod("GetComponent", new Type[0]);
					if (method != null && method.IsGenericMethod)
					{
						object obj = method.MakeGenericMethod(type).Invoke(((Component)(object)plant).gameObject, null);
						if (obj != null)
						{
							PropertyInfo property = type.GetProperty("speed");
							if (property != null && property.CanRead && property.CanWrite && (float)property.GetValue(obj) < 3f)
							{
								property.SetValue(obj, 3f);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[黑曜石堡垒] 确保动画速度失败：" + ex.Message);
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(plant, 0f);
			}
			ModifyAllAttackIntervalFields(plant);
		}
		catch (Exception ex2)
		{
			Debug.LogError("[黑曜石堡垒] EnsureAttackSpeedBoost 执行失败：" + ex2.Message);
		}
	}

	private static void ModifyAllAttackIntervalFields(Plant plant)
	{
		try
		{
			string[] array = new string[8] { "thePlantAttackInterval", "attackInterval", "theAttackInterval", "shootInterval", "fireInterval", "cd", "field_Public_Single_1", "field_Public_Single_2" };
			foreach (string name in array)
			{
				FieldInfo field = ((object)plant).GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null && field.FieldType == typeof(float))
				{
					field.SetValue(plant, 0f);
				}
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if (!((UnityEngine.Object)(object)val != null))
			{
				return;
			}
			array = new string[4] { "theAttackInterval", "attackInterval", "shootInterval", "fireInterval" };
			foreach (string name2 in array)
			{
				FieldInfo field2 = ((object)val).GetType().GetField(name2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null && field2.FieldType == typeof(float))
				{
					field2.SetValue(val, 0f);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] ModifyAllAttackIntervalFields 执行失败：" + ex.Message);
		}
	}

	private static void RestorePlantOriginalState(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || !plantOriginalStates.ContainsKey(plant))
		{
			return;
		}
		try
		{
			PlantOriginalState plantOriginalState = plantOriginalStates[plant];
			try
			{
				Type type = Type.GetType("UnityEngine.Animator, UnityEngine.AnimationModule");
				if (type != null)
				{
					MethodInfo method = typeof(GameObject).GetMethod("GetComponent", new Type[0]);
					if (method != null && method.IsGenericMethod)
					{
						object obj = method.MakeGenericMethod(type).Invoke(((Component)(object)plant).gameObject, null);
						if (obj != null)
						{
							PropertyInfo property = type.GetProperty("speed");
							if (property != null && property.CanWrite)
							{
								property.SetValue(obj, plantOriginalState.originalAnimSpeed);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[黑曜石堡垒] 恢复动画速度失败：" + ex.Message);
			}
			FieldInfo field = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				if (plantOriginalState.originalAttackInterval.HasValue)
				{
					field.SetValue(plant, plantOriginalState.originalAttackInterval.Value);
				}
				else
				{
					field.SetValue(plant, 1f);
				}
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				if (plantOriginalState.originalPlantAttackInterval.HasValue)
				{
					field2.SetValue(plant, plantOriginalState.originalPlantAttackInterval.Value);
				}
				else
				{
					field2.SetValue(plant, 1f);
				}
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if ((UnityEngine.Object)(object)val != null && plantOriginalState.originalShooterAttackInterval.HasValue)
			{
				FieldInfo field3 = ((object)val).GetType().GetField("theAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field3 != null)
				{
					field3.SetValue(val, plantOriginalState.originalShooterAttackInterval.Value);
				}
			}
			string[] array = new string[8] { "thePlantAttackInterval", "attackInterval", "theAttackInterval", "shootInterval", "fireInterval", "cd", "field_Public_Single_1", "field_Public_Single_2" };
			foreach (string text in array)
			{
				try
				{
					FieldInfo field4 = ((object)plant).GetType().GetField(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field4 != null && field4.FieldType == typeof(float))
					{
						if (plantOriginalState.originalFieldValues.ContainsKey(text))
						{
							field4.SetValue(plant, plantOriginalState.originalFieldValues[text]);
						}
						else
						{
							field4.SetValue(plant, 1f);
						}
					}
				}
				catch
				{
				}
			}
			Shooter val2 = (Shooter)(object)((plant is Shooter) ? plant : null);
			if (!((UnityEngine.Object)(object)val2 != null))
			{
				return;
			}
			array = new string[4] { "theAttackInterval", "attackInterval", "shootInterval", "fireInterval" };
			foreach (string text2 in array)
			{
				if (!plantOriginalState.originalFieldValues.ContainsKey(text2))
				{
					continue;
				}
				try
				{
					FieldInfo field5 = ((object)val2).GetType().GetField(text2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field5 != null && field5.FieldType == typeof(float))
					{
						field5.SetValue(val2, plantOriginalState.originalFieldValues[text2]);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError("[黑曜石堡垒] RestorePlantOriginalState 执行失败：" + ex2.Message);
		}
	}
}
