using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace CoffeeBeanSale.BepInEx;

internal static class CoffeeBeanSaleSunDiscount
{
	private static IntPtr _boardPtr = IntPtr.Zero;

	private static readonly Dictionary<int, int> DiscountByPlantType = new Dictionary<int, int>();

	private static readonly Dictionary<int, float> PromoTargetFullCdByPlantType = new Dictionary<int, float>();

	private static void ResetIfBoardChanged(Board board)
	{
		if (!(((Il2CppObjectBase)(object)board).Pointer == IntPtr.Zero) && !(_boardPtr == ((Il2CppObjectBase)(object)board).Pointer))
		{
			_boardPtr = ((Il2CppObjectBase)(object)board).Pointer;
			DiscountByPlantType.Clear();
			PromoTargetFullCdByPlantType.Clear();
		}
	}

	internal static void ClearIfNoBoard()
	{
		if ((!((UnityEngine.Object)(object)Board.Instance != null) || !(((Il2CppObjectBase)(object)Board.Instance).Pointer != IntPtr.Zero)) && !(_boardPtr == IntPtr.Zero))
		{
			_boardPtr = IntPtr.Zero;
			DiscountByPlantType.Clear();
			PromoTargetFullCdByPlantType.Clear();
		}
	}

	internal static void AddDiscountForPlantType(PlantType type, int amount)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		//IL_004f: Expected I4, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Board instance = Board.Instance;
		if (!((UnityEngine.Object)(object)instance == null) && !(((Il2CppObjectBase)(object)instance).Pointer == IntPtr.Zero))
		{
			ResetIfBoardChanged(instance);
			if (DiscountByPlantType.GetValueOrDefault((int)type) <= 0)
			{
				DiscountByPlantType[(int)type] = DiscountByPlantType.GetValueOrDefault((int)type) + amount;
				CoffeeBeanSaleCardCostSync.ReapplyDiscountToAllCardsOfType(type);
			}
		}
	}

	internal static bool IsTypeAlreadyDiscounted(PlantType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetDiscount(type) > 0;
	}

	internal static int GetDiscount(PlantType type)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		ClearIfNoBoard();
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null || ((Il2CppObjectBase)(object)instance).Pointer == IntPtr.Zero)
		{
			return 0;
		}
		ResetIfBoardChanged(instance);
		return DiscountByPlantType.GetValueOrDefault((int)type);
	}

	internal static bool TryGetPromoTargetFullCd(PlantType type, out float targetFullCd)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		return PromoTargetFullCdByPlantType.TryGetValue((int)type, out targetFullCd);
	}

	internal static void SetPromoTargetFullCd(PlantType type, float targetFullCd)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		PromoTargetFullCdByPlantType[(int)type] = targetFullCd;
	}
}
