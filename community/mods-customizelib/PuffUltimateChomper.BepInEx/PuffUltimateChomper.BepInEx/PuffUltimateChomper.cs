using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace PuffUltimateChomper.BepInEx;

public class PuffUltimateChomper : MonoBehaviour
{
	public static ID PlantID = ((ID)(1959));

	public UltimateChomper plant => ((Component)this).gameObject.GetComponent<UltimateChomper>();

	public void Awake()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			((Plant)plant).isShort = true;
			((Plant)plant).uncrashable = true;
			((Plant)plant).shoot = ((Component)this).transform.FindChild("PuffCherrychomper/Shoot");
		}
	}

	public void Update()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (!((Object)(object)plant == (Object)null) && (Object)(object)((Plant)plant).targetZombie == (Object)null && (int)GameAPP.theGameStatus == 0)
		{
			((Chomper)plant).ChomperSearchZombie((Collider2D)null);
		}
	}

	static PuffUltimateChomper()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
