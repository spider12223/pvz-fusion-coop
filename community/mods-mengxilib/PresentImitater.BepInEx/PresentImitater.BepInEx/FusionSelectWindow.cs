using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using UnityEngine;

namespace PresentImitater.BepInEx;

internal static class FusionSelectWindow
{
	private static PumpinerChestMenu _menu;

	private static readonly List<TheCard> _cards = new List<TheCard>();

	private static Action<PlantType> _onPicked;

	private static Action _onCancel;

	private static bool _completed;

	public static bool IsOpen => (UnityEngine.Object)(object)_menu != null;

	public static bool TryOpen(List<PlantType> candidates, Action<PlantType> onPicked, Action onCancel)
	{
		try
		{
			if (candidates == null || candidates.Count == 0)
			{
				return false;
			}
			if (IsOpen)
			{
				return false;
			}
			if (GameAPP.UIManager == null)
			{
				return false;
			}
			Time.timeScale = 0f;
			GameAPP.theGameStatus = (GameStatus)1;
			_menu = ((Il2CppObjectBase)(object)GameAPP.UIManager.Push((UIType)83, false)).TryCast<PumpinerChestMenu>();
			if ((UnityEngine.Object)(object)_menu == null)
			{
				RestoreGameState();
				return false;
			}
			_onPicked = onPicked;
			_onCancel = onCancel;
			_completed = false;
			if (!BuildCards(candidates))
			{
				Close();
				return false;
			}
			PresentImitaterStar.LogInfo("[礼盒模仿者] 已弹出「选择要模仿的融合植物」窗口，候选 " + candidates.Count + " 项");
			return true;
		}
		catch (Exception ex)
		{
			PresentImitaterStar.LogWarning("[礼盒模仿者] 打开选择窗口失败: " + ex.Message);
			Close();
			return false;
		}
	}

	public static void Tick()
	{
		if ((UnityEngine.Object)(object)_menu == null || _completed)
		{
			return;
		}
		try
		{
			if (((Component)(object)_menu).gameObject == null || !((Component)(object)_menu).gameObject.activeInHierarchy || ((BaseMenu)_menu).poped)
			{
				Action onCancel = _onCancel;
				_completed = true;
				_onPicked = null;
				_onCancel = null;
				Cleanup();
				PresentImitaterStar.LogInfo("[礼盒模仿者] 选择窗口被关闭，按未选择处理");
				onCancel?.Invoke();
			}
		}
		catch
		{
		}
	}

	internal static void OnCardClicked(TheCard card)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)_menu == null) && !_completed && !((UnityEngine.Object)(object)card == null) && IsOurCard(card))
		{
			PlantType thePlantType;
			try
			{
				thePlantType = card.thePlantType;
			}
			catch
			{
				return;
			}
			Action<PlantType> onPicked = _onPicked;
			_completed = true;
			_onPicked = null;
			_onCancel = null;
			Cleanup();
			PresentImitaterStar.LogInfo("[礼盒模仿者] 已选择模仿植物: " + ((object)thePlantType/*cast due to constrained. prefix*/).ToString());
			onPicked?.Invoke(thePlantType);
		}
	}

	private static bool IsOurCard(TheCard card)
	{
		try
		{
			int instanceID = ((UnityEngine.Object)(object)card).GetInstanceID();
			foreach (TheCard card2 in _cards)
			{
				if ((UnityEngine.Object)(object)card2 != null && ((UnityEngine.Object)(object)card2).GetInstanceID() == instanceID)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool BuildCards(List<PlantType> candidates)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Transform transform = ((_menu.container != null) ? _menu.container : ((Component)(object)_menu).transform);
			if (transform == null || (UnityEngine.Object)(object)_menu.prefab == null)
			{
				return false;
			}
			foreach (PlantType candidate in candidates)
			{
				try
				{
					TheCard val = UnityEngine.Object.Instantiate<TheCard>(_menu.prefab, transform);
					if ((UnityEngine.Object)(object)val == null)
					{
						continue;
					}
					val.thePlantType = candidate;
					try
					{
						val.SetIcon(candidate);
					}
					catch
					{
					}
					try
					{
						val.SetBg();
					}
					catch
					{
					}
					try
					{
						PlantDataManager.PlantData plantData = PlantDataManager.GetPlantData(candidate);
						if (plantData != null && (UnityEngine.Object)(object)val.costText != null)
						{
							((TMP_Text)val.costText).text = plantData.cost.ToString();
						}
					}
					catch
					{
					}
					((Component)(object)val).gameObject.SetActive(value: true);
					_cards.Add(val);
				}
				catch (Exception ex)
				{
					PresentImitaterStar.LogWarning("[礼盒模仿者] 铺卡片失败: " + ex.Message);
				}
			}
			return _cards.Count > 0;
		}
		catch (Exception ex2)
		{
			PresentImitaterStar.LogWarning("[礼盒模仿者] 构建卡片墙失败: " + ex2.Message);
			return false;
		}
	}

	private static void Cleanup()
	{
		foreach (TheCard card in _cards)
		{
			try
			{
				if ((UnityEngine.Object)(object)card != null)
				{
					UnityEngine.Object.Destroy(((Component)(object)card).gameObject);
				}
			}
			catch
			{
			}
		}
		_cards.Clear();
		PumpinerChestMenu menu = _menu;
		_menu = null;
		try
		{
			if ((UnityEngine.Object)(object)menu != null && !((BaseMenu)menu).poped)
			{
				((BaseMenu)menu).PopMenu();
			}
		}
		catch (Exception ex)
		{
			PresentImitaterStar.LogWarning("[礼盒模仿者] 关闭选择窗口失败: " + ex.Message);
		}
		RestoreGameState();
	}

	private static void RestoreGameState()
	{
		try
		{
			float timeScale = 1f;
			try
			{
				if (GameAPP.config != null)
				{
					timeScale = GameAPP.config.gameSpeed;
				}
			}
			catch
			{
			}
			Time.timeScale = timeScale;
			GameAPP.theGameStatus = (GameStatus)0;
		}
		catch
		{
		}
	}

	private static void Close()
	{
		_completed = true;
		_onPicked = null;
		_onCancel = null;
		Cleanup();
	}
}
