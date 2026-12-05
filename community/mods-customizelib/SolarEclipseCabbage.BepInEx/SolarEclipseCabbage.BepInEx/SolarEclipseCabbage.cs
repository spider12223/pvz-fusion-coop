using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

public class SolarEclipseCabbage : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1944;

	public static BulletType BulletID = (BulletType)1944;

	public static BulletType BulletSkinID = (BulletType)1945;

	public static ParticleType ParticleType = (ParticleType)1944;

	public static BuffID BuffID = ((BuffID)(-1));

	public bool byTimer = false;

	public SolarCabbage plant => ((Component)this).gameObject.GetComponent<SolarCabbage>();

	public void Update()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && !((Object)(object)((Entity)plant).board == (Object)null) && !((Object)(object)((Entity)plant).anim == (Object)null) && Lawnf.TravelAdvanced(((BuffID)(BuffID))) && Lawnf.GetPlantCount((PlantType)302, ((Entity)plant).board) > 0 && Lawnf.GetPlantCount(PlantID, ((Entity)plant).board) > 0 && (Object)(object)Lunar.Instance != (Object)null && Lunar.Instance.lifeTimer <= 7f && Lunar.Instance.red)
		{
			Lunar instance = Lunar.Instance;
			instance.lifeTimer += 15f;
		}
	}

	public void SolarEclipseCabbage_SuperSkill()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (!byTimer)
		{
			((Plant)plant).Recover((float)((Plant)plant).thePlantMaxHealth, (DamageType)0, true, false);
			((Plant)plant).flashCountDown = 1f;
		}
		if (byTimer && (Object)(object)SolarEclipse.Instance != (Object)null)
		{
			byTimer = false;
			return;
		}
		byTimer = false;
		if ((Object)(object)Solar.Instance != (Object)null)
		{
			Solar.Instance.Awake();
		}
		else if ((Object)(object)SolarEclipse.Instance == (Object)null)
		{
			if (!((Object)(object)((Entity)plant).board == (Object)null))
			{
				SolarEclipse component = Object.Instantiate<GameObject>(Core.SolarEclipse, new Vector3(-25f, 33f, 0f), Quaternion.identity, ((Component)((Entity)plant).board).transform).GetComponent<SolarEclipse>();
				component.targetPosition = new Vector3(-9.5f, 6.5f);
				GameAPP.PlaySound(95, 0.5f, 1f);
			}
		}
		else
		{
			SolarEclipse.Instance.deathTime += 15f;
		}
	}

	public static void RegisterSuperSkill()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I4, but got Unknown
		CustomCore.RegisterSuperSkill((int)PlantID, (Func<Plant, int>)((Plant plant) => 1000), (Action<Plant>)((Plant plant) =>
		{
			((Entity)plant).anim.SetTrigger("super");
		}), 1000);
	}

	static SolarEclipseCabbage()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
	}
}
