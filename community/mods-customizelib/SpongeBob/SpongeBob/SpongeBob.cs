using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SpongeBob;

public class SpongeBob : MonoBehaviour
{
	public static int PlantID = -2022;

	private float attackTimer = 0f;

	private const float attackInterval = 0.5f;

	public ObsidianWallNut plant => ((Component)this).gameObject.GetComponent<ObsidianWallNut>();

	public SpongeBob(IntPtr i)
		: base(i)
	{
	}

	private void Update()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			attackTimer += Time.deltaTime;
			if (attackTimer >= 0.5f)
			{
				attackTimer = 0f;
				GarlicFume__Attack();
			}
		}
	}

	public void GarlicFume__Attack()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == (Object)null || (Object)(object)Board.Instance == (Object)null)
		{
			return;
		}
		try
		{
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null && (Object)(object)((Component)current).gameObject != (Object)null && ((Component)current).gameObject.activeInHierarchy && !current.isMindControlled && current.theZombieRow == ((Plant)plant).thePlantRow && ((Entity)current).axis.position.x >= ((Entity)plant).axis.position.x - 1.125f && ((Entity)current).axis.position.x <= ((Entity)plant).axis.position.x + 1.125f)
				{
					if (((Plant)plant).thePlantHealth >= 5350 && ((Plant)plant).thePlantHealth <= ((Plant)plant).thePlantMaxHealth)
					{
						PlantExtensions.TakeDamage(current, (DmgType)10, 5, (PlantType)(-1), true);
						current.SetJalaed();
					}
					if (((Plant)plant).thePlantHealth >= 2650 && ((Plant)plant).thePlantHealth <= 5350)
					{
						current.AddfreezeLevel(25, 0);
					}
					if (((Plant)plant).thePlantHealth <= 2650)
					{
						current.AddPoisonLevel();
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
