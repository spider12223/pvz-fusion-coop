using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Apocastar;

public class ApocastarComponent : MonoBehaviour
{
	public static int PlantID;

	public System.Collections.Generic.List<Transform> listShoot = new System.Collections.Generic.List<Transform>();

	public float freezeInterval = 1f;

	public int freezeAmount = 25;

	private float lastFreezeTime;

	public UltimateStar plant => gameObject.GetComponent<UltimateStar>();

	public ApocastarComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	static ApocastarComponent()
	{
		PlantID = 821;
		ClassInjector.RegisterTypeInIl2Cpp<ApocastarComponent>();
	}

	private void Awake()
	{
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler;
		for (int i = 1; i <= 5; i++)
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.FindChild($"Shoot{i}");
			if (transform != null)
			{
				listShoot.Add(transform);
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 找到射击点 Shoot");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(i);
				}
				logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		ManualLogSource logger2 = Core.Instance.Logger;
		bool isEnabled2 = true;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled2);
		if (isEnabled2)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 总共找到 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(listShoot.Count);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个射击点");
		}
		logger2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private void Update()
	{
		if (HasZombiesOnField() && Time.time - lastFreezeTime >= freezeInterval)
		{
			FreezeAllZombies();
			lastFreezeTime = Time.time;
		}
	}

	public void AnimShoot()
	{
		try
		{
			if (!HasZombiesOnField())
			{
				Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: 场上没有僵尸，跳过攻击");
				return;
			}
			Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: AnimShoot方法被调用");
			foreach (Transform item in listShoot)
			{
				if (!(item != null))
				{
					continue;
				}
				Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(item.position.x + 0.1f, item.position.y, ((Plant)plant).thePlantRow, (BulletType)39, (BulletMoveWay)3, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.Damage = ((Plant)plant).attackDamage;
					ManualLogSource logger = Core.Instance.Logger;
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 发射子弹，伤害: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(val.Damage);
					}
					logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					Board.Instance.CreateUltimateMateorite();
					Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: CreateUltimateMateorite调用成功");
				}
				else
				{
					Core.Instance.Logger.LogError("Apocastar植物BepInEx版本: Board.Instance为null，无法创建陨石");
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger2 = Core.Instance.Logger;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(51, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: CreateUltimateMateorite调用失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
				ManualLogSource logger3 = Core.Instance.Logger;
				bool isEnabled3 = true;
				bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 异常详情: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
				}
				logger3.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: AnimShoot方法执行完成");
		}
		catch (Exception ex2)
		{
			ManualLogSource logger4 = Core.Instance.Logger;
			bool isEnabled4 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(39, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Apocastar植物BepInEx版本: AnimShoot方法执行失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			logger4.LogError(bepInExErrorLogInterpolatedStringHandler2);
			ManualLogSource logger5 = Core.Instance.Logger;
			bool isEnabled5 = true;
			bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled5);
			if (isEnabled5)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Apocastar植物BepInEx版本: 异常详情: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2);
			}
			logger5.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}

	private bool HasZombiesOnField()
	{
		try
		{
			Board instance = Board.Instance;
			Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Zombie val = list._items[i];
				if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy)
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 检查僵尸失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			return false;
		}
	}

	private void FreezeAllZombies()
	{
		try
		{
			Board instance = Board.Instance;
			Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
			if (list == null)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				Zombie val = list._items[i];
				if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy)
				{
					val.AddfreezeLevel(freezeAmount, 0);
					val.SetFreeze(5f, 0);
					num++;
				}
			}
			if (num > 0)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 给 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个僵尸添加了 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(freezeAmount);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 点冻结值");
				}
				logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger2 = Core.Instance.Logger;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 冻结僵尸失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	public void MyAnimShoot()
	{
		AnimShoot();
	}
}
