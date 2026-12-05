using IntPtr = System.IntPtr;
using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections.Generic;
using CustomizeLib.MelonLoader;
using Il2CppGameLevel.RogueShooting;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UltimatePortalSpring.BepInEx;

public class UltimatePortalSpringConfig : BaseConfig
{
	private System.Collections.Generic.List<BaseBuff> CustomBuffs = new System.Collections.Generic.List<BaseBuff> { (BaseBuff)(object)new UniqueUpgrade() };

	public PlantType PlantType
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return ((ID)(UltimatePortalSpring.PlantID));
		}
	}

	public System.Collections.Generic.List<BaseBuff> Buffs
	{
		get
		{
			System.Collections.Generic.List<BaseBuff> val = new System.Collections.Generic.List<BaseBuff>();
			foreach (BaseBuff customBuff in CustomBuffs)
			{
				val.Add(customBuff);
			}
			return val;
		}
	}

	public override string Role => "No Snickering";

	public UltimatePortalSpringConfig(IntPtr ptr)
		: base(ptr)
	{
	}

	public UltimatePortalSpringConfig()
		: base(ClassInjector.DerivedConstructorPointer<UltimatePortalSpringConfig>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public override void ReinforcePlant(Plant plant)
	{
		plant.ModifyDamage((PlantDamageAdder)14, 1f, false, new Il2CppSystem.Nullable<float>(float.MaxValue));
	}
}
