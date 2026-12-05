using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

public class MultiplyObsidianNut : MonoBehaviour
{
	private const float HEAL_INTERVAL_ONE_SECOND = 1f;

	private const int HEAL_AMOUNT_BASE_PER_SECOND = 10;

	private const int HEAL_AMOUNT_BUFF_PER_SECOND = 500;

	private const int DAMAGE_LIMIT = 1;

	private const int ATTACK_DAMAGE = 1000000;

	private const float ATTACK_INTERVAL = 1f;

	private Plant _cachedPlant;

	private float healTimerBase;

	private float healTimerBuff;

	private bool isBuff2Active;

	private float buffCheckTimer;

	private const float BUFF_CHECK_INTERVAL = 0.5f;

	private float attackTimer;

	private Transform tnf1Transform;

	private Transform tnf2Transform;

	private Transform tnf3Transform;

	private int currentDamageStage = -1;

	private int lastHealth = -1;

	public static int PlantID = 5184;

	public Plant Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null)
			{
				_cachedPlant = gameObject.GetComponent<Plant>();
			}
			return _cachedPlant;
		}
	}

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public static int Buff3 { get; set; } = -1;

	public static int Buff4 { get; set; } = -1;

	public MultiplyObsidianNut(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		_cachedPlant = gameObject.GetComponent<Plant>();
		if (transform != null)
		{
			transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
		}
		CheckBuff2Status();
		if ((UnityEngine.Object)(object)_cachedPlant != null)
		{
			lastHealth = _cachedPlant.thePlantHealth;
		}
		try
		{
			if (transform != null)
			{
				tnf1Transform = transform.Find("tnf1");
				tnf2Transform = transform.Find("tnf2");
				tnf3Transform = transform.Find("tnf3");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 查找破损阶段子物体失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_cachedPlant == null || _cachedPlant.thePlantHealth <= 0)
		{
			return;
		}
		buffCheckTimer += Time.deltaTime;
		if (buffCheckTimer >= 0.5f)
		{
			buffCheckTimer = 0f;
			CheckBuff2Status();
		}
		healTimerBase += Time.deltaTime;
		if (healTimerBase >= 1f)
		{
			healTimerBase = 0f;
			HealPlant(10);
		}
		if (Buff2 != -1 && isBuff2Active)
		{
			healTimerBuff += Time.deltaTime;
			if (healTimerBuff >= 1f)
			{
				healTimerBuff = 0f;
				HealPlant(500);
			}
		}
		attackTimer += Time.deltaTime;
		if (attackTimer >= 1f)
		{
			attackTimer = 0f;
			AttackZombiesInSameCell();
		}
		int thePlantHealth = _cachedPlant.thePlantHealth;
		if (thePlantHealth != lastHealth)
		{
			lastHealth = thePlantHealth;
			UpdateDamageStageDisplay();
		}
		if ((UnityEngine.Object)(object)_cachedPlant != null && _cachedPlant.thePlantHealth <= 0)
		{
			_cachedPlant.thePlantHealth = 1;
			_cachedPlant.UpdateText();
			Debug.Log("MultiplyObsidianNut: 终极黑曜石高坚果血量保护激活，防止被转化");
		}
	}

	private void HealPlant(int amount)
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			if (Plant.thePlantHealth < Plant.thePlantMaxHealth)
			{
				Plant.Recover((float)amount, (DamageType)0, true, false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 回血失败: " + ex.Message);
		}
	}

	private void CheckBuff2Status()
	{
		TravelMgrPatch.EnsureBuffIdsResolved();
		try
		{
			if (Buff2 == -1)
			{
				isBuff2Active = false;
			}
			else
			{
				isBuff2Active = Lawnf.TravelAdvanced((AdvBuff)Buff2);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 检查Buff2状态时发生错误: " + ex.Message + "\n" + ex.StackTrace);
			isBuff2Active = false;
		}
	}

	private void UpdateDamageStageDisplay()
	{
		try
		{
			if (!((UnityEngine.Object)(object)Plant == null) && Plant.thePlantMaxHealth > 0)
			{
				float num = (float)Plant.thePlantHealth / (float)Plant.thePlantMaxHealth;
				int num2 = 1;
				if (num <= 1f / 3f)
				{
					num2 = 3;
				}
				else if (num <= 2f / 3f)
				{
					num2 = 2;
				}
				if (num2 != currentDamageStage)
				{
					SetDamageStageActive(num2);
					currentDamageStage = num2;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 刷新破损阶段显示时发生错误: " + ex.Message);
		}
	}

	private void SetDamageStageActive(int stage)
	{
		try
		{
			if (!(tnf1Transform == null) || !(tnf2Transform == null) || !(tnf3Transform == null))
			{
				bool active = stage == 1;
				bool active2 = stage == 2;
				bool active3 = stage == 3;
				if (tnf1Transform != null)
				{
					tnf1Transform.gameObject.SetActive(active);
				}
				if (tnf2Transform != null)
				{
					tnf2Transform.gameObject.SetActive(active2);
				}
				if (tnf3Transform != null)
				{
					tnf3Transform.gameObject.SetActive(active3);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 切换破损阶段时发生错误: " + ex.Message);
		}
	}

	private void AttackZombiesInSameCell()
	{
		try
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			int thePlantColumn = _cachedPlant.thePlantColumn;
			int thePlantRow = _cachedPlant.thePlantRow;
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(thePlantColumn);
			Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
			int length = componentsInChildren.Length;
			for (int i = 0; i < length; i++)
			{
				Zombie val = componentsInChildren[i];
				if ((UnityEngine.Object)(object)val != null && !val.beforeDying && !val.isMindControlled && val.theZombieRow == thePlantRow && Mathf.Abs(((Entity)val).axis.position.x - boxXFromColumn) < 0.5f)
				{
					val.BodyTakeDamage(1000000);
					GameAPP.PlaySound(58, 0.5f, 1f);
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(53, new Vector3(((Entity)val).axis.position.x, ((Entity)val).axis.position.y, 0f), thePlantRow, true);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 攻击僵尸时发生错误: " + ex.Message);
		}
	}
}
