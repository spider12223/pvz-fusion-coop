using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ButterGloom.BepInEx;

public class ButterGloomBehaviour : MonoBehaviour
{
	private ButterGloomAnimBridge _animBridge;

	public GloomShroom plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<GloomShroom>();
			}
			catch
			{
				return null;
			}
		}
	}

	public ButterGloomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ButterGloomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ButterGloomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		EnsureGloomFields();
	}

	private void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		GloomShroom val = plant;
		if ((UnityEngine.Object)(object)val != null && (int)((Plant)val).thePlantType == 5158)
		{
			InitCombatState(val);
		}
		EnsureGloomFields();
	}

	internal void InitCombatState(GloomShroom p)
	{
		try
		{
			((Plant)p).thePlantMaxHealth = 300;
			if (((Plant)p).thePlantHealth > 300 || ((Plant)p).thePlantHealth <= 0)
			{
				((Plant)p).thePlantHealth = 300;
			}
			if (((Plant)p).thePlantAttackInterval < 0.05f)
			{
				((Plant)p).thePlantAttackInterval = 1.5f;
			}
			if (((Plant)p).thePlantAttackCountDown < 0.05f)
			{
				((Plant)p).thePlantAttackCountDown = Mathf.Min(0.2f, ((Plant)p).thePlantAttackInterval);
			}
			if (((Plant)p).attackDamage <= 0)
			{
				((Plant)p).attackDamage = 200;
			}
			if (((Plant)p).thePlantSpeed <= 0.001f)
			{
				((Plant)p).thePlantSpeed = ((((Plant)p).theOriginSpeed > 0.001f) ? ((Plant)p).theOriginSpeed : 1f);
			}
			RefreshStarGlimmerFields(p);
			ButterGloomAnim.BindPlantFields(p, this);
		}
		catch
		{
		}
	}

	internal void RegisterAnimBridge(ButterGloomAnimBridge bridge)
	{
		_animBridge = bridge;
	}

	public void EnsureGloomFields(GloomShroom p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = plant;
		}
		if (!((UnityEngine.Object)(object)p == null))
		{
			ButterGloomAnim.BindPlantFields(p, this);
			RefreshStarGlimmerFields(p);
		}
	}

	internal void RefreshStarGlimmerFields(GloomShroom p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = plant;
		}
		if ((UnityEngine.Object)(object)p == null)
		{
			return;
		}
		try
		{
			p.Range = ButterGloomStarState.GetMeleeDetectRadius(p);
		}
		catch
		{
		}
		try
		{
			p.MaxRow = ButterGloomStarState.GetGloomMaxRow(p);
		}
		catch
		{
		}
		try
		{
			((Plant)p).vision = ButterGloomStarState.GetMeleeDetectRadius(p);
		}
		catch
		{
		}
	}
}
