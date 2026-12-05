using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace NuclearDoomSniperPeaMod;

[HarmonyPatch(typeof(DoomSniper), "SearchZombie")]
internal static class DoomSniperSearchPatch
{
	[HarmonyPrefix]
	private static bool Prefix(DoomSniper __instance, ref GameObject __result)
	{
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			NuclearDoomSniperPea component = ((Component)(object)__instance).GetComponent<NuclearDoomSniperPea>();
			if (component != null)
			{
				DoomSniper plant = component.Plant;
				if ((Object)(object)plant == null || (Object)(object)((Entity)plant).board == null)
				{
					__result = null;
					return false;
				}
				Zombie val = null;
				float num = float.MaxValue;
				Board board = ((Entity)plant).board;
				if ((Object)(object)board != null && board.zombieArray != null)
				{
					Vector3 vector;
					if (((Plant)plant).shoot != null)
					{
						vector = ((Plant)plant).shoot.position;
					}
					else
					{
						vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
					}
					foreach (Zombie item in board.zombieArray)
					{
						if ((Object)(object)item == null || !component.SearchUniqueZombie(item))
						{
							continue;
						}
						Transform transform = ((Component)(object)item).transform;
						if (transform == null)
						{
							continue;
						}
						Vector3 position = transform.position;
						if (position.x > vector.x)
						{
							Vector3 vector2 = position - vector;
							float num2 = vector2.x * vector2.x + vector2.y * vector2.y;
							if (num2 < num)
							{
								num = num2;
								val = item;
							}
						}
					}
				}
				if ((Object)(object)val != null)
				{
					((Plant)plant).targetZombie = val;
					__result = ((Component)(object)val).gameObject;
				}
				else
				{
					((Plant)plant).targetZombie = null;
					__result = null;
				}
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
