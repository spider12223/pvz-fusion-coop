using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;

namespace VolcanicRockFume.BepInEx;

public class VolcanicRockFume(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	public static int PlantID = 5104;

	public static BuffID BuffHotVolcano = -1;

	public static BuffID BuffExplosive = -1;

	private FireFume _cachedPlant;

	private int _energy;

	private bool _appliedHotVolcanoAttackSpeed;

	private TextMeshPro _energyText;

	private TextMeshPro _energyTextShadow;

	private bool _energyTextInitialized;

	private int _lastDisplayedEnergy = -1;

	private float _lastEnergyTextInitTime = -1f;

	private static PropertyInfo _cachedHealthSliderProperty;

	private static PropertyInfo _cachedTextHeadProperty;

	private static bool _reflectionInitialized = false;

	public FireFume Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null && gameObject != null)
			{
				_cachedPlant = gameObject.GetComponent<FireFume>();
			}
			return _cachedPlant;
		}
	}

	private void Awake()
	{
		_energy = 0;
	}

	private void Update()
	{
		ApplyHotVolcanoAttackSpeedIfNeeded();
		DoFastShootContinuousDamage();
		CheckFastShootStopByNoZombie();
		UpdateEnergyTextLogic();
	}

	private void DoFastShootContinuousDamage()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		bool fastShoot;
		try
		{
			fastShoot = ((Shooter)Plant).fastShoot;
		}
		catch
		{
			return;
		}
		if (!fastShoot)
		{
			return;
		}
		bool flag = Lawnf.TravelAdvanced((AdvBuff)BuffHotVolcano);
		int thePlantRow = ((Plant)Plant).thePlantRow;
		Vector3 position = ((Entity)Plant).axis.transform.position;
		List<Zombie> zombiesByRow = Lawnf.GetZombiesByRow(thePlantRow, false);
		if (zombiesByRow == null || zombiesByRow.Count == 0)
		{
			return;
		}
		foreach (Zombie item in zombiesByRow)
		{
			if ((UnityEngine.Object)(object)item == null || ((Component)(object)item).gameObject == null || !((Component)(object)item).gameObject.activeInHierarchy || item.beforeDying || item.isMindControlled)
			{
				continue;
			}
			try
			{
				Transform transform = ((Component)(object)item).transform;
				if (!(transform == null))
				{
					float x = transform.position.x;
					if (x >= position.x && (flag || x <= position.x + 7f))
					{
						item.BodyTakeDamage(300);
					}
				}
			}
			catch
			{
			}
		}
	}

	public void OnAfterAttack()
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		bool flag = Lawnf.TravelAdvanced((AdvBuff)BuffHotVolcano);
		int thePlantRow = ((Plant)Plant).thePlantRow;
		Vector3 position = ((Entity)Plant).axis.transform.position;
		List<Zombie> zombiesByRow = Lawnf.GetZombiesByRow(thePlantRow, false);
		if (zombiesByRow == null || zombiesByRow.Count == 0)
		{
			return;
		}
		bool flag2 = false;
		foreach (Zombie item in zombiesByRow)
		{
			if ((UnityEngine.Object)(object)item == null || ((Component)(object)item).gameObject == null || !((Component)(object)item).gameObject.activeInHierarchy || item.beforeDying || item.isMindControlled)
			{
				continue;
			}
			try
			{
				Transform transform = ((Component)(object)item).transform;
				if (transform == null)
				{
					continue;
				}
				float x = transform.position.x;
				if (x >= position.x && (flag || x <= position.x + 7f))
				{
					if (flag && x > position.x + 7f)
					{
						DealOneHitDamage(item);
					}
					try
					{
						item.SetJalaed();
					}
					catch
					{
					}
					AttachOrRefreshLavaSpore(item);
					if (Lawnf.TravelAdvanced((AdvBuff)BuffExplosive))
					{
						TriggerCherryExplodeOnZombie(item);
					}
					flag2 = true;
				}
			}
			catch
			{
			}
		}
		if (flag2)
		{
			AddEnergy(1);
		}
	}

	private void DealOneHitDamage(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)Plant == null) && !((UnityEngine.Object)(object)zombie == null))
		{
			zombie.BodyTakeDamage(((Plant)Plant).attackDamage);
		}
	}

	private void AttachOrRefreshLavaSpore(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).gameObject == null))
		{
			LavaSporeDebuff lavaSporeDebuff = ((Component)(object)zombie).gameObject.GetComponent<LavaSporeDebuff>();
			if (lavaSporeDebuff == null)
			{
				lavaSporeDebuff = ((Component)(object)zombie).gameObject.AddComponent<LavaSporeDebuff>();
			}
			if (lavaSporeDebuff != null)
			{
				lavaSporeDebuff.ResetDebuff(zombie, (Plant)(object)Plant, 150, 6f);
			}
		}
	}

	private void TriggerCherryExplodeOnZombie(Zombie zombie)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)zombie).transform.position;
			int theZombieRow = zombie.theZombieRow;
			Vector2 vector = new Vector2(position.x, Lawnf.GetBoxYFromRow(theZombieRow, 5));
			((Entity)Plant).board.boardAction.CreateCherryExplode(vector, theZombieRow, (CherryBombType)2, ((Plant)Plant).attackDamage, ((Plant)Plant).thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
		}
		catch
		{
		}
	}

	private void AddEnergy(int amount)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			if (((Shooter)Plant).fastShoot)
			{
				return;
			}
		}
		catch
		{
		}
		_energy += amount;
		bool flag = Lawnf.TravelAdvanced((AdvBuff)BuffHotVolcano);
		int num = (flag ? 15 : 20);
		float duration = (flag ? 15f : 10f);
		if (_energy >= num)
		{
			_energy = 0;
			EnterFastShootState(duration);
		}
	}

	private void EnterFastShootState(float duration)
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			((Shooter)Plant).fastShoot = true;
			((Shooter)Plant).fastShootTimer = duration;
		}
		catch
		{
		}
	}

	private void ApplyHotVolcanoAttackSpeedIfNeeded()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		bool flag = Lawnf.TravelAdvanced((AdvBuff)BuffHotVolcano);
		TowerPlant val = null;
		try
		{
			val = ((Component)(object)Plant).GetComponent<TowerPlant>();
		}
		catch
		{
		}
		if (!((UnityEngine.Object)(object)val == null))
		{
			if (flag && !_appliedHotVolcanoAttackSpeed)
			{
				TowerPlant val2 = val;
				val2.attackInterval /= 3f;
				_appliedHotVolcanoAttackSpeed = true;
			}
			else if (!flag && _appliedHotVolcanoAttackSpeed)
			{
				TowerPlant val3 = val;
				val3.attackInterval *= 3f;
				_appliedHotVolcanoAttackSpeed = false;
			}
		}
	}

	private void CheckFastShootStopByNoZombie()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		bool fastShoot;
		try
		{
			fastShoot = ((Shooter)Plant).fastShoot;
		}
		catch
		{
			return;
		}
		if (!fastShoot)
		{
			return;
		}
		int thePlantRow = ((Plant)Plant).thePlantRow;
		Vector3 position = ((Entity)Plant).axis.transform.position;
		List<Zombie> zombiesByRow = Lawnf.GetZombiesByRow(thePlantRow, false);
		if (zombiesByRow == null || zombiesByRow.Count == 0)
		{
			StopFastShoot();
			return;
		}
		foreach (Zombie item in zombiesByRow)
		{
			if ((UnityEngine.Object)(object)item == null || ((Component)(object)item).gameObject == null || !((Component)(object)item).gameObject.activeInHierarchy || item.beforeDying || item.isMindControlled)
			{
				continue;
			}
			try
			{
				Transform transform = ((Component)(object)item).transform;
				if (!(transform == null) && transform.position.x >= position.x)
				{
					return;
				}
			}
			catch
			{
			}
		}
		StopFastShoot();
	}

	private void StopFastShoot()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			((Shooter)Plant).fastShoot = false;
			((Shooter)Plant).fastShootTimer = 0f;
		}
		catch
		{
		}
	}

	private void UpdateEnergyTextLogic()
	{
		if ((UnityEngine.Object)(object)Plant == null || ((Component)(object)Plant).transform == null)
		{
			return;
		}
		if (!_energyTextInitialized)
		{
			if (_lastEnergyTextInitTime < 0f || Time.time - _lastEnergyTextInitTime >= 0.5f)
			{
				_lastEnergyTextInitTime = Time.time;
				InitializeEnergyText();
			}
		}
		else if ((UnityEngine.Object)(object)_energyText != null && (UnityEngine.Object)(object)_energyTextShadow != null)
		{
			if (_energy != _lastDisplayedEnergy)
			{
				UpdateEnergyText();
			}
		}
		else
		{
			_energyTextInitialized = false;
		}
	}

	private void InitializeEnergyText()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		Transform transform = null;
		try
		{
			if (!_reflectionInitialized)
			{
				_reflectionInitialized = true;
				_cachedHealthSliderProperty = ((object)Plant).GetType().GetProperty("healthSlider");
			}
			PropertyInfo cachedHealthSliderProperty = _cachedHealthSliderProperty;
			if (cachedHealthSliderProperty != null)
			{
				object value = cachedHealthSliderProperty.GetValue(Plant);
				if (value != null)
				{
					if (_cachedTextHeadProperty == null)
					{
						_cachedTextHeadProperty = value.GetType().GetProperty("textHead");
					}
					PropertyInfo cachedTextHeadProperty = _cachedTextHeadProperty;
					if (cachedTextHeadProperty != null)
					{
						Transform transform2 = cachedTextHeadProperty.GetValue(value) as Transform;
						if (transform2 != null)
						{
							transform = transform2;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)Plant).transform.Find("textHead");
				if (transform == null)
				{
					transform = ((Component)(object)Plant).transform.Find("TextHead");
				}
			}
			catch
			{
			}
		}
		if (transform == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)_energyText != null && (UnityEngine.Object)(object)_energyTextShadow != null)
		{
			_energyTextInitialized = true;
			return;
		}
		try
		{
			Transform transform3 = transform.FindChild("energy");
			if (transform3 == null)
			{
				transform3 = transform.Find("energy");
			}
			Transform transform4 = transform.FindChild("energyShadow");
			if (transform4 == null)
			{
				transform4 = transform.Find("energyShadow");
			}
			if ((UnityEngine.Object)(object)_energyText == null && transform3 != null)
			{
				transform3.gameObject.SetActive(value: true);
				_energyText = transform3.GetComponent<TextMeshPro>();
			}
			if ((UnityEngine.Object)(object)_energyTextShadow == null && transform4 != null)
			{
				transform4.gameObject.SetActive(value: true);
				_energyTextShadow = transform4.GetComponent<TextMeshPro>();
			}
			if ((UnityEngine.Object)(object)_energyText != null && (UnityEngine.Object)(object)_energyTextShadow != null)
			{
				_energyTextInitialized = true;
				_lastDisplayedEnergy = -1;
				UpdateEnergyText();
			}
		}
		catch
		{
		}
	}

	private void UpdateEnergyText()
	{
		if ((UnityEngine.Object)(object)_energyText == null || (UnityEngine.Object)(object)_energyTextShadow == null)
		{
			return;
		}
		try
		{
			if (_energy != _lastDisplayedEnergy)
			{
				string text = _energy.ToString();
				((TMP_Text)_energyText).text = text;
				((TMP_Text)_energyTextShadow).text = text;
				_lastDisplayedEnergy = _energy;
			}
		}
		catch
		{
		}
	}
}
