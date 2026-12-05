using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace JungleBamboo.BepInEx;

public class JungleBambooComponent : MonoBehaviour
{
	private Plant _plant;

	private Transform _tnf1;

	private Transform _tnf2;

	private Transform _tnf3;

	private float _healTimer;

	private int _lastHealthForTnf = -1;

	public bool RegrowDisabled { get; set; }

	public bool RegrowScheduled { get; set; }

	private void Awake()
	{
		_plant = GetComponent<Plant>();
		try
		{
			Transform transform = base.transform;
			_tnf1 = ((transform != null) ? transform.Find("tnf1") : null);
			Transform transform2 = base.transform;
			_tnf2 = ((transform2 != null) ? transform2.Find("tnf2") : null);
			Transform transform3 = base.transform;
			_tnf3 = ((transform3 != null) ? transform3.Find("tnf3") : null);
		}
		catch
		{
		}
		ForceStageUpdate();
	}

	private void Update()
	{
		if (!((Object)(object)_plant == null) && _plant.thePlantHealth > 0)
		{
			_healTimer += Time.deltaTime;
			if (_healTimer >= 10f)
			{
				_healTimer = 0f;
				TryHeal();
			}
			int thePlantHealth = _plant.thePlantHealth;
			if (thePlantHealth != _lastHealthForTnf)
			{
				_lastHealthForTnf = thePlantHealth;
				UpdateStageByHealth(thePlantHealth);
			}
		}
	}

	private void TryHeal()
	{
		try
		{
			if (!((Object)(object)_plant == null) && _plant.thePlantMaxHealth > 0 && _plant.thePlantHealth < _plant.thePlantMaxHealth)
			{
				_plant.Recover(500f, (DamageType)0, true, false);
			}
		}
		catch
		{
		}
	}

	private void UpdateStageByHealth(int health)
	{
		int activeByStage = ((health < 3000) ? 3 : ((health >= 6000) ? 1 : 2));
		SetActiveByStage(activeByStage);
	}

	private void SetActiveByStage(int stage)
	{
		bool active = stage == 1;
		bool active2 = stage == 2;
		bool active3 = stage == 3;
		if (_tnf1 != null)
		{
			_tnf1.gameObject.SetActive(active);
		}
		if (_tnf2 != null)
		{
			_tnf2.gameObject.SetActive(active2);
		}
		if (_tnf3 != null)
		{
			_tnf3.gameObject.SetActive(active3);
		}
	}

	public void ForceStageUpdate()
	{
		if ((Object)(object)_plant == null)
		{
			_lastHealthForTnf = -1;
			return;
		}
		_lastHealthForTnf = _plant.thePlantHealth;
		UpdateStageByHealth(_lastHealthForTnf);
	}
}
