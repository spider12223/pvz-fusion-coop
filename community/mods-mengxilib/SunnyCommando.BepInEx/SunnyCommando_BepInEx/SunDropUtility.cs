using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace SunnyCommando_BepInEx;

internal static class SunDropUtility
{
	public static void DropSmallSun(Vector3 position, int row)
	{
		position.z = 0f;
		try
		{
			if ((UnityEngine.Object)(object)CreateItem.Instance != null)
			{
				CreateItem.Instance.SetCoin(0, 0, 1, 0, position, false);
				return;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("SunnyCommando_BepInEx: 生成阳光掉落失败，改为直接加阳光: " + ex.Message);
		}
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.GetSun(5f, true);
			}
		}
		catch
		{
		}
	}
}
