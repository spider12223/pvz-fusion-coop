using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

public class UltimateCornFume : MonoBehaviour
{
	public static ID PlantID = ((ID)(1966));

	public static ID BulletID = ((ID)(1967));

	public float recover = 1f;

	public CornFume plant => ((Component)this).gameObject.GetComponent<CornFume>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("FumeShroom_head/Shoot");
	}

	public void Update()
	{
		if (!((Object)(object)plant != (Object)null))
		{
			return;
		}
		if ((float)((Plant)plant).thePlantHealth < (float)((Plant)plant).thePlantMaxHealth * 0.15f)
		{
			((Plant)plant).thePlantAttackCountDown = 0.5f;
		}
		if (((Plant)plant).attributeCountdown <= 0f)
		{
			recover -= Time.deltaTime * ((Plant)plant).attributeSpeed;
			if (recover <= 0f)
			{
				((Plant)plant).Recover((float)((Plant)plant).thePlantMaxHealth * 0.05f * (CoreTools.TravelAdvanced("滑滑梯") ? 3f : 1f), (DamageType)0, true, false);
				recover = 1f;
			}
		}
		if (!(((Plant)plant).thePlantAttackCountDown > 0f))
		{
			return;
		}
		((Plant)plant).UpdateAttackCountDown(Time.deltaTime);
		if (!(((Plant)plant).thePlantAttackCountDown <= 0f))
		{
			return;
		}
		((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackInterval;
		bool flag = false;
		var enumerator = plant.GetZombies().GetEnumerator();
		while (enumerator.MoveNext())
		{
			Zombie current = enumerator.Current;
			if (!((Plant)plant).SearchUniqueZombie(current))
			{
				continue;
			}
			flag = true;
			break;
		}
		if (flag)
		{
			((Entity)plant).anim.SetTrigger("shoot");
		}
	}

	static UltimateCornFume()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
