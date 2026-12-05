using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

internal static class FertilizeDropUtil
{
	private static GameObject _prefab;

	private static bool _loggedMissing;

	private static GameObject ResolvePrefab()
	{
		if (_prefab != null)
		{
			return _prefab;
		}
		string[] array = new string[9] { "Items/Fertilize/Ferilize", "items/fertilize/ferilize", "Items/Fertilize/Fertilize", "items/fertilize/fertilize", "Items/Fertilize/FertilizePrefab", "items/fertilize/fertilizeprefab", "Fertilize", "Items/Fertilize", "items/fertilize" };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = Resources.Load<GameObject>(array[i]);
			if (gameObject != null)
			{
				_prefab = gameObject;
				return _prefab;
			}
		}
		if (!_loggedMissing)
		{
			_loggedMissing = true;
			Debug.LogWarning("[FertilizeTallNut] 未找到肥料预制体 Resources 路径，已尝试 Items/Fertilize/Ferilize 等候选路径。");
		}
		return null;
	}

	internal static void TrySpawnAt(Vector2 worldPosition)
	{
		try
		{
			GameObject gameObject = ResolvePrefab();
			if (!(gameObject == null))
			{
				Transform parent = (((UnityEngine.Object)(object)Board.Instance != null) ? ((Component)(object)Board.Instance).transform : null);
				Vector3 position = new Vector3(worldPosition.x, worldPosition.y, 0f);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity, parent);
				if (gameObject2 != null)
				{
					gameObject2.SetActive(value: true);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[FertilizeTallNut] 生成肥料失败: " + ex.Message);
		}
	}
}
