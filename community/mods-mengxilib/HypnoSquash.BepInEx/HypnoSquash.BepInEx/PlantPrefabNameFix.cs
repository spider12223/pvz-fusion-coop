using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace HypnoSquash.BepInEx;

internal static class PlantPrefabNameFix
{
	internal static void RenameConflictingGameObjectNamesInBundle(AssetBundle ab, string conflictName, string newName)
	{
		if (ab == null || string.IsNullOrEmpty(conflictName) || string.IsNullOrEmpty(newName))
		{
			return;
		}
		try
		{
			Il2CppReferenceArray<UnityEngine.Object> il2CppReferenceArray = ab.LoadAllAssets();
			if (il2CppReferenceArray == null)
			{
				return;
			}
			foreach (UnityEngine.Object item in il2CppReferenceArray)
			{
				if (!(item is GameObject gameObject))
				{
					continue;
				}
				RenameIfMatch(gameObject, conflictName, newName);
				try
				{
					Il2CppArrayBase<Transform> componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
					if (componentsInChildren == null)
					{
						continue;
					}
					foreach (Transform item2 in componentsInChildren)
					{
						if (!(item2 == null))
						{
							RenameIfMatch(item2.gameObject, conflictName, newName);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	internal static void DedupeGameObjectNameGlobal(string targetName, string suffixPrefix)
	{
		if (string.IsNullOrEmpty(targetName))
		{
			return;
		}
		Il2CppArrayBase<GameObject> il2CppArrayBase = Resources.FindObjectsOfTypeAll<GameObject>();
		if (il2CppArrayBase == null || il2CppArrayBase.Length == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < il2CppArrayBase.Length; i++)
		{
			GameObject gameObject = il2CppArrayBase[i];
			if (!(gameObject == null) && string.Equals(gameObject.name, targetName, StringComparison.Ordinal))
			{
				if (num == 0)
				{
					num++;
					continue;
				}
				gameObject.name = $"{suffixPrefix}{num}";
				num++;
			}
		}
	}

	private static void RenameIfMatch(GameObject go, string conflictName, string newName)
	{
		if (!(go == null) && string.Equals(go.name, conflictName, StringComparison.Ordinal))
		{
			go.name = newName;
		}
	}
}
