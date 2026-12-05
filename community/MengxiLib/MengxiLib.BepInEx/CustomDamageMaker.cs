using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MengxiLib.MelonLoader;

public class CustomDamageMaker : IDamageMaker
{
	private static Dictionary<Team, InterfaceBehaviour> DamageMakerObjs = new Dictionary<Team, InterfaceBehaviour>();

	public static IDamageMaker DamageMaker => GetDamageMaker();

	public Team Team
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public CustomDamageMaker(IntPtr ptr)
		: base(ptr)
	{
	}

	public override bool CanAttack(IDamageable target)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (target != null)
		{
			return target.Team != Team;
		}
		return false;
	}

	public static IDamageMaker GetDamageMaker()
	{
		return (IDamageMaker)(object)InterfaceCreator.GetInterfaceInstance<CustomDamageMaker>();
	}
}
