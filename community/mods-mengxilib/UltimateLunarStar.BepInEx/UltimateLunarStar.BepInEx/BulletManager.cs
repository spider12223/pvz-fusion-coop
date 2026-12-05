using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public static class BulletManager
{
	private class BulletInfo
	{
		public Bullet bullet;

		public float createTime;

		public BulletInfo(Bullet bullet)
		{
			this.bullet = bullet;
			createTime = Time.time;
		}
	}

	private const int MAX_BULLET_COUNT = 200;

	private const int CLEANUP_EXCESS = 50;

	private static readonly List<BulletInfo> _activeBullets = new List<BulletInfo>();

	private static float _lastCleanupTime = 0f;

	private const float CLEANUP_INTERVAL = 0.5f;

	private static int _lastUpdateFrame = -1;

	private static float _lastForceCleanupTime = 0f;

	public static void RegisterBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < _activeBullets.Count; i++)
			{
				if ((UnityEngine.Object)(object)_activeBullets[i].bullet == (UnityEngine.Object)(object)bullet)
				{
					return;
				}
			}
			_activeBullets.Add(new BulletInfo(bullet));
			if (_activeBullets.Count > 200)
			{
				CleanupOldBullets();
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 注册子弹失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public static void UnregisterBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			for (int num = _activeBullets.Count - 1; num >= 0; num--)
			{
				if ((UnityEngine.Object)(object)_activeBullets[num].bullet == null || (UnityEngine.Object)(object)_activeBullets[num].bullet == (UnityEngine.Object)(object)bullet)
				{
					_activeBullets.RemoveAt(num);
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 注销子弹失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public static void Update()
	{
		int frameCount = Time.frameCount;
		if (frameCount == _lastUpdateFrame)
		{
			return;
		}
		_lastUpdateFrame = frameCount;
		if (Time.time - _lastCleanupTime < 0.5f)
		{
			return;
		}
		_lastCleanupTime = Time.time;
		try
		{
			float time = Time.time;
			for (int num = _activeBullets.Count - 1; num >= 0; num--)
			{
				BulletInfo bulletInfo = _activeBullets[num];
				if ((UnityEngine.Object)(object)bulletInfo.bullet == null || ((Component)(object)bulletInfo.bullet).gameObject == null || !((Component)(object)bulletInfo.bullet).gameObject.activeInHierarchy)
				{
					_activeBullets.RemoveAt(num);
				}
				else if (time - bulletInfo.createTime > 10f)
				{
					try
					{
						bulletInfo.bullet.Die();
					}
					catch
					{
					}
					_activeBullets.RemoveAt(num);
				}
				else
				{
					try
					{
						Vector3 position = ((Component)(object)bulletInfo.bullet).transform.position;
						if (position.x > 30f || position.x < -15f || position.y > 15f || position.y < -15f)
						{
							try
							{
								bulletInfo.bullet.Die();
							}
							catch
							{
							}
							_activeBullets.RemoveAt(num);
						}
					}
					catch
					{
						_activeBullets.RemoveAt(num);
					}
				}
			}
			if (_activeBullets.Count > 200)
			{
				CleanupOldBullets();
			}
			if (time - _lastForceCleanupTime >= 10f)
			{
				_lastForceCleanupTime = time;
				ForceCleanupAllBullets();
			}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 子弹管理器更新失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void CleanupOldBullets()
	{
		try
		{
			List<BulletInfo> list = new List<BulletInfo>();
			for (int i = 0; i < _activeBullets.Count; i++)
			{
				BulletInfo bulletInfo = _activeBullets[i];
				if ((UnityEngine.Object)(object)bulletInfo.bullet != null && ((Component)(object)bulletInfo.bullet).gameObject != null)
				{
					list.Add(bulletInfo);
				}
			}
			list.Sort((BulletInfo a, BulletInfo b) => a.createTime.CompareTo(b.createTime));
			int num = 150;
			int num2 = list.Count - num;
			if (num2 <= 0)
			{
				return;
			}
			for (int num3 = 0; num3 < num2 && num3 < list.Count; num3++)
			{
				BulletInfo bulletInfo2 = list[num3];
				if ((UnityEngine.Object)(object)bulletInfo2.bullet != null && ((Component)(object)bulletInfo2.bullet).gameObject != null)
				{
					try
					{
						bulletInfo2.bullet.Die();
					}
					catch
					{
					}
				}
			}
			for (int num4 = _activeBullets.Count - 1; num4 >= 0; num4--)
			{
				BulletInfo bulletInfo3 = _activeBullets[num4];
				if ((UnityEngine.Object)(object)bulletInfo3.bullet == null || ((Component)(object)bulletInfo3.bullet).gameObject == null || !((Component)(object)bulletInfo3.bullet).gameObject.activeInHierarchy)
				{
					_activeBullets.RemoveAt(num4);
				}
			}
			if (num2 <= 10)
			{
				return;
			}
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExDebugLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 清理了 ");
					bepInExDebugLogInterpolatedStringHandler.AppendFormatted(num2);
					bepInExDebugLogInterpolatedStringHandler.AppendLiteral(" 个旧子弹，当前子弹数: ");
					bepInExDebugLogInterpolatedStringHandler.AppendFormatted(_activeBullets.Count);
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 清理旧子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public static int GetBulletCount()
	{
		int num = 0;
		for (int i = 0; i < _activeBullets.Count; i++)
		{
			BulletInfo bulletInfo = _activeBullets[i];
			if ((UnityEngine.Object)(object)bulletInfo.bullet != null && ((Component)(object)bulletInfo.bullet).gameObject != null && ((Component)(object)bulletInfo.bullet).gameObject.activeInHierarchy)
			{
				num++;
			}
		}
		return num;
	}

	public static void ForceCleanupAllBullets()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < _activeBullets.Count; i++)
			{
				if ((UnityEngine.Object)(object)_activeBullets[i].bullet != null && ((Component)(object)_activeBullets[i].bullet).gameObject != null && ((Component)(object)_activeBullets[i].bullet).gameObject.activeInHierarchy)
				{
					num++;
				}
			}
			if (!((float)num >= 160f))
			{
				return;
			}
			Il2CppArrayBase<Bullet> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Bullet>(true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				return;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			float time = Time.time;
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Bullet val = componentsInChildren[j];
				if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || (int)val.theBulletType != 507 || (int)val.fromType != 5083)
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				BulletInfo bulletInfo = null;
				for (int k = 0; k < _activeBullets.Count; k++)
				{
					if ((UnityEngine.Object)(object)_activeBullets[k].bullet == (UnityEngine.Object)(object)val)
					{
						flag2 = true;
						bulletInfo = _activeBullets[k];
						break;
					}
				}
				if (!flag2)
				{
					flag = true;
					num4++;
				}
				else
				{
					if (bulletInfo != null && time - bulletInfo.createTime > 10f)
					{
						flag = true;
					}
					if (!((Component)(object)val).gameObject.activeInHierarchy)
					{
						flag = true;
						num3++;
					}
					if (!flag)
					{
						try
						{
							Vector3 position = ((Component)(object)val).transform.position;
							if (position.x > 30f || position.x < -15f || position.y > 15f || position.y < -15f)
							{
								flag = true;
								num5++;
							}
						}
						catch
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					try
					{
						val.Die();
						num2++;
					}
					catch
					{
					}
				}
			}
			for (int num6 = _activeBullets.Count - 1; num6 >= 0; num6--)
			{
				BulletInfo bulletInfo2 = _activeBullets[num6];
				if ((UnityEngine.Object)(object)bulletInfo2.bullet == null || ((Component)(object)bulletInfo2.bullet).gameObject == null || !((Component)(object)bulletInfo2.bullet).gameObject.activeInHierarchy)
				{
					_activeBullets.RemoveAt(num6);
				}
			}
			if (num2 <= 5)
			{
				return;
			}
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(56, 5, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 强制清理了 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个子弹（未注册:");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num4);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 隐藏:");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num3);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 超出边界:");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num5);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("），当前注册数: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(_activeBullets.Count);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 强制清理子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
