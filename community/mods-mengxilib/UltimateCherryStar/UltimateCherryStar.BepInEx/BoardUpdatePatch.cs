using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryStar.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
public class BoardUpdatePatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		if ((Object)(object)Board.Instance == null || (Object)(object)CreatePlant.Instance == null)
		{
			return;
		}
		UltimateCherryStar[] array = ((Component)(object)Board.Instance).gameObject.transform.GetComponentsInChildren<UltimateCherryStar>();
		if (array == null || array.Length == 0)
		{
			return;
		}
		Core.UltimateCherryStartMeteoriteCountDown -= Time.deltaTime;
		if (!(Core.UltimateCherryStartMeteoriteCountDown <= 0f))
		{
			return;
		}
		Core.UltimateCherryStartMeteoriteCountDown = Core.UltimateCherryStartMeteoriteInterval;
		UltimateCherryStar[] array2 = array;
		foreach (UltimateCherryStar ultimateCherryStar in array2)
		{
			Object obj;
			if (ultimateCherryStar == null)
			{
				obj = null;
			}
			else
			{
				UltimateStar plant = ultimateCherryStar.plant;
				obj = (((Object)(object)plant != null) ? ((Entity)plant).anim : null);
			}
			if (obj != null)
			{
				((Entity)ultimateCherryStar.plant).anim.SetTrigger("summon");
			}
		}
		if (UltimateCherryStar.Meteorite != null)
		{
			GameObject gameObject = Object.Instantiate(UltimateCherryStar.Meteorite, ((Component)(object)Board.Instance).gameObject.transform);
			if (gameObject != null)
			{
				gameObject.name = "UltimateCherryStartMeteorite";
				gameObject.AddComponent<BigStar>();
			}
		}
	}
}
