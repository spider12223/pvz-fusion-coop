using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

public class ObsidianFortressComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private const float HealInterval = 15f;

	private const int HealAmount = 2560;

	private float _healTimer;

	private Plant _cachedPlant;

	private bool _initialized;

	private Transform tnf1Transform;

	private Transform tnf2Transform;

	private Transform tnf3Transform;

	private int currentDamageStage = -1;

	private int lastHealth = -1;

	private const float EXTRA_CENTER_OFFSET_X = 0.09f;

	private const int AttackDamage = 5000;

	private float _attackTimer;

	private const float AttackInterval = 1f;

	private bool hasAppliedOffset;

	private bool hasAppliedInGameSnap;

	private int lastSnappedCol = -1;

	private int lastSnappedRow = -1;

	private bool hasAutoShoveled;

	private Plant Plant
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

	private void Awake()
	{
		if (gameObject == null || hasAppliedOffset)
		{
			return;
		}
		try
		{
			SnapCenterBetweenTwoTiles();
			hasAppliedOffset = true;
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 位置调整失败：" + ex.Message);
		}
	}

	private void Start()
	{
		TryInitialize();
		TryAutoShovelAtRightmostTile();
	}

	private void AwakeInternal()
	{
		Plant plant = Plant;
		if ((UnityEngine.Object)(object)plant != null)
		{
			lastHealth = plant.thePlantHealth;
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
			Debug.LogError("[黑曜石堡垒] 查找破损阶段子物体失败：" + ex.Message);
		}
		if ((UnityEngine.Object)(object)plant != null)
		{
			UpdateDamageStageDisplay();
		}
	}

	private void Update()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!(gameObject == null))
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && plant.thePlantHealth > 0)
			{
				_ = GameAPP.theGameStatus;
			}
		}
	}

	private void TryInitialize()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (_initialized || gameObject == null)
		{
			return;
		}
		try
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				if ((int)plant.thePlantType != 2029)
				{
					plant.thePlantType = (PlantType)2029;
				}
				if (plant.thePlantMaxHealth < 256000)
				{
					plant.thePlantMaxHealth = 256000;
				}
				if (plant.thePlantHealth < 256000)
				{
					plant.thePlantHealth = 256000;
				}
				EnsureAntiCrashFlags(plant);
				AwakeInternal();
				_initialized = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 初始化失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private static void EnsureAntiCrashFlags(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.jigsawType == null)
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
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] EnsureAntiCrashFlags错误：" + ex.Message);
		}
	}

	private void HealPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (plant.thePlantHealth < plant.thePlantMaxHealth)
			{
				plant.Recover(2560f, (DamageType)0, true, false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 回血失败：" + ex.Message);
		}
	}

	private void UpdateDamageStageDisplay()
	{
		try
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && plant.thePlantMaxHealth > 0)
			{
				float num = (float)plant.thePlantHealth / (float)plant.thePlantMaxHealth;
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
			Debug.LogError("[黑曜石堡垒] 刷新破损阶段显示时发生错误：" + ex.Message);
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
			Debug.LogError("[黑曜石堡垒] 切换破损阶段时发生错误：" + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private Zombie[] GetAllZombiesOnBoard()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return Array.Empty<Zombie>();
		}
		try
		{
			return ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
		}
		catch
		{
			return Array.Empty<Zombie>();
		}
	}

	private void AttackZombiesInRange(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Mouse.Instance == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			float x = ((Component)(object)plant).transform.position.x;
			int thePlantRow = plant.thePlantRow;
			float num = x + 2f + 0.25f;
			float num2 = x - 1f + 0.5f;
			float num3 = 0.25f;
			Zombie[] allZombiesOnBoard = GetAllZombiesOnBoard();
			if (allZombiesOnBoard == null || allZombiesOnBoard.Length == 0)
			{
				return;
			}
			Zombie[] array = allZombiesOnBoard;
			foreach (Zombie val in array)
			{
				if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying && !val.isMindControlled && ((Component)(object)val).gameObject.activeInHierarchy && val.theZombieRow == thePlantRow)
				{
					float x2 = ((Component)(object)val).transform.position.x;
					bool flag = false;
					float num4 = Mathf.Abs(x2 - num);
					if (x2 > x && num4 <= num3)
					{
						flag = true;
					}
					float num5 = Mathf.Abs(x2 - num2);
					if (x2 < x && num5 <= num3)
					{
						flag = true;
					}
					if (flag)
					{
						val.BodyTakeDamage(5000);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 攻击僵尸时发生错误：" + ex.Message);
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
				transform.position = new Vector3(x + 0.5f + 0.09f, transform.position.y, transform.position.z);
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
			transform.position = new Vector3(num6 + 0.09f, transform.position.y, transform.position.z);
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				lastSnappedCol = Mouse.Instance.GetColumnFromX(transform.position.x);
			}
			Plant plant = Plant;
			if ((UnityEngine.Object)(object)plant != null)
			{
				lastSnappedRow = plant.thePlantRow;
			}
		}
		catch (Exception ex)
		{
			try
			{
				transform.position += new Vector3(0.59000003f, 0f, 0f);
				if ((UnityEngine.Object)(object)Mouse.Instance != null)
				{
					lastSnappedCol = Mouse.Instance.GetColumnFromX(transform.position.x);
				}
				Plant plant2 = Plant;
				if ((UnityEngine.Object)(object)plant2 != null)
				{
					lastSnappedRow = plant2.thePlantRow;
				}
			}
			catch
			{
				Debug.LogError("[黑曜石堡垒] 位置调整异常降级失败：" + ex.Message);
			}
		}
	}

	private bool TryAutoShovelAtRightmostTile()
	{
		if (hasAutoShoveled)
		{
			return true;
		}
		Plant plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return false;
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
				Debug.LogWarning("[黑曜石堡垒] 禁止在最右侧一格种植，已自动铲除。");
				DropPlantCard(plant);
				plant.Die((Plant.DieReason)0);
			}
			catch (Exception ex)
			{
				Debug.LogError("[黑曜石堡垒] 自动铲除失败：" + ex.Message);
			}
			return true;
		}
		return false;
	}

	private void DropPlantCard(Plant plant)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)plant == null))
			{
				Lawnf.SetDroppedCard((Vector2)((((Component)(object)plant).transform != null) ? ((Component)(object)plant).transform.position : Vector3.zero), plant.thePlantType, 0);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 掉落卡片失败：" + ex.Message);
		}
	}
}
