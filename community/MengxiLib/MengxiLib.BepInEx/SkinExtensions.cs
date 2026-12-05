using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader;

public static class SkinExtensions
{
	public static void AddValueToTypeMgrExtraSkinBackup(this CustomTypeMgrExtraSkin typeMgrExtraSkinFromJson, PlantType plantType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		CustomCore.TypeMgrExtraSkinBackup.BigNut.Add(plantType, typeMgrExtraSkinFromJson.BigNut);
		CustomCore.TypeMgrExtraSkinBackup.DoubleBoxPlants.Add(plantType, typeMgrExtraSkinFromJson.DoubleBoxPlants);
		CustomCore.TypeMgrExtraSkinBackup.FlyingPlants.Add(plantType, typeMgrExtraSkinFromJson.FlyingPlants);
		CustomCore.TypeMgrExtraSkinBackup.IsCaltrop.Add(plantType, typeMgrExtraSkinFromJson.IsCaltrop);
		CustomCore.TypeMgrExtraSkinBackup.IsCustomPlant.Add(plantType, typeMgrExtraSkinFromJson.IsCustomPlant);
		CustomCore.TypeMgrExtraSkinBackup.IsFirePlant.Add(plantType, typeMgrExtraSkinFromJson.IsFirePlant);
		CustomCore.TypeMgrExtraSkinBackup.IsIcePlant.Add(plantType, typeMgrExtraSkinFromJson.IsIcePlant);
		CustomCore.TypeMgrExtraSkinBackup.IsMagnetPlants.Add(plantType, typeMgrExtraSkinFromJson.IsMagnetPlants);
		CustomCore.TypeMgrExtraSkinBackup.IsNut.Add(plantType, typeMgrExtraSkinFromJson.IsNut);
		CustomCore.TypeMgrExtraSkinBackup.IsPlantern.Add(plantType, typeMgrExtraSkinFromJson.IsPlantern);
		CustomCore.TypeMgrExtraSkinBackup.IsPot.Add(plantType, typeMgrExtraSkinFromJson.IsPot);
		CustomCore.TypeMgrExtraSkinBackup.IsPotatoMine.Add(plantType, typeMgrExtraSkinFromJson.IsPotatoMine);
		CustomCore.TypeMgrExtraSkinBackup.IsPuff.Add(plantType, typeMgrExtraSkinFromJson.IsPuff);
		CustomCore.TypeMgrExtraSkinBackup.IsPumpkin.Add(plantType, typeMgrExtraSkinFromJson.IsPumpkin);
		CustomCore.TypeMgrExtraSkinBackup.IsSmallRangeLantern.Add(plantType, typeMgrExtraSkinFromJson.IsSmallRangeLantern);
		CustomCore.TypeMgrExtraSkinBackup.IsSpecialPlant.Add(plantType, typeMgrExtraSkinFromJson.IsSpecialPlant);
		CustomCore.TypeMgrExtraSkinBackup.IsSpickRock.Add(plantType, typeMgrExtraSkinFromJson.IsSpickRock);
		CustomCore.TypeMgrExtraSkinBackup.IsTallNut.Add(plantType, typeMgrExtraSkinFromJson.IsTallNut);
		CustomCore.TypeMgrExtraSkinBackup.IsTangkelp.Add(plantType, typeMgrExtraSkinFromJson.IsTangkelp);
		CustomCore.TypeMgrExtraSkinBackup.IsWaterPlant.Add(plantType, typeMgrExtraSkinFromJson.IsWaterPlant);
		CustomCore.TypeMgrExtraSkinBackup.UmbrellaPlants.Add(plantType, typeMgrExtraSkinFromJson.UmbrellaPlants);
	}

