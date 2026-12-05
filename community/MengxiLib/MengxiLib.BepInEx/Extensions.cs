using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

namespace MengxiLib.MelonLoader;

public static class Extensions
{
	public static void SetLayer(this Transform transform, string layerName)
	{
		if (!(transform == null))
		{
			if (transform.TryGetComponent<SortingGroup>(out var component))
			{
				component.sortingLayerName = layerName;
			}
			if (transform.TryGetComponent<SpriteRenderer>(out var component2))
			{
				component2.sortingLayerName = layerName;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).SetLayer(layerName);
			}
		}
	}

	public static T? GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		if (gameObject != null && gameObject.TryGetComponent<T>(out var component) && component != null)
		{
			return component;
		}
		if (gameObject != null)
		{
			return gameObject.AddComponent<T>();
		}
		return null;
	}

	public static T? GetOrAddComponent<T>(this Transform gameObject) where T : Component
	{
		if (gameObject != null && gameObject.TryGetComponent<T>(out var component) && component != null)
		{
			return component;
		}
		if (gameObject != null)
		{
			return gameObject.AddComponent<T>();
		}
		return null;
	}

	public static T? GetOrAddComponent<T>(this Component gameObject) where T : Component
	{
		if (gameObject != null && gameObject.TryGetComponent<T>(out var component) && component != null)
		{
			return component;
		}
		if (gameObject != null)
		{
			return gameObject.AddComponent<T>();
		}
		return null;
	}

	public static Coroutine StartCoroutine(this MonoBehaviour self, IEnumerator routine)
	{
		return MonoBehaviourExtensions.StartCoroutine(self, routine);
	}

	public static bool TryGetAsset<T>(this AssetBundle ab, string name, out T obj) where T : UnityEngine.Object
	{
		if ((object)ab != null)
		{
			foreach (UnityEngine.Object allAsset in ab.LoadAllAssetsAsync().allAssets)
			{
				if (allAsset.TryCast<T>()?.name == name)
				{
					obj = allAsset.Cast<T>();
					return true;
				}
			}
		}
		obj = null;
		return false;
	}

	public static T GetAsset<T>(this AssetBundle ab, string name) where T : UnityEngine.Object
	{
		foreach (UnityEngine.Object allAsset in ab.LoadAllAssetsAsync().allAssets)
		{
			if (allAsset.TryCast<T>()?.name == name)
			{
				return allAsset.Cast<T>();
			}
		}
		throw new ArgumentException("Could not find " + name + " from " + ab.name);
	}

	public static Sprite ToSprite(this Texture2D texture2D)
	{
		return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));
	}

	public static List<string> GetAssetBundleAssetNames(this AssetBundle assetBundle)
	{
		if (assetBundle == null)
		{
			CustomCore.Instance.Value.Log.LogError("Failed to get AssetBundle!");
			return new List<string>();
		}
		List<string> list = new List<string>();
		foreach (UnityEngine.Object item in assetBundle.LoadAllAssets())
		{
			list.Add(item.name);
		}
		return list;
	}

	public static void AddLayer(this Transform transform, int level)
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).IsObjExist() && transform.GetChild(i).GetComponent<SpriteRenderer>() != null)
			{
				transform.GetChild(i).GetComponent<SpriteRenderer>().sortingOrder += level;
				transform.GetChild(i).AddLayer(level);
			}
		}
	}

	public static Bounds GetCombinedSpriteBounds(GameObject root)
	{
		Bounds result = new Bounds(root.transform.position, Vector3.zero);
		bool flag = false;
		foreach (SpriteRenderer componentsInChild in root.GetComponentsInChildren<SpriteRenderer>())
		{
			if (componentsInChild.IsObjExist())
			{
				if (!flag)
				{
					result = componentsInChild.bounds;
					flag = true;
				}
				else
				{
					result.Encapsulate(componentsInChild.bounds);
				}
			}
		}
		if (!flag)
		{
			result.center = root.transform.position;
			result.size = Vector3.zero;
		}
		return result;
	}

	public static Vector3 GetCenterWorldBound(this GameObject root)
	{
		return GetCombinedSpriteBounds(root).center;
	}

	public static Vector3 GetCenterLocalBound(this GameObject root)
	{
		Vector3 centerWorldBound = root.GetCenterWorldBound();
		return root.transform.InverseTransformPoint(centerWorldBound);
	}

	public static Vector3 GetCenterWorldSprite(this GameObject root)
	{
		SpriteRenderer[] array = root.GetComponentsInChildren<SpriteRenderer>();
		if (array.Length == 0)
		{
			return root.transform.position;
		}
		Vector3 zero = Vector3.zero;
		int num = 0;
		SpriteRenderer[] array2 = array;
		foreach (SpriteRenderer spriteRenderer in array2)
		{
			if (spriteRenderer == null)
			{
				continue;
			}
			Sprite sprite = spriteRenderer.sprite;
			if (sprite == null)
			{
				continue;
			}
			Il2CppStructArray<Vector2> vertices = sprite.vertices;
			if (vertices.Length == 0)
			{
				continue;
			}
			foreach (Vector2 item in vertices)
			{
				Vector3 vector = spriteRenderer.transform.TransformPoint(item);
				zero += vector;
				num++;
			}
		}
		if (num == 0)
		{
			return root.transform.position;
		}
		return zero / num;
	}

	public static Vector3 GetCenterLocalSprite(this GameObject root)
	{
		Vector3 centerWorldSprite = root.GetCenterWorldSprite();
		return root.transform.InverseTransformPoint(centerWorldSprite);
	}
}
