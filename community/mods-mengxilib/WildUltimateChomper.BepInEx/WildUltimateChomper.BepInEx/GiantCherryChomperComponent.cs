using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

public class GiantCherryChomperComponent : MonoBehaviour
{
	private static readonly BindingFlags BombFlags;

	private static readonly FieldInfo CherryExplodeDamageField;

	private const int TOUGHNESS = 40000;

	private const int MAX_HEALTH = 400000;

	private const int DAMAGE_LIMIT = 1000;

	private const float SPECIAL_ATTACK_INTERVAL = 40f;

	private const float POSITION_OFFSET_X = 0.5f;

	private const float EXTRA_CENTER_OFFSET_X = 0.32f;

	private float specialAttackTimer;

	private float invincibleTimer;

	private float invincibleCooldown;

	private bool isInvincible;

	private bool isFirstSpawn = true;

	private bool hasAppliedOffset;

	private bool hasAppliedInGameSnap;

	private bool hasAutoShoveled;

	private int lastSnappedCol = -999;

	private int lastSnappedRow = -999;

	private List<GameObject> sprites = new List<GameObject>();

	private GameObject faceUpper;

	private GameObject body;

	private GameObject faceUpper1;

	private GameObject body1;

	private GameObject faceUpper2;

	private GameObject body2;

	private int currentDamageStage = -1;

	public int SwallowLevel { get; private set; }

	public UltimateChomper plant => gameObject.GetComponent<UltimateChomper>();

