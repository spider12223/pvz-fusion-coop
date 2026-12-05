using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace Creeper;

public class Creeper : MonoBehaviour
{
	[HarmonyPatch(typeof(UltimateMachineNutZombie), "GetDamage")]
	public class SafeDamageCapPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateMachineNutZombie __instance, ref long theDamage, DmgType theDamageType, bool fix, ref long __result)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				long num = CalculateDamageDirectly(__instance, theDamage, theDamageType, fix);
				__result = num;
				return false;
			}
			catch (Exception value)
			{
				Debug.LogError(((Object)($"Damage cap failed: {value}")));
				return true;
			}
		}

		private static long CalculateDamageDirectly(UltimateMachineNutZombie zombie, long baseDamage, DmgType damageType, bool fix)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (fix)
			{
				return Math.Max(1L, baseDamage);
			}
			long val = baseDamage;
			long damageCap = GetDamageCap(zombie, damageType);
			val = Math.Min(val, damageCap);
			return Math.Max(1L, val);
		}

		private static long GetDamageCap(UltimateMachineNutZombie zombie, DmgType type)
		{
			if (1 == 0)
			{
			}
			int num = 99999999;
			if (1 == 0)
			{
			}
			return num;
		}
	}

	public static int PlantID = -2005;

	public float Timer = 0f;

	public const float Interval = 11f;

	public const float Timers = 1f;

	public int i = 0;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	public void Awake()
	{
		if (!((Object)(object)plant == (Object)null) && !((Object)(object)Board.Instance == (Object)null))
		{
			Timer = 0f;
			i = 0;
		}
	}

	public void Update()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == (Object)null)
		{
			return;
		}
		Timer += Time.deltaTime;
		if (Timer >= 1f && this.i == 0)
		{
			for (int i = 0; i < Board.Instance.columnNum; i++)
			{
				for (int j = 0; j < Board.Instance.rowNum; j++)
				{
					Board.Instance.boardAction.SetDoom(i, j, false, default(Vector2), 99999999, null, true, (PlantType)(-1), (ParticleType)25);
				}
			}
			this.i++;
		}
		if (!(Timer >= 11f))
		{
			return;
		}
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff1))
		{
			int num = Random.Range(0, 3);
			if (num < 1)
			{
				Timer = 6f;
				for (int k = 0; k < Board.Instance.columnNum; k++)
				{
					for (int l = 0; l < Board.Instance.rowNum; l++)
					{
						Board.Instance.boardAction.SetDoom(k, l, false, default(Vector2), 99999999, null, true, (PlantType)(-1), (ParticleType)25);
					}
				}
			}
			else
			{
				((Plant)plant).Die((Plant.DieReason)0);
			}
		}
		else
		{
			((Plant)plant).Die((Plant.DieReason)0);
		}
	}
}
