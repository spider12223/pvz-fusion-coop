using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace UltimateIronGargantuarMod;

public class IronGuardGargantuar : MonoBehaviour
{
	private IronGargantuar _zombie;

	public int maxhealthValue = 25000;

	public float damagePerSecond = 500f;

	private System.Collections.Generic.Dictionary<Plant, float> plantDamageTimers = new System.Collections.Generic.Dictionary<Plant, float>();

	private float minX;

	private float maxX;

	private const int MIN_COLUMN = 0;

	private const int MAX_COLUMN = 7;

	private Animator anim;

	private float baseSpeed = 3.6f;

	private float currentSpeed = 3.6f;

	private float speedDecayRate = 0.5f;

	private const float MIN_SPEED = 0.8f;

	public bool isInDeathDelay;

	public float deathDelayTimer;

	private const float DEATH_DELAY_DURATION = 30f;

	private const float HEAL_LASER_REVIVE_ACCEL = 1f;

	private float revivedDamageMultiplier = 2f;

	private float revivedSpeedMultiplier = 1.5f;

	public float laserAttackBoostMultiplier = 1f;

	private int originalAttackDamage = -1;

	private GameObject _deathTimerTextObj;

	private TextMeshPro _deathTimerTmp;

	private TextMeshPro attackBoostText;

	private GameObject attackBoostTextObject;

	public bool isUltimateInRange;

	private float rangeCheckTimer;

	private const float RANGE_CHECK_INTERVAL = 0.2f;

	public IronGargantuar zombie
	{
		get
		{
			if ((UnityEngine.Object)(object)_zombie == null)
			{
				_zombie = gameObject.GetComponent<IronGargantuar>();
			}
			return _zombie;
		}
	}

	public void Awake()
	{
		_zombie = gameObject.GetComponent<IronGargantuar>();
		anim = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
	}

