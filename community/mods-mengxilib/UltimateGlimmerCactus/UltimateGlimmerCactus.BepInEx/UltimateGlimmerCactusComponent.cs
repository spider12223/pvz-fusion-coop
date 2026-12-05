using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateGlimmerCactus.BepInEx;

public class UltimateGlimmerCactusComponent : MonoBehaviour
{
	private static readonly List<LightLevelRecord> pendingLightReductions = new List<LightLevelRecord>();

	private static float lastLightCheckTime = 0f;

	private const float LIGHT_CHECK_INTERVAL = 0.1f;

	private UltimateCactus? plant;

	private float shootTimer;

	private float superSkillTimer;

	private float attackBuffTimer;

	private float lightBuffTimer;

	private float superSkillLightTimer;

	private bool isSuperSkillActive;

	private float superSkillCooldown;

	private const float SUPER_SKILL_COOLDOWN_TIME = 3f;

	private int killCountThisAttack;

	private bool allowSuperSkillAnimation;

	private float superSkillChance = 0.02f;

	private const float SUPER_SKILL_CHANCE_INCREASE = 0.01f;

	private const float SUPER_SKILL_CHANCE_MAX = 0.15f;

	private const float SUPER_SKILL_CHANCE_RESET = 0.02f;

	private const float KILL_CHANCE_INCREASE = 0.002f;

	private const float ATTACK_BUFF_DURATION = 10f;

	private const int LIGHT_AREA_BONUS = 2;

	private const int DEATH_LIGHT_LEVEL = 20;

	private const float DEATH_LIGHT_DURATION = 5f;

	private bool hasBuff1;

	private bool hasBuff2;

	private readonly List<Zombie> reusableZombieBuffer = new List<Zombie>(64);

	private readonly Collider2D[] attackCollidersBuffer = new Collider2D[64];

	private readonly Collider2D[] explosionCollidersBuffer = new Collider2D[32];

	private TextMeshPro? probabilityText;

	private TextMeshPro? probabilityTextShadow;

	private bool textInitialized;

	private float textInitRetryTimer;

	private const float TEXT_INIT_RETRY_INTERVAL = 0.5f;

	private static int explosionRecursionDepth = 0;

	private const int MAX_EXPLOSION_RECURSION = 3;

