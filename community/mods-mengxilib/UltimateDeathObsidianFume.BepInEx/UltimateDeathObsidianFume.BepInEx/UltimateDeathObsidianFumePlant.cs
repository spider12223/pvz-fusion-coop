using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateDeathObsidianFume.BepInEx;

public class UltimateDeathObsidianFumePlant : MonoBehaviour
{
	private const int BaseDamage = 600;

	private const int BaseToughness = 8000;

	private const float BaseAttackInterval = 0.5f;

	private const int CharmStackThreshold = 50;

	private const float CharmHealthRatio = 0.5f;

	private const int ExecutionFloor = 100;

	private const float KnockBackDistance = 0.35f;

	private const float FatalStrikeChanceBase = 0.05f;

	private const float FatalStrikeChanceBuffed = 0.05f;

	private const float FatalStrikeDamagePercentBase = 0.05f;

	private const float FatalStrikeDamagePercentBuffed = 0.1f;

	private readonly System.Collections.Generic.List<Zombie> _targets = new System.Collections.Generic.List<Zombie>(32);

	private UltimateFume _plant;

	private bool _initialized;

	private bool _sprayActive;

	private bool _shouldSpray;

	private ParticleSystem _spray;

	private int _findAttempts;

	private const int MaxFindAttempts = 10;

	private float _attackTimer;

	private bool _loggedAirZombieCheckError;

	private UltimateFume Plant
	{
		get
		{
			UltimateFume result;
			if ((UnityEngine.Object)(object)(result = _plant) == null)
			{
				result = (_plant = gameObject.GetComponent<UltimateFume>());
			}
			return result;
		}
	}

