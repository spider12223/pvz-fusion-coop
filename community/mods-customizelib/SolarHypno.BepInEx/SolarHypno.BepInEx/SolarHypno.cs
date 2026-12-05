using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SolarHypno.BepInEx;

public class SolarHypno : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1954;

	public static BulletType BulletID = (BulletType)1954;

	public static BulletType BulletSkinID = (BulletType)1955;

	public static GameObject SmallSun;

	public static GameObject SmallSunSkin;

	public SolarCabbage plant => ((Component)this).gameObject.GetComponent<SolarCabbage>();

	public void Awake()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			((Plant)plant).shoot = ((Component)this).transform.FindChild("Back/Shoot");
			((Plant)plant).attributeCount = 5;
		}
	}

	public void Update()
	{
		if ((Object)(object)plant == (Object)null)
		{
			return;
		}
		if (((Plant)plant).attributeCount <= 0)
		{
			((Plant)plant).Die((Plant.DieReason)0);
		}
		if (!((Object)(object)((Entity)plant).board == (Object)null) && ((Entity)plant).board.solarCountDown <= 0f)
		{
			if ((Object)(object)Solar.Instance == (Object)null)
			{
				((Entity)plant).anim.SetTrigger("super");
				((Entity)plant).board.CreateSolar();
				Solar.Instance.deathTime = 30f;
			}
			else
			{
				Solar instance = Solar.Instance;
				instance.deathTime += 15f;
			}
			((Entity)plant).board.solarCountDown = ((Entity)plant).board.solarMaxTime;
		}
	}

	static SolarHypno()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
