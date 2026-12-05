using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightSkillCooldownHelper
{
	private static readonly string[] SkillVirtualMethodNames = new string[5] { "OnClicked", "SuperSkill", "AnimSuperShoot", "AnimShoot", "SetTargetByMouse" };

	internal static void AccelerateSkillCooldown(Plant plant, float reduceRatio)
	{
		if (!((UnityEngine.Object)(object)plant == null) && !(reduceRatio <= 0f))
		{
			float factor = Mathf.Clamp01(1f - reduceRatio);
			AccelerateInterfaceTargets(plant, reduceRatio);
			AcceleratePlantPublicCountdowns(plant, factor);
			AcceleratePlantComponentFields(plant, factor);
			AccelerateAttachedComponentFields(plant, factor);
			AccelerateKnownPrivateFields(plant, factor);
			MoonlightHeiTaStyleModifiers.AccelerateProduceCountdown(plant, factor);
		}
	}

	internal static void HandleCountdownJump(Plant plant, MoonlightSkillCooldownBuffState state, float factor)
	{
		if ((UnityEngine.Object)(object)plant == null || state == null || factor <= 0f || factor >= 0.999f)
		{
			return;
		}
		try
		{
			float flashCountDown = plant.flashCountDown;
			if (flashCountDown > state.PrevFlashCountDown + 0.5f)
			{
				plant.flashCountDown = flashCountDown * factor;
			}
		}
		catch
		{
		}
		try
		{
			if (!IsChomperPlant(plant))
			{
				float attributeCountdown = plant.attributeCountdown;
				if (attributeCountdown > state.PrevAttributeCountdown + 0.5f)
				{
					plant.attributeCountdown = attributeCountdown * factor;
				}
			}
		}
		catch
		{
		}
	}

	internal static void UpdateCountdownSnapshots(Plant plant, MoonlightSkillCooldownBuffState state)
	{
		if ((UnityEngine.Object)(object)plant == null || state == null)
		{
			return;
		}
		try
		{
			state.PrevFlashCountDown = plant.flashCountDown;
		}
		catch
		{
			state.PrevFlashCountDown = 0f;
		}
		try
		{
			state.PrevAttributeCountdown = plant.attributeCountdown;
		}
		catch
		{
			state.PrevAttributeCountdown = 0f;
		}
	}

	internal static void TickAllSkillCooldowns(Plant plant, float deltaTime, float recoverBoostPerSecond)
	{
		if ((UnityEngine.Object)(object)plant == null || recoverBoostPerSecond <= 0f)
		{
			return;
		}
		float num = deltaTime * recoverBoostPerSecond;
		try
		{
			if (plant.flashCountDown > 0f)
			{
				plant.flashCountDown -= num;
			}
		}
		catch
		{
		}
		try
		{
			if (!IsChomperPlant(plant) && plant.attributeCountdown > 0f)
			{
				plant.attributeCountdown = Mathf.Max(0f, plant.attributeCountdown - num);
			}
		}
		catch
		{
		}
		if (!IsChomperPlant(plant))
		{
			MoonlightHeiTaStyleModifiers.TickProduceCountdown(plant, deltaTime, recoverBoostPerSecond);
			TickKnownPrivateFields(plant, num);
			TickAttachedManagedCooldownFields(plant, num);
		}
	}

	internal static void AccelerateChomperDigestAtStart(Plant plant)
	{
		if (!((UnityEngine.Object)(object)plant == null) && MoonlightSkillCooldownBuff.IsActive(plant))
		{
			MoonlightSkillCooldownBuffState component;
			try
			{
				component = ((Component)(object)plant).gameObject.GetComponent<MoonlightSkillCooldownBuffState>();
			}
			catch
			{
				return;
			}
			if (!(component == null))
			{
				float stackedReduceFactor = GetStackedReduceFactor(component.StackCount);
				AccelerateChomperDigest(plant, stackedReduceFactor);
			}
		}
	}

	internal static void AccelerateChomperDigest(Plant plant, float factor)
	{
		if ((UnityEngine.Object)(object)plant == null || factor <= 0f || factor >= 0.999f || !MoonlightSkillCooldownBuff.IsActive(plant))
		{
			return;
		}
		try
		{
			if (!(plant.attributeCountdown <= 0.001f))
			{
				plant.attributeCountdown *= factor;
			}
		}
		catch
		{
		}
	}

	internal static float GetStackedReduceFactor(int stackCount)
	{
		int num = Mathf.Max(1, stackCount);
		return Mathf.Pow(Mathf.Clamp01(0.5f), num);
	}

	private static void AcceleratePlantPublicCountdowns(Plant plant, float factor)
	{
		try
		{
			if (plant.flashCountDown > 0.001f)
			{
				plant.flashCountDown *= factor;
			}
		}
		catch
		{
		}
		if (IsChomperPlant(plant))
		{
			AccelerateChomperDigest(plant, factor);
			return;
		}
		try
		{
			if (plant.attributeCountdown > 0.001f)
			{
				plant.attributeCountdown *= factor;
			}
		}
		catch
		{
		}
	}

	private static void AccelerateKnownPrivateFields(Plant plant, float factor)
	{
		TryMulDeclaredField(plant, typeof(UltimateChomper), "undeadCD", factor);
	}

	private static void TickKnownPrivateFields(Plant plant, float extra)
	{
		TrySubDeclaredField(plant, typeof(UltimateChomper), "undeadCD", extra);
	}

	private static void TryMulDeclaredField(Plant plant, System.Type il2cppType, string fieldName, float factor)
	{
		if ((UnityEngine.Object)(object)plant == null || il2cppType == null || !il2cppType.IsInstanceOfType(plant))
		{
			return;
		}
		System.Reflection.FieldInfo fieldInfo;
		try
		{
			fieldInfo = AccessTools.Field(il2cppType, fieldName);
		}
		catch
		{
			return;
		}
		if (fieldInfo == null || fieldInfo.FieldType != typeof(float))
		{
			return;
		}
		try
		{
			float num = (float)fieldInfo.GetValue(plant);
			if (!(num <= 0.001f))
			{
				fieldInfo.SetValue(plant, num * factor);
			}
		}
		catch
		{
		}
	}

	private static void TrySubDeclaredField(Plant plant, System.Type il2cppType, string fieldName, float extra)
	{
		if ((UnityEngine.Object)(object)plant == null || il2cppType == null || !il2cppType.IsInstanceOfType(plant))
		{
			return;
		}
		System.Reflection.FieldInfo fieldInfo;
		try
		{
			fieldInfo = AccessTools.Field(il2cppType, fieldName);
		}
		catch
		{
			return;
		}
		if (fieldInfo == null || fieldInfo.FieldType != typeof(float))
		{
			return;
		}
		try
		{
			float num = (float)fieldInfo.GetValue(plant);
			if (!(num <= 0f))
			{
				fieldInfo.SetValue(plant, num - extra);
			}
		}
		catch
		{
		}
	}

	private static void TickAttachedManagedCooldownFields(Plant plant, float extra)
	{
		try
		{
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)plant).GetComponents<MonoBehaviour>();
			if (components == null)
			{
				return;
			}
			for (int i = 0; i < components.Length; i++)
			{
				MonoBehaviour monoBehaviour = components[i];
				if (!(monoBehaviour == null) && (object)monoBehaviour != plant && !IsMoonlightComponent(monoBehaviour))
				{
					TickManagedComponentFields(monoBehaviour, extra);
				}
			}
		}
		catch
		{
		}
	}

	private static void TickManagedComponentFields(object target, float extra)
	{
		System.Type type = target.GetType();
		while (type != null && type != typeof(MonoBehaviour) && type != typeof(object))
		{
			List<System.Reflection.FieldInfo> declaredFields;
			try
			{
				declaredFields = AccessTools.GetDeclaredFields(type);
			}
			catch
			{
				type = type.BaseType;
				continue;
			}
			for (int i = 0; i < declaredFields.Count; i++)
			{
				System.Reflection.FieldInfo fieldInfo = declaredFields[i];
				if (fieldInfo.FieldType != typeof(float) || !LooksLikeSkillCooldownField(fieldInfo.Name))
				{
					continue;
				}
				try
				{
					float num = (float)fieldInfo.GetValue(target);
					if (!(num <= 0f))
					{
						fieldInfo.SetValue(target, num - extra);
					}
				}
				catch
				{
				}
			}
			type = type.BaseType;
		}
	}

	internal static bool PlantHasSkillMechanism(Plant plant)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			if (CustomCore.CustomPlantClicks != null && CustomCore.CustomPlantClicks.ContainsKey(plant.thePlantType))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Money.IsGoldPlant(plant.thePlantType))
			{
				return true;
			}
		}
		catch
		{
		}
		if (IsChomperPlant(plant))
		{
			return true;
		}
		if (Il2CppTypeDeclaresAnySkillMethod(plant))
		{
			return true;
		}
		if (HasInterfaceSkillTarget(plant))
		{
			return true;
		}
		if (HasNamedSkillCooldownField(plant))
		{
			return true;
		}
		try
		{
			if (plant.flashCountDown > 0.001f)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool Il2CppTypeDeclaresAnySkillMethod(Plant plant)
	{
		try
		{
			Il2CppSystem.Type type = ((Il2CppSystem.Object)(object)plant).GetIl2CppType();
			while (type != null && type.Name != "Plant")
			{
				for (int i = 0; i < SkillVirtualMethodNames.Length; i++)
				{
					if (Il2CppTypeDeclaresMethod(type, SkillVirtualMethodNames[i]))
					{
						return true;
					}
				}
				type = type.BaseType;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool Il2CppTypeDeclaresMethod(Il2CppSystem.Type il2cppType, string methodName)
	{
		if (il2cppType == null || string.IsNullOrEmpty(methodName))
		{
			return false;
		}
		try
		{
			Il2CppReferenceArray<Il2CppSystem.Reflection.MethodInfo> methods = il2cppType.GetMethods(Il2CppSystem.Reflection.BindingFlags.DeclaredOnly | Il2CppSystem.Reflection.BindingFlags.Instance | Il2CppSystem.Reflection.BindingFlags.Public | Il2CppSystem.Reflection.BindingFlags.NonPublic);
			for (int i = 0; i < methods.Length; i++)
			{
				if (methods[i].Name == methodName)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool HasInterfaceSkillTarget(Plant plant)
	{
		try
		{
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)plant).GetComponents<MonoBehaviour>();
			if (components == null)
			{
				return false;
			}
			for (int i = 0; i < components.Length; i++)
			{
				MonoBehaviour monoBehaviour = components[i];
				if (!(monoBehaviour == null) && !IsMoonlightComponent(monoBehaviour) && monoBehaviour is IMoonlightSkillCooldownTarget { HasSkillMechanism: not false })
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool HasNamedSkillCooldownField(Plant plant)
	{
		try
		{
			if (ComponentHasSkillCooldownField(plant, requirePositiveValue: false))
			{
				return true;
			}
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)plant).GetComponents<MonoBehaviour>();
			if (components == null)
			{
				return false;
			}
			for (int i = 0; i < components.Length; i++)
			{
				MonoBehaviour monoBehaviour = components[i];
				if (!(monoBehaviour == null) && !IsMoonlightComponent(monoBehaviour) && ComponentHasSkillCooldownField(monoBehaviour, requirePositiveValue: false))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static void AccelerateInterfaceTargets(Plant plant, float reduceRatio)
	{
		try
		{
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)plant).GetComponents<MonoBehaviour>();
			if (components == null)
			{
				return;
			}
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] is IMoonlightSkillCooldownTarget { HasSkillMechanism: not false } moonlightSkillCooldownTarget)
				{
					moonlightSkillCooldownTarget.AccelerateSkillCooldown(reduceRatio);
				}
			}
		}
		catch
		{
		}
	}

	private static void AcceleratePlantComponentFields(Plant plant, float factor)
	{
		AccelerateManagedComponentFields(plant, factor);
	}

	private static void AccelerateAttachedComponentFields(Plant plant, float factor)
	{
		try
		{
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)plant).GetComponents<MonoBehaviour>();
			if (components == null)
			{
				return;
			}
			for (int i = 0; i < components.Length; i++)
			{
				MonoBehaviour monoBehaviour = components[i];
				if (!(monoBehaviour == null) && (object)monoBehaviour != plant && !IsMoonlightComponent(monoBehaviour))
				{
					AccelerateManagedComponentFields(monoBehaviour, factor);
				}
			}
		}
		catch
		{
		}
	}

	private static void AccelerateManagedComponentFields(object target, float factor)
	{
		System.Type type = target.GetType();
		while (type != null && type != typeof(MonoBehaviour) && type != typeof(object))
		{
			List<System.Reflection.FieldInfo> declaredFields;
			try
			{
				declaredFields = AccessTools.GetDeclaredFields(type);
			}
			catch
			{
				type = type.BaseType;
				continue;
			}
			for (int i = 0; i < declaredFields.Count; i++)
			{
				System.Reflection.FieldInfo fieldInfo = declaredFields[i];
				if (fieldInfo.FieldType != typeof(float) || !LooksLikeSkillCooldownField(fieldInfo.Name))
				{
					continue;
				}
				float num;
				try
				{
					num = (float)fieldInfo.GetValue(target);
				}
				catch
				{
					continue;
				}
				if (!(num <= 0.001f))
				{
					try
					{
						fieldInfo.SetValue(target, num * factor);
					}
					catch
					{
					}
				}
			}
			type = type.BaseType;
		}
	}

	private static bool ComponentHasSkillCooldownField(object target, bool requirePositiveValue)
	{
		System.Type type = target.GetType();
		while (type != null && type != typeof(MonoBehaviour) && type != typeof(object))
		{
			List<System.Reflection.FieldInfo> declaredFields;
			try
			{
				declaredFields = AccessTools.GetDeclaredFields(type);
			}
			catch
			{
				type = type.BaseType;
				continue;
			}
			for (int i = 0; i < declaredFields.Count; i++)
			{
				System.Reflection.FieldInfo fieldInfo = declaredFields[i];
				if (fieldInfo.FieldType != typeof(float) || !LooksLikeSkillCooldownField(fieldInfo.Name))
				{
					continue;
				}
				if (!requirePositiveValue)
				{
					return true;
				}
				try
				{
					if ((float)fieldInfo.GetValue(target) > 0.001f)
					{
						return true;
					}
				}
				catch
				{
				}
			}
			type = type.BaseType;
		}
		return false;
	}

	internal static bool IsChomperPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			if (plant is Chomper)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			Il2CppSystem.Type type = ((Il2CppSystem.Object)(object)plant).GetIl2CppType();
			while (type != null && type.Name != "Plant")
			{
				if (type.Name.Contains("Chomper"))
				{
					return true;
				}
				type = type.BaseType;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool IsMoonlightComponent(MonoBehaviour mb)
	{
		if (!(mb is MoonlightComponent))
		{
			return mb is MoonlightGrassComponent;
		}
		return true;
	}

	private static bool LooksLikeSkillCooldownField(string fieldName)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			return false;
		}
		string text = fieldName.ToLowerInvariant();
		if (text.Contains("flashcountdown"))
		{
			return true;
		}
		if (text.Contains("skill") && (text.Contains("cool") || text.Contains("cd") || text.Contains("timer") || text.Contains("countdown")))
		{
			return true;
		}
		switch (text)
		{
		case "_skillcooldowntimer":
		case "superskillcooldown":
		case "_skillcooldown":
			return true;
		default:
			return false;
		}
	}
}
