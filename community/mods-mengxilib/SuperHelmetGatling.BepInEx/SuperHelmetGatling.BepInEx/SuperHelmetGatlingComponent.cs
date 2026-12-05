using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperHelmetGatling.BepInEx;

public class SuperHelmetGatlingComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	public int bulletCount;

	public bool isUltimateActive;

	public float ultimateTimer;

	public float ultimateDuration = 5f;

	public float ultimateShootInterval = 0.02f;

	public float lastUltimateShootTime;

	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	private void Awake()
	{
		if (!((UnityEngine.Object)(object)plant != null))
		{
			return;
		}
		try
		{
			((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
		}
		catch
		{
			try
			{
				((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0);
			}
			catch
			{
			}
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).isCrashed || !isUltimateActive)
		{
			return;
		}
		ultimateTimer += Time.deltaTime;
		if (ultimateTimer >= ultimateDuration)
		{
			isUltimateActive = false;
			ultimateTimer = 0f;
			lastUltimateShootTime = 0f;
		}
		else
		{
			if (!HasZombieAhead() || !(Time.time - lastUltimateShootTime >= ultimateShootInterval))
			{
				return;
			}
			lastUltimateShootTime = Time.time;
			for (int i = 0; i < 3; i++)
			{
				if ((UnityEngine.Object)(object)plant != null && !((Plant)plant).isCrashed)
				{
					try
					{
						((Shooter)plant).Shoot1();
					}
					catch
					{
					}
				}
			}
		}
	}

	private bool HasZombieAhead()
	{
		try
		{
			List<Zombie> zombiesByRow = Lawnf.GetZombiesByRow(((Plant)plant).thePlantRow, false);
			if (zombiesByRow == null)
			{
				return false;
			}
			float x = ((Component)(object)plant).transform.position.x;
			for (int i = 0; i < zombiesByRow.Count; i++)
			{
				Zombie val = zombiesByRow[i];
				if (!((UnityEngine.Object)(object)val == null) && ((Component)(object)val).transform.position.x > x + 0.1f)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public void TriggerUltimate()
	{
		if (!isUltimateActive)
		{
			isUltimateActive = true;
			ultimateTimer = 0f;
			lastUltimateShootTime = Time.time;
		}
	}
}
