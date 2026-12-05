using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace UltimateChomperSpike.BepInEx;

public class UltimateChomperSpikeComponent : MonoBehaviour
{
	private Plant _plant;

	private float _drainRemainder;

	private int _lastSyncedHp = int.MinValue;

	private bool _entryLogged;

	public int SwallowHitCount { get; set; }

	public int LastSwallowedHealth { get; set; }

	public bool AttackBusy { get; set; }

	public Plant plant
	{
		get
		{
			if (!((UnityEngine.Object)(object)_plant != null))
			{
				return _plant = GetComponent<Plant>();
			}
			return _plant;
		}
	}

	public int RequiredSwallowHits
	{
		get
		{
			if (!Patches.HasEntry(5246, 1))
			{
				return 10;
			}
			return 3;
		}
	}

	public int ExplodeTimes
	{
		get
		{
			if (!Patches.HasEntry(5246, 0))
			{
				return 1;
			}
			return 3;
		}
	}

	public bool CanSwallowLeader => Patches.HasEntry(5246, 3000);

	public UltimateChomperSpikeComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateChomperSpikeComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateChomperSpikeComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public int ConsumeLegendBonus()
	{
		int lastSwallowedHealth = LastSwallowedHealth;
		LastSwallowedHealth = 0;
		if (!CanSwallowLeader)
		{
			return 0;
		}
		return lastSwallowedHealth;
	}

	public void LogEntryStatusOnce()
	{
		if (_entryLogged)
		{
			return;
		}
		_entryLogged = true;
		try
		{
			bool flag = Patches.HasEntry(5246, 1);
			bool flag2 = Patches.HasEntry(5246, 0);
			bool flag3 = Patches.HasEntry(5246, 3000);
			Core.Log?.LogInfo("[战神刺] 词条状态诊断 —— 极速吞噬(UltiBuff#1)=" + flag + " | 嗜血如命(UltiBuff#0)=" + flag2 + " | 我是传奇(AdvBuff#3000)=" + flag3 + " | 当前吞噬阈值=" + RequiredSwallowHits + " | 每次攻击爆炸次数=" + ExplodeTimes + " | 可吞领袖=" + CanSwallowLeader);
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] 词条诊断失败: " + ex.Message);
		}
	}

	private void Awake()
	{
		try
		{
			SwallowHitCount = 0;
			Plant val = plant;
			if (!Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val, null))
			{
				val.isShort = true;
			}
			LogEntryStatusOnce();
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] Awake: " + ex.Message);
		}
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			Plant val = plant;
			if (Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val, null) || val.isCrashed || val.dying)
			{
				return;
			}
			int thePlantMaxHealth = val.thePlantMaxHealth;
			if (thePlantMaxHealth <= 0)
			{
				return;
			}
			int num = thePlantMaxHealth * 4;
			int num2 = val.thePlantHealth;
			if (num2 > num)
			{
				val.thePlantHealth = num;
				num2 = num;
			}
			bool flag = false;
			if (num2 > thePlantMaxHealth)
			{
				float num3 = (float)thePlantMaxHealth * 0.1f;
				_drainRemainder += num3 * Time.deltaTime;
				int num4 = (int)_drainRemainder;
				if (num4 > 0)
				{
					_drainRemainder -= num4;
					int num5 = num2 - num4;
					if (num5 < thePlantMaxHealth)
					{
						num5 = thePlantMaxHealth;
					}
					val.thePlantHealth = num5;
					num2 = num5;
					flag = true;
				}
			}
			else
			{
				_drainRemainder = 0f;
			}
			if (num2 != _lastSyncedHp)
			{
				flag = true;
			}
			if (flag)
			{
				_lastSyncedHp = num2;
				SyncHealthDisplay(val);
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] 超量血流失异常: " + ex.Message);
		}
	}

	internal static void SyncHealthDisplay(Plant p)
	{
		try
		{
			p.UpdateText();
		}
		catch
		{
		}
		try
		{
			p.ReplaceSprite();
		}
		catch
		{
		}
	}
}
