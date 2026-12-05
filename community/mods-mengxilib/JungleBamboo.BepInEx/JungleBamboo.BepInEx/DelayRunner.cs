using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace JungleBamboo.BepInEx;

public class DelayRunner : MonoBehaviour
{
	private static DelayRunner _instance;

	public static DelayRunner Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("JungleBamboo_DelayRunner");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<DelayRunner>();
			}
			return _instance;
		}
	}

	public void Delay(float seconds, Action action)
	{
		this.StartCoroutine(DelayCoroutineImpl(seconds, action));
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayCoroutineImpl(float seconds, Action action)
	{
		float elapsed = 0f;
		while (elapsed < seconds)
		{
			elapsed += Time.deltaTime;
			yield return null;
		}
		try
		{
			action?.Invoke();
		}
		catch
		{
		}
	}
}
