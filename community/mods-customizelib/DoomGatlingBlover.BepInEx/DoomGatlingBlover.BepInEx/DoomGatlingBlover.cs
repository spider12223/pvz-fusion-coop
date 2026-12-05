using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

public class DoomGatlingBlover : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1950;

	public UltimateGatlingBlover plant => ((Component)this).gameObject.GetComponent<UltimateGatlingBlover>();

	public void Start()
	{
		((Plant)plant).shoot = ((Component)this).gameObject.transform.FindChild("PeaShooter_Head/Shoot");
	}

	public void Update()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant != (Object)null && (int)GameAPP.theGameStatus == 0)
		{
			if (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("枕戈待旦")))
			{
				UltimateGatlingBlover val = plant;
				((Plant)val).thePlantAttackCountDown = ((Plant)val).thePlantAttackCountDown - Time.deltaTime;
			}
			plant.coordination = 0f;
		}
	}

	public bool IsBigShoot()
	{
		return ((Plant)plant).attributeCount % (CoreTools.TravelAdvanced("核能威慑") ? 4 : 8) == 0;
	}

	public BulletType GetBulletType()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (IsBigShoot())
		{
			return GetBigBulletType();
		}
		return GetNormalBulletType();
	}

	public virtual BulletType GetNormalBulletType()
	{
		return (BulletType)23;
	}

	public virtual BulletType GetBigBulletType()
	{
		return (BulletType)126;
	}

	static DoomGatlingBlover()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
