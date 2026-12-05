using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateMachineStar;

public class UltimateMachineStartMeteorite : MonoBehaviour
{
	[HarmonyPatch(typeof(BigStar), "Crash")]
	public class UltimateMachineStar_Crash
	{
		[HarmonyPrefix]
		private static bool Prefix(BigStar __instance)
		{
			if (((Component)(object)__instance).gameObject.name.Contains("UltimateMachineStartMeteorite"))
			{
				try
				{
					try
					{
						GameAPP.PlaySound(40, 0.5f, 1f);
					}
					catch
					{
					}
					int num = 18000;
					Il2CppArrayBase<Zombie> il2CppArrayBase = Resources.FindObjectsOfTypeAll<Zombie>();
					for (int i = 0; i < il2CppArrayBase.Length; i++)
					{
						Zombie val = il2CppArrayBase[i];
						if (!((Object)(object)val == null))
						{
							GameObject gameObject = ((Component)(object)val).gameObject;
							if (!(gameObject == null) && gameObject.activeInHierarchy && !val.beforeDying && !val.isMindControlled)
							{
								val.BodyTakeDamage(num);
							}
						}
					}
				}
				catch
				{
				}
				finally
				{
					try
					{
						Object.Destroy(((Component)(object)__instance).gameObject);
					}
					catch
					{
					}
				}
				return false;
			}
			return true;
		}
	}

	public static float UltimateMachineStartMeteoriteCountDown;

	public static float UltimateMachineStartMeteoriteInterval = 30f;

	private void Awake()
	{
		UltimateMachineStartMeteoriteCountDown = 10f;
	}

	private void Update()
	{
		if (!((Object)(object)Board.Instance != null) || !((Object)(object)CreatePlant.Instance != null) || !Board.Instance.ObjectExist<UltimateMachineStar>())
		{
			return;
		}
		UltimateMachineStartMeteoriteCountDown -= Time.deltaTime;
		if (!(UltimateMachineStartMeteoriteCountDown < 0f))
		{
			return;
		}
		UltimateMachineStartMeteoriteCountDown = UltimateMachineStartMeteoriteInterval;
		foreach (UltimateMachineStar componentsInChild in ((Component)(object)Board.Instance).gameObject.transform.GetComponentsInChildren<UltimateMachineStar>())
		{
			((Entity)componentsInChild.plant).anim.SetTrigger("summon");
		}
		GameObject gameObject = Object.Instantiate(UltimateMachineStar.Meteorite, ((Component)(object)Board.Instance).gameObject.transform);
		if (gameObject != null)
		{
			gameObject.name = "UltimateMachineStartMeteorite";
			gameObject.AddComponent<BigStar>();
		}
	}
}
