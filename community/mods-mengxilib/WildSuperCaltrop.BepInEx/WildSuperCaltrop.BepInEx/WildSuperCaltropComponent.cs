using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace WildSuperCaltrop.BepInEx;

public class WildSuperCaltropComponent : MonoBehaviour
{
	private float _cornTimer = 3f;

	private float _killCarTimer;

	public Plant Plant => gameObject.GetComponent<Plant>();

	public int HitCount { get; set; }

	public WildSuperCaltropComponent()
		: base(ClassInjector.DerivedConstructorPointer<WildSuperCaltropComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public WildSuperCaltropComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		TryInit();
	}

	private void Start()
	{
		TryInit();
	}

	private void Update()
	{
		TrySpawnCornFromComponent();
		TryKillCarFromComponent();
	}

	private void TryInit()
	{
		try
		{
			Plant plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				plant.isShort = true;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 初始化失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void TrySpawnCornFromComponent()
	{
		try
		{
			Plant plant = Plant;
			if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).axis == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
			{
				return;
			}
			_cornTimer -= Time.deltaTime;
			if (!(_cornTimer <= 0f))
			{
				return;
			}
			_cornTimer = 3f;
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				bool flag = false;
				Vector3 position = ((Entity)plant).axis.position;
				foreach (Zombie item in instance.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == plant.thePlantRow && Mathf.Abs(((Component)(object)item).transform.position.x - position.x) <= 3f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
			}
			GameObject cornSquashPrefab = WildSuperCaltropPatches.GetCornSquashPrefab();
			if (!(cornSquashPrefab == null))
			{
				Vector3 position2 = ((Entity)plant).axis.position;
				Transform parent = ((Component)(object)((Entity)plant).board).transform;
				WildSuperCaltropPatches.SpawnLittleSquashInstance(cornSquashPrefab, position2, parent, plant, isBullet: false);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 组件生成玉米小窝失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void TryKillCarFromComponent()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant plant = Plant;
			if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).axis == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
			{
				return;
			}
			SuperCaltrop component = GetComponent<SuperCaltrop>();
			if ((UnityEngine.Object)(object)component == null || ((Entity)component).axis == null)
			{
				return;
			}
			_killCarTimer -= Time.deltaTime;
			if (!(_killCarTimer <= 0f))
			{
				return;
			}
			_killCarTimer = 0.05f;
			float num = ((Caltrop)component).range;
			if (num <= 0f)
			{
				num = 1f;
			}
			Vector2 point = ((((Entity)component).axis != null) ? ((Entity)component).axis.position : ((Entity)plant).axis.position);
			Vector2 size = new Vector3(num, 1f);
			LayerMask zombieLayer = ((Entity)component).zombieLayer;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(point, size, 0f, zombieLayer);
			if ((il2CppReferenceArray?.Length ?? 0) <= 0)
			{
				return;
			}
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if (item == null || !item.TryGetComponent<Zombie>(out var component2) || (UnityEngine.Object)(object)component2 == null || component2.theZombieRow != plant.thePlantRow)
				{
					continue;
				}
				bool flag = false;
				try
				{
					flag = TypeMgr.IsDriverZombie(component2.theZombieType);
				}
				catch
				{
				}
				if (flag && !component2.beforeDying)
				{
					try
					{
						component2.Die(0);
					}
					catch
					{
					}
					try
					{
						GameAPP.PlaySound(77, 0.5f, 1f);
					}
					catch
					{
					}
					try
					{
						((Entity)plant).TakeDamage(10, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
						break;
					}
					catch
					{
						break;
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
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 组件KillCar 异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
