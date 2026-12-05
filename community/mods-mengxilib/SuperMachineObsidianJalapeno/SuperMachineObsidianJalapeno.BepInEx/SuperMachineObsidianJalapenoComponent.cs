using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

public class SuperMachineObsidianJalapenoComponent : MonoBehaviour
{
	private ObsidianJalapeno _plant;

	private int _feedCount;

	private bool _initializedHealth;

	public SuperMachineObsidianJalapenoComponent()
		: base(ClassInjector.DerivedConstructorPointer<SuperMachineObsidianJalapenoComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperMachineObsidianJalapenoComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		ApplySpawnHealth(force: true);
	}

	private void Start()
	{
		ApplySpawnHealth(force: true);
	}

	private void Update()
	{
		if (!_initializedHealth)
		{
			ApplySpawnHealth(force: false);
		}
	}

	private void ApplySpawnHealth(bool force)
	{
		_plant = GetComponent<ObsidianJalapeno>();
		if (!((UnityEngine.Object)(object)_plant == null))
		{
			int num = 2560000;
			if (force || ((Plant)_plant).thePlantMaxHealth < num || ((Plant)_plant).thePlantHealth < num)
			{
				((Plant)_plant).thePlantMaxHealth = num;
				((Plant)_plant).thePlantHealth = num;
				((Plant)_plant).UpdateText();
			}
			_initializedHealth = ((Plant)_plant).thePlantHealth >= num;
		}
	}

	public void OnFedMetal()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		_feedCount++;
		if (_feedCount < 5)
		{
			return;
		}
		_feedCount = 0;
		if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)((Entity)_plant).board == null || ((Entity)_plant).axis == null)
		{
			return;
		}
		if (UnityEngine.Random.value < 0.5f)
		{
			int num = ((((Plant)_plant).attackDamage > 0) ? ((Plant)_plant).attackDamage : 1800);
			try
			{
				for (int i = 0; i < ((Entity)_plant).board.rowNum; i++)
				{
					((Entity)_plant).board.boardAction.CreateFireLine(i, num, false, false, true, (Il2CppSystem.Action<Zombie>)null, ((Plant)_plant).thePlantType);
				}
				return;
			}
			catch
			{
				for (int j = 0; j < ((Entity)_plant).board.rowNum; j++)
				{
					foreach (Zombie item in ((Entity)_plant).board.zombieArray)
					{
						if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == j)
						{
							((Entity)item).TakeDamage(num, (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
							item.SetJalaed();
						}
					}
				}
				return;
			}
		}
		try
		{
			Vector3 position = ((Entity)_plant).axis.position;
			((Entity)_plant).board.boardAction.CreateFreeze(new Vector2(position.x, position.y), 4f, true);
		}
		catch
		{
			foreach (Zombie item2 in ((Entity)_plant).board.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item2 == null))
				{
					item2.SetFreeze(4f, 0);
				}
			}
		}
	}
}
