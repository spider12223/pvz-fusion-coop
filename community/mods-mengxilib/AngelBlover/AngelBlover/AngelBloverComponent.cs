using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AngelBlover;

public class AngelBloverComponent : MonoBehaviour
{
	private SeaBlover plant;

	private bool preventNextDeath;

	private bool skipNextAnimBlow;

	private const int BIG_SUN_ITEM_TYPE = 1;

	private bool initialAbsorbCompleted;

	private int pendingConvertedArmorCount;

	private const float INITIAL_BLOW_INTERVAL = 60f;

	private const float GROWTH_INTERVAL = 30f;

	private const float BLOW_INTERVAL_DECREASE = 15f;

	private const float MIN_BLOW_INTERVAL = 15f;

	private const int MAX_GROWTH_STAGE = 3;

	private const int BLOVER_SOUND_ID = 87;

	private int currentGrowthStage = 1;

	private Coroutine blowRoutine;

	private Coroutine growthRoutine;

	private WaitForSeconds growthIntervalWait;

	private TextMeshPro stageText;

	private TextMeshPro stageTextShadow;

	private Transform stageTextAnchor;

	private Transform cooldownTextAnchor;

	private bool stageTextInitialized;

	private int _lastDisplayedStage = -1;

	private static readonly Color StageTextColor = new Color32(173, 216, byte.MaxValue, byte.MaxValue);

	private static readonly Color StageShadowColor = new Color32(20, 35, 60, byte.MaxValue);

	private static readonly Vector2 StageTextOffset = new Vector2(0f, -0.85f);

	private static readonly Vector2 StageShadowOffset = new Vector2(0.02f, -0.87f);

	private TextMeshPro cooldownText;

	private TextMeshPro cooldownTextShadow;

	private bool cooldownTextInitialized;

	private static readonly Vector2 CooldownTextOffset = new Vector2(0f, -0.5f);

	private static readonly Vector2 CooldownShadowOffset = new Vector2(0.02f, -0.52f);

	private float nextBlowTime;

	private float lastShownCooldown = -1f;

	private float _lastTextInitAttemptTime = -1f;

	private const float TextInitRetryInterval = 0.5f;

