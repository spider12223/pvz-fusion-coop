using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem;
using UnityEngine;

namespace UltimateJalapenoObsidianPotatoNut.BepInEx;

public class UltimateJalapenoObsidianPotatoNutComponent(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	private UltimateJalapeno _selfPlant;

	private int _energyCount;

	private int _lastDisplayedEnergy = int.MinValue;

	private float _recoverTimer;

	private int _damageAcc;

	private bool _shareDamageUntilFull;

	private int _lastCrushFrame = -999999;

	private float _mashUntil;

	private GameObject _body1;

	private GameObject _body2;

	private GameObject _body3;

	private GameObject _mash;

	private void Awake()
	{
		_selfPlant = GetComponent<UltimateJalapeno>();
		InitVisualObjects();
		if ((UnityEngine.Object)(object)_selfPlant != null)
		{
			((Plant)_selfPlant).isShort = true;
			((Plant)_selfPlant).thePlantMaxHealth = 96000;
			((Plant)_selfPlant).thePlantHealth = 96000;
		}
		RefreshVisual();
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || ((Plant)_selfPlant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		_shareDamageUntilFull = (_shareDamageUntilFull ? (((Plant)_selfPlant).thePlantHealth < 96000) : (((Plant)_selfPlant).thePlantHealth <= 3000));
		_recoverTimer += Time.deltaTime;
		if (_recoverTimer >= 15f)
		{
			_recoverTimer = 0f;
			if (((Plant)_selfPlant).thePlantHealth < 96000 && ConsumeEnergy(10))
			{
				((Plant)_selfPlant).Recover(15000f, (DamageType)0, true, false);
				((Plant)_selfPlant).UpdateText();
			}
		}
		if (_mash != null && _mash.activeSelf && Time.realtimeSinceStartup >= _mashUntil)
		{
			_mash.SetActive(value: false);
		}
		RefreshText();
		RefreshVisual();
	}

	public void AddEnergy(int amount)
	{
		if (amount > 0)
		{
			_energyCount += amount;
			RefreshText();
		}
	}

	public bool ConsumeEnergy(int amount)
	{
		if (amount <= 0)
		{
			return true;
		}
		if (_energyCount < amount)
		{
			return false;
		}
		_energyCount -= amount;
		RefreshText();
		return true;
	}

	public int GetEnergyCount()
	{
		return _energyCount;
	}

	public bool ShouldShareDamageUntilFull()
	{
		return _shareDamageUntilFull;
	}

	public void EnterShareDamageUntilFull()
	{
		_shareDamageUntilFull = true;
	}

	public bool TryConsumeCrushTrigger(int minFrameInterval = 120)
	{
		int frameCount = Time.frameCount;
		if (frameCount - _lastCrushFrame < minFrameInterval)
		{
			return false;
		}
		_lastCrushFrame = frameCount;
		return true;
	}

	public void OnSelfDamaged(int actualDamage)
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null) && actualDamage > 0)
		{
			AddEnergy(1);
			_damageAcc += actualDamage;
			while (_damageAcc > 500)
			{
				_damageAcc -= 500;
				ReleasePotatoExplosion(500, showMash: true);
			}
		}
	}

	public void TriggerEffect3(int energyGain)
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null) && !((Plant)_selfPlant).isCrashed && !((UnityEngine.Object)(object)((Entity)_selfPlant).board == null))
		{
			AddEnergy(energyGain);
			int num = (int)((float)GetEnergyCount() * 0.2f);
			if (num > 0 && ConsumeEnergy(num))
			{
				int damage = (int)((float)(num * ((Plant)_selfPlant).thePlantHealth) / 200f);
				DamageAllZombies(((Entity)_selfPlant).board, damage);
				ReleasePotatoExplosion(Mathf.Max(1, ((Plant)_selfPlant).thePlantHealth / 10), showMash: true, triggerEffect3: false);
			}
		}
	}

	public void ReleasePotatoExplosion(int damage, bool showMash, bool triggerEffect3 = true)
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)((Entity)_selfPlant).board == null || ((Entity)_selfPlant).axis == null)
		{
			return;
		}
		Vector3 position = ((Entity)_selfPlant).axis.position;
		AoeDamage.SmallBombPotato(position, 1f, ((Entity)_selfPlant).zombieLayer, ((Plant)_selfPlant).thePlantRow, damage, (PlantType)5119, (Il2CppSystem.Action<Zombie>)null);
		try
		{
			if ((UnityEngine.Object)(object)ParticleManager.Instance != null)
			{
				ParticleManager.Instance.SetParticle((ParticleType)8, new Vector2(position.x, position.y), 11, true, 0f);
			}
			else
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(8, position, ((Plant)_selfPlant).thePlantRow, true);
			}
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(47, 0.5f, 1f);
		}
		catch
		{
		}
		if (showMash && _mash != null)
		{
			_mash.SetActive(value: true);
			_mashUntil = Time.realtimeSinceStartup + 1f;
		}
		if (triggerEffect3)
		{
			TriggerEffect3(3);
		}
	}

	private void DamageAllZombies(Board board, int damage)
	{
		if (damage <= 0 || (((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		for (int i = 0; i < board.zombieArray.Count; i++)
		{
			Zombie val = board.zombieArray[i];
			if (!((UnityEngine.Object)(object)val == null))
			{
				((Entity)val).TakeDamage(damage, (IDamageMaker)null, (DamageType)0, (PlantType)5119, false);
			}
		}
	}

	private void RefreshText()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || _lastDisplayedEnergy == _energyCount)
		{
			return;
		}
		_lastDisplayedEnergy = _energyCount;
		try
		{
			((Plant)_selfPlant).attributeCount = _energyCount;
		}
		catch
		{
		}
		try
		{
			((Plant)_selfPlant).UpdateText();
		}
		catch
		{
		}
	}

	private void InitVisualObjects()
	{
		Transform transform = base.transform.Find("ObsidianPotatoNut_body");
		_body1 = ((transform != null) ? transform.gameObject : null);
		Transform transform2 = base.transform.Find("ObsidianPotatoNut_body2");
		_body2 = ((transform2 != null) ? transform2.gameObject : null);
		Transform transform3 = base.transform.Find("ObsidianPotatoNut_body3");
		_body3 = ((transform3 != null) ? transform3.gameObject : null);
		Transform transform4 = base.transform.Find("mash");
		_mash = ((transform4 != null) ? transform4.gameObject : null);
		if (_mash != null)
		{
			_mash.SetActive(value: false);
		}
	}

	public void RefreshVisual()
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null))
		{
			int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
			bool active = thePlantHealth < 32000;
			bool active2 = thePlantHealth >= 32000 && thePlantHealth < 64000;
			bool active3 = thePlantHealth >= 64000;
			if (_body1 != null)
			{
				_body1.SetActive(active3);
			}
			if (_body2 != null)
			{
				_body2.SetActive(active2);
			}
			if (_body3 != null)
			{
				_body3.SetActive(active);
			}
		}
	}
}
