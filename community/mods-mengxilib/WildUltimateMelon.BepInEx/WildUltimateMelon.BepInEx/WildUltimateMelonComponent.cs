using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace WildUltimateMelon.BepInEx;

public class WildUltimateMelonComponent : MonoBehaviour
{
	private const int RAPID_FIRE_CHANCE = 60;

	private const int SCATTER_CHANCE = 60;

	private const int TRAIT_ID_SCATTER = 12;

	private const float GARLIC_VALUE_DAMAGE_MULTIPLIER = 1f;

	private const int GARLIC_VALUE_AMOUNT = 3;

	private const float EXTRA_CENTER_OFFSET_X = 0.09f;

	private const int PLANT_ID = 1666;

	private bool hasAppliedOffset;

	private bool hasAppliedInGameSnap;

	private int lastSnappedCol = -999;

	private int lastSnappedRow = -999;

	private bool hasAutoShoveled;

	public UltimateMelon plant => gameObject.GetComponent<UltimateMelon>();

	public WildUltimateMelonComponent()
		: base(ClassInjector.DerivedConstructorPointer<WildUltimateMelonComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public WildUltimateMelonComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			((Plant)plant).attributeCount = 60;
			try
			{
				if (((Plant)plant).jigsawType != null && !((Plant)plant).jigsawType.Contains((JigsawType)6))
				{
					((Plant)plant).jigsawType.Add((JigsawType)6);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("[巨型究极投手] 添加替伤标记错误: " + ex.Message);
			}
		}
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
	}

	private void Start()
	{
		TryAutoShovelAtRightmostTile();
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).thePlantType == 1666)
		{
			_ = GameAPP.theGameStatus;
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
				if ((UnityEngine.Object)(object)Mouse.Instance != null)
				{
					lastSnappedCol = Mouse.Instance.GetColumnFromX(transform.position.x);
				}
				if ((UnityEngine.Object)(object)plant != null)
				{
					lastSnappedRow = ((Plant)plant).thePlantRow;
				}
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
			if ((UnityEngine.Object)(object)plant != null)
			{
				lastSnappedRow = ((Plant)plant).thePlantRow;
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
				if ((UnityEngine.Object)(object)plant != null)
				{
					lastSnappedRow = ((Plant)plant).thePlantRow;
				}
			}
			catch
			{
				Console.WriteLine("[巨型究极投手] 位置调整异常降级失败: " + ex.Message);
			}
		}
	}

	private bool TryAutoShovelAtRightmostTile()
	{
		if (hasAutoShoveled)
		{
			return true;
		}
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
				Console.WriteLine("[巨型究极投手] 禁止在最右侧一格种植，已自动铲除。");
				DropPlantCard((Plant)(object)plant);
				((Plant)plant).Die((Plant.DieReason)0);
			}
			catch (Exception ex)
			{
				Console.WriteLine("[巨型究极投手] 自动铲除失败：" + ex.Message);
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
			Console.WriteLine("[巨型究极投手] 掉落卡片失败：" + ex.Message);
		}
	}
}
