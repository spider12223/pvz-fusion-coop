using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GhostEndoFlame.BepInEx;

public class GhostEndoFlameComponent : MonoBehaviour
{
	private const float BulletAbsorbRadius = 0.75f;

	private const int AbsorbCountToExplode = 6;

	private const float DoomExplodeExtraRatio = 0.1f;

	private const float ClawIntervalSeconds = 5f;

	private const float ClawActiveSeconds = 1.5f;

	private const float ClawSiphonTickSeconds = 1f;

	private const float ClawSlowRatio = 0.5f;

	private const int ClawSiphonBase = 500;

	private const float ClawSiphonExtraRatio = 0.002f;

	private const int ClawHalfTiles = 2;

	private const float MaxHealthCap = 100000f;

	private const float UncrushableThresholdRatio = 0.8f;

	private const float AbsorbSelfMaxHealthScale = 1f;

	private EndoFlame _plant;

	private Animator _anim;

	private int _absorbCount;

	private int _absorbTotalDamage;

	private float _nextClawTime;

	private float _clawEndTime;

	private float _nextSiphonTickTime;

	private readonly System.Collections.Generic.List<Zombie> _attachedZombies = new System.Collections.Generic.List<Zombie>();

	private readonly System.Collections.Generic.Dictionary<Zombie, float> _originalZombieSpeeds = new System.Collections.Generic.Dictionary<Zombie, float>();

	private readonly System.Collections.Generic.HashSet<int> _processedDeathSourceInstanceIds = new System.Collections.Generic.HashSet<int>();

	private void Awake()
	{
		_plant = GetComponent<EndoFlame>();
		_anim = (((UnityEngine.Object)(object)_plant != null) ? ((Entity)_plant).anim : GetComponent<Animator>());
	}

	private void Start()
	{
		if (!((UnityEngine.Object)(object)_plant == null))
		{
			try
			{
				((Plant)_plant).attributeCount = 6;
				((Plant)_plant).UpdateText();
			}
			catch
			{
			}
			_nextClawTime = Time.time + 5f;
			_clawEndTime = 0f;
			_nextSiphonTickTime = 0f;
		}
	}

