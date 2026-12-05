using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class UltimateLunarStarComponent : MonoBehaviour
{
	private UltimateStar _plant;

	private float _attackTimer;

	private const float BASE_ATTACK_INTERVAL = 1.5f;

	private const int BASE_DAMAGE = 200;

	private const int BULLET_COUNT = 5;

	private const int BULLET_COUNT_BUFF1 = 15;

	private const float MAGNET_DAMAGE_BOOST_PER_PLANT = 0.08f;

	private const int LIGHT_LEVEL_DAMAGE_BOOST = 50;

	private bool _hasBuff1;

	private bool _hasBuff2;

	private float _lastBuffCheckTime;

	private const float BUFF_CHECK_INTERVAL = 0.2f;

	private int _currentLightLevel;

	private float _lastLightLevelCheckTime;

	private const float LIGHT_LEVEL_CHECK_INTERVAL = 0.1f;

	private Animator _cachedAnimator;

	private System.Collections.Generic.List<Transform> _cachedShootPoints;

	private bool _shootPointsInitialized;

	private float _lastZombieCheckTime;

	private const float ZOMBIE_CHECK_INTERVAL = 0.3f;

	private bool _cachedHasZombies;

	private bool _attackIntervalInitialized;

	private UltimateStar Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<UltimateStar>();
			}
			return _plant;
		}
	}

	public UltimateLunarStarComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateLunarStarComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateLunarStarComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				((Plant)Plant).attackDamage = 200;
				((Plant)Plant).thePlantAttackInterval = 1.5f;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] Awake失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void Start()
	{
		try
		{
			if (!((UnityEngine.Object)(object)Plant != null))
			{
				return;
			}
			((Plant)Plant).thePlantAttackInterval = 1.5f;
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExDebugLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] Start: 设置攻击间隔为 ");
					bepInExDebugLogInterpolatedStringHandler.AppendFormatted(1.5f);
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral(" 秒");
				}
				log.LogDebug(bepInExDebugLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] Start失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void Update()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		try
		{
			if (!_attackIntervalInitialized && (UnityEngine.Object)(object)Plant != null)
			{
				float thePlantAttackInterval = ((Plant)Plant).thePlantAttackInterval;
				if (Mathf.Abs(thePlantAttackInterval - 1.5f) > 0.01f)
				{
					((Plant)Plant).thePlantAttackInterval = 1.5f;
					Core instance = Core.Instance;
					if (instance != null)
					{
						ManualLogSource log = instance.Log;
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExDebugLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(44, 2, ref isEnabled);
						if (isEnabled)
						{
							bepInExDebugLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] Update: 修正攻击间隔为 ");
							bepInExDebugLogInterpolatedStringHandler.AppendFormatted(1.5f);
							bepInExDebugLogInterpolatedStringHandler.AppendLiteral(" 秒（原值: ");
							bepInExDebugLogInterpolatedStringHandler.AppendFormatted(thePlantAttackInterval);
							bepInExDebugLogInterpolatedStringHandler.AppendLiteral("）");
						}
						log.LogDebug(bepInExDebugLogInterpolatedStringHandler);
					}
				}
				_attackIntervalInitialized = true;
			}
			float time = Time.time;
			if (time - _lastBuffCheckTime >= 0.2f)
			{
				_lastBuffCheckTime = time;
				CheckBuffs();
			}
			if (time - _lastLightLevelCheckTime >= 0.1f)
			{
				_lastLightLevelCheckTime = time;
				UpdateLightLevel();
			}
			_attackTimer += Time.deltaTime;
			float num = (_hasBuff2 ? 0.5f : 1.5f);
			bool flag = false;
			if (_hasBuff1 || _currentLightLevel >= 1)
			{
				flag = _attackTimer >= num;
			}
			else
			{
				if (time - _lastZombieCheckTime >= 0.3f)
				{
					_lastZombieCheckTime = time;
					_cachedHasZombies = HasZombiesOnScreen();
				}
				if (_cachedHasZombies && _attackTimer >= num)
				{
					flag = true;
				}
			}
			if (flag)
			{
				_attackTimer = 0f;
				PerformAttack();
			}
			if (Core.GlobalLunarStarBombCooldown > 0f)
			{
				Core.GlobalLunarStarBombCooldown -= Time.deltaTime;
				if (Core.GlobalLunarStarBombCooldown < 0f)
				{
					Core.GlobalLunarStarBombCooldown = 0f;
				}
			}
			else if (Core.GlobalLunarStarBombCooldown <= 0f)
			{
				float globalLunarStarBombCooldown = Core.GlobalLunarStarBombCooldown;
				Core.GlobalLunarStarBombCooldown = 15f;
				if (Core.GlobalLunarStarBombCooldown >= 14.85f)
				{
					SummonLunarStarBomb();
				}
				else
				{
					Core.GlobalLunarStarBombCooldown = globalLunarStarBombCooldown;
				}
			}
			BulletManager.Update();
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] Update失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CheckBuffs()
	{
		try
		{
			_hasBuff1 = Core.Buff1Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff1Id);
			_hasBuff2 = Core.Buff2Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2Id);
		}
		catch
		{
			_hasBuff1 = false;
			_hasBuff2 = false;
		}
	}

	private void UpdateLightLevel()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant != null)
			{
				_currentLightLevel = ((Plant)Plant).currentLightLevel;
			}
		}
		catch
		{
			_currentLightLevel = 0;
		}
	}

	private bool HasZombiesOnScreen()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return false;
			}
			int count = zombieArray.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = zombieArray[i];
				if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void PerformAttack()
	{
		if ((UnityEngine.Object)(object)Plant == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		try
		{
			PlayShootAnimation();
			int num = (_hasBuff1 ? 15 : 5);
			int magnetCount = ((Plant)Plant).magnetCount;
			float num2 = 1f + (float)magnetCount * 0.08f;
			int num3 = _currentLightLevel * 50;
			int damage = Mathf.RoundToInt((200f + (float)num3) * num2);
			System.Collections.Generic.List<Transform> shootPoints = GetShootPoints();
			for (int i = 0; i < num; i++)
			{
				Transform shootPoint = shootPoints[i % shootPoints.Count];
				CreateBulletInstance(damage, shootPoint);
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 执行攻击失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void PlayShootAnimation()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant == null || ((Component)(object)Plant).gameObject == null)
			{
				return;
			}
			if (_cachedAnimator == null)
			{
				_cachedAnimator = ((Component)(object)Plant).gameObject.GetComponent<Animator>();
			}
			if (!(_cachedAnimator != null))
			{
				return;
			}
			int num = 2;
			_cachedAnimator.SetLayerWeight(num, 1f);
			_cachedAnimator.Play("shoot", num, 0f);
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExDebugLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 植物 ");
					bepInExDebugLogInterpolatedStringHandler.AppendFormatted(((Component)(object)Plant).gameObject.name);
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral(" 播放shoot层动画");
				}
				log.LogDebug(bepInExDebugLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 播放shoot动画失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private float GetShootDirection(Transform shootPoint)
	{
		if (shootPoint == null)
		{
			return 0f;
		}
		return shootPoint.name switch
		{
			"Shoot1" => 90f, 
			"Shoot2" => 225f, 
			"Shoot3" => 180f, 
			"Shoot4" => 0f, 
			"Shoot5" => 315f, 
			_ => shootPoint.eulerAngles.z, 
		};
	}

	[HideFromIl2Cpp]
	private System.Collections.Generic.List<Transform> GetShootPoints()
	{
		if (_shootPointsInitialized && _cachedShootPoints != null)
		{
			return _cachedShootPoints;
		}
		if (_cachedShootPoints == null)
		{
			_cachedShootPoints = new System.Collections.Generic.List<Transform>();
		}
		else
		{
			_cachedShootPoints.Clear();
		}
		try
		{
			if ((UnityEngine.Object)(object)Plant == null || ((Component)(object)Plant).gameObject == null)
			{
				_shootPointsInitialized = true;
				return _cachedShootPoints;
			}
			for (int i = 1; i <= 5; i++)
			{
				Transform transform = ((Component)(object)Plant).transform.Find($"Shoot{i}");
				if (transform != null)
				{
					_cachedShootPoints.Add(transform);
				}
			}
			if (_cachedShootPoints.Count == 0 && ((Entity)Plant).axis != null)
			{
				_cachedShootPoints.Add(((Entity)Plant).axis);
				Core.Instance?.Log.LogWarning("[UltimateLunarStar] 未找到Shoot点，使用axis作为后备");
			}
			_shootPointsInitialized = true;
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 获取Shoot点失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).axis != null)
			{
				_cachedShootPoints.Add(((Entity)Plant).axis);
			}
			_shootPointsInitialized = true;
		}
		return _cachedShootPoints;
	}

	private void CreateBulletInstance(int damage, Transform shootPoint = null)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return;
		}
		if (shootPoint == null)
		{
			shootPoint = ((Entity)Plant).axis;
		}
		if (shootPoint == null)
		{
			return;
		}
		try
		{
			Vector3 position = shootPoint.position;
			int thePlantRow = ((Plant)Plant).thePlantRow;
			Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow, (BulletType)507, (BulletMoveWay)3, false);
			if (!((UnityEngine.Object)(object)val != null))
			{
				return;
			}
			val.Damage = damage;
			val.fromType = (PlantType)5083;
			val.from = (Plant)(object)Plant;
			try
			{
				Patches.SafeInitBullet(val);
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 初始化普通子弹失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			float shootDirection = GetShootDirection(shootPoint);
			if (((Component)(object)val).transform != null)
			{
				((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, shootDirection);
			}
		}
		catch (Exception ex2)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 创建子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void SummonLunarStarBomb(int lightLevel = -1, bool ignoreCooldown = false)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (!ignoreCooldown && Core.GlobalLunarStarBombCooldown < 13.5f))
		{
			return;
		}
		try
		{
			int lightLevel2 = ((lightLevel >= 0) ? lightLevel : _currentLightLevel);
			if ((UnityEngine.Object)(object)((Entity)Plant).board != null)
			{
				try
				{
					if ((UnityEngine.Object)(object)Lunar.Instance == null || ((Component)(object)Lunar.Instance).gameObject == null || !((Component)(object)Lunar.Instance).gameObject.activeInHierarchy)
					{
						LunarCabbage.CreateLunar(((Entity)Plant).board);
						Core.Instance?.Log.LogDebug("[UltimateLunarStar] 召唤月亮");
					}
					else
					{
						Core.Instance?.Log.LogDebug("[UltimateLunarStar] 场上已存在月亮，跳过召唤");
					}
				}
				catch
				{
				}
			}
			if (Core.LunarStarBombPrefab != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.LunarStarBombPrefab, new Vector3(-5f, 15f, 0f), Quaternion.identity, ((Component)(object)((Entity)Plant).board).transform);
				gameObject.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
				LunarStarBombBehaviour lunarStarBombBehaviour = gameObject.GetComponent<LunarStarBombBehaviour>();
				if (lunarStarBombBehaviour == null)
				{
					lunarStarBombBehaviour = gameObject.AddComponent<LunarStarBombBehaviour>();
				}
				Vector2 randomTargetPosition = GetRandomTargetPosition();
				lunarStarBombBehaviour.Init(this, lightLevel2, randomTargetPosition);
			}
			if (Core.GlobalLunarStarBombCooldown < 15f)
			{
				Core.GlobalLunarStarBombCooldown = 15f;
			}
			PlaySummonAnimationOnAllPlants();
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 召唤月神流星失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void PlaySummonAnimationOnAllPlants()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			int count = allPlants.Count;
			for (int i = 0; i < count; i++)
			{
				Plant val = allPlants[i];
				if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy || (int)val.thePlantType != 5083)
				{
					continue;
				}
				try
				{
					Animator component = ((Component)(object)val).gameObject.GetComponent<Animator>();
					if (!(component != null))
					{
						continue;
					}
					int num = 1;
					component.SetLayerWeight(num, 1f);
					component.Play("summon", num, 0f);
					Core instance = Core.Instance;
					if (instance != null)
					{
						ManualLogSource log = instance.Log;
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExDebugLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExDebugLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 植物 ");
							bepInExDebugLogInterpolatedStringHandler.AppendFormatted(((Component)(object)val).gameObject.name);
							bepInExDebugLogInterpolatedStringHandler.AppendLiteral(" 播放summon层动画");
						}
						log.LogDebug(bepInExDebugLogInterpolatedStringHandler);
					}
				}
				catch (Exception ex)
				{
					Core instance2 = Core.Instance;
					if (instance2 != null)
					{
						ManualLogSource log2 = instance2.Log;
						bool isEnabled2 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 播放summon动画失败: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Core instance3 = Core.Instance;
			if (instance3 != null)
			{
				ManualLogSource log3 = instance3.Log;
				bool isEnabled3 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 播放summon动画失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private Vector2 GetRandomTargetPosition()
	{
		Vector2 result;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return new Vector2(0f, 0f);
			}
			Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
			Zombie val = null;
			float num = float.MaxValue;
			Vector2 vector = (((UnityEngine.Object)(object)Plant != null && ((Component)(object)Plant).transform != null) ? new Vector2(((Component)(object)Plant).transform.position.x, ((Component)(object)Plant).transform.position.y) : new Vector2(0f, 0f));
			foreach (Zombie item in componentsInChildren)
			{
				if (!((UnityEngine.Object)(object)item == null) && ((Component)(object)item).gameObject.activeInHierarchy && !item.isMindControlled && !item.beforeDying)
				{
					Vector2 vector2;
					try
					{
						vector2 = ((!(item.col != null) || !(item.col.bounds.size.sqrMagnitude > 0f)) ? new Vector2(((Component)(object)item).transform.position.x, ((Component)(object)item).transform.position.y) : new Vector2(item.col.bounds.center.x, item.col.bounds.center.y));
					}
					catch
					{
						vector2 = new Vector3(((Component)(object)item).transform.position.x, ((Component)(object)item).transform.position.y);
					}
					float num2 = vector2.x - vector.x;
					float num3 = vector2.y - vector.y;
					float num4 = num2 * num2 + num3 * num3;
					if (num4 < num)
					{
						num = num4;
						val = item;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				try
				{
					if (val.col != null && val.col.bounds.size.sqrMagnitude > 0f)
					{
						return new Vector2(val.col.bounds.center.x, val.col.bounds.center.y);
					}
					return new Vector2(((Component)(object)val).transform.position.x, ((Component)(object)val).transform.position.y);
				}
				catch
				{
					return new Vector2(((Component)(object)val).transform.position.x, ((Component)(object)val).transform.position.y);
				}
			}
			int num5 = UnityEngine.Random.Range(0, Board.Instance.columnNum);
			int num6 = UnityEngine.Random.Range(0, Board.Instance.rowNum);
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(num5);
			float boxYFromRow = Mouse.Instance.GetBoxYFromRow(num6);
			return new Vector2(boxXFromColumn, boxYFromRow);
		}
		catch
		{
			result = new Vector2(0f, 0f);
		}
		return result;
	}

	public void UseUltimateSkill()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			if (Board.Instance.theMoney >= 1000)
			{
				Board instance = Board.Instance;
				instance.theMoney -= 1000;
				int lightLevel = (_hasBuff1 ? 4 : 3);
				SummonLunarStarBomb(lightLevel);
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log = instance2.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 使用大招失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
