using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using UnityEngine;

namespace BambooWoodMortar.BepInEx;

internal static class BambooWoodMortarStiffStun
{
	private const string MortarStiffStunStateSuffix = "MortarStiffStunState";

	internal static void Apply(Zombie zombie, float durationSeconds)
	{
		if ((UnityEngine.Object)(object)zombie == null || durationSeconds <= 0f)
		{
			return;
		}
		TryReleaseIfDying(zombie);
		if (IsDyingOrDead(zombie) || !CanReceiveStiffStun(zombie))
		{
			return;
		}
		BambooWoodMortarStiffStunState orAddState = GetOrAddState(zombie);
		if (!(orAddState == null))
		{
			if (!orAddState.Active || !orAddState.SpeedCaptured)
			{
				CaptureSpeed(zombie, orAddState);
			}
			float num = Time.time + durationSeconds;
			if (orAddState.Active && orAddState.StunEndTime > num)
			{
				EnforceStunMovement(zombie, orAddState);
				return;
			}
			orAddState.ToughnessAtStunStart = GetCurrentToughness(zombie);
			orAddState.StunEndTime = num;
			orAddState.Active = true;
			EnforceStunMovement(zombie, orAddState);
		}
	}

	internal static void ReleaseOnDeath(Zombie zombie)
	{
		ReleaseAllMortarStunStates(zombie);
	}

