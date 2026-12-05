using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinAnim
{
	internal static readonly int ShootTriggerHash = Animator.StringToHash("shoot");

	internal static void BindPlantFields(GloomShroom plant, GloomPumpkinBehaviour behaviour)
	{
		if ((Object)(object)plant == null)
		{
			return;
		}
		Transform transform = ((Component)(object)plant).transform;
		try
		{
			if (((Plant)plant).shoot == null)
			{
				Transform shoot;
				if ((shoot = FindTransform(transform, "Shoot")) == null && (shoot = FindTransform(transform, "shoot")) == null)
				{
					shoot = ((Entity)plant).axis ?? transform;
				}
				((Plant)plant).shoot = shoot;
			}
		}
		catch
		{
		}
		try
		{
			if (((Entity)plant).axis == null)
			{
				Transform axis;
				if ((axis = FindTransform(transform, "axis")) == null && (axis = FindTransform(transform, "Axis")) == null)
				{
					axis = FindTransform(transform, "GloomShroom_base") ?? transform;
				}
				((Entity)plant).axis = axis;
			}
		}
		catch
		{
		}
		try
		{
			if (plant.center == null && ((Plant)plant).shoot != null)
			{
				plant.center = ((Plant)plant).shoot.gameObject;
			}
		}
		catch
		{
		}
		BindAnimator(plant, behaviour);
	}

	internal static void BindAnimator(GloomShroom plant, GloomPumpkinBehaviour behaviour)
	{
		if ((Object)(object)plant == null)
		{
			return;
		}
		Animator animator = null;
		try
		{
			Transform transform = ((Component)(object)plant).transform.Find("GloomShroom_base");
			if (transform != null)
			{
				animator = transform.GetComponent<Animator>();
			}
		}
		catch
		{
		}
		if (animator == null)
		{
			try
			{
				animator = ((Component)(object)plant).GetComponentInChildren<Animator>(true);
			}
			catch
			{
				animator = null;
			}
		}
		if (!(animator == null))
		{
			try
			{
				((Entity)plant).anim = animator;
			}
			catch
			{
			}
			EnsureAnimatorPlaying(plant, animator);
			WireBridge(plant, animator, behaviour);
		}
	}

	internal static void PlayMeleeTrigger(GloomShroom plant)
	{
		if ((Object)(object)plant == null)
		{
			return;
		}
		Animator anim = ((Entity)plant).anim;
		if (anim == null || !anim.enabled || anim.runtimeAnimatorController == null)
		{
			return;
		}
		EnsureAnimatorPlaying(plant, anim);
		try
		{
			anim.ResetTrigger(ShootTriggerHash);
			anim.SetTrigger(ShootTriggerHash);
		}
		catch
		{
		}
	}

	internal static void EnsureAnimatorPlaying(GloomShroom plant, Animator anim)
	{
		if ((Object)(object)plant == null || anim == null)
		{
			return;
		}
		try
		{
			if (((Plant)plant).thePlantSpeed <= 0.001f)
			{
				((Plant)plant).thePlantSpeed = ((((Plant)plant).theOriginSpeed > 0.001f) ? ((Plant)plant).theOriginSpeed : 1f);
			}
			float num = ((((Plant)plant).thePlantSpeed > 0.001f) ? ((Plant)plant).thePlantSpeed : 1f);
			if (anim.speed <= 0.001f)
			{
				anim.speed = num;
			}
			anim.SetFloat("Speed", num);
		}
		catch
		{
			try
			{
				if (anim.speed <= 0.001f)
				{
					anim.speed = 1f;
				}
			}
			catch
			{
			}
		}
	}

	internal static bool IsMeleeAttackState(GloomShroom plant)
	{
		Animator animator = null;
		try
		{
			animator = ((Entity)plant).anim;
		}
		catch
		{
			animator = null;
		}
		if (animator == null || !animator.enabled)
		{
			return false;
		}
		try
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("attack_ice1") || currentAnimatorStateInfo.IsName("attack"))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static Transform FindTransform(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		try
		{
			return root.Find(name);
		}
		catch
		{
			return null;
		}
	}

	private static void WireBridge(GloomShroom plant, Animator anim, GloomPumpkinBehaviour behaviour)
	{
		if ((Object)(object)plant == null || anim == null || anim.gameObject == ((Component)(object)plant).gameObject)
		{
			return;
		}
		try
		{
			GloomPumpkinAnimBridge gloomPumpkinAnimBridge = anim.gameObject.GetComponent<GloomPumpkinAnimBridge>();
			if (gloomPumpkinAnimBridge == null)
			{
				gloomPumpkinAnimBridge = anim.gameObject.AddComponent<GloomPumpkinAnimBridge>();
			}
			gloomPumpkinAnimBridge.Bind(plant);
			if (behaviour != null)
			{
				behaviour.RegisterAnimBridge(gloomPumpkinAnimBridge);
			}
		}
		catch
		{
		}
	}
}
