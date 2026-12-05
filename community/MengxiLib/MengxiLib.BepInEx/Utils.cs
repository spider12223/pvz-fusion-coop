using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public static class Utils
{
	private static readonly HashSet<string> _loggedPaths = new HashSet<string>();

	public static LevelType CustomLevelType => (LevelType)66;

	public static bool InGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		GameStatus theGameStatus = GameAPP.theGameStatus;
		if ((int)theGameStatus <= 1)
		{
			return true;
		}
		return false;
	}

	public static bool IsCustomLevel(out CustomLevelData levelData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (GameAPP.theBoardType == CustomLevelType)
		{
			levelData = CustomCore.CustomLevels[GameAPP.theBoardLevel];
			return true;
		}
		levelData = default;
		return false;
	}

	public static bool IsGameRunning()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)GameAPP.theGameStatus == 0;
	}

	public static bool IsNotNull<T>(this T obj)
	{
		return obj != null;
	}

	public static int ToInt(this bool value)
	{
		return value ? 1 : 0;
	}

	public static GameObject? GetColorfulCardGameObject()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			return InGameUI.Instance.SeedBank.transform.parent.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/ColorCards/SampleGrid(Clone)").GetChild(0).gameObject;
		}
		if (Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			return IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid/ColorfulCards/Page1/CattailGirl").gameObject;
		}
		return null;
	}

	public static GameObject? GetNormalCardGameObject()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			return InGameUI.Instance.SeedBank.transform.parent.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/NormalCards/SampleGrid(Clone)").GetChild(0).gameObject;
		}
		if (Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			return IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid/Main/Page1/PeaShooter").gameObject;
		}
		return null;
	}

	private static void LogPathOnce(string key, string message)
	{
		if (!_loggedPaths.Add(key))
		{
			return;
		}
		try
		{
			CustomCore.CLogger.LogInfo(message);
		}
		catch (Exception)
		{
		}
	}

	public static Transform? GetColorfulCardParent()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			try
			{
				SeedLibrary instance = SeedLibrary.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					Transform transform = instance.LateCreateCardPage("ColorCards");
					if (transform != null)
					{
						LogPathOnce("colorful-paged", $"[选卡] 彩卡父级已走原版自动分页 SeedLibrary.LateCreateCardPage（当前页={transform.name}，该页已有卡数={transform.childCount}）。");
						return transform;
					}
				}
			}
			catch (Exception ex)
			{
				LogPathOnce("colorful-fallback", "[选卡] LateCreateCardPage 不可用（" + ex.GetType().Name + "），彩卡回退老的单页塞法 —— 植物多时仍会溢出 54 格。");
			}
			return InGameUI.Instance.SeedBank.transform.parent.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/ColorCards/SampleGrid(Clone)");
		}
		if ((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			return IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid/ColorfulCards/Page1");
		}
		return null;
	}

	public static Transform? GetNormalCardParent()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.boardTag.isTowerDefence)
		{
			return InGameUI.Instance.SeedBank.transform.parent.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/TowerCards/Page1");
		}
		if ((UnityEngine.Object)(object)Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			return InGameUI.Instance.SeedBank.transform.parent.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/NormalCards/SampleGrid(Clone)");
		}
		if ((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			return IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid/Pages/Page1");
		}
		return null;
	}

	public static bool IsCheat()
	{
		return GameAPP.developerMode;
	}

	public static bool EnableTravelPlant()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!Board.Instance.boardTag.enableAllTravelPlant && !Board.Instance.boardTag.isSuperRandom && !Board.Instance.boardTag.isUltimateSuperRandom && !IsCheat())
		{
			return Board.Instance.boardTag.isTravel;
		}
		return true;
	}
}
