using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

public class GloomShroomPultBurstRunner : MonoBehaviour
{
	private struct ScheduledBurst
	{
		public float TriggerAt;

		public Vector2 EffectCenter;

		public int GridCol;

		public int GridRow;

		public int Damage;

		public PlantType FromType;
	}

	private readonly List<ScheduledBurst> _pending = new List<ScheduledBurst>();

	public GloomShroomPultBurstRunner()
		: base(ClassInjector.DerivedConstructorPointer<GloomShroomPultBurstRunner>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GloomShroomPultBurstRunner(IntPtr pointer)
		: base(pointer)
	{
	}

	public void ScheduleGloomBursts(Vector2 effectCenter, int gridCol, int gridRow, int totalDamage, PlantType fromType)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (totalDamage > 0)
		{
			int num = 4;
			if (num <= 0)
			{
				num = 1;
			}
			float time = Time.time;
			float num2 = 0.2f;
			for (int i = 0; i < num; i++)
			{
				_pending.Add(new ScheduledBurst
				{
					TriggerAt = time + num2 * (float)i,
					EffectCenter = effectCenter,
					GridCol = gridCol,
					GridRow = gridRow,
					Damage = totalDamage,
					FromType = fromType
				});
			}
		}
	}

	private void Update()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_pending.Count == 0)
		{
			return;
		}
		float time = Time.time;
		for (int num = _pending.Count - 1; num >= 0; num--)
		{
			ScheduledBurst scheduledBurst = _pending[num];
			if (time >= scheduledBurst.TriggerAt)
			{
				GloomShroomPultCombat.ApplyGloomAreaBurst(scheduledBurst.EffectCenter, scheduledBurst.GridCol, scheduledBurst.GridRow, scheduledBurst.Damage, scheduledBurst.FromType);
				_pending.RemoveAt(num);
			}
		}
	}
}
