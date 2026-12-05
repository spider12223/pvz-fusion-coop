using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HatsuneAndShiori.BepInEx;

public class HatsuneAndShiori : MonoBehaviour
{
	public static int PlantID = 2010;

	public static List<GameObject> MeteoriteList = new List<GameObject>();

	public MelonCannon Plant => gameObject.GetComponent<MelonCannon>();

	private void Awake()
	{
		try
		{
			((Plant)Plant).shoot = ((Component)(object)Plant).gameObject.transform.FindChild("Shoot");
			Debug.Log("HatsuneAndShiori: 组件初始化完成");
		}
		catch (Exception ex)
		{
			Debug.LogError("HatsuneAndShiori: 组件初始化失败: " + ex.Message);
		}
	}

	public void MyAnimShoot(int i)
	{
		try
		{
			if (i < 0 || i >= MeteoriteList.Count)
			{
				Debug.LogWarning($"HatsuneAndShiori: 无效的流星类型索引: {i}");
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(MeteoriteList[i], ((Component)(object)Board.Instance).gameObject.transform);
			if (gameObject != null)
			{
				gameObject.name = "初音和栞的大流星";
				gameObject.AddComponent<BigStar>();
				BigStar component = gameObject.GetComponent<BigStar>();
				component.speedX *= 0.7f + ((Plant)Plant).cannonTarget.x / 10f + (UnityEngine.Random.value * 2f - 1f) * 0.1f;
				component.type = (BigStar.BigStarType)i;
				gameObject.transform.localScale *= 2f;
				Debug.Log($"HatsuneAndShiori: 发射流星类型 {i}");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("HatsuneAndShiori: 发射流星失败: " + ex.Message);
		}
	}
}