	public void Start()
	{
		if ((UnityEngine.Object)(object)Mouse.Instance != null)
		{
			maxX = Mouse.Instance.GetBoxXFromColumn(7);
			minX = Mouse.Instance.GetBoxXFromColumn(0);
		}
		if ((UnityEngine.Object)(object)zombie != null)
		{
			((Zombie)zombie).towards = (Towards)0;
			((Component)(object)zombie).transform.localScale *= 0.7f;
			currentSpeed = baseSpeed;
			((Zombie)zombie).theSpeed = baseSpeed;
			if (anim != null)
			{
				anim.SetFloat("Speed", baseSpeed);
				anim.SetBool("Waiting", value: false);
			}
			originalAttackDamage = ((Zombie)zombie).theAttackDamage;
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				CreateAttackBoostText();
			}
		}
	}

	private void CreateAttackBoostText()
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		attackBoostTextObject = new GameObject("damgeText");
		attackBoostTextObject.transform.SetParent(((Component)(object)Board.Instance).transform, worldPositionStays: false);
		attackBoostTextObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		attackBoostText = attackBoostTextObject.AddComponent<TextMeshPro>();
		if ((UnityEngine.Object)(object)attackBoostText != null)
		{
			((TMP_Text)attackBoostText).font = GameAPP.font;
			((TMP_Text)attackBoostText).fontSize = 6f;
			((TMP_Text)attackBoostText).text = "";
			((TMP_Text)attackBoostText).fontStyle = (FontStyles)1;
			((TMP_Text)attackBoostText).alignment = (TextAlignmentOptions)514;
			((Graphic)(object)attackBoostText).color = Color.red;
			((TMP_Text)attackBoostText).outlineColor = new Color(0f, 0f, 0f, 1f);
			((TMP_Text)attackBoostText).outlineWidth = 0.2f;
			MeshRenderer component = ((Component)(object)attackBoostText).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = 10000;
			}
			SortingGroup sortingGroup = attackBoostTextObject.AddComponent<SortingGroup>();
			if (sortingGroup != null)
			{
				sortingGroup.sortingLayerName = "particle11";
				sortingGroup.sortingOrder = 10000;
			}
			if (((TMP_Text)attackBoostText).fontSharedMaterial != null)
			{
				((TMP_Text)attackBoostText).fontSharedMaterial.renderQueue = 5000;
			}
		}
		attackBoostTextObject.SetActive(value: false);
	}

	private void UpdateAttackBoostText()
	{
		if (attackBoostTextObject == null || (UnityEngine.Object)(object)attackBoostText == null || (UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		if (originalAttackDamage <= 0)
		{
			attackBoostTextObject.SetActive(value: false);
			return;
		}
		int num = Mathf.RoundToInt((float)(((Zombie)zombie).theAttackDamage - originalAttackDamage) * 100f / (float)originalAttackDamage);
		if (num <= 0)
		{
			attackBoostTextObject.SetActive(value: false);
			return;
		}
		num = Mathf.Min(num, 100);
		((TMP_Text)attackBoostText).text = $"{num}%";
		Vector3 vector = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
		attackBoostTextObject.transform.position = new Vector3(vector.x, vector.y + 1.25f, -10f);
		attackBoostTextObject.SetActive((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.showZombieHealth);
	}

	public void OnTakeDamage(int damage)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !isInDeathDelay)
		{
			float num = 0.004f;
			float a = baseSpeed / (1f + (float)damage * num);
			a = Mathf.Max(a, 0.8f);
			currentSpeed = Mathf.Min(currentSpeed, a);
			currentSpeed = Mathf.Max(currentSpeed, 0.8f);
			((Zombie)zombie).theSpeed = currentSpeed;
			if (anim != null)
			{
				anim.SetFloat("Speed", ((Zombie)zombie).theSpeed);
			}
		}
	}

	public void TriggerDeathDelay()
	{
		if (isInDeathDelay)
		{
			return;
		}
		if ((UnityEngine.Object)(object)Plugin.ironZombie == null)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		isInDeathDelay = true;
		deathDelayTimer = 0f;
		if ((UnityEngine.Object)(object)zombie != null && originalAttackDamage > 0)
		{
			((Zombie)zombie).theAttackDamage = originalAttackDamage;
		}
		originalAttackDamage = -1;
		if ((UnityEngine.Object)(object)Plugin.ironZombie != null)
		{
			UltimateIronGargantuar component = ((Component)(object)Plugin.ironZombie).gameObject.GetComponent<UltimateIronGargantuar>();
			if (component != null)
			{
				Vector3 position = component.transform.position;
				_ = ((Entity)zombie).axis.position;
				position.x -= 0.8f;
				((Component)(object)zombie).transform.position = position;
				Mouse.Instance.GetBoxXFromColumn(((Zombie)component.zombie).Column);
				((Zombie)zombie).theHealth = 1L;
				((Zombie)zombie).theMaxHealth = maxhealthValue;
				((Zombie)zombie).ChangeRow(((Zombie)component.zombie).theZombieRow, false);
			}
		}
		if ((UnityEngine.Object)(object)zombie != null)
		{
			anim.SetBool("Waiting", value: true);
			anim.SetFloat("Speed", 0f);
			((Zombie)zombie).theSpeed = 0f;
			currentSpeed = 0f;
		}
		CreateDeathTimerText();
	}

	private void CreateDeathTimerText()
	{
		if (!(_deathTimerTextObj != null) && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			_deathTimerTextObj = new GameObject("DeathDelayTimerText");
			_deathTimerTextObj.transform.SetParent(((Component)(object)Board.Instance).transform, worldPositionStays: false);
			_deathTimerTextObj.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
			_deathTimerTmp = _deathTimerTextObj.AddComponent<TextMeshPro>();
			((TMP_Text)_deathTimerTmp).font = GameAPP.font;
			((TMP_Text)_deathTimerTmp).fontSize = 8f;
			((TMP_Text)_deathTimerTmp).fontStyle = (FontStyles)1;
			((TMP_Text)_deathTimerTmp).alignment = (TextAlignmentOptions)514;
			((Graphic)(object)_deathTimerTmp).color = new Color(1f, 0.6f, 0f, 1f);
			((TMP_Text)_deathTimerTmp).outlineColor = new Color(0f, 0f, 0f, 1f);
			((TMP_Text)_deathTimerTmp).outlineWidth = 0.2f;
			MeshRenderer component = ((Component)(object)_deathTimerTmp).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = 10001;
			}
			SortingGroup sortingGroup = _deathTimerTextObj.AddComponent<SortingGroup>();
			sortingGroup.sortingLayerName = "particle11";
			sortingGroup.sortingOrder = 10001;
			if (((TMP_Text)_deathTimerTmp).fontSharedMaterial != null)
			{
				((TMP_Text)_deathTimerTmp).fontSharedMaterial.renderQueue = 5000;
			}
		}
	}

	private void DestroyDeathTimerText()
	{
		if (_deathTimerTextObj != null)
		{
			UnityEngine.Object.Destroy(_deathTimerTextObj);
			_deathTimerTextObj = null;
			_deathTimerTmp = null;
		}
	}

	private void DestroyAttackBoostText()
	{
		if ((UnityEngine.Object)(object)attackBoostText != null)
		{
			UnityEngine.Object.Destroy(attackBoostTextObject.gameObject);
			UnityEngine.Object.Destroy(((Component)(object)attackBoostText).gameObject);
			attackBoostTextObject = null;
			attackBoostText = null;
		}
	}

	private void Revive()
	{
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			DestroyDeathTimerText();
			DestroyAttackBoostText();
			CreateAttackBoostText();
			if ((UnityEngine.Object)(object)Plugin.ironZombie != null)
			{
				_ = ((Component)(object)Plugin.ironZombie).gameObject.GetComponent<UltimateIronGargantuar>() != null;
			}
			_ = damagePerSecond;
			_ = baseSpeed;
			isInDeathDelay = false;
			deathDelayTimer = 0f;
			((Zombie)zombie).theHealth = maxhealthValue;
			((Zombie)zombie).theMaxHealth = maxhealthValue;
			currentSpeed = baseSpeed;
			((Zombie)zombie).theSpeed = baseSpeed;
			if (anim != null)
			{
				anim.SetBool("Waiting", value: false);
				anim.SetFloat("Speed", baseSpeed);
			}
			laserAttackBoostMultiplier = 1f;
		}
	}

	public void ApplyHealLaserTick(int healAmount, bool enhanced)
	{
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			if (isInDeathDelay)
			{
				float num = 1f * (enhanced ? 2f : 1f);
				deathDelayTimer = Mathf.Min(30f, deathDelayTimer + num);
			}
			else if (!((Zombie)zombie).beforeDying && healAmount > 0)
			{
				((Zombie)zombie).Recover((float)healAmount);
			}
		}
	}

	private void ChangeRow()
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !((Zombie)zombie).isChangingRow)
		{
			int theZombieRow = ((Zombie)zombie).theZombieRow;
			int num = Board.Instance.rowNum - 1;
			bool flag = false;
			bool flag2 = false;
			if (theZombieRow > 0)
			{
				flag = true;
			}
			if (theZombieRow < num)
			{
				flag2 = true;
			}
			int num2 = 0;
			if (flag & flag2)
			{
				num2 = ((!(UnityEngine.Random.value > 0.5f)) ? 1 : (-1));
			}
			else if (flag2)
			{
				num2 = 1;
			}
			else if (flag)
			{
				num2 = -1;
			}
			if (num2 != 0)
			{
				((Zombie)zombie).ChangeRow(theZombieRow + num2, false);
			}
		}
	}

	public void Update()
	{
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null)
		{
			if (this != null)
			{
				UnityEngine.Object.Destroy(this);
			}
			return;
		}
		rangeCheckTimer += Time.deltaTime;
		if (rangeCheckTimer >= 0.2f)
		{
			rangeCheckTimer = 0f;
			isUltimateInRange = false;
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if (!((UnityEngine.Object)(object)allZombie == null) && !((UnityEngine.Object)(object)allZombie == (UnityEngine.Object)(object)zombie) && !allZombie.beforeDying && IsInRange3x3(allZombie))
				{
					isUltimateInRange = true;
					break;
				}
			}
		}
		if (((Zombie)zombie).theHealth <= 1 && !isInDeathDelay)
		{
			TriggerDeathDelay();
			return;
		}
		if (isInDeathDelay)
		{
			((Zombie)zombie).theHealth = 1L;
			deathDelayTimer += Time.deltaTime;
			if (_deathTimerTextObj != null && (UnityEngine.Object)(object)_deathTimerTmp != null)
			{
				Vector3 vector = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
				_deathTimerTextObj.transform.position = new Vector3(vector.x, vector.y + 1.75f, -10f);
				float f = Mathf.Max(0f, 30f - deathDelayTimer);
				((TMP_Text)_deathTimerTmp).text = $"{Mathf.CeilToInt(f)}s";
				_deathTimerTextObj.SetActive((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.showZombieHealth);
			}
			if (deathDelayTimer >= 30f)
			{
				bool flag = (UnityEngine.Object)(object)Plugin.ironZombie != null && ((Component)(object)Plugin.ironZombie).gameObject != null;
				if (!flag)
				{
					foreach (Zombie allZombie2 in Lawnf.GetAllZombies(false))
					{
						if (!((UnityEngine.Object)(object)allZombie2 == null) && !((UnityEngine.Object)(object)allZombie2 == (UnityEngine.Object)(object)zombie) && allZombie2.theZombieType == Plugin.theNewZombieType_a)
						{
							Plugin.ironZombie = allZombie2;
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					Revive();
					return;
				}
				DestroyDeathTimerText();
				if ((UnityEngine.Object)(object)Plugin.ironZombie != null)
				{
					_ = ((Component)(object)Plugin.ironZombie).gameObject.GetComponent<UltimateIronGargantuar>() != null;
				}
				RemoveFromSummonList();
				if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).gameObject != null)
				{
					UnityEngine.Object.Destroy(((Component)(object)zombie).gameObject);
				}
				UnityEngine.Object.Destroy(this);
			}
			else
			{
				if (((Entity)zombie).anim != null)
				{
					((Entity)zombie).anim.SetBool("Waiting", value: true);
					((Entity)zombie).anim.SetFloat("Speed", 0f);
				}
				((Zombie)zombie).theSpeed = 0f;
				currentSpeed = 0f;
			}
			return;
		}
		Vector3 position = ((Entity)zombie).axis.position;
		float num = Mathf.Max(currentSpeed, 0.8f);
		((Zombie)zombie).theSpeed = num;
		if (anim != null)
		{
			anim.SetFloat("Speed", num);
		}
		UpdateAttackBoostText();
		if (maxX == 0f && (UnityEngine.Object)(object)Mouse.Instance != null)
		{
			maxX = Mouse.Instance.GetBoxXFromColumn(7);
			minX = Mouse.Instance.GetBoxXFromColumn(0);
		}
		if ((int)((Zombie)zombie).towards == 0)
		{
			if (position.x <= minX + 0.5f)
			{
				ChangeRow();
				position.x = minX + 0.5f;
				((Component)(object)zombie).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
				Vector3 vector2 = new Vector3(position.x, position.y, 0f);
				((Zombie)zombie).AdjustPosition(vector2);
				((Zombie)zombie).towards = (Towards)1;
			}
		}
		else if ((int)((Zombie)zombie).towards == 1 && position.x >= maxX)
		{
			ChangeRow();
			position.x = maxX;
			((Component)(object)zombie).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			((Zombie)zombie).towards = (Towards)0;
			Vector3 vector3 = new Vector3(position.x, position.y, 0f);
			((Zombie)zombie).AdjustPosition(vector3);
		}
		((Entity)zombie).axis.position = position;
		Il2CppSystem.Collections.Generic.List<Plant> list = new Il2CppSystem.Collections.Generic.List<Plant>();
		foreach (System.Collections.Generic.KeyValuePair<Plant, float> plantDamageTimer in plantDamageTimers)
		{
			if ((UnityEngine.Object)(object)plantDamageTimer.Key == null || plantDamageTimer.Key.dying)
			{
				list.Add(plantDamageTimer.Key);
			}
		}
		foreach (Plant item in list)
		{
			plantDamageTimers.Remove(item);
		}
		if (!(((Component)(object)zombie).transform == null) && currentSpeed > 0.8f)
		{
			currentSpeed -= speedDecayRate * Time.deltaTime;
			if (currentSpeed < 0.8f)
			{
				currentSpeed = 0.8f;
			}
			((Zombie)zombie).theSpeed = currentSpeed;
			if (anim != null)
			{
				anim.SetFloat("Speed", ((Zombie)zombie).theSpeed);
			}
		}
	}

	public bool IsInRange3x3(Zombie z)
	{
		int theZombieRow = z.theZombieRow;
		int theZombieRow2 = ((Zombie)zombie).theZombieRow;
		if (theZombieRow != theZombieRow2 && theZombieRow != theZombieRow2 + 1 && theZombieRow != theZombieRow2 - 1)
		{
			return false;
		}
		int column = z.Column;
		int column2 = ((Zombie)zombie).Column;
		if (column != column2 && column != column2 + 1)
		{
			return column == column2 - 1;
		}
		return true;
	}

	private void RemoveFromSummonList()
	{
		try
		{
			if (!((UnityEngine.Object)(object)zombie == null) && (UnityEngine.Object)(object)Plugin.ironZombie != null)
			{
				UltimateIronGargantuar component = ((Component)(object)Plugin.ironZombie).GetComponent<UltimateIronGargantuar>();
				if (component != null && component.summonZombies.Contains((Zombie)(object)zombie))
				{
					component.summonZombies.Remove((Zombie)(object)zombie);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnDestroy()
	{
		try
		{
			if (attackBoostTextObject != null)
			{
				UnityEngine.Object.Destroy(attackBoostTextObject.gameObject);
			}
			DestroyDeathTimerText();
			RemoveFromSummonList();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnDestroy error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void OnTriggerStay2D(Collider2D collision)
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying || damagePerSecond <= 0f || isUltimateInRange)
		{
			return;
		}
		if (collision.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.beforeDying && component.isMindControlled)
		{
			component.TakeDamage(DmgType.RealDamage, (int)damagePerSecond, (PlantType)(-1));
		}
		if (collision.TryGetComponent<Plant>(out var component2) && !((UnityEngine.Object)(object)component2 == null) && !component2.dying && component2.thePlantRow == ((Zombie)zombie).theZombieRow)
		{
			if (!plantDamageTimers.ContainsKey(component2))
			{
				plantDamageTimers[component2] = 0f;
			}
			plantDamageTimers[component2] += Time.fixedDeltaTime;
			if (plantDamageTimers[component2] >= 1f)
			{
				plantDamageTimers[component2] = 0f;
				int damage = (int)damagePerSecond;
				component2.TakeDamage(damage);
				component2.FlashOnce();
			}
		}
	}
}