	public static void SwapTypeMgrExtraSkinAndBackup(PlantType plantType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		int value2;
		if (CustomCore.TypeMgrExtraSkin.BigNut.TryGetValue(plantType, out var value))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.BigNut.TryAdd(plantType, value))
			{
				CustomCore.TypeMgrExtraSkin.BigNut.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.BigNut.TryGetValue(plantType, out value2) && CustomCore.TypeMgrExtraSkin.BigNut.TryAdd(plantType, value2))
		{
			CustomCore.TypeMgrExtraSkinBackup.BigNut.Remove(plantType);
		}
		int value4;
		if (CustomCore.TypeMgrExtraSkin.DoubleBoxPlants.TryGetValue(plantType, out var value3))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.DoubleBoxPlants.TryAdd(plantType, value3))
			{
				CustomCore.TypeMgrExtraSkin.DoubleBoxPlants.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.DoubleBoxPlants.TryGetValue(plantType, out value4) && CustomCore.TypeMgrExtraSkin.DoubleBoxPlants.TryAdd(plantType, value4))
		{
			CustomCore.TypeMgrExtraSkinBackup.DoubleBoxPlants.Remove(plantType);
		}
		int value6;
		if (CustomCore.TypeMgrExtraSkin.FlyingPlants.TryGetValue(plantType, out var value5))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.FlyingPlants.TryAdd(plantType, value5))
			{
				CustomCore.TypeMgrExtraSkin.FlyingPlants.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.FlyingPlants.TryGetValue(plantType, out value6) && CustomCore.TypeMgrExtraSkin.FlyingPlants.TryAdd(plantType, value6))
		{
			CustomCore.TypeMgrExtraSkinBackup.FlyingPlants.Remove(plantType);
		}
		int value8;
		if (CustomCore.TypeMgrExtraSkin.IsCaltrop.TryGetValue(plantType, out var value7))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsCaltrop.TryAdd(plantType, value7))
			{
				CustomCore.TypeMgrExtraSkin.IsCaltrop.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsCaltrop.TryGetValue(plantType, out value8) && CustomCore.TypeMgrExtraSkin.IsCaltrop.TryAdd(plantType, value8))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsCaltrop.Remove(plantType);
		}
		int value10;
		if (CustomCore.TypeMgrExtraSkin.IsCustomPlant.TryGetValue(plantType, out var value9))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsCustomPlant.TryAdd(plantType, value9))
			{
				CustomCore.TypeMgrExtraSkin.IsCustomPlant.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsCustomPlant.TryGetValue(plantType, out value10) && CustomCore.TypeMgrExtraSkin.IsCustomPlant.TryAdd(plantType, value10))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsCustomPlant.Remove(plantType);
		}
		int value12;
		if (CustomCore.TypeMgrExtraSkin.IsFirePlant.TryGetValue(plantType, out var value11))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsFirePlant.TryAdd(plantType, value11))
			{
				CustomCore.TypeMgrExtraSkin.IsFirePlant.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsFirePlant.TryGetValue(plantType, out value12) && CustomCore.TypeMgrExtraSkin.IsFirePlant.TryAdd(plantType, value12))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsFirePlant.Remove(plantType);
		}
		int value14;
		if (CustomCore.TypeMgrExtraSkin.IsIcePlant.TryGetValue(plantType, out var value13))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsIcePlant.TryAdd(plantType, value13))
			{
				CustomCore.TypeMgrExtraSkin.IsIcePlant.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsIcePlant.TryGetValue(plantType, out value14) && CustomCore.TypeMgrExtraSkin.IsIcePlant.TryAdd(plantType, value14))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsIcePlant.Remove(plantType);
		}
		int value16;
		if (CustomCore.TypeMgrExtraSkin.IsMagnetPlants.TryGetValue(plantType, out var value15))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsMagnetPlants.TryAdd(plantType, value15))
			{
				CustomCore.TypeMgrExtraSkin.IsMagnetPlants.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsMagnetPlants.TryGetValue(plantType, out value16) && CustomCore.TypeMgrExtraSkin.IsMagnetPlants.TryAdd(plantType, value16))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsMagnetPlants.Remove(plantType);
		}
		int value18;
		if (CustomCore.TypeMgrExtraSkin.IsNut.TryGetValue(plantType, out var value17))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsNut.TryAdd(plantType, value17))
			{
				CustomCore.TypeMgrExtraSkin.IsNut.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsNut.TryGetValue(plantType, out value18) && CustomCore.TypeMgrExtraSkin.IsNut.TryAdd(plantType, value18))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsNut.Remove(plantType);
		}
		int value20;
		if (CustomCore.TypeMgrExtraSkin.IsPlantern.TryGetValue(plantType, out var value19))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsPlantern.TryAdd(plantType, value19))
			{
				CustomCore.TypeMgrExtraSkin.IsPlantern.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsPlantern.TryGetValue(plantType, out value20) && CustomCore.TypeMgrExtraSkin.IsPlantern.TryAdd(plantType, value20))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsPlantern.Remove(plantType);
		}
		int value22;
		if (CustomCore.TypeMgrExtraSkin.IsPot.TryGetValue(plantType, out var value21))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsPot.TryAdd(plantType, value21))
			{
				CustomCore.TypeMgrExtraSkin.IsPot.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsPot.TryGetValue(plantType, out value22) && CustomCore.TypeMgrExtraSkin.IsPot.TryAdd(plantType, value22))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsPot.Remove(plantType);
		}
		int value24;
		if (CustomCore.TypeMgrExtraSkin.IsPotatoMine.TryGetValue(plantType, out var value23))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsPotatoMine.TryAdd(plantType, value23))
			{
				CustomCore.TypeMgrExtraSkin.IsPotatoMine.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsPotatoMine.TryGetValue(plantType, out value24) && CustomCore.TypeMgrExtraSkin.IsPotatoMine.TryAdd(plantType, value24))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsPotatoMine.Remove(plantType);
		}
		int value26;
		if (CustomCore.TypeMgrExtraSkin.IsPuff.TryGetValue(plantType, out var value25))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsPuff.TryAdd(plantType, value25))
			{
				CustomCore.TypeMgrExtraSkin.IsPuff.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsPuff.TryGetValue(plantType, out value26) && CustomCore.TypeMgrExtraSkin.IsPuff.TryAdd(plantType, value26))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsPuff.Remove(plantType);
		}
		int value28;
		if (CustomCore.TypeMgrExtraSkin.IsPumpkin.TryGetValue(plantType, out var value27))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsPumpkin.TryAdd(plantType, value27))
			{
				CustomCore.TypeMgrExtraSkin.IsPumpkin.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsPumpkin.TryGetValue(plantType, out value28) && CustomCore.TypeMgrExtraSkin.IsPumpkin.TryAdd(plantType, value28))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsPumpkin.Remove(plantType);
		}
		int value30;
		if (CustomCore.TypeMgrExtraSkin.IsSmallRangeLantern.TryGetValue(plantType, out var value29))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsSmallRangeLantern.TryAdd(plantType, value29))
			{
				CustomCore.TypeMgrExtraSkin.IsSmallRangeLantern.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsSmallRangeLantern.TryGetValue(plantType, out value30) && CustomCore.TypeMgrExtraSkin.IsSmallRangeLantern.TryAdd(plantType, value30))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsSmallRangeLantern.Remove(plantType);
		}
		int value32;
		if (CustomCore.TypeMgrExtraSkin.IsSpecialPlant.TryGetValue(plantType, out var value31))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsSpecialPlant.TryAdd(plantType, value31))
			{
				CustomCore.TypeMgrExtraSkin.IsSpecialPlant.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsSpecialPlant.TryGetValue(plantType, out value32) && CustomCore.TypeMgrExtraSkin.IsSpecialPlant.TryAdd(plantType, value32))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsSpecialPlant.Remove(plantType);
		}
		int value34;
		if (CustomCore.TypeMgrExtraSkin.IsSpickRock.TryGetValue(plantType, out var value33))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsSpickRock.TryAdd(plantType, value33))
			{
				CustomCore.TypeMgrExtraSkin.IsSpickRock.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsSpickRock.TryGetValue(plantType, out value34) && CustomCore.TypeMgrExtraSkin.IsSpickRock.TryAdd(plantType, value34))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsSpickRock.Remove(plantType);
		}
		int value36;
		if (CustomCore.TypeMgrExtraSkin.IsTallNut.TryGetValue(plantType, out var value35))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsTallNut.TryAdd(plantType, value35))
			{
				CustomCore.TypeMgrExtraSkin.IsTallNut.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsTallNut.TryGetValue(plantType, out value36) && CustomCore.TypeMgrExtraSkin.IsTallNut.TryAdd(plantType, value36))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsTallNut.Remove(plantType);
		}
		int value38;
		if (CustomCore.TypeMgrExtraSkin.IsTangkelp.TryGetValue(plantType, out var value37))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsTangkelp.TryAdd(plantType, value37))
			{
				CustomCore.TypeMgrExtraSkin.IsTangkelp.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsTangkelp.TryGetValue(plantType, out value38) && CustomCore.TypeMgrExtraSkin.IsTangkelp.TryAdd(plantType, value38))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsTangkelp.Remove(plantType);
		}
		int value40;
		if (CustomCore.TypeMgrExtraSkin.IsWaterPlant.TryGetValue(plantType, out var value39))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.IsWaterPlant.TryAdd(plantType, value39))
			{
				CustomCore.TypeMgrExtraSkin.IsWaterPlant.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.IsWaterPlant.TryGetValue(plantType, out value40) && CustomCore.TypeMgrExtraSkin.IsWaterPlant.TryAdd(plantType, value40))
		{
			CustomCore.TypeMgrExtraSkinBackup.IsWaterPlant.Remove(plantType);
		}
		int value42;
		if (CustomCore.TypeMgrExtraSkin.UmbrellaPlants.TryGetValue(plantType, out var value41))
		{
			if (CustomCore.TypeMgrExtraSkinBackup.UmbrellaPlants.TryAdd(plantType, value41))
			{
				CustomCore.TypeMgrExtraSkin.UmbrellaPlants.Remove(plantType);
			}
		}
		else if (CustomCore.TypeMgrExtraSkinBackup.UmbrellaPlants.TryGetValue(plantType, out value42) && CustomCore.TypeMgrExtraSkin.UmbrellaPlants.TryAdd(plantType, value42))
		{
			CustomCore.TypeMgrExtraSkinBackup.UmbrellaPlants.Remove(plantType);
		}
	}
}