	public UltimateDeathObsidianFumePlant()
		: base(ClassInjector.DerivedConstructorPointer<UltimateDeathObsidianFumePlant>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateDeathObsidianFumePlant(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			SetSprayActive(active: false);
			return;
		}
		EnsureInitialized();
		UpdateAttackInterval();
		if (_spray == null && _findAttempts < 10)
		{
			FindParticleSystem();
		}
		UpdateShootingAnimation();
		UpdateParticleState();
		try
		{
			if ((UnityEngine.Object)(object)Plant != null && ((Plant)Plant).thePlantHealth > 0)
			{
				_attackTimer += Time.deltaTime;
				if (_attackTimer >= ((Plant)Plant).thePlantAttackInterval)
				{
					_attackTimer = 0f;
					HandleAttack();
				}
			}
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		SetSprayActive(active: false);
	}

	private void UpdateShootingAnimation()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Plant == null || (int)((Plant)Plant).theStatus == 1)
		{
			SetShootingAnimation(shooting: false);
			return;
		}
		try
		{
			bool shootingAnimation = false;
			if (((Plant)Plant).SearchZombie() != null)
			{
				shootingAnimation = true;
			}
			else if ((UnityEngine.Object)(object)((Plant)Plant).SearchBoss() != null)
			{
				shootingAnimation = true;
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
				if (allZombies != null)
				{
					foreach (Zombie item in allZombies)
					{
						if ((UnityEngine.Object)(object)item != null && item.isMindControlled && !IsAirZombieSafe(item) && item.theZombieRow == ((Plant)Plant).thePlantRow)
						{
							shootingAnimation = true;
							break;
						}
					}
				}
			}
			SetShootingAnimation(shootingAnimation);
		}
		catch (Exception ex)
		{
			ManualLogSource instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] 更新射击动画失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				instanceLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void SetShootingAnimation(bool shooting)
	{
		try
		{
			if (!((UnityEngine.Object)(object)Plant != null))
			{
				return;
			}
			Animator anim = ((Entity)Plant).anim;
			if (anim == null)
			{
				return;
			}
			string[] array = new string[5] { "shooting", "isShooting", "attack", "isAttacking", "hasTarget" };
			foreach (string text in array)
			{
				try
				{
					anim.SetBool(text, shooting);
					return;
				}
				catch
				{
				}
			}
			try
			{
				anim.SetBool("shooting", shooting);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			ManualLogSource instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] 设置射击动画失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				instanceLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void UpdateParticleState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Plant == null || (int)((Plant)Plant).theStatus == 1)
		{
			_shouldSpray = false;
			SetSprayActive(active: false);
			return;
		}
		bool flag = false;
		Board instance = Board.Instance;
		if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) != null)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if (IsValidTarget(allZombie))
				{
					flag = true;
					break;
				}
			}
		}
		if (_shouldSpray & flag)
		{
			SetSprayActive(active: true);
		}
		else
		{
			SetSprayActive(active: false);
		}
	}

	internal static bool TryHandleAttack(UltimateFume plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)((Plant)plant).thePlantType != 1665)
		{
			return false;
		}
		UltimateDeathObsidianFumePlant component = ((Component)(object)plant).gameObject.GetComponent<UltimateDeathObsidianFumePlant>();
		if (component == null)
		{
			return false;
		}
		component.HandleAttack();
		return true;
	}

	private void EnsureInitialized()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (!_initialized && !((UnityEngine.Object)(object)Plant == null))
		{
			((Plant)Plant).attackDamage = 600;
			((Plant)Plant).thePlantMaxHealth = Math.Max(((Plant)Plant).thePlantMaxHealth, 8000);
			((Plant)Plant).thePlantHealth = Math.Max(((Plant)Plant).thePlantHealth, 8000);
			try
			{
				Plant.emission.enabled = false;
				((Plant)(object)Plant).DisableDisMix();
				Plant.PlantTag plantTag = ((Plant)Plant).plantTag;
				plantTag.icePlant = false;
				((Plant)Plant).plantTag = plantTag;
			}
			catch
			{
			}
			FindParticleSystem();
			_shouldSpray = false;
			SetSprayActive(active: false);
			_initialized = true;
		}
	}

	private void UpdateAttackInterval()
	{
		if (!((UnityEngine.Object)(object)Plant == null))
		{
			float num = (Lawnf.TravelAdvanced((AdvBuff)Core.BuffOminous) ? 3f : 1f);
			((Plant)Plant).thePlantAttackInterval = Mathf.Max(0.05f, 0.5f / num);
			((Plant)Plant).attackDamage = 600;
			((Plant)Plant).thePlantMaxHealth = Math.Max(((Plant)Plant).thePlantMaxHealth, 8000);
			((Plant)Plant).thePlantHealth = Math.Max(1, ((Plant)Plant).thePlantHealth);
		}
	}

	private void FindParticleSystem()
	{
		if (_spray != null || (UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		_findAttempts++;
		if (_findAttempts > 10)
		{
			return;
		}
		Transform transform = ((Component)(object)Plant).transform;
		if (transform == null)
		{
			return;
		}
		if (transform.childCount > 1)
		{
			Transform child = transform.GetChild(1);
			if (child != null)
			{
				_spray = child.GetComponent<ParticleSystem>();
				if (_spray != null)
				{
					ManualLogSource instanceLog = Core.InstanceLog;
					if (instanceLog != null)
					{
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(66, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateDeathObsidianFume: Found ParticleSystem at child index 1: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(child.name);
						}
						instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
					ActivateParticleSystem();
					return;
				}
				_spray = FindParticleSystemRecursive(child);
				if (_spray != null)
				{
					ManualLogSource instanceLog2 = Core.InstanceLog;
					if (instanceLog2 != null)
					{
						bool isEnabled2 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(76, 0, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("UltimateDeathObsidianFume: Found ParticleSystem recursively in child index 1");
						}
						instanceLog2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
					}
					ActivateParticleSystem();
					return;
				}
			}
		}
		_spray = gameObject.GetComponentInChildren<ParticleSystem>(includeInactive: true);
		if (_spray != null)
		{
			ManualLogSource instanceLog3 = Core.InstanceLog;
			if (instanceLog3 != null)
			{
				bool isEnabled3 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(74, 0, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("UltimateDeathObsidianFume: Found ParticleSystem via GetComponentInChildren");
				}
				instanceLog3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
			}
			ActivateParticleSystem();
			return;
		}
		if (((Component)(object)Plant).gameObject != null)
		{
			_spray = ((Component)(object)Plant).gameObject.GetComponentInChildren<ParticleSystem>(includeInactive: true);
			if (_spray != null)
			{
				ManualLogSource instanceLog4 = Core.InstanceLog;
				if (instanceLog4 != null)
				{
					bool isEnabled4 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(68, 0, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("UltimateDeathObsidianFume: Found ParticleSystem via Plant.gameObject");
					}
					instanceLog4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
				}
				ActivateParticleSystem();
				return;
			}
		}
		_spray = FindParticleSystemRecursive(transform);
		if (_spray != null)
		{
			ManualLogSource instanceLog5 = Core.InstanceLog;
			if (instanceLog5 != null)
			{
				bool isEnabled5 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(68, 0, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("UltimateDeathObsidianFume: Found ParticleSystem via recursive search");
				}
				instanceLog5.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			ActivateParticleSystem();
		}
		else
		{
			if (_findAttempts != 1)
			{
				return;
			}
			ManualLogSource instanceLog6 = Core.InstanceLog;
			if (instanceLog6 != null)
			{
				bool isEnabled6 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler6 = new BepInExInfoLogInterpolatedStringHandler(96, 0, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExInfoLogInterpolatedStringHandler6.AppendLiteral("UltimateDeathObsidianFume: ParticleSystem not found in prefab, particle effects will be disabled");
				}
				instanceLog6.LogInfo(bepInExInfoLogInterpolatedStringHandler6);
			}
		}
	}

	private void ActivateParticleSystem()
	{
		if (_spray == null)
		{
			return;
		}
		try
		{
			ManualLogSource instanceLog;
			if (_spray.gameObject != null && !_spray.gameObject.activeSelf)
			{
				_spray.gameObject.SetActive(value: true);
				instanceLog = Core.InstanceLog;
				if (instanceLog != null)
				{
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(64, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateDeathObsidianFume: Activated ParticleSystem GameObject: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(_spray.gameObject.name);
					}
					instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			string t = ((_spray.gameObject != null) ? _spray.gameObject.name : "Unknown");
			_spray.emission.enabled = true;
			if (_spray.isPlaying)
			{
				_spray.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled2 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(88, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("UltimateDeathObsidianFume: Prepared ParticleSystem: ");
					bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(t);
					bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(" (ready for activation, but stopped)");
				}
				instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource instanceLog2 = Core.InstanceLog;
			if (instanceLog2 != null)
			{
				bool isEnabled3 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(61, 2, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateDeathObsidianFume: Error activating ParticleSystem: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				instanceLog2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private ParticleSystem FindParticleSystemRecursive(Transform parent)
	{
		if (parent == null)
		{
			return null;
		}
		ParticleSystem component = parent.GetComponent<ParticleSystem>();
		if (component != null)
		{
			return component;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child != null)
			{
				ParticleSystem particleSystem = FindParticleSystemRecursive(child);
				if (particleSystem != null)
				{
					return particleSystem;
				}
			}
		}
		return null;
	}

	public void StartShoot()
	{
		_shouldSpray = true;
	}

	public void StopShoot()
	{
		_shouldSpray = false;
		SetSprayActive(active: false);
	}

	private void SetSprayActive(bool active)
	{
		if (_sprayActive == active && _spray != null)
		{
			return;
		}
		if (_spray == null)
		{
			FindParticleSystem();
		}
		if (_spray == null)
		{
			_sprayActive = false;
			return;
		}
		if (_spray.gameObject != null && !_spray.gameObject.activeSelf)
		{
			_spray.gameObject.SetActive(value: true);
			ManualLogSource instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(64, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateDeathObsidianFume: Activated ParticleSystem GameObject: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(_spray.gameObject.name);
				}
				instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		_sprayActive = active;
		try
		{
			if (active)
			{
				string t = ((_spray.gameObject != null) ? _spray.gameObject.name : "Unknown");
				_spray.emission.enabled = true;
				ManualLogSource instanceLog2 = Core.InstanceLog;
				if (instanceLog2 != null)
				{
					bool isEnabled2 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(56, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("UltimateDeathObsidianFume: Enabled emission module for: ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(t);
					}
					instanceLog2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
				if (!_spray.isPlaying)
				{
					_spray.Play(withChildren: true);
					instanceLog2 = Core.InstanceLog;
					if (instanceLog2 != null)
					{
						bool isEnabled3 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(78, 3, ref isEnabled3);
						if (isEnabled3)
						{
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("UltimateDeathObsidianFume: Started ParticleSystem: ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(t);
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", isPlaying: ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(_spray.isPlaying);
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", isEmitting: ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(_spray.isEmitting);
						}
						instanceLog2.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
					}
					return;
				}
				instanceLog2 = Core.InstanceLog;
				if (instanceLog2 != null)
				{
					bool isEnabled4 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(86, 3, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("UltimateDeathObsidianFume: ParticleSystem already playing: ");
						bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(t);
						bepInExInfoLogInterpolatedStringHandler4.AppendLiteral(", isPlaying: ");
						bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(_spray.isPlaying);
						bepInExInfoLogInterpolatedStringHandler4.AppendLiteral(", isEmitting: ");
						bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(_spray.isEmitting);
					}
					instanceLog2.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
				}
			}
			else if (_spray.isPlaying)
			{
				_spray.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource instanceLog3 = Core.InstanceLog;
			if (instanceLog3 != null)
			{
				bool isEnabled5 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(62, 2, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateDeathObsidianFume: Error controlling ParticleSystem: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				instanceLog3.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			_spray = null;
			_sprayActive = false;
		}
	}

	private void HandleAttack()
	{
		if (!((UnityEngine.Object)(object)Plant != null))
		{
			return;
		}
		Board instance = Board.Instance;
		if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) == null)
		{
			return;
		}
		System.Collections.Generic.HashSet<Zombie> hashSet = new System.Collections.Generic.HashSet<Zombie>();
		int num = 0;
		int num2 = 0;
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies != null)
			{
				foreach (Zombie item in allZombies)
				{
					if (!((UnityEngine.Object)(object)item != null))
					{
						continue;
					}
					num++;
					try
					{
						if (item.isMindControlled)
						{
							hashSet.Add(item);
							num2++;
						}
					}
					catch (Exception ex)
					{
						ManualLogSource instanceLog = Core.InstanceLog;
						if (instanceLog != null)
						{
							bool isEnabled = true;
							BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(40, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] 检查僵尸魅惑状态失败: ");
								bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
							}
							instanceLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource instanceLog2 = Core.InstanceLog;
			if (instanceLog2 != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(40, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[UltimateDeathObsidianFume] 获取魅惑僵尸列表失败: ");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				instanceLog2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
		}
		_targets.Clear();
		int num3 = 0;
		int num4 = 0;
		foreach (Zombie item2 in hashSet)
		{
			if (!((UnityEngine.Object)(object)item2 == null) && (UnityEngine.Object)(object)Plant != null && !IsAirZombieSafe(item2) && item2.theZombieRow == ((Plant)Plant).thePlantRow)
			{
				_targets.Add(item2);
				num3++;
			}
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if (!hashSet.Contains(allZombie) && IsValidTarget(allZombie))
			{
				_targets.Add(allZombie);
				num4++;
			}
		}
		bool flag = false;
		foreach (Zombie target in _targets)
		{
			if ((UnityEngine.Object)(object)target == null)
			{
				continue;
			}
			bool flag2 = hashSet.Contains(target);
			bool flag3 = false;
			try
			{
				flag3 = target.isMindControlled;
			}
			catch
			{
			}
			if (flag2 | flag3)
			{
				if (flag3 && !flag2)
				{
					hashSet.Add(target);
				}
				bool flag4 = DamageMindControlled(target);
				flag |= flag4;
			}
			else
			{
				flag |= DamageNormal(target);
			}
		}
		if (flag)
		{
			try
			{
				GameAPP.PlaySound(UnityEngine.Random.RandomRangeInt(0, 3), 0.5f, 1f);
			}
			catch
			{
			}
		}
	}

	private bool DamageNormal(Zombie zombie)
	{
		bool result = false;
		try
		{
			zombie.BodyTakeDamage(600);
			result = true;
		}
		catch
		{
		}
		ZombieDecayStatus zombieDecayStatus = ZombieDecayStatus.From(zombie);
		if (zombieDecayStatus != null)
		{
			zombieDecayStatus.AddStacks(1);
		}
		TryApplyKnockback(zombie);
		TryHandleCharm(zombie);
		return result;
	}

	private bool DamageMindControlled(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		int zombieMaxToughness = GetZombieMaxToughness(zombie);
		int num = Mathf.Max(1, Mathf.RoundToInt((float)zombieMaxToughness * 0.1f));
		int num2 = (int)(zombie.theHealth + zombie.theFirstArmorHealth);
		int theFirstArmorHealth = zombie.theFirstArmorHealth;
		ManualLogSource instanceLog = Core.InstanceLog;
		if (instanceLog != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(58, 4, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] 攻击魅惑僵尸: 最大韧性=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(zombieMaxToughness);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 伤害=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 当前生命=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num2);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 护甲=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(theFirstArmorHealth);
			}
			instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		bool flag = false;
		try
		{
			if (zombie.theHealth + zombie.theFirstArmorHealth > 0)
			{
				flag = true;
				if (zombie.theFirstArmorHealth >= num)
				{
					zombie.theFirstArmorHealth -= num;
					instanceLog = Core.InstanceLog;
					if (instanceLog != null)
					{
						bool isEnabled2 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(41, 2, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[UltimateDeathObsidianFume] 扣除护甲: ");
							bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(num);
							bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(", 剩余护甲=");
							bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(zombie.theFirstArmorHealth);
						}
						instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
					}
				}
				else
				{
					int num3 = num - zombie.theFirstArmorHealth;
					zombie.theFirstArmorHealth = 0;
					zombie.theHealth = Math.Max(0L, zombie.theHealth - num3);
					instanceLog = Core.InstanceLog;
					if (instanceLog != null)
					{
						bool isEnabled3 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(49, 3, ref isEnabled3);
						if (isEnabled3)
						{
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("[UltimateDeathObsidianFume] 扣除护甲: ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(theFirstArmorHealth);
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", 扣除生命: ");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(num3);
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", 剩余生命=");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(zombie.theHealth);
						}
						instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
					}
				}
				if (zombie.theHealth < 0)
				{
					zombie.theHealth = 0L;
				}
				if (zombie.theFirstArmorHealth < 0)
				{
					zombie.theFirstArmorHealth = 0;
				}
				try
				{
					zombie.UpdateHealthText();
				}
				catch
				{
				}
				try
				{
					int num4 = (int)zombie.theHealth;
					zombie.theHealth = num4;
				}
				catch
				{
				}
				if (zombie.theHealth == 0L && zombie.theFirstArmorHealth == 0)
				{
					try
					{
						zombie.Die(2);
					}
					catch
					{
					}
				}
			}
			else
			{
				instanceLog = Core.InstanceLog;
				if (instanceLog != null)
				{
					bool isEnabled4 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(45, 0, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] 魅惑僵尸生命值已为0，无法造成伤害");
					}
					instanceLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		catch (Exception ex)
		{
			instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled5 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(59, 2, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateDeathObsidianFume] DamageMindControlled 修改生命值失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				instanceLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		int num5 = (int)(zombie.theHealth + zombie.theFirstArmorHealth);
		bool flag2 = num5 < num2;
		instanceLog = Core.InstanceLog;
		if (instanceLog != null)
		{
			bool isEnabled6 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(53, 3, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("[UltimateDeathObsidianFume] 伤害应用结果: 伤害前=");
				bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(num2);
				bepInExInfoLogInterpolatedStringHandler4.AppendLiteral(", 伤害后=");
				bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(num5);
				bepInExInfoLogInterpolatedStringHandler4.AppendLiteral(", 是否生效=");
				bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(flag2);
			}
			instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
		}
		if (flag)
		{
			instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled7 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(36, 0, ref isEnabled7);
				if (isEnabled7)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("[UltimateDeathObsidianFume] 触发致命打击判定");
				}
				instanceLog.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			TryApplyFatalStrike();
		}
		return flag2;
	}

	private bool IsValidTarget(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (IsAirZombieSafe(zombie))
		{
			return false;
		}
		if (zombie.theZombieRow != ((Plant)Plant).thePlantRow)
		{
			return false;
		}
		Transform axis = ((Entity)Plant).axis;
		Vector3 position;
		if (axis != null)
		{
			position = axis.position;
		}
		else
		{
			if (!(((Component)(object)Plant).transform != null))
			{
				return false;
			}
			position = ((Component)(object)Plant).transform.position;
		}
		Transform axis2 = ((Entity)zombie).axis;
		Vector3 position2;
		if (axis2 != null)
		{
			position2 = axis2.position;
		}
		else
		{
			if (!(((Component)(object)zombie).transform != null))
			{
				return false;
			}
			position2 = ((Component)(object)zombie).transform.position;
		}
		return position2.x > position.x;
	}

	private bool IsAirZombieSafe(Zombie zombie)
	{
		if (!_loggedAirZombieCheckError)
		{
			_loggedAirZombieCheckError = true;
			Core.InstanceLog?.LogWarning("[UltimateDeathObsidianFume] 已禁用 TypeMgr.IsAirZombie 调用以规避原生崩溃风险。");
		}
		return false;
	}

	private void TryApplyKnockback(Zombie zombie)
	{
		try
		{
			zombie.KnockBack(0.35f, (Zombie.KnockBackReason)2);
		}
		catch
		{
		}
	}

	private void TryHandleCharm(Zombie zombie)
	{
		ZombieDecayStatus zombieDecayStatus = ZombieDecayStatus.From(zombie);
		if (zombieDecayStatus == null)
		{
			return;
		}
		bool flag = zombieDecayStatus.Stacks > 50;
		bool flag2 = GetHealthRatio(zombie) <= 0.5f;
		if (flag || flag2)
		{
			if (TryCharmZombie(zombie))
			{
				TriggerCharmConversion(zombie);
			}
			else
			{
				TryExecuteUncharmable(zombie, zombieDecayStatus.Stacks);
			}
		}
	}

	private bool TryCharmZombie(Zombie zombie)
	{
		try
		{
			zombie.SetMindControl(0);
		}
		catch
		{
			return false;
		}
		return zombie.isMindControlled;
	}

	private void TryExecuteUncharmable(Zombie zombie, int stacks)
	{
		int num = (int)Math.Max(0L, zombie.theHealth + zombie.theFirstArmorHealth);
		int num2 = Math.Max(100, num / 600);
		if (stacks < num2)
		{
			return;
		}
		try
		{
			zombie.Die(2);
		}
		catch
		{
		}
	}

	private void TriggerCharmConversion(Zombie zombie)
	{
		Vector3 position = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
		SpawnDoomAndJalapeno(position, zombie.theZombieRow);
		SpawnReplacementZombie(zombie.theZombieRow, position.x, 227);
		SpawnReplacementZombie(zombie.theZombieRow, position.x, 213);
		try
		{
			zombie.Die(2);
		}
		catch
		{
		}
	}

	private void SpawnReplacementZombie(int row, float x, int zombieId)
	{
		try
		{
			Zombie val = CreateZombie.Instance.SetZombieWithMindControl(row, (ZombieType)zombieId, x, false);
			if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).GetComponent<DoomOnDeath>() == null)
			{
				((Component)(object)val).gameObject.AddComponent<DoomOnDeath>();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource instanceLog = Core.InstanceLog;
			if (instanceLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("SpawnReplacementZombie failed: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				instanceLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void TryApplyFatalStrike()
	{
		Board instance = Board.Instance;
		if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) == null)
		{
			return;
		}
		float num = (Lawnf.TravelAdvanced((AdvBuff)Core.BuffDecay) ? 0.05f : 0.05f);
		float num2 = (Lawnf.TravelAdvanced((AdvBuff)Core.BuffDecay) ? 0.1f : 0.05f);
		if (UnityEngine.Random.Range(0f, 1f) >= num)
		{
			return;
		}
		System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null)
			{
				list.Add(allZombie);
			}
		}
		foreach (Zombie item in list)
		{
			try
			{
				if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject != null && ((Component)(object)item).transform != null && ((Component)(object)item).gameObject.activeInHierarchy)
				{
					int zombieMaxToughness = GetZombieMaxToughness(item);
					int num3 = Mathf.Max(1, Mathf.RoundToInt((float)zombieMaxToughness * num2));
					try
					{
						item.BodyTakeDamage(num3);
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
	}

	private static int GetZombieMaxToughness(Zombie zombie)
	{
		return (int)Math.Max(1L, zombie.theMaxHealth + zombie.theFirstArmorMaxHealth);
	}

	private static float GetHealthRatio(Zombie zombie)
	{
		int zombieMaxToughness = GetZombieMaxToughness(zombie);
		return (float)Math.Max(0L, zombie.theHealth + zombie.theFirstArmorHealth) / (float)zombieMaxToughness;
	}

	private static void SpawnDoomAndJalapeno(Vector3 position, int row)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && !(((Component)(object)Board.Instance).gameObject == null) && ((Component)(object)Board.Instance).gameObject.activeInHierarchy)
		{
			_ = GameAPP.theGameStatus;
		}
	}

	internal static void TriggerDoomEffect(Vector3 position, int row)
	{
		SpawnDoomAndJalapeno(position, row);
	}
}
