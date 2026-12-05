using Il2Cpp;
using MelonLoader;
namespace FertilizeTallNut.BepInEx;

internal static class FertilizeTallNutFertilizeTargetGate
{
	internal static bool HasFertilizeUseContext;

	internal static bool CellHadNativeTallNutBeforeFertilize;

	internal static void Reset()
	{
		HasFertilizeUseContext = false;
		CellHadNativeTallNutBeforeFertilize = false;
	}
}