	internal static void TryReleaseIfDying(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && IsDyingOrDead(zombie))
		{
			ReleaseAllMortarStunStates(zombie);
		}
	}

	internal static void Tick(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		if ((UnityEngine.Object)(object)zombie == null || state == null || !state.Active)
		{
			return;
		}
		if (!CanReceiveStiffStun(zombie))
		{
			if (IsDyingOrDead(zombie))
			{
				ReleaseAllMortarStunStates(zombie);
			}
			else
			{
				Wake(zombie, state);
			}
		}
		else if (Time.time >= state.StunEndTime)
		{
			Wake(zombie, state);
		}
		else if (HasExceededToughnessLoss(zombie, state))
		{
			Wake(zombie, state);
		}
		else
		{
			EnforceStunMovement(zombie, state);
		}
	}

	private static bool CanReceiveStiffStun(Zombie zombie)
	{
		try
		{
			if (zombie.beforeDying || zombie.isMindControlled)
			{
				return false;
			}
			if (!zombie.Alive || zombie.theHealth <= 0)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	internal static bool IsDyingOrDead(Zombie zombie)
	{
		try
		{
			if (zombie.beforeDying || !zombie.Alive || zombie.theHealth <= 0)
			{
				return true;
			}
		}
		catch
		{
			return true;
		}
		return false;
	}

	private static BambooWoodMortarStiffStunState GetOrAddState(Zombie zombie)
	{
		try
		{
			BambooWoodMortarStiffStunState bambooWoodMortarStiffStunState = ((Component)(object)zombie).gameObject.GetComponent<BambooWoodMortarStiffStunState>();
			if (bambooWoodMortarStiffStunState == null)
			{
				bambooWoodMortarStiffStunState = ((Component)(object)zombie).gameObject.AddComponent<BambooWoodMortarStiffStunState>();
			}
			else if (!bambooWoodMortarStiffStunState.enabled)
			{
				bambooWoodMortarStiffStunState.enabled = true;
			}
			return bambooWoodMortarStiffStunState;
		}
		catch
		{
			return null;
		}
	}

	private static void CaptureSpeed(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		try
		{
			state.SavedOriginSpeed = zombie.theOriginSpeed;
			state.SavedSpeed = zombie.theSpeed;
			state.SpeedCaptured = true;
		}
		catch
		{
			state.SpeedCaptured = false;
		}
	}

	private static void EnforceStunMovement(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		if (IsDyingOrDead(zombie))
		{
			ReleaseAllMortarStunStates(zombie);
			return;
		}
		try
		{
			zombie.theSpeed = 0f;
			zombie.theOriginSpeed = 0f;
		}
		catch
		{
		}
		try
		{
			if (((Entity)zombie).anim != null)
			{
				((Entity)zombie).anim.SetFloat("Speed", 0f);
			}
		}
		catch
		{
		}
		try
		{
			if (zombie.rb != null)
			{
				zombie.rb.velocity = Vector2.zero;
			}
		}
		catch
		{
		}
	}

	private static void ReleaseForDeath(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		bool speedCaptured = state.SpeedCaptured;
		float savedOriginSpeed = state.SavedOriginSpeed;
		float savedSpeed = state.SavedSpeed;
		state.Active = false;
		state.StunEndTime = 0f;
		state.ToughnessAtStunStart = 0;
		state.SpeedCaptured = false;
		RestoreMovementFromStun(zombie, speedCaptured, savedOriginSpeed, savedSpeed);
		try
		{
			UnityEngine.Object.Destroy(state);
		}
		catch
		{
		}
	}

	private static void RestoreMovementFromStun(Zombie zombie, bool hadCaptured, float savedOrigin, float savedSpeed)
	{
		if (hadCaptured)
		{
			try
			{
				zombie.theOriginSpeed = savedOrigin;
				zombie.theSpeed = savedSpeed;
			}
			catch
			{
			}
			try
			{
				if (((Entity)zombie).anim != null)
				{
					float num = ((savedSpeed > 0.001f) ? savedSpeed : savedOrigin);
					if (num <= 0.001f)
					{
						num = 1f;
					}
					((Entity)zombie).anim.SetFloat("Speed", num);
				}
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			if (zombie.theOriginSpeed <= 0.001f)
			{
				zombie.theOriginSpeed = 0.45f;
			}
			if (zombie.theSpeed <= 0.001f)
			{
				zombie.theSpeed = zombie.theOriginSpeed;
			}
		}
		catch
		{
		}
	}

	private static void Wake(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		bool speedCaptured = state.SpeedCaptured;
		float savedOriginSpeed = state.SavedOriginSpeed;
		float savedSpeed = state.SavedSpeed;
		state.Active = false;
		state.StunEndTime = 0f;
		state.ToughnessAtStunStart = 0;
		state.SpeedCaptured = false;
		if (!HasAnyOtherActiveMortarStun(zombie, state))
		{
			RestoreMovementFromStun(zombie, speedCaptured, savedOriginSpeed, savedSpeed);
		}
	}

	private static bool HasExceededToughnessLoss(Zombie zombie, BambooWoodMortarStiffStunState state)
	{
		if (state.ToughnessAtStunStart <= 0)
		{
			return false;
		}
		int currentToughness = GetCurrentToughness(zombie);
		int num = state.ToughnessAtStunStart - currentToughness;
		if (num > 0)
		{
			return (float)num / (float)state.ToughnessAtStunStart > 0.2f;
		}
		return false;
	}

	internal static int GetCurrentToughness(Zombie zombie)
	{
		int num = 0;
		try
		{
			num += (int)Math.Max(0L, zombie.theHealth);
		}
		catch
		{
		}
		try
		{
			if (zombie.theFirstArmor != null)
			{
				num += Math.Max(0, zombie.theFirstArmorHealth);
			}
		}
		catch
		{
		}
		try
		{
			if (zombie.theSecondArmor != null)
			{
				num += Math.Max(0, zombie.theSecondArmorHealth);
			}
		}
		catch
		{
		}
		return num;
	}

	internal static void ReleaseAllMortarStunStates(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		bool flag = false;
		bool hadCaptured = false;
		float savedOrigin = 0f;
		float savedSpeed = 0f;
		MonoBehaviour[] array = ((Component)(object)zombie).gameObject.GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (!(monoBehaviour == null) && IsMortarStiffStunStateType(monoBehaviour.GetType()))
			{
				flag = true;
				TryReadSavedSpeed(monoBehaviour, ref hadCaptured, ref savedOrigin, ref savedSpeed);
				try
				{
					UnityEngine.Object.Destroy(monoBehaviour);
				}
				catch
				{
				}
			}
		}
		if (flag)
		{
			RestoreMovementFromStun(zombie, hadCaptured, savedOrigin, savedSpeed);
			if (IsDyingOrDead(zombie))
			{
				EnsureMovementForDeathAnimation(zombie);
			}
		}
	}

	private static bool IsMortarStiffStunStateType(Type type)
	{
		if (type != null)
		{
			return type.Name.EndsWith("MortarStiffStunState", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool IsMortarStunActive(MonoBehaviour behaviour)
	{
		try
		{
			FieldInfo field = behaviour.GetType().GetField("Active");
			return field != null && (bool)field.GetValue(behaviour);
		}
		catch
		{
			return false;
		}
	}

	private static bool HasAnyOtherActiveMortarStun(Zombie zombie, MonoBehaviour exclude)
	{
		MonoBehaviour[] array = ((Component)(object)zombie).gameObject.GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (!(monoBehaviour == null) && !(monoBehaviour == exclude) && IsMortarStiffStunStateType(monoBehaviour.GetType()) && IsMortarStunActive(monoBehaviour))
			{
				return true;
			}
		}
		return false;
	}

	private static void TryReadSavedSpeed(MonoBehaviour behaviour, ref bool hadCaptured, ref float savedOrigin, ref float savedSpeed)
	{
		try
		{
			Type type = behaviour.GetType();
			FieldInfo field = type.GetField("SpeedCaptured");
			if (field == null || !(bool)field.GetValue(behaviour))
			{
				return;
			}
			FieldInfo field2 = type.GetField("SavedOriginSpeed");
			FieldInfo field3 = type.GetField("SavedSpeed");
			if (!(field2 == null) && !(field3 == null))
			{
				float num = (float)field2.GetValue(behaviour);
				float num2 = (float)field3.GetValue(behaviour);
				if (!hadCaptured || num2 > savedSpeed)
				{
					hadCaptured = true;
					savedOrigin = num;
					savedSpeed = num2;
				}
			}
		}
		catch
		{
		}
	}

	private static void EnsureMovementForDeathAnimation(Zombie zombie)
	{
		try
		{
			if (zombie.theOriginSpeed <= 0.001f)
			{
				zombie.theOriginSpeed = 0.45f;
			}
			if (zombie.theSpeed <= 0.001f)
			{
				zombie.theSpeed = zombie.theOriginSpeed;
			}
		}
		catch
		{
		}
		try
		{
			if (((Entity)zombie).anim != null)
			{
				((Entity)zombie).anim.SetFloat("Speed", 1f);
			}
		}
		catch
		{
		}
	}
}
