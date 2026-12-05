using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

public class TabooIceGraveAuraRunner : MonoBehaviour
{
	private readonly List<Grave> _graves = new List<Grave>();

	private float _nextAuraTick;

	public TabooIceGraveAuraRunner()
		: base(ClassInjector.DerivedConstructorPointer<TabooIceGraveAuraRunner>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TabooIceGraveAuraRunner(IntPtr pointer)
		: base(pointer)
	{
	}

	internal static void ResetForLevel()
	{
		Board instance = Board.Instance;
		TabooIceGraveAuraRunner tabooIceGraveAuraRunner;
		if ((UnityEngine.Object)(object)instance == null)
		{
			tabooIceGraveAuraRunner = null;
		}
		else
		{
			GameObject gameObject = ((Component)(object)instance).gameObject;
			tabooIceGraveAuraRunner = ((gameObject != null) ? gameObject.GetComponent<TabooIceGraveAuraRunner>() : null);
		}
		if (!(tabooIceGraveAuraRunner == null))
		{
			tabooIceGraveAuraRunner._graves.Clear();
		}
	}

	internal static void Register(Grave grave, Board board)
	{
		if ((UnityEngine.Object)(object)grave == null || (UnityEngine.Object)(object)board == null)
		{
			return;
		}
		try
		{
			TabooIceGraveAuraRunner tabooIceGraveAuraRunner = Ensure(board);
			if (!(tabooIceGraveAuraRunner == null))
			{
				if (!tabooIceGraveAuraRunner._graves.Contains(grave))
				{
					tabooIceGraveAuraRunner._graves.Add(grave);
				}
				TabooIceShroomFieldEffect.ApplyColdToZombiesIn3x3(board, ((GridItem)grave).theItemColumn, ((GridItem)grave).theItemRow, 3f, 1);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TabooIceShroom] 注册墓碑光环：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void Unregister(Grave grave)
	{
		if ((UnityEngine.Object)(object)grave == null)
		{
			return;
		}
		try
		{
			Board instance = Board.Instance;
			TabooIceGraveAuraRunner tabooIceGraveAuraRunner;
			if ((UnityEngine.Object)(object)instance == null)
			{
				tabooIceGraveAuraRunner = null;
			}
			else
			{
				GameObject gameObject = ((Component)(object)instance).gameObject;
				tabooIceGraveAuraRunner = ((gameObject != null) ? gameObject.GetComponent<TabooIceGraveAuraRunner>() : null);
			}
			if (tabooIceGraveAuraRunner != null)
			{
				tabooIceGraveAuraRunner._graves.Remove(grave);
			}
		}
		catch
		{
		}
	}

	private static TabooIceGraveAuraRunner Ensure(Board board)
	{
		GameObject gameObject = ((Component)(object)board).gameObject;
		TabooIceGraveAuraRunner tabooIceGraveAuraRunner = gameObject.GetComponent<TabooIceGraveAuraRunner>();
		if (tabooIceGraveAuraRunner == null)
		{
			tabooIceGraveAuraRunner = gameObject.AddComponent<TabooIceGraveAuraRunner>();
		}
		return tabooIceGraveAuraRunner;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus != 0)
		{
			_graves.Clear();
		}
		else if (_graves.Count != 0)
		{
			float time = Time.time;
			if (!(time < _nextAuraTick))
			{
				_nextAuraTick = time + 0.5f;
				TickAllGraves();
			}
		}
	}

	private void TickAllGraves()
	{
		for (int num = _graves.Count - 1; num >= 0; num--)
		{
			Grave val = _graves[num];
			if ((UnityEngine.Object)(object)val == null)
			{
				_graves.RemoveAt(num);
				continue;
			}
			try
			{
				if (!((Component)(object)val).gameObject.activeInHierarchy)
				{
					_graves.RemoveAt(num);
					continue;
				}
			}
			catch
			{
				_graves.RemoveAt(num);
				continue;
			}
			Board val2 = ((GridItem)val).board ?? Board.Instance;
			if (!((UnityEngine.Object)(object)val2 == null))
			{
				TabooIceShroomFieldEffect.ApplyColdToZombiesIn3x3(val2, ((GridItem)val).theItemColumn, ((GridItem)val).theItemRow, 3f, 1);
			}
		}
	}
}