	public UltimateCactus Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				plant = gameObject.GetComponent<UltimateCactus>();
			}
			return plant;
		}
	}

	public UltimateGlimmerCactusComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateGlimmerCactusComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateGlimmerCactusComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public bool IsSuperSkillAnimationAllowed()
	{
		return allowSuperSkillAnimation;
	}

	public void Awake()
	{
		if (!((UnityEngine.Object)(object)Plant != null))
		{
			return;
		}
		try
		{
			if (((Plant)Plant).shoot == null && ((Component)(object)Plant).gameObject != null && ((Component)(object)Plant).transform != null)
			{
				Transform transform = ((Component)(object)Plant).transform.Find("shoot");
				if (transform == null && ((Component)(object)Plant).transform.childCount > 0)
				{
					Transform child = ((Component)(object)Plant).transform.GetChild(0);
					if (child != null && child.childCount > 3)
					{
						transform = child.GetChild(3);
					}
				}
				if (transform != null)
				{
					((Plant)Plant).shoot = transform;
				}
				else
				{
					((Plant)Plant).shoot = ((Component)(object)Plant).transform;
				}
			}
		}
		catch
		{
			if (((Plant)Plant).shoot == null)
			{
				((Plant)Plant).shoot = ((Component)(object)Plant).transform;
			}
		}
		((Plant)Plant).attackDamage = 300;
		((Plant)Plant).theStatus = (PlantStatus)0;
		isSuperSkillActive = false;
		superSkillCooldown = 0f;
		superSkillChance = (hasBuff1 ? 0.04f : 0.02f);
		CheckBuffs();
		InitializeProbabilityText();
	}

	private void InitializeProbabilityText()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)probabilityText != null && (UnityEngine.Object)(object)probabilityTextShadow != null)
		{
			textInitialized = true;
			return;
		}
		Transform transform = ResolveTextAnchor();
		if (transform == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)probabilityText == null)
			{
				float value = (hasBuff1 ? 0.04f : superSkillChance) * 100f;
				string text = $"{value:F1}%";
				probabilityText = TrySetPlantText("开大概率", Color.cyan, new Vector2(0f, -0.6f), transform, text, 20);
			}
			if ((UnityEngine.Object)(object)probabilityTextShadow == null)
			{
				float value2 = (hasBuff1 ? 0.04f : superSkillChance) * 100f;
				string text2 = $"{value2:F1}%";
				probabilityTextShadow = TrySetPlantText("开大概率", Color.black, new Vector2(0.01f, -0.61f), transform, text2, 19);
			}
			if ((UnityEngine.Object)(object)probabilityText != null && (UnityEngine.Object)(object)probabilityTextShadow != null)
			{
				textInitialized = true;
			}
		}
		catch
		{
		}
	}

	public void Start()
	{
		if ((UnityEngine.Object)(object)Plant != null)
		{
			this.StartCoroutine(TriggerSuperSkillOnPlant());
		}
	}

	private IEnumerator TriggerSuperSkillOnPlant()
	{
		yield return new WaitForSeconds(0.4f);
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			yield break;
		}
		allowSuperSkillAnimation = true;
		if (((Entity)Plant).anim != null)
		{
			((Entity)Plant).anim.SetTrigger("superskill");
		}
		this.StartCoroutine(DelayedResetAllowSuperSkillAnimation());
		isSuperSkillActive = true;
		superSkillTimer = 5f;
		yield return new WaitForSeconds(2f);
		int globalLightLevel = GetGlobalLightLevel();
		int damage = 300 * (globalLightLevel + 3);
		if (hasBuff2)
		{
			damage *= 3;
		}
		for (int i = 0; i < 7; i++)
		{
			GameAPP.PlaySound(80, 1f, 2f);
			DamageAllZombiesOnScreen(damage);
			if (i < 6)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		AddTemporaryLightLevel(10, 5f, ((Entity)Plant).board);
	}

	public void Update()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		CheckBuffs();
		float deltaTime = Time.deltaTime;
		shootTimer += deltaTime;
		if (shootTimer >= 2f)
		{
			shootTimer = 0f;
			if (HasZombiesOnScreen())
			{
				PerformNormalAttack();
			}
		}
		if (superSkillCooldown > 0f)
		{
			superSkillCooldown -= deltaTime;
			if (superSkillCooldown <= 0f)
			{
				superSkillCooldown = 0f;
			}
		}
		if (superSkillTimer > 0f)
		{
			superSkillTimer -= deltaTime;
			if (superSkillTimer <= 0f)
			{
				superSkillTimer = 0f;
				if (superSkillCooldown <= 0f)
				{
					this.StartCoroutine(DelayedResetSuperSkillFlag());
				}
			}
		}
		if (attackBuffTimer > 0f)
		{
			attackBuffTimer -= deltaTime;
			if (attackBuffTimer <= 0f)
			{
				attackBuffTimer = 0f;
			}
		}
		if (lightBuffTimer > 0f)
		{
			lightBuffTimer -= deltaTime;
			if (lightBuffTimer <= 0f)
			{
				lightBuffTimer = 0f;
			}
		}
		if (superSkillLightTimer > 0f)
		{
			superSkillLightTimer -= deltaTime;
			if (superSkillLightTimer <= 0f)
			{
				superSkillLightTimer = 0f;
			}
		}
		if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null && !allowSuperSkillAnimation)
		{
			AnimatorStateInfo currentAnimatorStateInfo = ((Entity)Plant).anim.GetCurrentAnimatorStateInfo(0);
			if ((currentAnimatorStateInfo.IsName("superskill") || currentAnimatorStateInfo.IsName("Base Layer.superskill")) && !isSuperSkillActive)
			{
				((Entity)Plant).anim.Play("idle", 0, 0f);
				((Entity)Plant).anim.ResetTrigger("superskill");
			}
		}
		ClearAllAirZombies();
		ProcessPendingLightReductions();
		ApplyLightAreaBonus();
		UpdateProbabilityText();
	}

	private void UpdateProbabilityText()
	{
		if (!textInitialized)
		{
			textInitRetryTimer -= Time.deltaTime;
			if (textInitRetryTimer <= 0f)
			{
				InitializeProbabilityText();
				textInitRetryTimer = 0.5f;
			}
		}
		if (!textInitialized || (UnityEngine.Object)(object)probabilityText == null || (UnityEngine.Object)(object)probabilityTextShadow == null)
		{
			return;
		}
		try
		{
			float value = superSkillChance * 100f;
			string text = $"{value:F1}%";
			((TMP_Text)probabilityText).text = text;
			((TMP_Text)probabilityTextShadow).text = text;
		}
		catch
		{
		}
	}

	private IEnumerator DelayedResetSuperSkillFlag()
	{
		yield return new WaitForSeconds(1f);
		while (superSkillCooldown > 0f)
		{
			yield return null;
		}
		isSuperSkillActive = false;
	}

	private IEnumerator DelayedResetAllowSuperSkillAnimation()
	{
		yield return new WaitForSeconds(0.1f);
		allowSuperSkillAnimation = false;
	}

	private void ApplyLightAreaBonus()
	{
	}

	private void PerformNormalAttack()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Plant)Plant).shoot == null || isSuperSkillActive || superSkillCooldown > 0f)
		{
			return;
		}
		killCountThisAttack = 0;
		float num = (hasBuff1 ? Mathf.Max(0.04f, superSkillChance) : superSkillChance);
		if (UnityEngine.Random.value < num)
		{
			TriggerSuperSkill(isOnPlant: false);
			if (hasBuff1)
			{
				superSkillChance += 0.02f;
			}
			else
			{
				superSkillChance += 0.01f;
			}
			if (superSkillChance > 0.15f)
			{
				superSkillChance = 0.15f;
			}
			if (superSkillChance >= 0.15f)
			{
				attackBuffTimer = 10f;
				superSkillChance = (hasBuff1 ? 0.04f : 0.02f);
			}
			return;
		}
		if (hasBuff1)
		{
			superSkillChance += 0.02f;
			if (superSkillChance > 0.15f)
			{
				superSkillChance = 0.15f;
			}
		}
		if (((Entity)Plant).anim != null)
		{
			((Entity)Plant).anim.SetTrigger("shoot1");
		}
	}

	public void AnimShoot()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)Plant == null) && !(((Plant)Plant).shoot == null) && (int)((Plant)Plant).thePlantType == 1701 && !isSuperSkillActive && !(superSkillCooldown > 0f))
		{
			killCountThisAttack = 0;
			Vector3 position = ((Plant)Plant).shoot.position;
			int globalLightLevel = GetGlobalLightLevel();
			int num = 300 * (globalLightLevel + 2);
			int num2 = (hasBuff2 ? (num * 3) : num);
			if (attackBuffTimer > 0f)
			{
				num2 *= 2;
			}
			GameAPP.PlaySound(80, 1f, 2f);
			ShootGlimmerBeam(position, num2);
		}
	}

	public void AnimSuperSkill()
	{
	}

	private void ShootGlimmerBeam(Vector3 startPos, int damage)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		CollectZombiesInLine(startPos, reusableZombieBuffer);
		int num = (hasBuff2 ? 150 : 50);
		bool flag = false;
		foreach (Zombie item in reusableZombieBuffer)
		{
			if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy)
			{
				int damage2 = ((item.freezeLevel > 0 || item.GetAttrTimers().freezeTimer > 0f) ? (damage * 4) : damage);
				SafeTakeDamage(item, DmgType.NormalAll, damage2);
				flag = true;
				item.AddfreezeLevel(num, 0);
				TryConvertZombie(item);
			}
		}
		if (flag)
		{
			GameAPP.PlaySound(UnityEngine.Random.Range(0, 3), 0.5f, 1f);
		}
		reusableZombieBuffer.Clear();
	}

	private void TryConvertZombie(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !zombie.isMindControlled)
		{
			float num = zombie.theMaxHealth + zombie.theFirstArmorMaxHealth;
			float num2 = zombie.theHealth + zombie.theFirstArmorHealth;
			if (((num > 0f) ? (num2 / num) : 1f) <= 0.6f && UnityEngine.Random.value < 0.3f)
			{
				ConvertToSnowClawZombie(zombie);
			}
		}
	}

	private void ConvertToSnowClawZombie(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !zombie.isMindControlled)
		{
			Vector3 position = ((Component)(object)zombie).transform.position;
			int theZombieRow = zombie.theZombieRow;
			float x = ((Component)(object)zombie).transform.position.x;
			TriggerFrostExplosion(position, theZombieRow);
			if ((UnityEngine.Object)(object)CreateZombie.Instance.SetZombieWithMindControl(theZombieRow, (ZombieType)227, x, false) != null)
			{
				zombie.Die(2);
			}
		}
	}

	private void TriggerFrostExplosion(Vector3 position, int zombieRow)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || explosionRecursionDepth >= 3)
		{
			return;
		}
		explosionRecursionDepth++;
		try
		{
			int globalLightLevel = GetGlobalLightLevel();
			int num = 1800 * globalLightLevel;
			if ((UnityEngine.Object)(object)((Entity)Plant).board != null && ((Entity)Plant).board.boardAction != null)
			{
				((Entity)Plant).board.boardAction.CreateCherryExplode((Vector2)position, zombieRow, (CherryBombType)3, num, (PlantType)(-1), (Il2CppSystem.Action<Zombie>)null, true);
				Vector2 point = new Vector2(position.x, position.y);
				int num2 = Physics2D.OverlapCircleNonAlloc(point, 1.5f, explosionCollidersBuffer, ((Entity)Plant).zombieLayer.m_Mask);
				List<Zombie> list = new List<Zombie>();
				if (num2 >= explosionCollidersBuffer.Length)
				{
					Collider2D[] array = Physics2D.OverlapCircleAll(point, 1.5f, ((Entity)Plant).zombieLayer.m_Mask);
					for (int i = 0; i < array.Length; i++)
					{
						if (!(array[i] == null))
						{
							Zombie component = array[i].GetComponent<Zombie>();
							if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy)
							{
								list.Add(component);
							}
						}
					}
				}
				else
				{
					for (int j = 0; j < num2; j++)
					{
						if (!(explosionCollidersBuffer[j] == null))
						{
							Zombie component2 = explosionCollidersBuffer[j].GetComponent<Zombie>();
							if ((UnityEngine.Object)(object)component2 != null && ((Component)(object)component2).gameObject.activeInHierarchy)
							{
								list.Add(component2);
							}
						}
					}
				}
				int num3 = (hasBuff2 ? 150 : 50);
				foreach (Zombie item in list)
				{
					if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy)
					{
						item.AddfreezeLevel(num3, 0);
						float num4 = item.theMaxHealth + item.theFirstArmorMaxHealth;
						float num5 = item.theHealth + item.theFirstArmorHealth;
						if (((num4 > 0f) ? (num5 / num4) : 1f) <= 0.6f && UnityEngine.Random.value < 0.3f)
						{
							ConvertToSnowClawZombie(item);
						}
					}
				}
			}
			if ((UnityEngine.Object)(object)((Entity)Plant).board != null)
			{
				AddTemporaryLightLevel(2, 5f, ((Entity)Plant).board);
			}
		}
		finally
		{
			explosionRecursionDepth--;
		}
	}

	private void AddTemporaryLightLevel(int amount, float duration, Board? boardRef = null)
	{
		Board val = boardRef ?? Board.Instance ?? (((UnityEngine.Object)(object)Plant != null) ? ((Entity)Plant).board : null);
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		val.AddLightLevel(amount);
		lock (pendingLightReductions)
		{
			pendingLightReductions.Add(new LightLevelRecord
			{
				Amount = amount,
				EndTime = Time.time + duration,
				BoardRef = val
			});
		}
	}

	private static void ProcessPendingLightReductions()
	{
		float time = Time.time;
		if (time - lastLightCheckTime < 0.1f)
		{
			return;
		}
		lastLightCheckTime = time;
		lock (pendingLightReductions)
		{
			for (int num = pendingLightReductions.Count - 1; num >= 0; num--)
			{
				LightLevelRecord lightLevelRecord = pendingLightReductions[num];
				if (time >= lightLevelRecord.EndTime)
				{
					Board val = lightLevelRecord.BoardRef ?? Board.Instance;
					if ((UnityEngine.Object)(object)val != null)
					{
						try
						{
							val.AddLightLevel(-lightLevelRecord.Amount);
						}
						catch (System.Exception ex)
						{
							Debug.LogError("UltimateGlimmerCactus: 减少光照等级失败! " + ex.Message);
						}
					}
					pendingLightReductions.RemoveAt(num);
				}
			}
		}
	}

	private IEnumerator ReduceLightLevelAfterDelay(int amount, float delay, Board? savedBoard = null)
	{
		AddTemporaryLightLevel(amount, delay, savedBoard ?? Board.Instance ?? (((UnityEngine.Object)(object)Plant != null) ? ((Entity)Plant).board : null));
		yield break;
	}

	private void ProcessExplosionColliders(Collider2D[] colliders, int count, int damage, List<Zombie> zombieList)
	{
		for (int i = 0; i < count; i++)
		{
			if (colliders[i] == null)
			{
				continue;
			}
			Zombie component = colliders[i].GetComponent<Zombie>();
			if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy && component.theZombieRow == ((Plant)Plant).thePlantRow)
			{
				SafeTakeDamage(component, DmgType.NormalAll, damage);
				if (!zombieList.Contains(component))
				{
					zombieList.Add(component);
				}
			}
		}
	}

	private void TriggerSuperSkill(bool isOnPlant)
	{
		if (!((UnityEngine.Object)(object)Plant == null) && !((UnityEngine.Object)(object)((Entity)Plant).board == null) && !(((Plant)Plant).shoot == null) && !isSuperSkillActive && !(superSkillCooldown > 0f))
		{
			isSuperSkillActive = true;
			superSkillCooldown = 3f;
			allowSuperSkillAnimation = true;
			if (((Entity)Plant).anim != null)
			{
				((Entity)Plant).anim.SetTrigger("superskill");
			}
			this.StartCoroutine(DelayedResetAllowSuperSkillAnimation());
			superSkillTimer = 5f;
			this.StartCoroutine(PerformSuperSkillDamageSequence());
			if ((UnityEngine.Object)(object)((Entity)Plant).board != null)
			{
				AddTemporaryLightLevel(10, 5f, ((Entity)Plant).board);
			}
			if (hasBuff1 && (UnityEngine.Object)(object)((Entity)Plant).board != null)
			{
				AddTemporaryLightLevel(20, 5f, ((Entity)Plant).board);
				superSkillLightTimer = 5f;
			}
		}
	}

	private IEnumerator PerformSuperSkillDamageSequence()
	{
		yield return new WaitForSeconds(2f);
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			yield break;
		}
		int globalLightLevel = GetGlobalLightLevel();
		int damage = 300 * (globalLightLevel + 3);
		if (hasBuff2)
		{
			damage *= 3;
		}
		for (int i = 0; i < 7; i++)
		{
			GameAPP.PlaySound(80, 1f, 2f);
			DamageAllZombiesOnScreen(damage);
			if (i < 6)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
	}

	private void DamageAllZombiesOnScreen(int damage)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		CollectActiveEnemyZombies(reusableZombieBuffer);
		int num = (hasBuff2 ? 150 : 50);
		foreach (Zombie item in reusableZombieBuffer)
		{
			if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy)
			{
				int damage2 = ((item.freezeLevel > 0 || item.GetAttrTimers().freezeTimer > 0f) ? (damage * 4) : damage);
				SafeTakeDamage(item, DmgType.NormalAll, damage2);
				item.AddfreezeLevel(num, 0);
			}
		}
	}

	private void DamageZombiesInSector(Vector3 center, float startAngle, float endAngle, float range, int damage)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		Vector2 point = new Vector2(center.x, center.y);
		int num = Physics2D.OverlapCircleNonAlloc(point, range, attackCollidersBuffer, ((Entity)Plant).zombieLayer.m_Mask);
		List<Zombie> list = new List<Zombie>();
		if (num >= attackCollidersBuffer.Length)
		{
			Collider2D[] array = Physics2D.OverlapCircleAll(point, range, ((Entity)Plant).zombieLayer.m_Mask);
			ProcessSectorColliders(array, array.Length, center, startAngle, endAngle, list);
		}
		else
		{
			ProcessSectorColliders(attackCollidersBuffer, num, center, startAngle, endAngle, list);
		}
		int num2 = (hasBuff2 ? 150 : 50);
		foreach (Zombie item in list)
		{
			if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy)
			{
				int damage2 = ((item.freezeLevel > 0 || item.GetAttrTimers().freezeTimer > 0f) ? (damage * 4) : damage);
				SafeTakeDamage(item, DmgType.NormalAll, damage2);
				item.AddfreezeLevel(num2, 0);
			}
		}
	}

	private void ProcessSectorColliders(Collider2D[] colliders, int count, Vector3 center, float startAngle, float endAngle, List<Zombie> zombieList)
	{
		for (int i = 0; i < count; i++)
		{
			if (colliders[i] == null)
			{
				continue;
			}
			Zombie component = colliders[i].GetComponent<Zombie>();
			if (!((UnityEngine.Object)(object)component == null) && ((Component)(object)component).gameObject.activeInHierarchy)
			{
				Vector3 vector = ((Component)(object)component).transform.position - center;
				float num;
				for (num = Mathf.Atan2(vector.y, vector.x) * 57.29578f; num > 180f; num -= 360f)
				{
				}
				for (; num < -180f; num += 360f)
				{
				}
				if (num >= startAngle && num <= endAngle && !zombieList.Contains(component))
				{
					zombieList.Add(component);
				}
			}
		}
	}

	private void ShootGlimmerBeamAtAngle(Vector3 startPos, float angle, int damage)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		float f = angle * ((float)System.Math.PI / 180f);
		RaycastHit2D[]? array = Physics2D.RaycastAll(direction: new Vector2(Mathf.Cos(f), Mathf.Sin(f)), origin: startPos, distance: 100f, layerMask: ((Entity)Plant).zombieLayer.m_Mask);
		int num = (hasBuff2 ? 150 : 50);
		RaycastHit2D[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit2D raycastHit2D = array2[i];
			if (!(raycastHit2D.collider == null))
			{
				Zombie component = raycastHit2D.collider.GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy && component.theZombieRow == ((Plant)Plant).thePlantRow)
				{
					int damage2 = ((component.freezeLevel > 0 || component.GetAttrTimers().freezeTimer > 0f) ? (damage * 4) : damage);
					SafeTakeDamage(component, DmgType.NormalAll, damage2);
					component.AddfreezeLevel(num, 0);
				}
			}
		}
	}

	private void CollectZombiesInLine(Vector3 startPos, List<Zombie> zombieList)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		zombieList.Clear();
		RaycastHit2D[] array = Physics2D.RaycastAll(startPos, Vector2.right, 100f, ((Entity)Plant).zombieLayer.m_Mask);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit2D raycastHit2D = array[i];
			if (!(raycastHit2D.collider == null))
			{
				Zombie component = raycastHit2D.collider.GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy && component.theZombieRow == ((Plant)Plant).thePlantRow)
				{
					zombieList.Add(component);
				}
			}
		}
	}

	private int GetGlobalLightLevel()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return 0;
		}
		try
		{
			try
			{
				FieldInfo field = ((object)((Entity)Plant).board).GetType().GetField("lightLevel", BindingFlags.Instance | BindingFlags.Public);
				if (field != null)
				{
					object value = field.GetValue(((Entity)Plant).board);
					if (value != null)
					{
						int num = (int)value;
						if (num > 100)
						{
							return 50;
						}
						return num;
					}
				}
			}
			catch
			{
			}
			int currentLightLevel = ((Plant)Plant).currentLightLevel;
			if (currentLightLevel > 100)
			{
				return 50;
			}
			return currentLightLevel;
		}
		catch
		{
			return 0;
		}
	}

	public void OnKillZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		killCountThisAttack++;
		if (killCountThisAttack == 1)
		{
			superSkillChance += 0.002f;
			if (superSkillChance > 0.15f)
			{
				superSkillChance = 0.15f;
			}
		}
	}

	public void OnDeath(Plant.DieReason reason)
	{
		if (!((UnityEngine.Object)(object)Plant == null) && !((UnityEngine.Object)(object)((Entity)Plant).board == null))
		{
			Board val = Board.Instance ?? ((Entity)Plant).board;
			if (!((UnityEngine.Object)(object)val == null))
			{
				FreezeAllZombies();
				AddTemporaryLightLevel(20, 5f, val);
				lightBuffTimer = 5f;
			}
		}
	}

	private void FreezeAllZombies()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		CollectActiveEnemyZombies(reusableZombieBuffer);
		foreach (Zombie item in reusableZombieBuffer)
		{
			if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy)
			{
				item.AddfreezeLevel(1000, 0);
			}
		}
		reusableZombieBuffer.Clear();
	}

	private void ClearAllAirZombies()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		CollectActiveEnemyZombies(reusableZombieBuffer);
		foreach (Zombie item in reusableZombieBuffer)
		{
			if ((UnityEngine.Object)(object)item == null || !((Component)(object)item).gameObject.activeInHierarchy || item.beforeDying)
			{
				continue;
			}
			bool flag = false;
			if (TypeMgr.IsAirZombie(item.theZombieType))
			{
				flag = true;
			}
			else if ((int)item.theZombieType == 221)
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			try
			{
				try
				{
					item.BodyTakeDamage(int.MaxValue);
				}
				catch
				{
				}
				item.Die(0);
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("UltimateGlimmerCactus: 清除僵尸失败: " + ex.Message);
			}
		}
		reusableZombieBuffer.Clear();
	}

	private void CheckBuffs()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			hasBuff1 = false;
			hasBuff2 = false;
			return;
		}
		try
		{
			hasBuff1 = Core.Buff1Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff1Id);
			hasBuff2 = Core.Buff2Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2Id);
		}
		catch
		{
			hasBuff1 = false;
			hasBuff2 = false;
		}
	}

	private bool HasZombiesOnScreen()
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllZombies(false) == null)
		{
			return false;
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null && ((Component)(object)allZombie).gameObject.activeInHierarchy && !allZombie.isMindControlled)
			{
				return true;
			}
		}
		return false;
	}

	private void CollectActiveEnemyZombies(List<Zombie> zombieList)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllZombies(false) == null)
		{
			return;
		}
		zombieList.Clear();
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null && ((Component)(object)allZombie).gameObject.activeInHierarchy && !allZombie.isMindControlled)
			{
				zombieList.Add(allZombie);
			}
		}
	}

	private Transform? ResolveTextAnchor()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return null;
		}
		try
		{
			if ((UnityEngine.Object)(object)((Plant)Plant).healthSlider != null)
			{
				PropertyInfo property = ((object)((Plant)Plant).healthSlider).GetType().GetProperty("textHead");
				if (property != null)
				{
					object value = property.GetValue(((Plant)Plant).healthSlider);
					if (value is Transform result)
					{
						return result;
					}
					if (value is GameObject { transform: var result2 })
					{
						return result2;
					}
				}
			}
		}
		catch
		{
		}
		return ((Component)(object)Plant).transform.Find("textHead") ?? ((Component)(object)Plant).transform.Find("TextHead") ?? ((Component)(object)Plant).transform;
	}

	private static TextMeshPro? TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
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
				((TMP_Text)val).fontSize = 1.5f;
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

	private static void SafeTakeDamage(Zombie zombie, DmgType dmgType, int damage)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			zombie.BodyTakeDamage(damage);
		}
		catch
		{
			try
			{
				zombie.theHealth -= damage;
			}
			catch
			{
			}
		}
	}
}
