using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace DoomBigGatlingPea.BepInEx;

public class DoomBigGatlingPea : MonoBehaviour
{
	public static int BulletId { get; set; } = 1000;

	public static int DoomParticles { get; set; } = 204;

	public static int DoomEffect { get; set; } = 205;

	public static int DoomSpark { get; set; } = 206;

	public BigGatling plant => gameObject.GetComponent<BigGatling>();

	public DoomBigGatlingPea(IntPtr i)
		: base(i)
	{
	}

	public void AnimRaised()
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			((Plant)plant).theStatus = (PlantStatus)8;
		}
	}

	public void AnimShoot()
	{
	}

	public void Awake()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).GetChild(3);
		Plant.PlantTag plantTag = ((Plant)plant).plantTag;
		plantTag.doubleBoxPlant = true;
		((Plant)plant).plantTag = plantTag;
		((Plant)plant).isConnected = true;
		((Plant)plant).theStatus = (PlantStatus)8;
		plant.attackSpeed = 0f;
		((Plant)plant).attackDamage = 500;
	}
}