	private void FixedUpdate()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && ((Plant)_plant).thePlantHealth > 0)
		{
			TryAbsorbBulletsAndExplode();
			TryDoClaw();
			TryShareExtraBlood();
		}
	}

	private void TryAbsorbBulletsAndExplode()
	{
		if (_absorbCount >= 6 || ((Entity)_plant).axis == null)
		{
			return;
		}
		try
		{
			Collider2D[] array = Physics2D.OverlapCircleAll(((Entity)_plant).axis.position, 0.75f, ((Plant)_plant).bulletLayer);
			if (array == null || array.Length == 0)
			{
				return;
			}
			Collider2D[] array2 = array;
			foreach (Collider2D collider2D in array2)
			{
				if (collider2D == null)
				{
					continue;
				}
				Bullet component = collider2D.GetComponent<Bullet>();
				if ((UnityEngine.Object)(object)component == null)
				{
					continue;
				}
				int damage = component._damage;
				int damage2 = component.Damage;
				int num = ((damage > 0) ? damage : damage2);
				if (num <= 0)
				{
					continue;
				}
				_absorbCount++;
				_absorbTotalDamage += num;
				try
				{
					int num2 = 6 - _absorbCount;
					if (num2 < 0)
					{
						num2 = 0;
					}
					((Plant)_plant).attributeCount = num2;
					((Plant)_plant).UpdateText();
				}
				catch
				{
				}
				try
				{
					GameAPP.PlaySound(UnityEngine.Random.Range(59, 61), 0.5f, 1f);
				}
				catch
				{
				}
				try
				{
					component.Die();
				}
				catch
				{
				}
				if (_absorbCount >= 6)
				{
					int num3 = 3 * _absorbTotalDamage;
					if (num3 < 0)
					{
						num3 = 0;
					}
					int extraDamage = (int)Math.Round((float)((Plant)_plant).thePlantMaxHealth * 0.1f);
					TriggerDoomExplosion(num3, extraDamage);
					_absorbCount = 0;
					_absorbTotalDamage = 0;
					try
					{
						((Plant)_plant).attributeCount = 6;
						((Plant)_plant).UpdateText();
						break;
					}
					catch
					{
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	private void TriggerDoomExplosion(int baseDamage, int extraDamage)
	{
		if ((UnityEngine.Object)(object)_plant == null || (baseDamage <= 0 && extraDamage <= 0))
		{
			return;
		}
		try
		{
			int thePlantColumn = ((Plant)_plant).thePlantColumn;
			int thePlantRow = ((Plant)_plant).thePlantRow;
			if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
			{
				return;
			}
			try
			{
				Vector2 vector = new Vector2(Lawnf.GetBoxXFromColumn(thePlantColumn), Lawnf.GetBoxYFromRow(thePlantRow, 5));
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(11, (Vector3)vector, thePlantRow, true);
				GameAPP.PlaySound(40, 0.2f, 1f);
			}
			catch
			{
			}
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return;
			}
			for (int i = 0; i < zombieArray.Count; i++)
			{
				Zombie val = zombieArray[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying)
				{
					if (baseDamage > 0)
					{
						val.BodyTakeDamage(baseDamage);
					}
					if (extraDamage > 0)
					{
						val.BodyTakeDamage(extraDamage);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void TryDoClaw()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		float time = Time.time;
		if (time >= _nextClawTime)
		{
			_nextClawTime = time + 5f;
			StartClawAttack();
		}
		if (time <= _clawEndTime)
		{
			if (time >= _nextSiphonTickTime)
			{
				_nextSiphonTickTime = time + 1f;
				SiphonOnce();
			}
		}
		else if (_attachedZombies.Count > 0)
		{
			EndClawAttack();
		}
	}

	private void StartClawAttack()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (_anim != null)
			{
				try
				{
					_anim.SetTrigger("attack");
				}
				catch
				{
				}
				try
				{
					_anim.SetBool("attack", value: true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		_attachedZombies.Clear();
		_originalZombieSpeeds.Clear();
		if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		try
		{
			int thePlantColumn = ((Plant)_plant).thePlantColumn;
			int thePlantRow = ((Plant)_plant).thePlantRow;
			foreach (Zombie item in Board.Instance.zombieArray)
			{
				if ((UnityEngine.Object)(object)item == null || item.beforeDying)
				{
					continue;
				}
				Vector3 position = ((Component)(object)item).transform.position;
				int columnFromX = Mouse.Instance.GetColumnFromX(position.x);
				int rowFromY = Mouse.Instance.GetRowFromY(position.x, position.y);
				if (Mathf.Abs(columnFromX - thePlantColumn) <= 2 && Mathf.Abs(rowFromY - thePlantRow) <= 2)
				{
					_attachedZombies.Add(item);
					if (!_originalZombieSpeeds.ContainsKey(item))
					{
						_originalZombieSpeeds[item] = item.theSpeed;
					}
					item.theSpeed = _originalZombieSpeeds[item] * 0.5f;
				}
			}
		}
		catch
		{
		}
		_clawEndTime = Time.time + 1.5f;
		_nextSiphonTickTime = Time.time;
	}

	private void SiphonOnce()
	{
		if ((UnityEngine.Object)(object)_plant == null || _attachedZombies.Count == 0 || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		int thePlantColumn = ((Plant)_plant).thePlantColumn;
		int thePlantRow = ((Plant)_plant).thePlantRow;
		for (int num = _attachedZombies.Count - 1; num >= 0; num--)
		{
			Zombie val = _attachedZombies[num];
			if ((UnityEngine.Object)(object)val == null || val.beforeDying)
			{
				if ((UnityEngine.Object)(object)val != null && _originalZombieSpeeds.TryGetValue(val, out var value))
				{
					val.theSpeed = value;
				}
				_attachedZombies.RemoveAt(num);
			}
			else
			{
				Vector3 position = ((Component)(object)val).transform.position;
				int columnFromX = Mouse.Instance.GetColumnFromX(position.x);
				int rowFromY = Mouse.Instance.GetRowFromY(position.x, position.y);
				if (Mathf.Abs(columnFromX - thePlantColumn) > 2 || Mathf.Abs(rowFromY - thePlantRow) > 2)
				{
					if (_originalZombieSpeeds.TryGetValue(val, out var value2))
					{
						val.theSpeed = value2;
					}
					_attachedZombies.RemoveAt(num);
				}
				else
				{
					int num2 = 500 + (int)Math.Round((float)val.theMaxHealth * 0.002f);
					if (num2 > 0)
					{
						int num3 = (int)Math.Min(num2, val.theHealth);
						if (num3 > 0)
						{
							val.BodyTakeDamage(num3);
							try
							{
								((Plant)_plant).Recover((float)num3, (DamageType)0, false, false);
							}
							catch
							{
							}
						}
					}
				}
			}
		}
	}

	private void EndClawAttack()
	{
		try
		{
			foreach (Zombie attachedZombie in _attachedZombies)
			{
				if (!((UnityEngine.Object)(object)attachedZombie == null) && _originalZombieSpeeds.TryGetValue(attachedZombie, out var value))
				{
					attachedZombie.theSpeed = value;
				}
			}
		}
		catch
		{
		}
		_attachedZombies.Clear();
		_originalZombieSpeeds.Clear();
		try
		{
			if (_anim != null)
			{
				try
				{
					_anim.SetBool("attack", value: false);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void TryShareExtraBlood()
	{
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).thePlantHealth <= 10000)
		{
			return;
		}
		try
		{
			int num = ((Plant)_plant).thePlantHealth - 10000;
			if (num <= 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get3x3Plants(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow);
			if (list == null)
			{
				return;
			}
			int num2 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_plant || val.thePlantHealth >= val.thePlantMaxHealth || val.isCrashed)
				{
					continue;
				}
				int num3 = val.thePlantMaxHealth - val.thePlantHealth;
				if (num3 > 0)
				{
					int num4 = Mathf.Min(num3, num);
					if (num4 <= 0)
					{
						break;
					}
					val.Recover((float)num4, (DamageType)0, false, false);
					num -= num4;
					num2 += num4;
					try
					{
						val.UpdateText();
					}
					catch
					{
					}
					if (num <= 0)
					{
						break;
					}
				}
			}
			if (num2 > 0)
			{
				EndoFlame plant = _plant;
				((Plant)plant).thePlantHealth = ((Plant)plant).thePlantHealth - num2;
				try
				{
					((Plant)_plant).UpdateText();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	public void OnEntityDiedAbsorb80PercentBlood(int targetDeathSourceInstanceId, int targetMaxHealth)
	{
		if ((UnityEngine.Object)(object)_plant == null || targetMaxHealth <= 0 || ((Plant)_plant).isCrashed || ((Plant)_plant).thePlantHealth <= 0)
		{
			return;
		}
		if (targetDeathSourceInstanceId != 0)
		{
			if (_processedDeathSourceInstanceIds.Contains(targetDeathSourceInstanceId))
			{
				return;
			}
			_processedDeathSourceInstanceIds.Add(targetDeathSourceInstanceId);
		}
		int num = (int)Math.Round((float)targetMaxHealth * 0.8f * 1f);
		if (num <= 0)
		{
			return;
		}
		float num2 = 100000f - (float)((Plant)_plant).thePlantMaxHealth;
		if (num2 <= 0f)
		{
			return;
		}
		int num3 = (int)Math.Round(Math.Min(num, num2));
		if (num3 <= 0)
		{
			return;
		}
		try
		{
			EndoFlame plant = _plant;
			((Plant)plant).thePlantMaxHealth = ((Plant)plant).thePlantMaxHealth + num3;
		}
		catch
		{
		}
		try
		{
			if ((float)((Plant)_plant).thePlantMaxHealth >= 80000f)
			{
				((Plant)_plant).uncrashable = true;
			}
		}
		catch
		{
		}
		try
		{
			((Plant)_plant).UpdateText();
		}
		catch
		{
		}
	}
}
