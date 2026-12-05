using Il2Cpp;
using MelonLoader;
namespace IceShroomKing.BepInEx;

internal static class IceShroomKingBoardState
{
	internal const float BaseCardCdSeconds = 25f;

	internal const float PerExplodePenaltySeconds = 25f;

	internal const int FreezeLevelBonus = 1000;

	internal static float AccumulatedExtraCd;

	internal static float CurrentFullCd()
	{
		return 25f + AccumulatedExtraCd;
	}

	internal static void ResetForNewLevel()
	{
		AccumulatedExtraCd = 0f;
	}
}
