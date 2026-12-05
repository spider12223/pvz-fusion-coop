using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MikamiTeru.BepInEx;

public class MikamiTeruComponent : MonoBehaviour
{
	private GoldSunflower _plant;

	private GameObject _targetFireInstance;

	private bool _isSelectingTarget;

	public GoldSunflower Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<GoldSunflower>();
			}
			return _plant;
		}
	}

	public MikamiTeruComponent()
		: base(ClassInjector.DerivedConstructorPointer<MikamiTeruComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MikamiTeruComponent(nint ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		try
		{
			_plant = gameObject.GetComponent<GoldSunflower>();
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.AddComponent<GoldSunflower>();
			}
			if (gameObject.GetComponent<Collider2D>() == null)
			{
				BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
				boxCollider2D.isTrigger = false;
				boxCollider2D.offset = Vector2.zero;
				boxCollider2D.size = new Vector2(0.55f, 1.2f);
			}
			int num = LayerMask.NameToLayer("Plant");
			if (num < 0)
			{
				num = LayerMask.NameToLayer("Default");
			}
			if (num >= 0)
			{
				gameObject.layer = num;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] 初始化植物碰撞体失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public bool OnClick(Mouse mouse)
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return false;
		}
		if (Core.DeathnoteTargetFirePrefab == null)
		{
			return false;
		}
		try
		{
			mouse.cannonPlant = (Plant)(object)Plant;
			if (Camera.main == null)
			{
				return false;
			}
			Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			position.z = 0f;
			GameObject gameObject = UnityEngine.Object.Instantiate(Core.DeathnoteTargetFirePrefab, position, Quaternion.identity, ((Component)(object)mouse).transform);
			gameObject.SetActive(value: true);
			gameObject.transform.localScale = new Vector3(0.105f, 0.105f, 1f);
			mouse.theItemOnMouse = gameObject;
			mouse.theItemOnMouse.name = "MikamiTeruTargetFire";
			_targetFireInstance = gameObject;
			_isSelectingTarget = true;
			return true;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] 创建死亡笔记准星失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return false;
		}
	}

	public void ReleaseClick(Mouse mouse)
	{
		if (!_isSelectingTarget || (UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			if (Camera.main == null)
			{
				return;
			}
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector.z = 0f;
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return;
			}
			int columnFromX = Mouse.Instance.GetColumnFromX(vector.x);
			int rowFromY = Mouse.Instance.GetRowFromY(vector.x, vector.y);
			if (columnFromX < 0 || rowFromY < 0 || columnFromX >= instance.columnNum || rowFromY >= instance.rowNum)
			{
				CleanupTarget(mouse);
				return;
			}
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(columnFromX);
			float boxYFromRow = Mouse.Instance.GetBoxYFromRow(rowFromY);
			Vector2 point = new Vector3(boxXFromColumn, boxYFromRow);
			try
			{
				foreach (Collider2D item in Physics2D.OverlapCircleAll(point, 0.35f, LayerMask.GetMask("Zombie")))
				{
					if (item == null)
					{
						continue;
					}
					Zombie component = item.GetComponent<Zombie>();
					if (!((UnityEngine.Object)(object)component != null) || component.beforeDying || component.isMindControlled || component.theHealth <= 0)
					{
						continue;
					}
					try
					{
						component.Die(0);
					}
					catch (Exception ex)
					{
						ManualLogSource logger = Core.Logger;
						if (logger != null)
						{
							bool isEnabled = true;
							BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] 秒杀僵尸失败: ");
								bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
							}
							logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ManualLogSource logger2 = Core.Logger;
				if (logger2 != null)
				{
					bool isEnabled2 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[MikamiTeru] 查找格子僵尸失败: ");
						bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
					}
					logger2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
				}
			}
			try
			{
				foreach (Plant allPlant in GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant == null || allPlant.isCrashed || allPlant.thePlantHealth <= 0)
					{
						continue;
					}
					int thePlantHealth = allPlant.thePlantHealth;
					if (thePlantHealth > 1)
					{
						int num = thePlantHealth / 2;
						if (num > 0)
						{
							allPlant.thePlantHealth = Mathf.Max(1, thePlantHealth - num);
							allPlant.UpdateText();
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ManualLogSource logger3 = Core.Logger;
				if (logger3 != null)
				{
					bool isEnabled3 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[MikamiTeru] 扣除全场植物生命失败: ");
						bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
					}
					logger3.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
				}
			}
		}
		finally
		{
			CleanupTarget(mouse);
		}
	}

	private static System.Collections.Generic.List<Plant> GetAllPlants()
	{
		System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return list;
			}
			Transform transform = ((Component)(object)instance).transform.Find("PlantParent");
			if (transform != null)
			{
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child != null)
					{
						Plant component = child.GetComponent<Plant>();
						if ((UnityEngine.Object)(object)component != null)
						{
							list.Add(component);
						}
					}
				}
			}
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					foreach (Plant item in allPlants)
					{
						if ((UnityEngine.Object)(object)item != null && !list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
		return list;
	}

	private void CleanupTarget(Mouse mouse)
	{
		_isSelectingTarget = false;
		if (_targetFireInstance != null)
		{
			try
			{
				UnityEngine.Object.Destroy(_targetFireInstance);
			}
			catch
			{
			}
			_targetFireInstance = null;
		}
		if (!((UnityEngine.Object)(object)mouse != null))
		{
			return;
		}
		if ((UnityEngine.Object)(object)mouse.cannonPlant != null && (UnityEngine.Object)(object)mouse.cannonPlant == (UnityEngine.Object)(object)Plant)
		{
			mouse.cannonPlant = null;
		}
		if (mouse.theItemOnMouse != null && mouse.theItemOnMouse.name == "MikamiTeruTargetFire")
		{
			try
			{
				UnityEngine.Object.Destroy(mouse.theItemOnMouse);
			}
			catch
			{
			}
			mouse.theItemOnMouse = null;
		}
	}
}
