using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using MengxiLib.MelonLoader.Extra.Attributes;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public static class PlantEvent
{
	private readonly struct DispatchGuard(bool ok) : IDisposable
	{
		public bool Ok { get; } = ok;

		public void Dispose()
		{
			if (Ok)
			{
				DispatchDepth--;
				if (DispatchDepth <= 0)
				{
					DispatchDepth = 0;
					RecursionLogged = false;
				}
			}
		}
	}

	private static class Strings
	{
		internal const string CachedCompsName = "MengxiLib_PlantCachedComps";
	}

	private const int MaxDispatchDepth = 32;

	[ThreadStatic]
	private static int DispatchDepth;

	[ThreadStatic]
	private static bool RecursionLogged;

	private static readonly Dictionary<MethodInfo, TriggerType?> TriggerCache = new Dictionary<MethodInfo, TriggerType?>();

	private const float ErrorLogCooldown = 10f;

	private static readonly Dictionary<string, float> _errorLogGate = new Dictionary<string, float>();

	private static readonly Dictionary<string, int> _errorSuppressed = new Dictionary<string, int>();

	private static DispatchGuard BeginDispatch()
	{
		if (DispatchDepth >= 32)
		{
			if (!RecursionLogged)
			{
				RecursionLogged = true;
				ManualLogSource cLogger = CustomCore.CLogger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(71, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("PlantEvent dispatch depth exceeded ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(32);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("; nested event dispatch was skipped.");
				}
				cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return new DispatchGuard(ok: false);
		}
		DispatchDepth++;
		return new DispatchGuard(ok: true);
	}

	public static void DieEvent(Component self, Plant.DieReason reason, TriggerType trigger)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component == null)
			{
				continue;
			}
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<Plant.DieReason, TriggerType, Task>(asyncPlantEvent.DieEvent), trigger) && (int)reason != 9 && (int)reason != 10 && (int)reason != 13)
					{
						asyncPlantEvent.DieEvent(reason, trigger);
					}
					if (IsMethodTrigger(new Func<Plant.DieReason, TriggerType, Task>(asyncPlantEvent.DieEventMustExecute), trigger))
					{
						asyncPlantEvent.DieEventMustExecute(reason, trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<Plant.DieReason, TriggerType>(plantEvent.DieEvent), trigger) && (int)reason != 9 && (int)reason != 10 && (int)reason != 13)
				{
					plantEvent.DieEvent(reason, trigger);
				}
				if (IsMethodTrigger(new Action<Plant.DieReason, TriggerType>(plantEvent.DieEventMustExecute), trigger))
				{
					plantEvent.DieEventMustExecute(reason, trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static (bool block, bool success) OnClicked(Component self, Mouse mouse, bool processOther, TriggerType trigger)
	{
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return (block: false, success: false);
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component == null)
			{
				continue;
			}
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<Mouse, TriggerType, Task>(asyncPlantEvent.OnClicked), trigger) && !processOther)
					{
						asyncPlantEvent.OnClicked(mouse, trigger);
						IEnumerable<bool> enumerable = AttributesTools.GetMethodExtResults(new Func<Mouse, TriggerType, Task>(asyncPlantEvent.OnClicked)).OfType<bool>();
						if (enumerable != null && enumerable.Any())
						{
							flag |= (flag2 |= enumerable.Any((bool b) => b));
						}
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
				try
				{
					if (IsMethodTrigger(new Func<Mouse, bool, TriggerType, Task>(asyncPlantEvent.OnClickedConfig), trigger))
					{
						asyncPlantEvent.OnClickedConfig(mouse, processOther, trigger);
						IEnumerable<OnClickData> enumerable2 = AttributesTools.GetMethodExtResults(new Func<Mouse, bool, TriggerType, Task>(asyncPlantEvent.OnClickedConfig)).OfType<OnClickData>();
						if (enumerable2 != null && enumerable2.Any())
						{
							flag |= enumerable2.Any((OnClickData data) => data.block);
							if (enumerable2.Any((OnClickData data) => data.success))
							{
								flag3 = true;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					LogErrorMessage(ex2, async: true);
				}
			}
			if (component is IPlantEvent plantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<Mouse, TriggerType, bool>(plantEvent.OnClicked), trigger) && !processOther)
					{
						flag |= (flag2 |= plantEvent.OnClicked(mouse, trigger));
					}
				}
				catch (Exception ex3)
				{
					LogErrorMessage(ex3);
				}
				try
				{
					if (IsMethodTrigger(new Func<Mouse, bool, TriggerType, OnClickData>(plantEvent.OnClickedConfig), trigger))
					{
						OnClickData onClickData = plantEvent.OnClickedConfig(mouse, processOther, trigger);
						flag |= onClickData.block;
						if (onClickData.success)
						{
							flag3 = true;
						}
					}
				}
				catch (Exception ex4)
				{
					LogErrorMessage(ex4);
				}
			}
			if (flag3)
			{
				return (block: flag, success: true);
			}
		}
		return (block: flag, success: flag2);
	}

	public static void MouseEvent(Component self, Mouse mouse, MouseState state, MouseClick click, TriggerType trigger)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component == null)
			{
				continue;
			}
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<Mouse, MouseState, MouseClick, TriggerType, Task>(asyncPlantEvent.MouseEvent), trigger) && (int)GameAPP.theGameStatus == 0)
					{
						asyncPlantEvent.MouseEvent(mouse, state, click, trigger);
					}
					if (IsMethodTrigger(new Func<Mouse, MouseState, MouseClick, TriggerType, Task>(asyncPlantEvent.MouseEventMustExecute), trigger))
					{
						asyncPlantEvent.MouseEventMustExecute(mouse, state, click, trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<Mouse, MouseState, MouseClick, TriggerType>(plantEvent.MouseEvent), trigger) && (int)GameAPP.theGameStatus == 0)
				{
					plantEvent.MouseEvent(mouse, state, click, trigger);
				}
				if (IsMethodTrigger(new Action<Mouse, MouseState, MouseClick, TriggerType>(plantEvent.MouseEventMustExecute), trigger))
				{
					plantEvent.MouseEventMustExecute(mouse, state, click, trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static bool SetTargetByMouse(Component self, Mouse mouse, TriggerType trigger)
	{
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return false;
		}
		bool flag = false;
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component == null)
			{
				continue;
			}
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<Mouse, TriggerType, Task>(asyncPlantEvent.SetTargetByMouse), trigger))
					{
						asyncPlantEvent.SetTargetByMouse(mouse, trigger);
						flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
					}
					if (IsMethodTrigger(new Func<Mouse, TriggerType, Task>(asyncPlantEvent.SetTargetByMouseBool), trigger))
					{
						asyncPlantEvent.SetTargetByMouseBool(mouse, trigger);
						IEnumerable<bool> enumerable = AttributesTools.GetMethodExtResults(new Func<Mouse, TriggerType, Task>(asyncPlantEvent.SetTargetByMouseBool)).OfType<bool>();
						if (enumerable != null && enumerable.Any())
						{
							flag |= enumerable.Any((bool b) => b);
						}
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<Mouse, TriggerType>(plantEvent.SetTargetByMouse), trigger))
				{
					plantEvent.SetTargetByMouse(mouse, trigger);
					flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
				}
				if (IsMethodTrigger(new Func<Mouse, TriggerType, bool>(plantEvent.SetTargetByMouseBool), trigger))
				{
					flag |= plantEvent.SetTargetByMouseBool(mouse, trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
		return flag;
	}

	public static void OnUpdate(Component self, TriggerType trigger)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if ((int)GameAPP.theGameStatus == 0 && IsMethodTrigger(new Func<TriggerType, Task>(asyncPlantEvent.OnUpdate), trigger))
					{
						asyncPlantEvent.OnUpdate(trigger);
					}
					if (IsMethodTrigger(new Func<TriggerType, Task>(asyncPlantEvent.OnUpdateMustExecute), trigger))
					{
						asyncPlantEvent.OnUpdateMustExecute(trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if ((int)GameAPP.theGameStatus == 0 && IsMethodTrigger(new Action<TriggerType>(plantEvent.OnUpdate), trigger))
				{
					plantEvent.OnUpdate(trigger);
				}
				if (IsMethodTrigger(new Action<TriggerType>(plantEvent.OnUpdateMustExecute), trigger))
				{
					plantEvent.OnUpdateMustExecute(trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static void OnFixedUpdate(Component self, Plant plant, TriggerType trigger)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if ((int)GameAPP.theGameStatus == 0 && ((Entity)plant).anim != null && ((Entity)plant).anim.speed != 0f && IsMethodTrigger(new Func<TriggerType, Task>(asyncPlantEvent.OnFixedUpdate), trigger))
					{
						asyncPlantEvent.OnFixedUpdate(trigger);
					}
					if (IsMethodTrigger(new Func<TriggerType, Task>(asyncPlantEvent.OnFixedUpdateMustExecute), trigger))
					{
						asyncPlantEvent.OnFixedUpdateMustExecute(trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if ((int)GameAPP.theGameStatus == 0 && ((Entity)plant).anim != null && ((Entity)plant).anim.speed != 0f && IsMethodTrigger(new Action<TriggerType>(plantEvent.OnFixedUpdate), trigger))
				{
					plantEvent.OnFixedUpdate(trigger);
				}
				if (IsMethodTrigger(new Action<TriggerType>(plantEvent.OnFixedUpdateMustExecute), trigger))
				{
					plantEvent.OnFixedUpdateMustExecute(trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static void AttributeEvent(Component self, TriggerType trigger)
	{
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<TriggerType, Task>(asyncPlantEvent.AttributeEvent), trigger))
					{
						asyncPlantEvent.AttributeEvent(trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<TriggerType>(plantEvent.AttributeEvent), trigger))
				{
					plantEvent.AttributeEvent(trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static void BeforeSerialized(Component self, SavePlantData data, TriggerType trigger)
	{
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<SavePlantData, TriggerType, Task>(asyncPlantEvent.BeforeSerialized), trigger))
					{
						asyncPlantEvent.BeforeSerialized(data, trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<SavePlantData, TriggerType>(plantEvent.BeforeSerialized), trigger))
				{
					plantEvent.BeforeSerialized(data, trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	public static void AfterDeserialized(Component self, SavePlantData data, TriggerType trigger)
	{
		using DispatchGuard dispatchGuard = BeginDispatch();
		if (!dispatchGuard.Ok)
		{
			return;
		}
		Component[] cachedComps = GetCachedComps(self);
		foreach (Component component in cachedComps)
		{
			if (component is IAsyncPlantEvent asyncPlantEvent)
			{
				try
				{
					if (IsMethodTrigger(new Func<SavePlantData, TriggerType, Task>(asyncPlantEvent.AfterDeserialized), trigger))
					{
						asyncPlantEvent.AfterDeserialized(data, trigger);
					}
				}
				catch (Exception ex)
				{
					LogErrorMessage(ex, async: true);
				}
			}
			if (!(component is IPlantEvent plantEvent))
			{
				continue;
			}
			try
			{
				if (IsMethodTrigger(new Action<SavePlantData, TriggerType>(plantEvent.AfterDeserialized), trigger))
				{
					plantEvent.AfterDeserialized(data, trigger);
				}
			}
			catch (Exception ex2)
			{
				LogErrorMessage(ex2);
			}
		}
	}

	private static bool IsMethodTrigger(Delegate box, TriggerType trigger)
	{
		MethodInfo method = box.Method;
		if (method == null)
		{
			return false;
		}
		if (!TriggerCache.TryGetValue(method, out var value))
		{
			value = method.GetCustomAttributes(typeof(TriggerOnceAttribute), inherit: false).OfType<TriggerOnceAttribute>().FirstOrDefault()?.Trigger;
			TriggerCache[method] = value;
		}
		if (value.HasValue)
		{
			return value == trigger;
		}
		return true;
	}

	public static Component?[] GetEventComponents(Component?[] comps)
	{
		return comps.Where((Component comp) =>
		{
			bool flag = comp != null;
			if (flag)
			{
				bool flag2 = ((comp is IAsyncPlantEvent || comp is IPlantEvent) ? true : false);
				flag = flag2;
			}
			return flag;
		}).ToArray();
	}

	private static void LogErrorMessage(Exception ex, bool async = false)
	{
		string key = ex.GetType().FullName + "|" + ex.Message + "|" + (async ? "async" : "sync");
		_errorLogGate.TryGetValue(key, out var value);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - value < 10f)
		{
			_errorSuppressed[key] = ((!_errorSuppressed.TryGetValue(key, out var value2)) ? 1 : (value2 + 1));
			return;
		}
		bool isEnabled = true;
		if (_errorSuppressed.TryGetValue(key, out var value3) && value3 > 0)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(49, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[IPlantEvent] 同一条异常在 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(string.Format("{0:F0}", 10f));
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("s 内重复 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(value3);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 次，已抑制；本条为最后一次之后的再次出现。");
			}
			cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			_errorSuppressed[key] = 0;
		}
		_errorLogGate[key] = realtimeSinceStartup;
		ManualLogSource cLogger2 = CustomCore.CLogger;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(64, 3, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("An exception occurred while executing I");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(async ? "Async" : "");
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("PlantEvent: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StackTrace:\n");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
		}
		cLogger2.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void MakeRefresh(Component comp)
	{
		comp.SetData("MengxiLib_PlantCachedComps", GetEventComponents(comp.GetComponents<Component>()));
	}

	public static Component?[] GetCachedComps(Component comp)
	{
		Component[] val = comp.GetData<Component[]>("MengxiLib_PlantCachedComps").val;
		if (val == null)
		{
			comp.SetData("MengxiLib_PlantCachedComps", Array.Empty<Component>());
			return Array.Empty<Component>();
		}
		return val;
	}

	public static int GetCachedCompCount(Component comp)
	{
		return GetCachedComps(comp).Length;
	}

	public static bool HasEventComp(Component comp)
	{
		return GetCachedCompCount(comp) > 0;
	}

	public static void AddToList(this IAsyncPlantEvent self)
	{
		if (self.Component != null)
		{
			MakeRefresh(self.Component);
		}
	}

	public static void AddToList(this IPlantEvent self)
	{
		if (self.Component != null)
		{
			MakeRefresh(self.Component);
		}
	}
}
