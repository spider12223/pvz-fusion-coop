using Il2Cpp;
using MelonLoader;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace IceShroomKing.BepInEx;

internal static class IceShroomKingCardMatch
{
	internal static bool IsKingCard(CardUI c)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if ((Object)(object)c == null)
		{
			return false;
		}
		if ((int)c.thePlantType == 5139 || c.theSeedType == 5139)
		{
			return true;
		}
		CheckCardState componentInParent = ((Component)(object)c).GetComponentInParent<CheckCardState>();
		if (componentInParent != null && (int)componentInParent.cardType == 5139)
		{
			return (int)c.thePlantType == 10;
		}
		return false;
	}
}
