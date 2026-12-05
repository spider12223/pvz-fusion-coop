using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CrazySqualourBepInEx;

[HarmonyPatch(typeof(Squash))]
public class SqualourUpdatePatch
{
	[HarmonyPatch("SquashUpdate")]
	[HarmonyPrefix]
	public static bool Prefix(Squash __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 248 || (int)((Plant)__instance).thePlantType == 1913 || (int)((Plant)__instance).thePlantType == 1914)
		{
			List<Plant> list = ((IEnumerable<Plant>)Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn + 1, ((Plant)__instance).thePlantRow).ToArray()).ToList();
			EndoFlameSaver endoFlameSaver = default;
			foreach (Plant item in list)
			{
				if ((!((Object)(object)item != (Object)null) || (int)item.thePlantType != 254) && (int)item.thePlantType != 228)
				{
					continue;
				}
				Plant val = item;
				if (((Component)__instance).TryGetComponent<EndoFlameSaver>(out endoFlameSaver))
				{
					endoFlameSaver.endoFlame = item;
					__instance.isJump = true;
					((Entity)__instance).anim.SetTrigger("lookleft");
					((Component)__instance).transform.SetParent(((Component)((Entity)__instance).board).transform);
					__instance.startTime = Time.time;
					__instance.endPos = ((Vector2)(((Component)((Entity)item).axis).transform.position));
					((Plant)__instance).targetZombie = null;
					((Plant)__instance).invincible = true;
					foreach (BoxCollider2D item2 in (Il2CppArrayBase<BoxCollider2D>)(object)__instance.boxCols)
					{
						((Behaviour)item2).enabled = false;
					}
				}
				return false;
			}
		}
		return true;
	}

	[HarmonyPatch("AnimMove")]
	[HarmonyPrefix]
	public static bool Prefix_(Squash __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 248 || (int)((Plant)__instance).thePlantType == 1913 || (int)((Plant)__instance).thePlantType == 1914)
		{
			bool flag = false;
			Plant val = null;
			EndoFlameSaver endoFlameSaver = default;
			foreach (Plant item in ((IEnumerable<Plant>)Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn + 1, ((Plant)__instance).thePlantRow).ToArray()).ToList())
			{
				if ((int)item.thePlantType == 254 || (int)item.thePlantType == 228)
				{
					flag = true;
					val = item;
					if (((Component)__instance).TryGetComponent<EndoFlameSaver>(out endoFlameSaver))
					{
						endoFlameSaver.endoFlame = item;
					}
					break;
				}
			}
			if (flag)
			{
				SpriteRenderer component = ((Component)((Entity)__instance).axis).GetComponent<SpriteRenderer>();
				Object.Destroy((Object)(object)component);
				((Plant)__instance).freeMoving = false;
				((Plant)__instance).RemoveFromList();
				Vector2 val2 = new Vector2(((Component)((Entity)val).axis).transform.position.x, ((Component)((Entity)val).axis).transform.position.y + 1.75f);
				((Plant)__instance).startPos = ((Component)((Entity)__instance).axis).transform.position;
				__instance.endPos = val2;
				((MonoBehaviour)__instance).StartCoroutine(__instance.MoveToZombie(((Vector2)(val2)), 5f));
			}
			return !flag;
		}
		return true;
	}
}
