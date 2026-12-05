using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace JalaFireGatling;

public class JalaFireGatlingComponent : MonoBehaviour
{
	public Transform mainShoot;

	public Transform subShoot;

	internal float lastAutoShootTime;

	private const float StaggerInterval = 0.07f;

	public SnowPeaShooter plant => gameObject.GetComponent<SnowPeaShooter>();

	public JalaFireGatlingComponent(nint ptr)
		: base(ptr)
	{
	}

	public void StaggerMainBullets(SnowPeaShooter shooter, int extraCount, int damage, BulletType bulletType, BulletMoveWay moveWay)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (extraCount > 0)
			{
				this.StartCoroutine(Co_StaggerMainBullets(shooter, extraCount, damage, bulletType, moveWay));
			}
		}
		catch
		{
		}
	}

	private IEnumerator Co_StaggerMainBullets(SnowPeaShooter shooter, int extraCount, int damage, BulletType bulletType, BulletMoveWay moveWay)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		CreateBullet create = CreateBullet.Instance;
		if ((UnityEngine.Object)(object)create == null || mainShoot == null)
		{
			yield break;
		}
		for (int i = 0; i < extraCount; i++)
		{
			yield return new WaitForSeconds(0.07f);
			Bullet val = create.SetBullet(mainShoot.position.x, mainShoot.position.y, ((Plant)shooter).thePlantRow, bulletType, moveWay, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = damage;
				val.fromType = ((Plant)shooter).thePlantType;
			}
		}
	}

	public void StaggerOneSubBullet(SnowPeaShooter shooter, int damage)
	{
		try
		{
			this.StartCoroutine(Co_StaggerOneSubBullet(shooter, damage));
		}
		catch
		{
		}
	}

	private IEnumerator Co_StaggerOneSubBullet(SnowPeaShooter shooter, int damage)
	{
		yield return new WaitForSeconds(0.07f);
		CreateBullet instance = CreateBullet.Instance;
		if (!((UnityEngine.Object)(object)instance == null) && !(subShoot == null))
		{
			Bullet val = instance.SetBullet(subShoot.position.x, subShoot.position.y, ((Plant)shooter).thePlantRow, (BulletType)180, (BulletMoveWay)3, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = damage;
				val.fromType = ((Plant)shooter).thePlantType;
			}
		}
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).thePlantType == 5089)
			{
				_ = GameAPP.theGameStatus;
			}
		}
		catch
		{
		}
	}

	private void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			Transform transform = ((Component)(object)plant).transform.Find("GatlingPea_head");
			if (transform == null && ((Component)(object)plant).transform.childCount > 0)
			{
				Transform child = ((Component)(object)plant).transform.GetChild(0);
				if (child != null)
				{
					transform = child.Find("GatlingPea_head");
				}
			}
			if (transform != null)
			{
				mainShoot = transform.Find("Shoot");
				if (mainShoot != null)
				{
					((Plant)plant).shoot = mainShoot;
				}
				Transform transform2 = transform.Find("HypnoGatling_14");
				if (transform2 != null)
				{
					subShoot = transform2.Find("Shoot1");
				}
			}
			if (subShoot == null)
			{
				subShoot = mainShoot;
				Core.Instance?.Log.LogWarning("JalaFireGatling: 未找到 HypnoGatling_14/Shoot1，使用主炮 Shoot 作为副炮发射点。");
			}
			Core.Instance?.Log.LogInfo("JalaFireGatlingComponent.Awake: mainShoot=" + ((mainShoot != null) ? mainShoot.name : "null") + ", subShoot=" + ((subShoot != null) ? subShoot.name : "null"));
		}
		catch (Exception t)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatlingComponent.Awake 出错: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public bool HasBuffRage()
	{
		try
		{
			return Core.BuffRageId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffRageId);
		}
		catch
		{
			return false;
		}
	}

	public bool HasBuffStarFire()
	{
		try
		{
			return Core.BuffStarFireId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffStarFireId);
		}
		catch
		{
			return false;
		}
	}
}
