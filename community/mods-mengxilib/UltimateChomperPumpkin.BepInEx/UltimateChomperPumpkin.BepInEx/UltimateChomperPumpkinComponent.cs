using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateChomperPumpkin.BepInEx;

public class UltimateChomperPumpkinComponent : MonoBehaviour
{
	private int _lastHealth = 16000;

	private int _lostSinceLastBomb;

	private bool _lowHpDevourUsed;

	private ChomperPumpkin Shell
	{
		get
		{
			try
			{
				if (this == null || gameObject == null)
				{
					return null;
				}
				return gameObject.GetComponent<ChomperPumpkin>();
			}
			catch
			{
				return null;
			}
		}
	}

	public UltimateChomperPumpkinComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateChomperPumpkinComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateChomperPumpkinComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ChomperPumpkin shell = Shell;
		if ((UnityEngine.Object)(object)shell == null)
		{
			return;
		}
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	internal void HealFromCherryExplosion(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			AddHealthSafe(plant, Mathf.RoundToInt(1600f));
		}
		catch
		{
		}
	}

	private void HandleChomperDigestionAcceleration(ChomperPumpkin p)
	{
	}

	private static bool IsChomperType(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (UnityEngine.Object)(object)((Component)(object)plant).GetComponent<Chomper>() != null;
		}
		catch
		{
			return false;
		}
	}

	private void HandleHpLossBomb(ChomperPumpkin p)
	{
		int num;
		try
		{
			num = ((Plant)p).thePlantHealth;
		}
		catch
		{
			return;
		}
		if (num < 0)
		{
			num = 0;
		}
		if (num > _lastHealth)
		{
			_lastHealth = num;
			return;
		}
		int num2 = _lastHealth - num;
		if (num2 > 0)
		{
			_lostSinceLastBomb += num2;
			_lastHealth = num;
			while (_lostSinceLastBomb >= 500)
			{
				_lostSinceLastBomb -= 500;
				TryCreateSelfCherryExplosion(p);
			}
		}
	}

	private void TryCreateSelfCherryExplosion(ChomperPumpkin p)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)p).transform.position;
			int num = ((Plant)p).thePlantRow;
			if (num < 0)
			{
				num = 0;
			}
			Board.Instance.boardAction.CreateCherryExplode((Vector2)position, num, (CherryBombType)0, 1800, (PlantType)(-1), (Il2CppSystem.Action<Zombie>)null, true);
		}
		catch
		{
		}
	}

	private void HandleLowHpDevour(ChomperPumpkin p)
	{
		if (!_lowHpDevourUsed)
		{
			int thePlantHealth;
			try
			{
				thePlantHealth = ((Plant)p).thePlantHealth;
			}
			catch
			{
				return;
			}
			if (thePlantHealth > 0 && thePlantHealth < 3000)
			{
				_lowHpDevourUsed = true;
				TrySwallowNearbyZombiesAndHeal(p);
			}
		}
	}

	private static System.Collections.Generic.List<Zombie> GetAllZombiesSafe()
	{
		System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies != null)
			{
				foreach (Zombie item in allZombies)
				{
					if ((UnityEngine.Object)(object)item != null)
					{
						list.Add(item);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private void TrySwallowNearbyZombiesAndHeal(ChomperPumpkin p)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int amount = 8000;
		try
		{
			System.Collections.Generic.List<Zombie> allZombiesSafe = GetAllZombiesSafe();
			if (allZombiesSafe.Count == 0)
			{
				AddHealthSafe((Plant)(object)p, amount);
				return;
			}
			int thePlantRow = ((Plant)p).thePlantRow;
			if (thePlantRow < 0)
			{
				AddHealthSafe((Plant)(object)p, amount);
				return;
			}
			float x = ((Component)(object)p).transform.position.x;
			float num = 3f;
			foreach (Zombie item in allZombiesSafe)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				try
				{
					if (item.theZombieRow == thePlantRow && !TypeMgr.IsBossZombie(item.theZombieType) && !TypeMgr.IsDriverZombie(item.theZombieType) && Mathf.Abs(((Component)(object)item).transform.position.x - x) <= num)
					{
						try
						{
							item.Die(2);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		AddHealthSafe((Plant)(object)p, amount);
	}

	private static void AddHealthSafe(Plant plant, int amount)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || amount <= 0)
		{
			return;
		}
		try
		{
			int num = ((plant.thePlantMaxHealth > 0) ? plant.thePlantMaxHealth : 16000);
			int num2 = plant.thePlantHealth + amount;
			if (num > 0 && num2 > num)
			{
				num2 = num;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			plant.thePlantHealth = num2;
			try
			{
				_ = GameAPP.theGameStatus;
			}
			catch
			{
			}
		}
		catch
		{
		}
	}
}
