using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

internal static class GloomShroomPultAnim
{
	internal static readonly int ShootTriggerHash = Animator.StringToHash("shoot");

	internal static readonly int Shoot2TriggerHash = Animator.StringToHash("shoot2");

	internal static void BindPlantFields(GloomShroom plant, GloomShroomPultBehaviour behaviour)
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
			if (((Plant)plant).shoot2 == null)
			{
				((Plant)plant).shoot2 = FindTransform(transform, "Shoot2") ?? FindTransform(transform, "shoot2");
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

	internal static void BindAnimator(GloomShroom plant, GloomShroomPultBehaviour behaviour)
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

	internal static void PlayRangedTrigger(GloomShroom plant)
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
			anim.ResetTrigger(Shoot2TriggerHash);
			anim.SetTrigger(Shoot2TriggerHash);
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

	internal static int ResolveAnimShootMode(GloomShroom plant, GloomShroomPultBehaviour behaviour)
	{
		if (behaviour != null)
		{
			int num = behaviour.PeekPendingAnimShootMode();
			if (num != 0)
			{
				return num;
			}
			behaviour.RefreshAttackMode();
			if (behaviour.CurrentMode == 1)
			{
				return 1;
			}
			if (behaviour.CurrentMode == 2)
			{
				return 2;
			}
		}
		Animator animator = null;
		try
		{
			animator = ((Entity)plant).anim;
		}
		catch
		{
			animator = null;
		}
		if (animator != null && animator.enabled)
		{
			try
			{
				AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName("attack"))
				{
					return 1;
				}
				if (currentAnimatorStateInfo.IsName("shoot"))
				{
					return 2;
				}
			}
			catch
			{
			}
			return 0;
		}
		return 0;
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

	private static void WireBridge(GloomShroom plant, Animator anim, GloomShroomPultBehaviour behaviour)
	{
		if ((Object)(object)plant == null || anim == null || anim.gameObject == ((Component)(object)plant).gameObject)
		{
			return;
		}
		try
		{
			GloomShroomPultAnimBridge gloomShroomPultAnimBridge = anim.gameObject.GetComponent<GloomShroomPultAnimBridge>();
			if (gloomShroomPultAnimBridge == null)
			{
				gloomShroomPultAnimBridge = anim.gameObject.AddComponent<GloomShroomPultAnimBridge>();
			}
			gloomShroomPultAnimBridge.Bind(plant);
			if (behaviour != null)
			{
				behaviour.RegisterAnimBridge(gloomShroomPultAnimBridge);
			}
		}
		catch
		{
		}
	}
}
