using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

public class FertilizeTallNutComponent : MonoBehaviour
{
	private WallNut _plant;

	public FertilizeTallNutComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<WallNut>();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).isShort = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[FertilizeTallNut] 组件初始化: " + ex.Message);
		}
	}
}
