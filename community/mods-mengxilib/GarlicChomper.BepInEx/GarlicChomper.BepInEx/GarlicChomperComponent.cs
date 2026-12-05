using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GarlicChomper.BepInEx;

public class GarlicChomperComponent : MonoBehaviour
{
	private bool isReplacing;

	private bool hasTriggeredReplacement;

	public Chomper plant => gameObject.GetComponent<Chomper>();

	public GarlicChomperComponent()
		: base(ClassInjector.DerivedConstructorPointer<GarlicChomperComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GarlicChomperComponent(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		Console.WriteLine("[大蒜大嘴花] GarlicChomperComponent.Awake 被调用");
		Invoke("DelayedInit", 0.1f);
	}

	private void DelayedInit()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant != null))
		{
			return;
		}
		try
		{
			isReplacing = false;
			hasTriggeredReplacement = false;
			plant.swallowMaxCountDown = 30f;
			((Plant)plant).thePlantType = (PlantType)2028;
			if (((Plant)plant).shoot == null && ((Component)(object)plant).transform.Find("Shoot") == null)
			{
				GameObject gameObject = new GameObject("Shoot");
				gameObject.transform.SetParent(((Component)(object)plant).transform);
				gameObject.transform.localPosition = Vector3.zero;
				((Plant)plant).shoot = gameObject.transform;
			}
			Console.WriteLine($"[大蒜大嘴花] 组件初始化完成，植物类型: {((Plant)plant).thePlantType}");
			Console.WriteLine($"[大蒜大嘴花] 状态重置 - isReplacing: {isReplacing}, hasTriggered: {hasTriggeredReplacement}");
		}
		catch (Exception ex)
		{
			Console.WriteLine("[大蒜大嘴花] 初始化失败: " + ex.Message);
		}
	}

	public void Update()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant != null) || (int)((Plant)plant).thePlantType != 2028)
		{
			return;
		}
		if (Time.frameCount % 60 == 0)
		{
			Console.WriteLine($"[大蒜大嘴花] Update调试 - attributeCountdown: {((Plant)plant).attributeCountdown:F1}, swallowMaxCountDown: {plant.swallowMaxCountDown:F1}, isReplacing: {isReplacing}, hasTriggered: {hasTriggeredReplacement}");
			Console.WriteLine($"[大蒜大嘴花] 组件状态 - GameObject: {gameObject.name}, PlantType: {((Plant)plant).thePlantType}");
		}
		if (!isReplacing && ((Plant)plant).attributeCountdown <= 1.1f && ((Plant)plant).attributeCountdown >= 0.9f)
		{
			Console.WriteLine("[大蒜大嘴花] 消化倒计时到1秒，准备在4秒后替换食人花");
			Console.WriteLine($"[大蒜大嘴花] 当前状态 - attributeCountdown: {((Plant)plant).attributeCountdown:F1}, swallowMaxCountDown: {plant.swallowMaxCountDown:F1}");
			try
			{
				Invoke("ReplaceChomperAfterDelay", 4f);
				isReplacing = true;
				Console.WriteLine("[大蒜大嘴花] 替换已安排，4秒后执行");
			}
			catch (Exception ex)
			{
				Console.WriteLine("[大蒜大嘴花] 安排替换失败: " + ex.Message);
			}
		}
	}

	private void ReplaceChomperAfterDelay()
	{
		_ = transform.position;
		Plant component = ((Component)(object)plant).GetComponent<Plant>();
		if ((UnityEngine.Object)(object)component != null)
		{
			int thePlantColumn = component.thePlantColumn;
			int thePlantRow = component.thePlantRow;
			Console.WriteLine($"[大蒜大嘴花] 开始替换食人花，位置: ({thePlantColumn}, {thePlantRow})");
			try
			{
				component.Die((Plant.DieReason)0);
				Console.WriteLine("[大蒜大嘴花] 原食人花已销毁");
			}
			catch (Exception ex)
			{
				Console.WriteLine("[大蒜大嘴花] 销毁食人花失败: " + ex.Message);
			}
			try
			{
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)2028, (Plant)null, default(Vector2), false, true, (Plant)null);
				Console.WriteLine("[大蒜大嘴花] 新食人花已放置，替换完成");
				isReplacing = false;
				hasTriggeredReplacement = false;
				Console.WriteLine("[大蒜大嘴花] 状态已重置，可以继续替换");
				return;
			}
			catch (Exception ex2)
			{
				Console.WriteLine("[大蒜大嘴花] 放置新食人花失败: " + ex2.Message);
				return;
			}
		}
		Console.WriteLine("[大蒜大嘴花] 无法获取植物组件，替换失败");
	}
}
