using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace SuperSunFortress.BepInEx;

public class SuperSunFortressComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private Plant _cachedPlant;

	private SuperSunNut _superSunNut;

	private Mouse _cachedMouse;

	private const float MouseRefreshInterval = 2f;

	private float _mouseRefreshTimer;

	private int _lastAdjustedColumn = -1;

	private int _lastAdjustedRow = -1;

	private bool _hasAppliedInGameSnap;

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

	private SuperSunNut SuperSunNut
	{
		get
		{
			if ((UnityEngine.Object)(object)_superSunNut == null)
			{
				_superSunNut = gameObject.GetComponent<SuperSunNut>();
			}
			return _superSunNut;
		}
	}

	private Mouse GetMouseCached()
	{
		_mouseRefreshTimer -= Time.deltaTime;
		if (((UnityEngine.Object)(object)_cachedMouse == null || !(UnityEngine.Object)(object)_cachedMouse) && _mouseRefreshTimer <= 0f)
		{
			_cachedMouse = UnityEngine.Object.FindObjectOfType<Mouse>();
			_mouseRefreshTimer = 2f;
		}
		return _cachedMouse;
	}

	private void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				if ((int)plant.thePlantType != 5090)
				{
					plant.thePlantType = (PlantType)5090;
				}
				if (plant.thePlantMaxHealth < 32000)
				{
					plant.thePlantMaxHealth = 32000;
				}
				if (plant.thePlantHealth < 32000)
				{
					plant.thePlantHealth = 32000;
				}
				transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] 初始化失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void OnClick()
	{
		try
		{
			SuperSunNut superSunNut = SuperSunNut;
			if ((UnityEngine.Object)(object)superSunNut != null)
			{
				superSunNut.SummonAndRecover();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] OnClick 处理失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void OnMouseDown()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		try
		{
			Mouse mouseCached = GetMouseCached();
			if ((UnityEngine.Object)(object)mouseCached != null && ((UnityEngine.Object)(object)mouseCached.theCardOnMouse != null || mouseCached.theItemOnMouse != null || (int)mouseCached.thePlantTypeOnMouse >= 0 || (UnityEngine.Object)(object)mouseCached.thePlantOnGlove != null || (UnityEngine.Object)(object)mouseCached.theGardenPlantOnGlove != null || (UnityEngine.Object)(object)mouseCached.cannonPlant != null))
			{
				return;
			}
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed && (int)plant.thePlantType == 5090)
			{
				SuperSunNut superSunNut = SuperSunNut;
				if ((UnityEngine.Object)(object)superSunNut != null)
				{
					superSunNut.SummonAndRecover();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] OnMouseDown 处理失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void Update()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed && !((UnityEngine.Object)(object)((Entity)plant).board == null))
			{
				_ = GameAPP.theGameStatus;
			}
		}
		catch
		{
		}
	}

	private void AdjustPosition()
	{
		try
		{
			Plant plant = Plant;
			if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
			{
				return;
			}
			Mouse mouseCached = GetMouseCached();
			if (!((UnityEngine.Object)(object)mouseCached == null))
			{
				float boxXFromColumn = mouseCached.GetBoxXFromColumn(plant.thePlantColumn);
				float boxXFromColumn2 = mouseCached.GetBoxXFromColumn(plant.thePlantColumn + 1);
				float num = (boxXFromColumn + boxXFromColumn2) / 2f;
				float num2 = (boxXFromColumn2 - boxXFromColumn) * 0.03f;
				float x = num + num2;
				int rowNum = ((Entity)plant).board.rowNum;
				float boxYFromRow = Lawnf.GetBoxYFromRow(plant.thePlantRow, rowNum);
				float num3 = 1.2f;
				if (plant.thePlantRow + 1 < rowNum)
				{
					num3 = Mathf.Abs(Lawnf.GetBoxYFromRow(plant.thePlantRow + 1, rowNum) - boxYFromRow);
				}
				float y = ((plant.thePlantRow > 0) ? Lawnf.GetBoxYFromRow(plant.thePlantRow - 1, rowNum) : (boxYFromRow + num3));
				((Component)(object)plant).transform.position = new Vector3(x, y, ((Component)(object)plant).transform.position.z);
				_lastAdjustedColumn = plant.thePlantColumn;
				_lastAdjustedRow = plant.thePlantRow;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] 位置调整失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}
}
