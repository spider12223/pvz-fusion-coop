using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateIceTallNut.BepInEx;

public class UltimateIceTallNutBehaviour : MonoBehaviour
{
	private const int HealthVisualTierMid = 32000;

	private const int HealthVisualTierHigh = 64000;

	private static readonly string[] ShootTransformNames = new string[5] { "Shoot", "shoot", "FirePos", "firepos", "ShootPoint" };

	private float _volleyTimer;

	private float _periodicTimer;

	private int _pendingPeas;

	private float _nextPeaTime;

	private float _ultimateEndTime;

	private float _nextUltimateBurstTime;

	private Animator _animator;

	private Transform _tnf1;

	private Transform _tnf2;

	private Transform _tnf3;

	private int _lastHealthVisualTier;

	private float _auraColdTimer;

	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	public UltimateIceTallNutBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<UltimateIceTallNutBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateIceTallNutBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		TryAssignShoot();
		_animator = GetComponentInChildren<Animator>(includeInactive: true);
		TryCacheHealthVisualNodes();
		_lastHealthVisualTier = -1;
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		SuperSnowGatling val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5150 || ((Plant)val).isCrashed || ((Plant)val).thePlantHealth <= 0)
		{
			return;
		}
		UpdateHealthVisuals(((Plant)val).thePlantHealth);
		float deltaTime = Time.deltaTime;
		_periodicTimer += deltaTime;
		if (_periodicTimer >= 30f)
		{
			_periodicTimer = 0f;
			TryPeriodicSelfHeal();
		}
		_auraColdTimer += deltaTime;
		if (_auraColdTimer >= 0.2f)
		{
			_auraColdTimer = 0f;
			TryApplyColdAura3x3(val);
		}
		if (_pendingPeas > 0 && Time.time >= _nextPeaTime)
		{
			SpawnOneSnowPea();
			_pendingPeas--;
			_nextPeaTime = Time.time + 0.066f;
		}
		if (Time.time < _ultimateEndTime && Time.time >= _nextUltimateBurstTime)
		{
			for (int i = 0; i < 2; i++)
			{
				SpawnOneSnowPea(slightSpread: true);
			}
			_nextUltimateBurstTime += 0.02f;
		}
		_volleyTimer += deltaTime;
		if (!(_volleyTimer < 2f) && HasZombieAheadOnRow())
		{
			_volleyTimer = 0f;
			StartVolleyAnimationOnly();
		}
	}

	public void OnAnimShootFromAnimation()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		SuperSnowGatling val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5150 || ((Plant)val).isCrashed || ((Plant)val).thePlantHealth <= 0)
		{
			return;
		}
		_pendingPeas = 6;
		_nextPeaTime = Time.time;
		if (!(UnityEngine.Random.Range(0f, 100f) < Core.GetUltimateTriggerChancePercent()))
		{
			return;
		}
		_ultimateEndTime = Time.time + 5f;
		_nextUltimateBurstTime = Time.time;
		try
		{
			((Plant)val).Recover(1500f, (DamageType)0, true, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 大招自愈：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void StartVolleyAnimationOnly()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			Animator animator = _animator;
			if (animator != null)
			{
				animator.SetTrigger("Shoot");
			}
		}
		catch
		{
		}
	}

	private void TryPeriodicSelfHeal()
	{
		SuperSnowGatling val = plant;
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		try
		{
			((Plant)val).Recover(4500f, (DamageType)0, true, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 周期回复：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void TryApplyColdAura3x3(SuperSnowGatling p)
	{
		Board board = ((Entity)p).board;
		if ((((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		int thePlantColumn = ((Plant)p).thePlantColumn;
		int thePlantRow = ((Plant)p).thePlantRow;
		try
		{
			foreach (Zombie item in ((Entity)p).board.zombieArray)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				try
				{
					if (item.Alive && Mathf.Abs(item.theZombieRow - thePlantRow) <= 1 && Mathf.Abs(item.Column - thePlantColumn) <= 1)
					{
						item.SetCold(3f, 1, false);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 寒冷光环：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void SpawnOneSnowPea(bool slightSpread = false)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		SuperSnowGatling val = plant;
		if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)((Entity)val).board == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return;
		}
		Vector3 position = ((((Plant)val).shoot != null) ? ((Plant)val).shoot : ((Component)(object)val).transform).position;
		if (slightSpread)
		{
			position.y += UnityEngine.Random.Range(-0.08f, 0.08f);
		}
		try
		{
			BulletType volleyBulletType = UltimateIceTallNutPatches.GetVolleyBulletType(val);
			Bullet val2 = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)val).thePlantRow, volleyBulletType, (BulletMoveWay)0, false);
			if (!((UnityEngine.Object)(object)val2 == null))
			{
				val2.Damage = Mathf.Max(1, Core.GetVolleyAttackDamage());
				val2.from = (Plant)(object)val;
				val2.fromType = ((Plant)val).thePlantType;
				val2.theBulletRow = ((Plant)val).thePlantRow;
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 发弹：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private bool HasZombieAheadOnRow()
	{
		SuperSnowGatling val = plant;
		bool flag;
		if ((UnityEngine.Object)(object)val == null)
		{
			flag = false;
		}
		else
		{
			Board board = ((Entity)val).board;
			flag = (((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) != null;
		}
		if (!flag || ((Entity)val).axis == null)
		{
			return false;
		}
		float x = ((Entity)val).axis.position.x;
		try
		{
			foreach (Zombie item in ((Entity)val).board.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.Alive && !(((Entity)item).axis == null) && item.theZombieRow == ((Plant)val).thePlantRow && ((Entity)item).axis.position.x > x + 0.05f)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void UpdateHealthVisuals(int health)
	{
		if (!(_tnf1 == null) || !(_tnf2 == null) || !(_tnf3 == null))
		{
			int num = ((health >= 64000) ? 1 : ((health < 32000) ? 3 : 2));
			if (num != _lastHealthVisualTier)
			{
				_lastHealthVisualTier = num;
				SetTnfActive(_tnf1, num == 1);
				SetTnfActive(_tnf2, num == 2);
				SetTnfActive(_tnf3, num == 3);
			}
		}
	}

	private static void SetTnfActive(Transform t, bool on)
	{
		if (t == null)
		{
			return;
		}
		try
		{
			if (t.gameObject.activeSelf != on)
			{
				t.gameObject.SetActive(on);
			}
		}
		catch
		{
		}
	}

	private void TryCacheHealthVisualNodes()
	{
		try
		{
			_tnf1 = FindChildRecursiveByName(transform, "tnf1");
			_tnf2 = FindChildRecursiveByName(transform, "tnf2");
			_tnf3 = FindChildRecursiveByName(transform, "tnf3");
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 血量外观节点：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildRecursiveByName(Transform root, string name)
	{
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!(child == null))
			{
				if (string.Equals(child.name, name, StringComparison.Ordinal))
				{
					return child;
				}
				Transform transform = FindChildRecursiveByName(child, name);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	private void TryAssignShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			SuperSnowGatling val = plant;
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5150 || ((Plant)val).shoot != null)
			{
				return;
			}
			string[] shootTransformNames = ShootTransformNames;
			foreach (string n in shootTransformNames)
			{
				Transform transform = base.transform.FindChild(n);
				if (transform != null)
				{
					((Plant)val).shoot = transform;
					return;
				}
			}
			Transform transform2 = FindChildRecursive(base.transform, ShootTransformNames);
			if (transform2 != null)
			{
				((Plant)val).shoot = transform2;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 发射点：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildRecursive(Transform root, string[] names)
	{
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child == null)
			{
				continue;
			}
			foreach (string b in names)
			{
				if (string.Equals(child.name, b, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
			}
			Transform transform = FindChildRecursive(child, names);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
