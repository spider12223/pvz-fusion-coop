using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal sealed class StarBulletCapIntroDriver : MonoBehaviour
{
	private const float GiveUpAfter = 300f;

	private const float PopupHardCapSeconds = 900f;

	private float _elapsed;

	private bool _done;

	private float _rivalT = 999f;

	private bool _rivalCached;

	private bool _frozenGraceLogged;

	private bool _loggedFirstFrame;

	private float _startRealtime = -1f;

	private bool _popupLogged;

	private bool _popupClosedLogged;

	public StarBulletCapIntroDriver()
		: base(ClassInjector.DerivedConstructorPointer<StarBulletCapIntroDriver>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public StarBulletCapIntroDriver(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_done)
		{
			return;
		}
		try
		{
			float num = Time.unscaledDeltaTime;
			if (num <= 0f || num > 0.5f)
			{
				num = 1f / 60f;
			}
			if (_startRealtime < 0f)
			{
				_startRealtime = Time.realtimeSinceStartup;
			}
			_elapsed += num;
			StarBulletCapIntro.NoteFrame();
			if (!_loggedFirstFrame)
			{
				_loggedFirstFrame = true;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：驱动器首帧（timeScale=" + Time.timeScale.ToString("0.###") + "，游戏状态=" + ((object)GameAPP.theGameStatus/*cast due to constrained. prefix*/).ToString() + "，Board=" + (((UnityEngine.Object)(object)Board.Instance != null) ? "已存在" : "null") + "，" + StarBulletCapIntro.TopMenuDesc() + "）");
			}
			if ((int)GameAPP.theGameStatus == 0 && (UnityEngine.Object)(object)Board.Instance != null)
			{
				Finish(showed: false, "玩家已进入关卡（Board 已存在）");
				return;
			}
			if (!_frozenGraceLogged && StarBulletCapIntro.FrozenGraceExceeded())
			{
				_frozenGraceLogged = true;
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 开场选择：时间已被冻住超过 " + 10f.ToString("0") + " 秒，判定为不是别人在弹面板，继续弹出");
			}
			if (StarBulletCapIntro.GamePopupUp())
			{
				_elapsed = 0f;
				if (!_popupLogged)
				{
					_popupLogged = true;
					HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：正在等玩家关闭游戏公告（" + StarBulletCapIntro.TopMenuDesc() + "）");
				}
				if (Time.realtimeSinceStartup - _startRealtime >= 900f)
				{
					Finish(showed: false, "游戏公告一直没关（超过 " + 900f.ToString("0") + " 秒）");
				}
				return;
			}
			if (_popupLogged && !_popupClosedLogged)
			{
				_popupClosedLogged = true;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：游戏公告已关闭（已让台 " + (Time.realtimeSinceStartup - _startRealtime).ToString("0.0") + " 秒），立即弹出");
			}
			_rivalT += num;
			if (_rivalT >= 0.2f)
			{
				_rivalT = 0f;
				_rivalCached = StarBulletCapIntro.RivalOverlayUp();
			}
			if (_rivalCached || StarBulletCapIntro.TimeFrozenHard())
			{
				if (_elapsed >= 300f)
				{
					Finish(showed: false, "等不到出场时机（别人面板一直占着？）");
				}
			}
			else
			{
				StarBulletCapPanel.Show();
				Finish(showed: true, null);
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 开场选择轮询异常：" + ex.Message);
			Finish(showed: false, null);
		}
	}

	private float TotalSeconds()
	{
		if (_startRealtime < 0f)
		{
			return 0f;
		}
		try
		{
			return Time.realtimeSinceStartup - _startRealtime;
		}
		catch
		{
			return 0f;
		}
	}

	private void Finish(bool showed, string why)
	{
		_done = true;
		StarBulletCapIntro.NoteDriverFinished(showed);
		if (showed)
		{
			HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：已弹出（自触发起共 " + TotalSeconds().ToString("0.0") + " 秒）");
		}
		else
		{
			HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 开场选择：本次不弹出（" + (why ?? "未知") + "，自触发起共 " + TotalSeconds().ToString("0.0") + " 秒）");
		}
		try
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		catch
		{
		}
	}
}
