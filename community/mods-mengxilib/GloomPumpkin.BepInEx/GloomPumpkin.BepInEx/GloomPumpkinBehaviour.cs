using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

public class GloomPumpkinBehaviour : MonoBehaviour
{
	private GloomPumpkinAnimBridge _animBridge;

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

	public GloomPumpkinBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<GloomPumpkinBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GloomPumpkinBehaviour(IntPtr pointer)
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
		if ((UnityEngine.Object)(object)val != null && (int)((Plant)val).thePlantType == 5165)
		{
			InitCombatState(val);
		}
		EnsureGloomFields();
	}

	internal void InitCombatState(GloomShroom p)
	{
		try
		{
			GloomPumpkinStats.ApplySpawnHealth((Plant)(object)p, refreshText: false);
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
			try
			{
				if ((UnityEngine.Object)(object)((Entity)p).board != null && ((Entity)p).board.columnNum > 0)
				{
					((Plant)p).vision = 9.5f * (float)((Entity)p).board.columnNum;
				}
				else if (((Plant)p).vision <= 0.1f)
				{
					((Plant)p).vision = 80f;
				}
			}
			catch
			{
			}
			GloomPumpkinAnim.BindPlantFields(p, this);
		}
		catch
		{
		}
	}

	internal void RegisterAnimBridge(GloomPumpkinAnimBridge bridge)
	{
		_animBridge = bridge;
	}

	public void EnsureGloomFields(GloomShroom p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = plant;
		}
		if ((UnityEngine.Object)(object)p == null)
		{
			return;
		}
		GloomPumpkinAnim.BindPlantFields(p, this);
		try
		{
			if (p.Range <= 0.1f)
			{
				p.Range = 3f;
			}
		}
		catch
		{
		}
		try
		{
			if (p.MaxRow <= 0)
			{
				p.MaxRow = 1;
			}
		}
		catch
		{
		}
	}
}
