using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace LifeFlower.BepInEx;

public class LifeFlowerComponent : MonoBehaviour
{
	private GoldSunflower _plant;

	private float _timer;

	private const float ProduceInterval = 30f;

	private GoldSunflower Plant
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

	public LifeFlowerComponent()
		: base(ClassInjector.DerivedConstructorPointer<LifeFlowerComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LifeFlowerComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnEnable()
	{
		_timer = 0f;
	}

	private void Update()
	{
		GoldSunflower plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0 || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		_timer += Time.deltaTime;
		if (_timer < 30f)
		{
			return;
		}
		_timer = 0f;
		try
		{
			Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.transform.position : transform.position);
			Lawnf.SetDroppedCard(new Vector2(vector.x, vector.y), (PlantType)5115, 0);
		}
		catch (Exception ex)
		{
			BasePlugin instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[LifeFlower] 生成生命果卡片失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
