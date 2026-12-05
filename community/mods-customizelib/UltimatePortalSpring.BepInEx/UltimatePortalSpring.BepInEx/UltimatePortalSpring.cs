using MidpointRounding = System.MidpointRounding;
using Nullable = System.Nullable;
using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using Il2CppSystem;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

public class UltimatePortalSpring : MonoBehaviour
{
	public static ID PlantID = ((ID)(1969));

	public static ID BulletID = ((ID)(1969));

	public static ID BombID = ((ID)(1969));

	public static ID DoomID = ((ID)(1970));

	public static GameObject target = null;

	public static GameObject hole = null;

	public bool registered = false;

	public float shootCountDown = 0f;

	public UltimateSpring plant => ((Component)this).gameObject.GetComponent<UltimateSpring>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("Shoot");
		Core.SetLayer(target.transform, "particle10");
		Core.SetLayer(hole.transform, "particle10");
	}

	public void Start()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && !((Object)(object)((Entity)plant).board == (Object)null) && !((Object)(object)TravelMgr.Instance == (Object)null) && ((Entity)plant).board.boardTag.rogueShooting)
		{
			TravelMgr.Instance.GetUltiBuff(CoreTools.GetUltiBuffByString("僵尸试图在火海中游泳"), false);
			InGameText.Instance.ShowText("In this mode, the Ultimate Fire God Black Hole Shroom auto-fires once charged", 3f, false, -400f);
		}
	}

	public void Update()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == (Object)null || (Object)(object)((Entity)plant).board == (Object)null)
		{
			return;
		}
		if (((Entity)plant).board.boardTag.rogueShooting)
		{
			((Plant)plant).thePlantAttackInterval = 1000000f;
			((Plant)plant).thePlantAttackCountDown = 1000000f;
		}
		if (!registered)
		{
			System.Func<string> func = () => $"{Math.Round(GetHoleTime(), 2, MidpointRounding.AwayFromZero)}";
			PlantExtensions.ClearAllText((Plant)(object)plant);
			PlantExtensions.RegisterText((Plant)(object)plant, Color.cyan, func, default);
			registered = true;
		}
		((Plant)plant).UpdateText();
		if (shootCountDown > 0f)
		{
			shootCountDown -= Time.deltaTime;
			if (shootCountDown <= 0f)
			{
				shootCountDown = 0f;
			}
			((Entity)plant).anim.ResetTrigger("shoot2");
		}
		if ((Object)(object)((Thrower)plant).ThrowerSearchZombie() == (Object)null)
		{
			((Entity)plant).anim.ResetTrigger("shoot");
		}
	}

	public float GetHoleTime()
	{
		return 2.5f * (1f + 0.1f * ((MelonFume)plant).timer);
	}

	public void PortalShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, ((ID)(BulletID)), (BulletMoveWay)8, false);
		Plant val2 = ((Thrower)plant).FindUmbrella(((Vector2)(((Plant)plant).shoot.position)));
		if ((Object)(object)val2 != (Object)null)
		{
			val.ThrowTo(val2, new Il2CppSystem.Nullable<Vector2>(((Vector2)(((Plant)plant).shoot.position))), new Il2CppSystem.Nullable<float>());
		}
		else if ((Object)(object)((Plant)plant).targetZombie != (Object)null && (Object)(object)((Plant)plant).targetZombie.col != (Object)null)
		{
			val.ThrowTo(((Plant)plant).targetZombie, new Il2CppSystem.Nullable<Vector2>(((Vector2)(((Plant)plant).shoot.position))), new Il2CppSystem.Nullable<float>(((Thrower)plant).flightTime));
		}
		else if (((Entity)plant).board.gridSystem != null)
		{
			BoardGrid grid = ((Entity)plant).board.gridSystem.GetGrid(((Entity)plant).board.columnNum - 1, ((Plant)plant).thePlantRow);
			if (grid != null)
			{
				val.SetSpeed(((Vector2)(((Plant)plant).shoot.position)), Vector2.zero, grid.Position, ((Thrower)plant).flightTime);
			}
		}
		val.targetPlant = val2;
		val.Damage = ((Plant)plant).attackDamage;
		val.fromType = ((Plant)plant).thePlantType;
		if (((Plant)plant).melonSputter)
		{
			val.melonSputter = true;
		}
		if ((int)((Plant)plant).PumpkinType == 1352)
		{
			((Thrower)plant).MelonShoot();
		}
		ExtensionData.SetData((Component)(object)val, "UltimatePortalSpring_HoleTime", (object)GetHoleTime());
		((MelonFume)plant).timer = 0f;
		((Plant)plant).targetZombie = null;
		Extensions.StartCoroutine((MonoBehaviour)(object)this, ResetCharge());
		GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
	}

	public IEnumerator ResetCharge()
	{
		yield return (object)new WaitForSeconds(1.5f);
		if ((Object)(object)plant != (Object)null)
		{
			((Entity)plant).anim.SetTrigger("charge");
		}
	}

	public void PortalShootByMouse()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, Mouse.Instance.GetRowFromY(((Plant)plant).cannonTarget.x, ((Plant)plant).cannonTarget.y), ((ID)(BulletID)), (BulletMoveWay)8, false);
		if (!((Object)(object)val == (Object)null))
		{
			val.SetSpeed(((Vector2)(((Plant)plant).shoot.position)), Vector2.zero, ((Vector2)(((Plant)plant).cannonTarget)), 1.5f);
			val.melonSputter = ((Plant)plant).melonSputter;
			val.fromType = ((Plant)plant).thePlantType;
			ExtensionData.SetData((Component)(object)val, "UltimatePortalSpring_HoleTime", (object)GetHoleTime());
			((MelonFume)plant).timer = 0f;
			val.Damage = ((Plant)plant).attackDamage;
			val.Damage *= 2;
			Extensions.StartCoroutine((MonoBehaviour)(object)this, ResetCharge());
			if (((Entity)plant).board.boardTag.rogueShooting)
			{
				shootCountDown = 2f;
			}
		}
	}

	public void SetShootTarget(Vector2 position)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)plant).theStatus == 17)
		{
			((Entity)plant).anim.SetTrigger("shoot2");
			((Plant)plant).cannonTarget = ((Vector2)(position));
		}
	}

	static UltimatePortalSpring()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
