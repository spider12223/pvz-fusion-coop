using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public static class TravelExtensions
{
	public const string BUFF_TYPEDATA = "MengxiLib_BuffOptionType";

	public const string BUFF_IDDATA = "MengxiLib_BuffOptionID";

	public static (BuffType, int) TryGetTypeAndID(this TravelBuffOptionButton option)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)(object)option).GetData("MengxiLib_BuffOptionType") != null && ((Component)(object)option).GetData("MengxiLib_BuffOptionID") != null)
		{
			return (((Component)(object)option).GetData<BuffType>("MengxiLib_BuffOptionType"), ((Component)(object)option).GetData<int>("MengxiLib_BuffOptionID"));
		}
		throw new System.InvalidOperationException("Option data is not exist");
	}

	public static void SetTypeAndID(this TravelBuffOptionButton option, BuffType type, int id)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Component)(object)option).SetData("MengxiLib_BuffOptionType", type);
		((Component)(object)option).SetData("MengxiLib_BuffOptionID", id);
	}

	public static (BuffType, int) TryGetTypeAndID(this TravelStoreWindow option)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)(object)option).GetData("MengxiLib_BuffOptionType") != null && ((Component)(object)option).GetData("MengxiLib_BuffOptionID") != null)
		{
			return (((Component)(object)option).GetData<BuffType>("MengxiLib_BuffOptionType"), ((Component)(object)option).GetData<int>("MengxiLib_BuffOptionID"));
		}
		throw new System.InvalidOperationException("Option data is not exist");
	}

	public static void SetTypeAndID(this TravelStoreWindow option, BuffType type, int id)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Component)(object)option).SetData("MengxiLib_BuffOptionType", type);
		((Component)(object)option).SetData("MengxiLib_BuffOptionID", id);
	}

	public static (BuffType, int) GetTypeAndID(Il2CppSystem.Object buff)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I4, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		BuffType item = (BuffType)(-1);
		int item2 = -1;
		if (buff.IsTypeOf<AdvBuff>())
		{
			item = (BuffType)1;
			item2 = (int)((Il2CppObjectBase)buff).Unbox<AdvBuff>();
		}
		else if (buff.IsTypeOf<UltiBuff>())
		{
			item = (BuffType)2;
			item2 = (int)((Il2CppObjectBase)buff).Unbox<UltiBuff>();
		}
		else if (buff.IsTypeOf<TravelDebuff>())
		{
			item = (BuffType)3;
			item2 = (int)((Il2CppObjectBase)buff).Unbox<TravelDebuff>();
		}
		else if (buff.IsTypeOf<InvestBuff>())
		{
			item = (BuffType)4;
			item2 = (int)((Il2CppObjectBase)buff).Unbox<InvestBuff>();
		}
		else if (buff.IsTypeOf<TravelUnlocks>())
		{
			item = (BuffType)0;
			item2 = (int)((Il2CppObjectBase)buff).Unbox<TravelUnlocks>();
		}
		return (item, item2);
	}

	public static (BuffType, int) GeneralSet(this TravelBuffOptionButton option, Il2CppSystem.Object buff)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) typeAndID = GetTypeAndID(buff);
		option.SetTypeAndID(typeAndID.Item1, typeAndID.Item2);
		return typeAndID;
	}

	public static (BuffType, int) GeneralSet(this TravelStoreWindow window, Il2CppSystem.Object buff)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) typeAndID = GetTypeAndID(buff);
		window.SetTypeAndID(typeAndID.Item1, typeAndID.Item2);
		return typeAndID;
	}

	public static System.Type GetBuffType(BuffType buffType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)buffType switch
		{
			1 => typeof(AdvBuff), 
			2 => typeof(UltiBuff), 
			3 => typeof(TravelDebuff), 
			4 => typeof(InvestBuff), 
			0 => typeof(TravelUnlocks), 
			_ => null, 
		};
	}

	public static GameObject SetSaveMaterial(this GameObject gameObject)
	{
		gameObject.AddComponent<SaveMaterial>();
		return gameObject;
	}
}
