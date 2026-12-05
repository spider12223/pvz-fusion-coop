using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class StarBulletCapIntro
{
	[HarmonyPatch(typeof(UIMgr), "EnterMainMenu")]
	internal static class UIMgr_EnterMainMenu_Intro
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			Boot();
		}
	}

	private static bool _shown;

	private static bool _pending;

	internal static bool HengMingInstalled;

	private static float _frozenSince = -1f;

	internal const float FrozenGraceSeconds = 10f;

	private static FieldInfo _hengMingInitEnd;

	private static bool _hengMingProbed;

	internal static void NoteFrame()
	{
		try
		{
			if (Time.timeScale <= 0.0001f)
			{
				if (_frozenSince < 0f)
				{
					_frozenSince = Time.realtimeSinceStartup;
				}
			}
			else
			{
				_frozenSince = -1f;
			}
		}
		catch
		{
		}
	}

	internal static bool TimeFrozenHard()
	{
		try
		{
			if (Time.timeScale > 0.0001f)
			{
				return false;
			}
			return _frozenSince < 0f || Time.realtimeSinceStartup - _frozenSince < 10f;
		}
		catch
		{
			return false;
		}
	}

	internal static bool FrozenGraceExceeded()
	{
		try
		{
			return Time.timeScale <= 0.0001f && _frozenSince >= 0f && Time.realtimeSinceStartup - _frozenSince >= 10f;
		}
		catch
		{
			return false;
		}
	}

	internal static bool RivalOverlayUp()
	{
		try
		{
			if (Time.timeScale <= 0.0001f)
			{
				return true;
			}
			if (!HengMingInstalled)
			{
				return false;
			}
			if (GameObject.Find("LoadingPanel") != null)
			{
				return true;
			}
			if (GameObject.Find("SpeedSelectPanel") != null)
			{
				return true;
			}
			return HengMingLoading();
		}
		catch
		{
			return false;
		}
	}

	internal static bool GamePopupUp()
	{
		try
		{
			UIResourcesLoader uIManager = GameAPP.UIManager;
			if (uIManager == null)
			{
				return false;
			}
			Stack<List<BaseMenu>> menuStack = uIManager.menuStack;
			if (menuStack == null)
			{
				return false;
			}
			return menuStack.Count > 1;
		}
		catch
		{
			return false;
		}
	}

	internal static string TopMenuDesc()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected I4, but got Unknown
		try
		{
			UIResourcesLoader uIManager = GameAPP.UIManager;
			if (uIManager == null)
			{
				return "UIManager=null";
			}
			Stack<List<BaseMenu>> menuStack = uIManager.menuStack;
			if (menuStack == null)
			{
				return "menuStack=null";
			}
			int count = menuStack.Count;
			if (count <= 0)
			{
				return "层数=" + count;
			}
			List<BaseMenu> list = menuStack.Peek();
			if (list == null || list.Count <= 0)
			{
				return "层数=" + count + "，顶层为空";
			}
			BaseMenu val = list[0];
			if ((UnityEngine.Object)(object)val == null)
			{
				return "层数=" + count + "，顶层[0]=null";
			}
			return "层数=" + count + "，顶层 UIType=" + ((object)val.uIType/*cast due to constrained. prefix*/).ToString() + "(" + (int)val.uIType + ")";
		}
		catch (Exception ex)
		{
			return "读取失败（" + ex.GetType().Name + "）";
		}
	}

	private static bool HengMingLoading()
	{
		try
		{
			if (!_hengMingProbed)
			{
				_hengMingProbed = true;
				Type type = Type.GetType("HengMingModsLib.InitMods, HengMingModsLib", throwOnError: false);
				if (type == null)
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					for (int i = 0; i < assemblies.Length; i++)
					{
						try
						{
							if (assemblies[i].GetName().Name == "HengMingModsLib")
							{
								type = assemblies[i].GetType("HengMingModsLib.InitMods", throwOnError: false);
								break;
							}
						}
						catch
						{
						}
					}
				}
				if (type != null)
				{
					_hengMingInitEnd = type.GetField("InitEnd", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				}
				HengMingInstalled = type != null;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：对手模组 HengMingModsLib = " + (HengMingInstalled ? "已安装（会按它的面板名让位）" : "未安装（不做按名让位，只保留时间闸）"));
			}
			if (_hengMingInitEnd == null)
			{
				return false;
			}
			object value = _hengMingInitEnd.GetValue(null);
			return value is bool && !(bool)value;
		}
		catch
		{
			return false;
		}
	}

	internal static void Boot()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (_shown)
		{
			return;
		}
		try
		{
			if (!StarBulletCapSettings.ShowIntro)
			{
				_shown = true;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：配置「显示子弹上限选择界面」= false，本次会话不再询问");
			}
			else if (!_pending && !(StarBulletCapPanel.Current != null))
			{
				_pending = true;
				ProbeHengMing();
				GameObject gameObject = new GameObject("HolyStarCapIntro");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<StarBulletCapIntroDriver>();
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：已触发（timeScale=" + Time.timeScale.ToString("0.###") + "，游戏状态=" + ((object)GameAPP.theGameStatus/*cast due to constrained. prefix*/).ToString() + "）");
			}
		}
		catch (Exception ex)
		{
			_pending = false;
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 开场选择引导启动失败：" + ex.Message);
		}
	}

	internal static void NoteDriverFinished(bool showed)
	{
		_pending = false;
		if (showed)
		{
			_shown = true;
		}
	}

	private static void ProbeHengMing()
	{
		if (!_hengMingProbed)
		{
			HengMingLoading();
		}
	}
}
