using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using Il2CppGameLevel.RogueShooting;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppUI;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

public class UniqueUpgrade : BaseBuff
{
	public override PlantType ShowType
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return ((ID)(UltimatePortalSpring.PlantID));
		}
	}

	public override string Title => "Upgrade: Black Hole";

	public override string Description => "Black hole size +20%\nCharge speed and charge cap +40%";

	public override int MaxCount => 5;

	public override float AppearWeight => 0.167f;

	public override Quality Rarity => (Quality)2;

	public UniqueUpgrade(IntPtr ptr)
		: base(ptr)
	{
	}

	public UniqueUpgrade()
		: base(ClassInjector.DerivedConstructorPointer<UniqueUpgrade>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public override void OnGet()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Plant val = default;
		if (ShootingManager.Instance.TryGetPlant(((ID)(UltimatePortalSpring.PlantID)), out val) && (Object)(object)val != (Object)null)
		{
			val.attributeFloat = (int)val.attributeFloat + 1;
		}
	}
}
