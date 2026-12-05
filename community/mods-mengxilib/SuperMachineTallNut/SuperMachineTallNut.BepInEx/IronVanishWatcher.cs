using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

internal static class IronVanishWatcher
{
	private const float ScanInterval = 0.25f;

	private const float HealPerVanish = 4800f;

	private static float _lastScanTime;

	private static IntPtr _boardPtr;

	private static readonly Dictionary<IntPtr, int> _prevMetalAlive = new Dictionary<IntPtr, int>();

	public static void Tick()
	{
		if (Time.time - _lastScanTime < 0.25f)
		{
			return;
		}
		_lastScanTime = Time.time;
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || ((Component)(object)instance).gameObject == null)
			{
				_prevMetalAlive.Clear();
				return;
			}
			if (_boardPtr != IntPtr.Zero && ((Il2CppObjectBase)(object)instance).Pointer != _boardPtr)
			{
				_prevMetalAlive.Clear();
			}
			_boardPtr = ((Il2CppObjectBase)(object)instance).Pointer;
			int vanishCount = 0;
			Dictionary<IntPtr, int> dictionary = new Dictionary<IntPtr, int>();
			foreach (Zombie componentsInChild in ((Component)(object)instance).GetComponentsInChildren<Zombie>())
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !(((Component)(object)componentsInChild).gameObject == null))
				{
					dictionary[((Il2CppObjectBase)(object)componentsInChild).Pointer] = ReadMetalState(componentsInChild, ref vanishCount);
				}
			}
			_prevMetalAlive.Clear();
			foreach (KeyValuePair<IntPtr, int> item in dictionary)
			{
				_prevMetalAlive[item.Key] = item.Value;
			}
			if (vanishCount > 0)
			{
				ApplyHeal(vanishCount);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperMachineTallNut] 铁器消失监视失败: " + ex.Message);
		}
	}

	private static int ReadMetalState(Zombie zombie, ref int vanishCount)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected I4, but got Unknown
		int num = 0;
		int value = 0;
		_prevMetalAlive.TryGetValue(((Il2CppObjectBase)(object)zombie).Pointer, out value);
		try
		{
			bool flag = IsMetalFirst((int)zombie.theFirstArmorType) && zombie.theFirstArmorHealth > 0 && zombie.theFirstArmor != null;
			if (flag)
			{
				num |= 1;
			}
			if ((value & 1) != 0 && !flag)
			{
				vanishCount++;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			bool flag2 = IsMetalSecond((int)zombie.theSecondArmorType) && zombie.theSecondArmorHealth > 0 && zombie.theSecondArmor != null;
			if (flag2)
			{
				num |= 2;
			}
			if ((value & 2) != 0 && !flag2)
			{
				vanishCount++;
			}
		}
		catch (Exception)
		{
		}
		return num;
	}

	private static bool IsMetalFirst(int type)
	{
		if (type != 2 && type != 4 && type != 7)
		{
			return type == 8;
		}
		return true;
	}

	private static bool IsMetalSecond(int type)
	{
		if (type != 1)
		{
			return type == 3;
		}
		return true;
	}

	private static void ApplyHeal(int count)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return;
			}
			float num = 4800f * (float)count;
			for (int i = 0; i < Lawnf.GetAllPlants().Count; i++)
			{
				Plant val = Lawnf.GetAllPlants()[i];
				if ((UnityEngine.Object)(object)val != null && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == 5191)
				{
					val.Recover(num, (DamageType)0, false, false);
					val.UpdateText();
					SuperMachineTallNutComponent component = ((Component)(object)val).GetComponent<SuperMachineTallNutComponent>();
					if (component != null)
					{
						component.UpdateSpriteBasedOnHealth(val.thePlantHealth);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] 铁器消失回血失败: " + ex.Message);
		}
	}
}