	public SeaBlover Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				plant = gameObject.GetComponent<SeaBlover>();
			}
			return plant;
		}
	}

	public AngelBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<AngelBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public AngelBloverComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		growthIntervalWait = new WaitForSeconds(30f);
	}

	private void Start()
	{
		plant = gameObject.GetComponent<SeaBlover>();
		TryScheduleInitialAbsorb();
		EnsureBlowRoutine();
		EnsureGrowthRoutine();
		EnsureTextDisplays();
		UpdateStageText();
		UpdateCooldownText(force: true);
	}

	private void OnEnable()
	{
		TryScheduleInitialAbsorb();
		EnsureBlowRoutine();
		EnsureGrowthRoutine();
		EnsureTextDisplays();
		UpdateStageText();
		UpdateCooldownText(force: true);
	}

	private void OnDisable()
	{
		StopBlowRoutine();
		StopGrowthRoutine();
	}

	private void OnDestroy()
	{
		StopBlowRoutine();
		StopGrowthRoutine();
	}

	private void Update()
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		if (!stageTextInitialized || !cooldownTextInitialized)
		{
			if (_lastTextInitAttemptTime < 0f || Time.time - _lastTextInitAttemptTime >= 0.5f)
			{
				_lastTextInitAttemptTime = Time.time;
				EnsureTextDisplays();
				UpdateStageText();
				UpdateCooldownText(force: true);
			}
		}
		else
		{
			UpdateCooldownText();
		}
	}

	[HideFromIl2Cpp]
	private void TryScheduleInitialAbsorb()
	{
		if (!initialAbsorbCompleted && !((UnityEngine.Object)(object)Plant == null) && gameObject.activeInHierarchy)
		{
			this.StartCoroutine(AbsorbColumnIronItemsRoutine());
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator AbsorbColumnIronItemsRoutine()
	{
		yield return null;
		if (!((UnityEngine.Object)(object)Plant == null) && !initialAbsorbCompleted)
		{
			AbsorbColumnIronItemsIntoSun();
			initialAbsorbCompleted = true;
		}
	}

	public void ActivateDeathPrevention()
	{
		preventNextDeath = true;
	}

	[HideFromIl2Cpp]
	public bool ShouldPreventDeath()
	{
		return preventNextDeath;
	}

	[HideFromIl2Cpp]
	public void ClearDeathPrevention()
	{
		preventNextDeath = false;
	}

	[HideFromIl2Cpp]
	public bool ShouldSkipAnimBlow()
	{
		return skipNextAnimBlow;
	}

	[HideFromIl2Cpp]
	public void FinishAnimBlowBypass()
	{
		skipNextAnimBlow = false;
	}

	[HideFromIl2Cpp]
	public void PrepareBlowImmortality()
	{
		preventNextDeath = true;
		skipNextAnimBlow = true;
	}

	[HideFromIl2Cpp]
	private void EnsureBlowRoutine()
	{
		if (blowRoutine == null && gameObject != null && gameObject.activeInHierarchy)
		{
			blowRoutine = this.StartCoroutine(BlowRoutine());
		}
	}

	[HideFromIl2Cpp]
	private void StopBlowRoutine()
	{
		if (blowRoutine != null)
		{
			StopCoroutine(blowRoutine);
			blowRoutine = null;
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator BlowRoutine()
	{
		while (gameObject != null && gameObject.activeInHierarchy)
		{
			float currentBlowInterval = GetCurrentBlowInterval();
			nextBlowTime = Time.time + currentBlowInterval;
			yield return new WaitForSeconds(currentBlowInterval);
			if ((UnityEngine.Object)(object)Plant == null || !gameObject.activeInHierarchy)
			{
				break;
			}
			TriggerBlowEffect();
		}
	}

	[HideFromIl2Cpp]
	private float GetCurrentBlowInterval()
	{
		return Mathf.Clamp(60f - 15f * (float)(currentGrowthStage - 1), 15f, 60f);
	}

	[HideFromIl2Cpp]
	private void EnsureGrowthRoutine()
	{
		if (growthRoutine == null && gameObject != null && gameObject.activeInHierarchy)
		{
			growthRoutine = this.StartCoroutine(GrowthRoutine());
		}
	}

	[HideFromIl2Cpp]
	private void StopGrowthRoutine()
	{
		if (growthRoutine != null)
		{
			StopCoroutine(growthRoutine);
			growthRoutine = null;
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator GrowthRoutine()
	{
		while (gameObject != null && gameObject.activeInHierarchy)
		{
			yield return growthIntervalWait ?? new WaitForSeconds(30f);
			if (currentGrowthStage < 3)
			{
				currentGrowthStage++;
				TriggerGrowthFlash();
				UpdateStageText();
			}
		}
	}

	[HideFromIl2Cpp]
	private void TriggerGrowthFlash()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).FlashOnce();
			}
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void EnsureTextDisplays()
	{
		EnsureStageTextInitialized();
		EnsureCooldownTextInitialized();
	}

	[HideFromIl2Cpp]
	private void EnsureStageTextInitialized()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		Transform transform = ResolveStageTextAnchor();
		if (transform == null)
		{
			return;
		}
		if (!stageTextInitialized)
		{
			TextMeshPro val = TrySetPlantText("AngelBloverStage", StageTextColor, StageTextOffset, transform, currentGrowthStage.ToString(), 1);
			TextMeshPro val2 = TrySetPlantText("AngelBloverStageShadow", StageShadowColor, StageShadowOffset, transform, currentGrowthStage.ToString(), 0);
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val2 == null)
			{
				return;
			}
			stageText = val;
			stageTextShadow = val2;
			stageTextInitialized = true;
			stageTextAnchor = transform;
			_lastDisplayedStage = -1;
		}
		else if (stageTextAnchor != transform)
		{
			stageTextAnchor = transform;
			ReattachText(stageText, transform);
			ReattachText(stageTextShadow, transform);
		}
		ApplyStageTextAppearance();
	}

	[HideFromIl2Cpp]
	private void EnsureCooldownTextInitialized()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		Transform transform = ResolveStageTextAnchor();
		if (transform == null)
		{
			return;
		}
		if (!cooldownTextInitialized)
		{
			TextMeshPro val = TrySetPlantText("AngelBloverCooldown", StageTextColor, CooldownTextOffset, transform, "0", 1);
			TextMeshPro val2 = TrySetPlantText("AngelBloverCooldownShadow", StageShadowColor, CooldownShadowOffset, transform, "0", 0);
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val2 == null)
			{
				return;
			}
			cooldownText = val;
			cooldownTextShadow = val2;
			cooldownTextInitialized = true;
			cooldownTextAnchor = transform;
		}
		else if (cooldownTextAnchor != transform)
		{
			cooldownTextAnchor = transform;
			ReattachText(cooldownText, transform);
			ReattachText(cooldownTextShadow, transform);
		}
		ApplyCooldownTextAppearance();
	}

	[HideFromIl2Cpp]
	private Transform ResolveStageTextAnchor()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return null;
		}
		if (stageTextAnchor != null)
		{
			return stageTextAnchor;
		}
		Transform transform = null;
		try
		{
			System.Reflection.PropertyInfo property = ((object)Plant).GetType().GetProperty("textHead");
			if (property != null)
			{
				GameObject gameObject = property.GetValue(Plant) as GameObject;
				if (gameObject != null)
				{
					transform = gameObject.transform;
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
				transform = ((Component)(object)Plant).transform.Find("TextHead");
				if (transform == null)
				{
					transform = ((Component)(object)Plant).transform.Find("textHead");
				}
			}
			catch
			{
			}
		}
		return transform;
	}

	[HideFromIl2Cpp]
	private void ReattachText(TextMeshPro text, Transform anchor)
	{
		if (!((UnityEngine.Object)(object)text == null) && !(anchor == null))
		{
			text.transform.SetParent(anchor, worldPositionStays: false);
		}
	}

	[HideFromIl2Cpp]
	private void ApplyStageTextAppearance()
	{
		if ((UnityEngine.Object)(object)stageText != null)
		{
			((Graphic)(object)stageText).color = StageTextColor;
			SetTextLocalOffset(stageText, StageTextOffset);
		}
		if ((UnityEngine.Object)(object)stageTextShadow != null)
		{
			((Graphic)(object)stageTextShadow).color = StageShadowColor;
			SetTextLocalOffset(stageTextShadow, StageShadowOffset);
		}
	}

	[HideFromIl2Cpp]
	private void ApplyCooldownTextAppearance()
	{
		if ((UnityEngine.Object)(object)cooldownText != null)
		{
			((Graphic)(object)cooldownText).color = StageTextColor;
			SetTextLocalOffset(cooldownText, CooldownTextOffset);
		}
		if ((UnityEngine.Object)(object)cooldownTextShadow != null)
		{
			((Graphic)(object)cooldownTextShadow).color = StageShadowColor;
			SetTextLocalOffset(cooldownTextShadow, CooldownShadowOffset);
		}
	}

	[HideFromIl2Cpp]
	private void SetTextLocalOffset(TextMeshPro text, Vector2 offset)
	{
		if (!((UnityEngine.Object)(object)text == null))
		{
			Vector3 localPosition = text.transform.localPosition;
			text.transform.localPosition = new Vector3(offset.x, offset.y, localPosition.z);
		}
	}

	[HideFromIl2Cpp]
	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 2.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}

	[HideFromIl2Cpp]
	private void UpdateStageText()
	{
		if (!stageTextInitialized)
		{
			EnsureStageTextInitialized();
		}
		if (_lastDisplayedStage != currentGrowthStage)
		{
			string text = currentGrowthStage.ToString();
			if ((UnityEngine.Object)(object)stageText != null)
			{
				((TMP_Text)stageText).text = text;
			}
			if ((UnityEngine.Object)(object)stageTextShadow != null)
			{
				((TMP_Text)stageTextShadow).text = text;
			}
			_lastDisplayedStage = currentGrowthStage;
		}
	}

	[HideFromIl2Cpp]
	private void UpdateCooldownText(bool force = false)
	{
		if (!cooldownTextInitialized)
		{
			EnsureCooldownTextInitialized();
		}
		if (!cooldownTextInitialized)
		{
			return;
		}
		float num = 0f;
		if (nextBlowTime > 0f)
		{
			num = Mathf.Max(0f, nextBlowTime - Time.time);
		}
		if (!force && Mathf.Abs(num - lastShownCooldown) < 0.1f)
		{
			return;
		}
		lastShownCooldown = num;
		string text = Mathf.CeilToInt(num).ToString();
		if (force || (UnityEngine.Object)(object)cooldownText == null || ((TMP_Text)cooldownText).text != text)
		{
			if ((UnityEngine.Object)(object)cooldownText != null)
			{
				((TMP_Text)cooldownText).text = text;
			}
			if ((UnityEngine.Object)(object)cooldownTextShadow != null)
			{
				((TMP_Text)cooldownTextShadow).text = text;
			}
		}
	}

	[HideFromIl2Cpp]
	private void TriggerBlowEffect()
	{
		if (!((UnityEngine.Object)(object)Plant == null) && gameObject.activeInHierarchy)
		{
			AbsorbColumnIronItemsIntoSun();
			int convertedArmorCount = ConsumePendingConvertedArmorCount();
			ApplyTravelBuffEffects(convertedArmorCount);
			try
			{
				GameAPP.PlaySound(87, 0.5f, 1f);
			}
			catch
			{
			}
			PrepareBlowImmortality();
			((Blover)Plant).BlowZombie();
		}
	}

	[HideFromIl2Cpp]
	private int AbsorbColumnIronItemsIntoSun()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return 0;
		}
		int num = 0;
		Collider2D[] array = Physics2D.OverlapCircleAll((((Entity)Plant).axis != null) ? ((Entity)Plant).axis.position : ((Component)(object)Plant).transform.position, 50f, LayerMask.GetMask("Zombie"));
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		Collider2D[] array2 = array;
		foreach (Collider2D collider2D in array2)
		{
			if (!(collider2D == null) && collider2D.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.beforeDying)
			{
				num += TryConvertZombieIronToSun(component);
			}
		}
		if (num > 0)
		{
			pendingConvertedArmorCount += num;
		}
		return num;
	}

	[HideFromIl2Cpp]
	private int ConsumePendingConvertedArmorCount()
	{
		int result = pendingConvertedArmorCount;
		pendingConvertedArmorCount = 0;
		return result;
	}

	[HideFromIl2Cpp]
	private int TryConvertZombieIronToSun(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return 0;
		}
		int num = 0;
		if (TryAbsorbFirstArmor(zombie))
		{
			num++;
		}
		if (TryAbsorbSecondArmor(zombie))
		{
			num++;
		}
		return num + TryAbsorbUniqueItems(zombie);
	}

	[HideFromIl2Cpp]
	private void ApplyTravelBuffEffects(int convertedArmorCount)
	{
		try
		{
			if (Core.TravelBuffHolyFlashId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.TravelBuffHolyFlashId))
			{
				ApplyHolyFlashEffect(convertedArmorCount);
			}
			if (Core.TravelBuffAngelJudgementId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.TravelBuffAngelJudgementId))
			{
				ApplyAngelJudgementEffect();
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[AngelBlover] 应用词条效果时发生错误: " + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private void ApplyHolyFlashEffect(int convertedArmorCount)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (convertedArmorCount > 0)
		{
			Zombie val = FindHighestHealthZombie();
			if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying)
			{
				int theDamage = 2000 * convertedArmorCount;
				val.TakeDamage(DmgType.NormalAll, theDamage, ((Plant)Plant).thePlantType);
			}
		}
	}

	[HideFromIl2Cpp]
	private void ApplyAngelJudgementEffect()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		int theSun = Board.Instance.theSun;
		if (theSun <= 15000)
		{
			return;
		}
		int num = (int)((float)theSun * 0.1f);
		Board.Instance.theSun = theSun - num;
		Vector3 vector;
		if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).axis != null)
		{
			vector = ((Entity)Plant).axis.position;
		}
		else
		{
			vector = (((UnityEngine.Object)(object)Plant != null) ? ((Component)(object)Plant).transform.position : Vector3.zero);
		}
		Collider2D[] array = Physics2D.OverlapCircleAll(vector, 50f, LayerMask.GetMask("Zombie"));
		if (array == null || array.Length == 0)
		{
			return;
		}
		Collider2D[] array2 = array;
		foreach (Collider2D collider2D in array2)
		{
			if (!(collider2D == null) && collider2D.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.beforeDying)
			{
				int num2 = (int)((float)component.theMaxHealth * 0.2f);
				if (num2 > 0)
				{
					component.TakeDamage(DmgType.NormalAll, num2, ((Plant)Plant).thePlantType);
				}
			}
		}
	}

	[HideFromIl2Cpp]
	private Zombie FindHighestHealthZombie()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return null;
		}
		Collider2D[] array = Physics2D.OverlapCircleAll((((Entity)Plant).axis != null) ? ((Entity)Plant).axis.position : ((Component)(object)Plant).transform.position, 50f, LayerMask.GetMask("Zombie"));
		if (array == null || array.Length == 0)
		{
			return null;
		}
		Zombie result = null;
		int num = 0;
		Collider2D[] array2 = array;
		foreach (Collider2D collider2D in array2)
		{
			if (!(collider2D == null) && collider2D.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.beforeDying)
			{
				int num2 = (int)(component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth);
				if (num2 > num)
				{
					num = num2;
					result = component;
				}
			}
		}
		return result;
	}

	[HideFromIl2Cpp]
	private bool TryAbsorbFirstArmor(Zombie zombie)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		int type = (int)zombie.theFirstArmorType;
		if (!IsMetalFirstArmorType(type))
		{
			return false;
		}
		if (zombie.theFirstArmor == null)
		{
			return false;
		}
		Vector3 bestSpawnPosition = GetBestSpawnPosition(zombie, zombie.theFirstArmor);
		SpawnBigSun(bestSpawnPosition);
		DestroyArmorObject(zombie.theFirstArmor);
		zombie.theFirstArmor = null;
		zombie.theFirstArmorHealth = 0;
		zombie.theFirstArmorMaxHealth = 0;
		zombie.theFirstArmorType = (Zombie.FirstArmorType)0;
		return true;
	}

	[HideFromIl2Cpp]
	private bool TryAbsorbSecondArmor(Zombie zombie)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		int type = (int)zombie.theSecondArmorType;
		if (!IsMetalSecondArmorType(type))
		{
			return false;
		}
		if (zombie.theSecondArmor == null)
		{
			return false;
		}
		Vector3 bestSpawnPosition = GetBestSpawnPosition(zombie, zombie.theSecondArmor);
		SpawnBigSun(bestSpawnPosition);
		HandleSecondArmorSpecialCases(zombie);
		DestroyArmorObject(zombie.theSecondArmor);
		zombie.theSecondArmor = null;
		zombie.theSecondArmorHealth = 0;
		zombie.theSecondArmorType = (Zombie.SecondArmorType)0;
		return true;
	}

	[HideFromIl2Cpp]
	private int TryAbsorbUniqueItems(Zombie zombie)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null || zombie.theUniqueItems == null || zombie.theUniqueItems.Count == 0)
		{
			return 0;
		}
		int num = (int)zombie.theUniqueItemType;
		if (!IsMetalUniqueItemType(num))
		{
			return 0;
		}
		int num2 = 0;
		bool flag = num == 3;
		List<GameObject> theUniqueItems = zombie.theUniqueItems;
		for (int num3 = theUniqueItems.Count - 1; num3 >= 0; num3--)
		{
			GameObject gameObject = theUniqueItems[num3];
			if (!(gameObject == null))
			{
				Vector3 bestSpawnPosition = GetBestSpawnPosition(zombie, gameObject);
				SpawnBigSun(bestSpawnPosition);
				if (flag)
				{
					num2++;
				}
				else
				{
					DestroyArmorObject(gameObject);
					theUniqueItems.RemoveAt(num3);
					num2++;
				}
			}
		}
		if (num2 > 0 && !flag)
		{
			HandleUniqueItemSpecialCases(zombie);
			zombie.theUniqueItemType = (Zombie.UniqueItemType)0;
		}
		return num2;
	}

	[HideFromIl2Cpp]
	private bool IsMetalUniqueItemType(int type)
	{
		return type - 1 <= 4;
	}

	[HideFromIl2Cpp]
	private bool IsMetalFirstArmorType(int type)
	{
		switch (type)
		{
		case 2:
		case 4:
		case 7:
		case 8:
			return true;
		default:
			return false;
		}
	}

	[HideFromIl2Cpp]
	private bool IsMetalSecondArmorType(int type)
	{
		if (type != 1)
		{
			return type == 3;
		}
		return true;
	}

	[HideFromIl2Cpp]
	private void HandleSecondArmorSpecialCases(Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		switch ((int)zombie.theSecondArmorType)
		{
		case 1:
			InvokeZombieComponentMethod(zombie, "DoorZombie", "DestoryHand");
			break;
		case 3:
			InvokeZombieComponentMethod(zombie, "LadderZombie", "LoseLadder");
			break;
		}
	}

	[HideFromIl2Cpp]
	private void HandleUniqueItemSpecialCases(Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		switch ((int)zombie.theUniqueItemType)
		{
		case 1:
			StopComponentLoop(zombie, "JackboxZombie", "StopJackboxAudio");
			break;
		case 2:
			InvokeZombieComponentMethod(zombie, "PogoZombie", "LosePogo");
			break;
		case 4:
		case 5:
			InvokeZombieComponentMethod(zombie, "IronGargantuar", "LoseIronHead");
			break;
		case 3:
			break;
		}
	}

	[HideFromIl2Cpp]
	private void StopComponentLoop(Zombie zombie, string componentName, string methodName)
	{
		Component component = FindZombieComponent(zombie, componentName);
		if (!(component == null))
		{
			InvokeMethodByName(component, methodName);
		}
	}

	[HideFromIl2Cpp]
	private Component FindZombieComponent(Zombie zombie, string componentName)
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null)
		{
			return null;
		}
		foreach (MonoBehaviour component in ((Component)(object)zombie).gameObject.GetComponents<MonoBehaviour>())
		{
			if (!(component == null))
			{
				Il2CppSystem.Type il2CppType = component.GetIl2CppType();
				if (!(il2CppType == null) && il2CppType.Name.Equals(componentName, System.StringComparison.OrdinalIgnoreCase))
				{
					return component;
				}
			}
		}
		return null;
	}

	[HideFromIl2Cpp]
	private void InvokeZombieComponentMethod(Zombie zombie, string componentName, string methodName)
	{
		Component component = FindZombieComponent(zombie, componentName);
		if (!(component == null))
		{
			InvokeMethodByName(component, methodName);
		}
	}

	[HideFromIl2Cpp]
	private void InvokeMethodByName(Component component, string methodName)
	{
		if (component == null || string.IsNullOrEmpty(methodName))
		{
			return;
		}
		try
		{
			Il2CppSystem.Type il2CppType = component.GetIl2CppType();
			Il2CppSystem.Reflection.MethodInfo methodInfo = ((il2CppType != null) ? il2CppType.GetMethod(methodName) : null);
			if (methodInfo != null)
			{
				methodInfo.Invoke(component, null);
			}
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void DestroyArmorObject(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return;
		}
		GameObject gameObject = obj as GameObject;
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		Component component = obj as Component;
		if (component != null)
		{
			UnityEngine.Object.Destroy(component.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	[HideFromIl2Cpp]
	private void SpawnBigSun(Vector3 worldPosition)
	{
		if (!((UnityEngine.Object)(object)CreateItem.Instance == null))
		{
			Vector3 vector = worldPosition;
			vector.z = 0f;
			CreateItem.Instance.SetCoin(0, 0, 1, 0, vector, false);
		}
	}

	[HideFromIl2Cpp]
	private Vector3 GetBestSpawnPosition(Zombie zombie, GameObject source)
	{
		if (source != null && source.transform != null)
		{
			return source.transform.position;
		}
		if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).transform != null)
		{
			return ((Component)(object)zombie).transform.position;
		}
		if (!((UnityEngine.Object)(object)Plant != null) || !(((Component)(object)Plant).transform != null))
		{
			return Vector3.zero;
		}
		return ((Component)(object)Plant).transform.position;
	}
}
