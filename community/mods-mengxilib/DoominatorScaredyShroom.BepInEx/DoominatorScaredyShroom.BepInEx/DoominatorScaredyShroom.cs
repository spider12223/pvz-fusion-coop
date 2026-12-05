using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace DoominatorScaredyShroom.BepInEx;

public class DoominatorScaredyShroom : MonoBehaviour
{
	public IceScaredyShroom plant => gameObject.GetComponent<IceScaredyShroom>();

	public DoominatorScaredyShroom()
		: base(ClassInjector.DerivedConstructorPointer<DoominatorScaredyShroom>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DoominatorScaredyShroom(IntPtr pointer)
		: base(pointer)
	{
	}

	public void AnimDoom()
	{
		if (!((UnityEngine.Object)(object)plant == null) && ((Plant)plant).thePlantHealth > 0)
		{
			int ashDamage = Mathf.Max(1, ((Plant)plant).thePlantHealth);
			TriggerDoomFieldBurst((Plant)(object)plant, ashDamage);
			int a = (int)((float)((Plant)plant).thePlantHealth / 0.8f);
			((Plant)plant).thePlantHealth = Mathf.Min(a, 20000);
			((Plant)plant).UpdateText();
		}
	}

	public static void TriggerDoomFieldBurst(Plant plant, int ashDamage)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		ashDamage = Mathf.Max(1, ashDamage);
		Board val = (((UnityEngine.Object)(object)((Entity)plant).board != null) ? ((Entity)plant).board : Board.Instance);
		try
		{
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			int thePlantColumn = plant.thePlantColumn;
			int thePlantRow = plant.thePlantRow;
			Vector2 vector = new Vector2(Lawnf.GetBoxXFromColumn(thePlantColumn), Lawnf.GetBoxYFromRow(thePlantRow, 5));
			try
			{
				ScreenShake.TriggerShake(0.22f);
			}
			catch
			{
			}
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(25, (Vector3)vector, thePlantRow, true);
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			catch
			{
			}
			List<Zombie> zombieArray = val.zombieArray;
			if (zombieArray == null)
			{
				return;
			}
			for (int i = 0; i < zombieArray.Count; i++)
			{
				Zombie val2 = zombieArray[i];
				if (!((UnityEngine.Object)(object)val2 == null) && !val2.beforeDying)
				{
					try
					{
						val2.BodyTakeDamage(ashDamage);
					}
					catch
					{
					}
					try
					{
						val2.AddfreezeLevel(1000, 0);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(51, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[DoominatorScaredyShroom] TriggerDoomFieldBurst 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public void SuperAnimShoot()
	{
		Transform transform = ((Component)(object)plant).transform.Find("Shoot");
		CreateBullet.Instance.SetBullet(transform.position.x + 0.1f, transform.position.y, ((Plant)plant).thePlantRow, (BulletType)100, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
		GameAPP.PlaySound(68, 0.5f, 1f);
	}
}
