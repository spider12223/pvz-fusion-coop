using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppSystem.Collections;
using UnityEngine;

namespace GoldApple.BepInEx;

public static class StarUpHelper
{
	public static bool ApplyStarUp(Plant plant)
	{
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			Core.Logger?.LogWarning("[StarUpHelper] 植物为 null，无法上星辉");
			return false;
		}
		try
		{
			MethodInfo method = typeof(Plant).GetMethod("StarUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			PropertyInfo property = typeof(Plant).GetProperty("starUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo field = typeof(Plant).GetField("starUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			MethodInfo method2 = typeof(Plant).GetMethod("UpdateStarIcon", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool isEnabled = true;
			if (method != null)
			{
				try
				{
					method.Invoke(plant, null);
				}
				catch (Exception ex)
				{
					ManualLogSource logger = Core.Logger;
					if (logger != null)
					{
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[StarUpHelper] 调用 StarUp() 方法时出错: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
			bool flag = false;
			if (property != null)
			{
				try
				{
					property.SetValue(plant, true);
					flag = true;
				}
				catch (Exception ex2)
				{
					ManualLogSource logger2 = Core.Logger;
					if (logger2 != null)
					{
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[StarUpHelper] 通过属性设置 starUp 时出错: ");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
						}
						logger2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
					}
				}
			}
			else
			{
				if (!(field != null))
				{
					Core.Logger?.LogError("[StarUpHelper] 无法找到 Plant.starUp 属性或字段");
					return false;
				}
				try
				{
					field.SetValue(plant, true);
					flag = true;
					Core.Logger?.LogInfo("[StarUpHelper] 通过字段设置 starUp = true");
				}
				catch (Exception ex3)
				{
					ManualLogSource logger3 = Core.Logger;
					if (logger3 != null)
					{
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[StarUpHelper] 通过字段设置 starUp 时出错: ");
							bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
						}
						logger3.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
					}
				}
			}
			if (!flag)
			{
				Core.Logger?.LogError("[StarUpHelper] 设置 starUp 失败");
				return false;
			}
			if (method2 != null)
			{
				try
				{
					method2.Invoke(plant, null);
				}
				catch (Exception ex4)
				{
					ManualLogSource logger4 = Core.Logger;
					if (logger4 != null)
					{
						bool isEnabled2 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler4 = new BepInExWarningLogInterpolatedStringHandler(42, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("[StarUpHelper] 调用 UpdateStarIcon() 方法时出错: ");
							bepInExWarningLogInterpolatedStringHandler4.AppendFormatted(ex4.Message);
						}
						logger4.LogWarning(bepInExWarningLogInterpolatedStringHandler4);
					}
				}
			}
			bool flag2 = false;
			if (property != null)
			{
				flag2 = (bool)(property.GetValue(plant) ?? ((object)false));
			}
			else if (field != null)
			{
				flag2 = (bool)(field.GetValue(plant) ?? ((object)false));
			}
			if (flag2)
			{
				if ((int)plant.thePlantType == 4035)
				{
					ReplaceGoldAppleModel(plant);
				}
				return true;
			}
			ManualLogSource logger5 = Core.Logger;
			if (logger5 != null)
			{
				bool isEnabled3 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler5 = new BepInExWarningLogInterpolatedStringHandler(40, 0, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExWarningLogInterpolatedStringHandler5.AppendLiteral("[StarUpHelper] 设置 starUp 后验证失败，值仍为 false");
				}
				logger5.LogWarning(bepInExWarningLogInterpolatedStringHandler5);
			}
			return false;
		}
		catch (Exception ex5)
		{
			ManualLogSource logger6 = Core.Logger;
			if (logger6 != null)
			{
				bool isEnabled4 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 2, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[StarUpHelper] 给植物上星辉时发生错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.StackTrace);
				}
				logger6.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return false;
		}
	}

	public static bool HasStarUp(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			PropertyInfo property = typeof(Plant).GetProperty("starUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				return (bool)(property.GetValue(plant) ?? ((object)false));
			}
			FieldInfo field = typeof(Plant).GetField("starUp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return (bool)(field.GetValue(plant) ?? ((object)false));
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static int ApplyStarUpTo3x3Range(Plant centerPlant)
	{
		if ((UnityEngine.Object)(object)centerPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return 0;
		}
		int num = 0;
		int thePlantColumn = centerPlant.thePlantColumn;
		int thePlantRow = centerPlant.thePlantRow;
		try
		{
			foreach (Plant componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !componentsInChild.isCrashed && componentsInChild.thePlantHealth > 0)
				{
					int num2 = Math.Abs(componentsInChild.thePlantColumn - thePlantColumn);
					int num3 = Math.Abs(componentsInChild.thePlantRow - thePlantRow);
					if (num2 <= 1 && num3 <= 1 && !HasStarUp(componentsInChild) && ApplyStarUp(componentsInChild))
					{
						num++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[StarUpHelper] 给3x3范围植物上星辉时发生错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return num;
	}

	private static void ReplaceGoldAppleModel(Plant plant)
	{
		if (!((UnityEngine.Object)(object)plant == null) && !(Core.EnchantmentGoldApplePrefab == null))
		{
			try
			{
				GameObject enchantmentGoldApplePrefab = Core.EnchantmentGoldApplePrefab;
				_ = ((Component)(object)plant).transform.position;
				_ = ((Component)(object)plant).transform.rotation;
				Transform transform = null;
				string[] array = new string[6] { "body", "model", "skin", "display", "mesh", "sprite" };
				string[] array2 = array;
				foreach (string n in array2)
				{
					Transform transform2 = enchantmentGoldApplePrefab.transform.Find(n);
					if (transform2 != null)
					{
						transform = transform2;
						break;
					}
				}
				if (transform == null)
				{
					transform = enchantmentGoldApplePrefab.transform;
				}
				Transform transform3 = null;
				array2 = array;
				foreach (string n2 in array2)
				{
					Transform transform4 = ((Component)(object)plant).transform.Find(n2);
					if (transform4 != null)
					{
						transform3 = transform4;
						break;
					}
				}
				if (transform3 == null && ((Component)(object)plant).transform.childCount > 0)
				{
					transform3 = ((Component)(object)plant).transform.GetChild(0);
				}
				if (transform3 != null && transform != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, ((Component)(object)plant).transform);
					gameObject.name = transform.name;
					gameObject.transform.localPosition = transform3.localPosition;
					gameObject.transform.localRotation = transform3.localRotation;
					gameObject.transform.localScale = transform3.localScale;
					transform3.gameObject.SetActive(value: false);
					Core.Logger?.LogInfo("[StarUpHelper] 成功替换金苹果模型为附魔金苹果模型");
				}
				else
				{
					for (int num = ((Component)(object)plant).transform.childCount - 1; num >= 0; num--)
					{
						Transform child = ((Component)(object)plant).transform.GetChild(num);
						if (child.name != "shoot" && child.name != "Shoot" && child.name != "shoot2" && child.name != "Shoot2" && child.name != "axis" && child.name != "Axis")
						{
							UnityEngine.Object.Destroy(child.gameObject);
						}
					}
					IEnumerator enumerator = enchantmentGoldApplePrefab.transform.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Transform transform5 = (Transform)(UnityEngine.Object)enumerator.Current;
							if (!(transform5.name == "shoot") && !(transform5.name == "Shoot") && !(transform5.name == "shoot2") && !(transform5.name == "Shoot2") && !(transform5.name == "axis") && !(transform5.name == "Axis"))
							{
								GameObject gameObject2 = UnityEngine.Object.Instantiate(transform5.gameObject, ((Component)(object)plant).transform);
								gameObject2.name = transform5.name;
								gameObject2.transform.localPosition = transform5.localPosition;
								gameObject2.transform.localRotation = transform5.localRotation;
								gameObject2.transform.localScale = transform5.localScale;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
					Core.Logger?.LogInfo("[StarUpHelper] 通过替换子对象的方式更新了金苹果模型");
				}
				return;
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[StarUpHelper] 替换金苹果模型时发生错误: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
					}
					logger.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				return;
			}
		}
		Core.Logger?.LogWarning("[StarUpHelper] 无法替换模型：植物为null或附魔金苹果Prefab未加载");
	}
}