	public GiantCherryChomperComponent()
		: base(ClassInjector.DerivedConstructorPointer<GiantCherryChomperComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GiantCherryChomperComponent(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		if (!hasAppliedOffset)
		{
			try
			{
				SnapCenterBetweenTwoTiles();
				hasAppliedOffset = true;
			}
			catch
			{
			}
		}
		Invoke("DelayedInit", 0.1f);
	}

	private void DelayedInit()
	{
		if (!((UnityEngine.Object)(object)plant != null))
		{
			return;
		}
		try
		{
			((Plant)plant).thePlantType = (PlantType)5187;
			EnsureCrushImmunityTraits((Plant)(object)plant);
			if (((Plant)plant).thePlantHealth <= 0 || ((Plant)plant).thePlantHealth < 40000)
			{
				((Plant)plant).thePlantHealth = 40000;
			}
			((Plant)plant).attributeCountdown = 0f;
			if (((Plant)plant).shoot == null)
			{
				Transform transform = ((Component)(object)plant).transform.FindChild("Shoot");
				if (transform == null)
				{
					transform = ((Component)(object)plant).transform.FindChild("shoot");
				}
				if (transform != null)
				{
					((Plant)plant).shoot = transform;
				}
			}
			if (((Entity)plant).axis == null)
			{
				Transform transform2 = ((Component)(object)plant).transform.FindChild("Axis");
				if (transform2 == null)
				{
					transform2 = ((Component)(object)plant).transform.FindChild("axis");
				}
				if (transform2 != null)
				{
					((Entity)plant).axis = transform2;
				}
				else
				{
					((Entity)plant).axis = ((((Plant)plant).shoot != null) ? ((Plant)plant).shoot : ((Component)(object)plant).transform);
				}
			}
			specialAttackTimer = 0f;
			if (isFirstSpawn)
			{
				invincibleCooldown = 0f;
				isFirstSpawn = false;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 初始化失败: " + ex.Message);
		}
	}

	public void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant != null) || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		if (((Plant)plant).shoot == null)
		{
			((Plant)plant).shoot = base.transform.FindChild("Shoot");
			if (((Plant)plant).shoot == null)
			{
				((Plant)plant).shoot = base.transform.FindChild("shoot");
			}
		}
		if (((Entity)plant).axis == null)
		{
			Transform transform = base.transform.FindChild("Axis");
			if (transform == null)
			{
				transform = base.transform.FindChild("axis");
			}
			if (transform != null)
			{
				((Entity)plant).axis = transform;
			}
			else
			{
				((Entity)plant).axis = ((((Plant)plant).shoot != null) ? ((Plant)plant).shoot : base.transform);
			}
		}
		if (((Plant)plant).thePlantMaxHealth != 40000)
		{
			((Plant)plant).thePlantMaxHealth = 40000;
		}
		if (((Plant)plant).thePlantHealth == 160000)
		{
			((Plant)plant).thePlantHealth = 40000;
		}
		else if (((Plant)plant).thePlantHealth <= 0 || ((Plant)plant).thePlantHealth < 40000)
		{
			((Plant)plant).thePlantHealth = 40000;
		}
		EnsureCrushImmunityTraits((Plant)(object)plant);
		try
		{
			FieldInfo field = typeof(UltimateChomper).GetField("killingText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo field2 = typeof(UltimateChomper).GetField("killingTextShadow", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field2 != null)
			{
				MonoBehaviour monoBehaviour = field.GetValue(plant) as MonoBehaviour;
				MonoBehaviour monoBehaviour2 = field2.GetValue(plant) as MonoBehaviour;
				if (monoBehaviour != null && monoBehaviour2 != null)
				{
					monoBehaviour.gameObject.SetActive(value: false);
					monoBehaviour2.gameObject.SetActive(value: false);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 隐藏 killingText 失败: " + ex.Message);
		}
		try
		{
			sprites.Clear();
			Transform transform2 = base.transform.FindChild("Chomper_face_upper");
			if (transform2 != null)
			{
				faceUpper = transform2.gameObject;
				sprites.Add(faceUpper);
				Transform transform3 = transform2.FindChild("Chomper_face_upper1");
				if (transform3 != null)
				{
					faceUpper1 = transform3.gameObject;
					faceUpper1.SetActive(value: false);
				}
				Transform transform4 = transform2.FindChild("Chomper_face_upper2");
				if (transform4 != null)
				{
					faceUpper2 = transform4.gameObject;
					faceUpper2.SetActive(value: false);
				}
			}
			Transform transform5 = base.transform.FindChild("Chomper_body");
			if (transform5 != null)
			{
				body = transform5.gameObject;
				sprites.Add(body);
				Transform transform6 = transform5.FindChild("Chomper_body1");
				if (transform6 != null)
				{
					body1 = transform6.gameObject;
					body1.SetActive(value: false);
				}
				Transform transform7 = transform5.FindChild("Chomper_body2");
				if (transform7 != null)
				{
					body2 = transform7.gameObject;
					body2.SetActive(value: false);
				}
			}
		}
		catch (Exception ex2)
		{
			Console.WriteLine("[巨型樱桃战神] 缓存破损阶段精灵失败: " + ex2.Message);
		}
		TryAutoShovelAtRightmostTile();
	}

	public bool HandleTakeDamage(Plant plant, ref int theDamage)
	{
		if (isInvincible && plant.thePlantHealth <= 1)
		{
			plant.thePlantHealth = 1;
			return false;
		}
		if (!isInvincible && plant.thePlantHealth - theDamage <= 0 && invincibleCooldown <= 0f)
		{
			isInvincible = true;
			invincibleTimer = 10f;
			invincibleCooldown = 3f;
			plant.thePlantHealth = 1;
			return false;
		}
		if (!isInvincible)
		{
			_ = invincibleCooldown;
			return true;
		}
		return true;
	}

	public void HealFromCherryExplosion(Plant plant)
	{
		int num = 4000;
		plant.thePlantHealth = Mathf.Min(plant.thePlantHealth + num, 400000);
	}

	public void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || (int)((Plant)plant).thePlantType != 5187 || ((Component)(object)plant).gameObject == null)
		{
			return;
		}
		try
		{
			if (((Component)(object)plant).gameObject.tag == "Preview")
			{
				return;
			}
		}
		catch
		{
		}
		if ((int)GameAPP.theGameStatus != 0 || TryAutoShovelAtRightmostTile())
		{
			return;
		}
		try
		{
			if (!hasAppliedInGameSnap)
			{
				SnapCenterBetweenTwoTiles();
				hasAppliedInGameSnap = true;
			}
			else if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				int columnFromX = Mouse.Instance.GetColumnFromX(((Component)(object)plant).transform.position.x);
				int thePlantRow = ((Plant)plant).thePlantRow;
				if (columnFromX != lastSnappedCol || thePlantRow != lastSnappedRow)
				{
					SnapCenterBetweenTwoTiles();
				}
			}
			EnsureCrushImmunityTraits((Plant)(object)plant);
			if (((Plant)plant).thePlantMaxHealth != 40000)
			{
				((Plant)plant).thePlantMaxHealth = 40000;
			}
			if (((Plant)plant).thePlantHealth == 160000)
			{
				_ = ((Plant)plant).thePlantMaxHealth;
			}
			LimitTargetToFrontThreeTiles();
			float deltaTime = Time.deltaTime;
			if (isInvincible)
			{
				invincibleTimer -= deltaTime;
				if (invincibleTimer <= 0f)
				{
					isInvincible = false;
				}
				if (((Plant)plant).thePlantHealth < 1)
				{
					((Plant)plant).thePlantHealth = 1;
				}
			}
			if (invincibleCooldown > 0f)
			{
				invincibleCooldown -= deltaTime;
			}
			if (!isInvincible && ((Plant)plant).thePlantHealth <= 0)
			{
				((Plant)plant).Die((Plant.DieReason)0);
				return;
			}
			if (((Plant)plant).thePlantHealth == 160000)
			{
				_ = ((Plant)plant).thePlantMaxHealth;
			}
			_ = ((Plant)plant).theStatus;
			((Plant)plant).theStatus = (PlantStatus)0;
			if (((Plant)plant).attributeCountdown > 0f)
			{
				((Plant)plant).attributeCountdown = 0f;
			}
			if (((Plant)plant).thePlantHealth > 400000)
			{
				((Plant)plant).thePlantHealth = 400000;
			}
			if (((Plant)plant).thePlantHealth > 40000)
			{
				float a = (float)((Plant)plant).thePlantHealth - 400f * deltaTime;
				((Plant)plant).thePlantHealth = (int)Mathf.Max(a, 40000f);
			}
			if (((Plant)plant).attributeCountdown > 0f)
			{
				((Plant)plant).attributeCountdown = Mathf.Max(0f, ((Plant)plant).attributeCountdown - deltaTime);
			}
			specialAttackTimer += deltaTime;
			if (specialAttackTimer >= 40f)
			{
				specialAttackTimer = 0f;
				PerformSpecialAttack();
			}
			ReplaceSprite();
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] Update 错误: " + ex.Message);
		}
	}

	private void SnapCenterBetweenTwoTiles()
	{
		if ((UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		try
		{
			float x = transform.position.x;
			int columnFromX = Mouse.Instance.GetColumnFromX(x);
			float num = x;
			float num2 = x;
			float num3 = 0.1f;
			int num4 = 0;
			while (Mouse.Instance.GetColumnFromX(num2) == columnFromX && num4 < 64)
			{
				num2 += num3;
				num3 *= 1.5f;
				num4++;
			}
			if (Mouse.Instance.GetColumnFromX(num2) == columnFromX)
			{
				transform.position = new Vector3(x + 0.5f + 0.32f, transform.position.y, transform.position.z);
				return;
			}
			for (int i = 0; i < 24; i++)
			{
				float num5 = (num + num2) * 0.5f;
				if (Mouse.Instance.GetColumnFromX(num5) == columnFromX)
				{
					num = num5;
				}
				else
				{
					num2 = num5;
				}
			}
			float num6 = (num + num2) * 0.5f;
			transform.position = new Vector3(num6 + 0.32f, transform.position.y, transform.position.z);
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				lastSnappedCol = Mouse.Instance.GetColumnFromX(transform.position.x);
			}
			if ((UnityEngine.Object)(object)plant != null)
			{
				lastSnappedRow = ((Plant)plant).thePlantRow;
			}
		}
		catch
		{
			transform.position += new Vector3(0.82f, 0f, 0f);
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				lastSnappedCol = Mouse.Instance.GetColumnFromX(transform.position.x);
			}
			if ((UnityEngine.Object)(object)plant != null)
			{
				lastSnappedRow = ((Plant)plant).thePlantRow;
			}
		}
	}

	private bool TryAutoShovelAtRightmostTile()
	{
		if (hasAutoShoveled || (UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return hasAutoShoveled;
		}
		int num = Mathf.Max(Board.Instance.columnNum, 0);
		if (num <= 0)
		{
			return false;
		}
		int columnFromX = Mouse.Instance.GetColumnFromX(((Component)(object)plant).transform.position.x);
		int num2 = num - 1;
		if (columnFromX >= num2)
		{
			hasAutoShoveled = true;
			try
			{
				Console.WriteLine("[巨型樱桃战神] 禁止在最右侧一格种植，已自动铲除。");
				DropPlantCard((Plant)(object)plant);
				((Plant)plant).Die((Plant.DieReason)0);
			}
			catch (Exception ex)
			{
				Console.WriteLine("[巨型樱桃战神] 自动铲除失败: " + ex.Message);
			}
			return true;
		}
		return false;
	}

	private void LimitTargetToFrontThreeTiles()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		try
		{
			int columnFromX = Mouse.Instance.GetColumnFromX(((Component)(object)plant).transform.position.x);
			int thePlantRow = ((Plant)plant).thePlantRow;
			if ((UnityEngine.Object)(object)((Plant)plant).targetZombie != null)
			{
				int columnFromX2 = Mouse.Instance.GetColumnFromX(((Component)(object)((Plant)plant).targetZombie).transform.position.x);
				bool flag = ((Plant)plant).targetZombie.theZombieRow == thePlantRow;
				bool flag2 = ((Component)(object)((Plant)plant).targetZombie).transform.position.x > ((Component)(object)plant).transform.position.x;
				bool flag3 = columnFromX2 >= columnFromX + 1 && columnFromX2 <= columnFromX + 3;
				if (!flag || !flag2 || !flag3 || ((Plant)plant).targetZombie.beforeDying || ((Plant)plant).targetZombie.isMindControlled)
				{
					((Plant)plant).targetZombie = null;
				}
			}
			if (!((UnityEngine.Object)(object)((Plant)plant).targetZombie == null))
			{
				return;
			}
			Zombie val = null;
			float num = float.MaxValue;
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if (!((UnityEngine.Object)(object)allZombie == null) && ((Component)(object)allZombie).gameObject.activeInHierarchy && !allZombie.isMindControlled && !allZombie.beforeDying && allZombie.theZombieRow == thePlantRow && ((Component)(object)allZombie).transform.position.x > ((Component)(object)plant).transform.position.x)
				{
					int columnFromX3 = Mouse.Instance.GetColumnFromX(((Component)(object)allZombie).transform.position.x);
					if (columnFromX3 >= columnFromX + 1 && columnFromX3 <= columnFromX + 3 && ((Component)(object)allZombie).transform.position.x < num && ((Plant)plant).SearchUniqueZombie(allZombie))
					{
						val = allZombie;
						num = ((Component)(object)allZombie).transform.position.x;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				((Plant)plant).targetZombie = val;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 限定两格索敌失败: " + ex.Message);
		}
	}

	private void PerformSpecialAttack()
	{
		if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).axis == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((Entity)plant).axis.position;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f);
			if (il2CppReferenceArray == null)
			{
				return;
			}
			List<Zombie> list = new List<Zombie>();
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if (item != null && item.gameObject != null && item.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled && !component.beforeDying)
				{
					list.Add(component);
				}
			}
			foreach (Zombie item2 in list)
			{
				if ((UnityEngine.Object)(object)item2 != null && ((Component)(object)item2).transform != null)
				{
					BiteZombie(item2);
					SpawnCherryBomb(((Component)(object)item2).transform.position, item2.theZombieRow);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 特殊攻击异常: " + ex.Message);
		}
	}

	private void BiteZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			float num = CalculateZombieToughnessPercent(zombie);
			int num2 = (int)((float)zombie.theMaxHealth * num / 100f);
			int num3 = 5000 + num2;
			zombie.BodyTakeDamage(num3);
			int num4 = num2;
			((Plant)plant).thePlantHealth = Mathf.Min(((Plant)plant).thePlantHealth + num4, 400000);
			TrySwallowZombie(zombie);
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 啃咬异常: " + ex.Message);
		}
	}

	private float CalculateZombieToughnessPercent(Zombie zombie)
	{
		return 3f + 0.5f * (float)SwallowLevel;
	}

	private void TrySwallowZombie(Zombie zombie)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Chomper val = (Chomper)(object)plant;
		if (!((UnityEngine.Object)(object)val != null) || TypeMgr.IsBossZombie(zombie.theZombieType))
		{
			return;
		}
		float num = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
		if (num > 0f && num < 10000f)
		{
			try
			{
				val.Chomp(zombie);
				int num2 = 200000;
				((Plant)plant).thePlantHealth = Mathf.Min(((Plant)plant).thePlantHealth + num2, 400000);
				SwallowLevel++;
			}
			catch (Exception ex)
			{
				Console.WriteLine("[巨型樱桃战神] 吞噬僵尸失败: " + ex.Message);
			}
		}
	}

	private void SpawnCherryBomb(Vector3 position, int row)
	{
		try
		{
			GameObject gameObject = global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(1, position, row, true);
			if (!(gameObject != null))
			{
				return;
			}
			BombCherry component = gameObject.GetComponent<BombCherry>();
			if (component == null)
			{
				return;
			}
			component.bombRow = row;
			if (CherryExplodeDamageField != null)
			{
				try
				{
					CherryExplodeDamageField.SetValue(component, 1000);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 生成樱桃炸弹异常: " + ex.Message);
		}
	}

	public void ReplaceSprite()
	{
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).thePlantMaxHealth <= 0)
		{
			return;
		}
		try
		{
			float num = (float)((Plant)plant).thePlantHealth / (float)((Plant)plant).thePlantMaxHealth;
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
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] ReplaceSprite 失败: " + ex.Message);
		}
	}

	private void SetDamageStageActive(int stage)
	{
		try
		{
			if (faceUpper == null && body == null && faceUpper1 == null && body1 == null && faceUpper2 == null && body2 == null)
			{
				return;
			}
			bool flag = stage == 1;
			bool flag2 = stage == 2;
			bool flag3 = stage == 3;
			if (faceUpper != null)
			{
				faceUpper.SetActive(value: true);
				SpriteRenderer component = faceUpper.GetComponent<SpriteRenderer>();
				if (component != null)
				{
					component.enabled = flag;
				}
			}
			if (body != null)
			{
				body.SetActive(value: true);
				SpriteRenderer component2 = body.GetComponent<SpriteRenderer>();
				if (component2 != null)
				{
					component2.enabled = flag;
				}
			}
			if (faceUpper1 != null)
			{
				faceUpper1.SetActive(value: true);
				SpriteRenderer component3 = faceUpper1.GetComponent<SpriteRenderer>();
				if (component3 != null)
				{
					component3.enabled = flag2;
				}
			}
			if (body1 != null)
			{
				body1.SetActive(value: true);
				SpriteRenderer component4 = body1.GetComponent<SpriteRenderer>();
				if (component4 != null)
				{
					component4.enabled = flag2;
				}
			}
			if (faceUpper2 != null)
			{
				faceUpper2.SetActive(value: true);
				SpriteRenderer component5 = faceUpper2.GetComponent<SpriteRenderer>();
				if (component5 != null)
				{
					component5.enabled = flag3;
				}
			}
			if (body2 != null)
			{
				body2.SetActive(value: true);
				SpriteRenderer component6 = body2.GetComponent<SpriteRenderer>();
				if (component6 != null)
				{
					component6.enabled = flag3;
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] SetDamageStageActive 失败: " + ex.Message);
		}
	}

	internal static void EnsureCrushImmunityTraits(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5187 || plant.jigsawType == null)
		{
			return;
		}
		try
		{
			if (!plant.jigsawType.Contains((JigsawType)6))
			{
				plant.jigsawType.Add((JigsawType)6);
			}
			if (!plant.jigsawType.Contains((JigsawType)7))
			{
				plant.jigsawType.Add((JigsawType)7);
			}
		}
		catch
		{
		}
	}

	private void DropPlantCard(Plant plant)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)plant == null))
			{
				Lawnf.SetDroppedCard((Vector2)((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position), plant.thePlantType, 0);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型樱桃战神] 掉落卡片失败: " + ex.Message);
		}
	}

	static GiantCherryChomperComponent()
	{
		BombFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo cherryExplodeDamageField;
		if ((cherryExplodeDamageField = typeof(BombCherry).GetField("explodeDamage", BombFlags)) == null)
		{
			cherryExplodeDamageField = typeof(BombCherry).GetField("<explodeDamage>k__BackingField", BombFlags) ?? typeof(BombCherry).GetField("_explodeDamage", BombFlags);
		}
		CherryExplodeDamageField = cherryExplodeDamageField;
	}
}
