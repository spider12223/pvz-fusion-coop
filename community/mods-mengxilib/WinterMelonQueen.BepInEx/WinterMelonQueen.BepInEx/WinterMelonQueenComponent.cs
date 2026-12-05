using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WinterMelonQueen.BepInEx;

public class WinterMelonQueenComponent : MonoBehaviour
{
	private WinterMelon _plant;

	private float _lastAttackTime;

	private const float ATTACK_INTERVAL = 0.375f;

	private const int FREEZE_VALUE = 10;

	private const float DAMAGE_MULTIPLIER_PER_ULTIMATE = 0.5f;

	private WinterMelon Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<WinterMelon>();
			}
			return _plant;
		}
	}

	public WinterMelonQueenComponent()
		: base(ClassInjector.DerivedConstructorPointer<WinterMelonQueenComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public WinterMelonQueenComponent(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		TryInitialize();
	}

	private void Start()
	{
		TryInitialize();
	}

	private void Update()
	{
		try
		{
			WinterMelon plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && !((Plant)plant).isCrashed && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				UpdateAttackDamage(plant);
				float time = Time.time;
				if (time - _lastAttackTime >= 0.375f)
				{
					TryAttack(plant);
					_lastAttackTime = time;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] Update失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void TryInitialize()
	{
		try
		{
			WinterMelon plant = Plant;
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			((Plant)plant).thePlantType = (PlantType)1770;
			if (((Plant)plant).thePlantMaxHealth < 1000)
			{
				((Plant)plant).thePlantMaxHealth = 1000;
			}
			if (((Plant)plant).thePlantHealth < 1000)
			{
				((Plant)plant).thePlantHealth = 1000;
			}
			if (((Plant)plant).shoot == null && ((Component)(object)plant).transform != null)
			{
				Transform transform = FindChildIgnoreCase(((Component)(object)plant).transform, "Shoot");
				if (transform == null)
				{
					transform = FindChildIgnoreCase(((Component)(object)plant).transform, "shoot");
				}
				if (transform != null)
				{
					((Plant)plant).shoot = transform;
				}
				else
				{
					((Plant)plant).shoot = ((Component)(object)plant).transform;
				}
			}
			_lastAttackTime = Time.time;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 初始化失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void UpdateAttackDamage(WinterMelon plant)
	{
		try
		{
			int ultimatePlantTypeCount = GetUltimatePlantTypeCount();
			float num = 1f + (float)ultimatePlantTypeCount * 0.5f;
			int attackDamage = Mathf.RoundToInt(80f * num);
			((Plant)plant).attackDamage = attackDamage;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(15, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 更新攻击力失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private int GetUltimatePlantTypeCount()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return 0;
			}
			System.Collections.Generic.HashSet<PlantType> hashSet = new System.Collections.Generic.HashSet<PlantType>();
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			for (int i = 0; i < allPlants.Count; i++)
			{
				try
				{
					Plant val = allPlants[i];
					if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType != 1770)
					{
						Il2CppSystem.Collections.Generic.List<PlantType> ultimatePlants = Lawnf.GetUltimatePlants();
						if (ultimatePlants != null && ultimatePlants.Contains(val.thePlantType))
						{
							hashSet.Add(val.thePlantType);
						}
					}
				}
				catch
				{
				}
			}
			return hashSet.Count;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 获取究极植物数量失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return 0;
		}
	}

	private void TryAttack(WinterMelon plant)
	{
		try
		{
			Zombie val = FindGroundTarget();
			if (!((UnityEngine.Object)(object)val == null))
			{
				ShootBullet(plant, val);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 攻击失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private Zombie FindGroundTarget()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllZombies(false) == null)
			{
				return null;
			}
			Zombie result = null;
			float num = float.MaxValue;
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			for (int i = 0; i < allZombies.Count; i++)
			{
				try
				{
					Zombie val = allZombies[i];
					if (!((UnityEngine.Object)(object)val == null) && val.theHealth > 0 && !val.beforeDying && !val.isMindControlled && !TypeMgr.IsAirZombie(val.theZombieType) && ((Component)(object)val).transform != null)
					{
						float x = ((Component)(object)val).transform.position.x;
						if (x < num)
						{
							num = x;
							result = val;
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 寻找目标失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}

	private void ShootBullet(WinterMelon plant, Zombie target)
	{
		try
		{
			if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return;
			}
			if (((Plant)plant).shoot == null)
			{
				TryInitialize();
				if (((Plant)plant).shoot == null)
				{
					return;
				}
			}
			Vector3 position = ((Plant)plant).shoot.position;
			int thePlantRow = ((Plant)plant).thePlantRow;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, thePlantRow, (BulletType)60, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = ((Plant)plant).attackDamage;
				val.targetZombie = target;
				val.from = (Plant)(object)plant;
				val.melonSputter = true;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 发射子弹失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildIgnoreCase(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		try
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child != null && string.Equals(child.name, name, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
				if (child != null)
				{
					Transform transform = FindChildIgnoreCase(child, name);
					if (transform != null)
					{
						return transform;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
