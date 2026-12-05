using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

[HarmonyPatch(typeof(CornFume))]
public static class CornFumePatch
{
	[HarmonyPatch("AnimShoot")]
	[HarmonyPrefix]
	public static bool PreAnimShoot(CornFume __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(UltimateCornFume.PlantID)))
		{
			if ((float)((Plant)__instance).thePlantHealth < (float)((Plant)__instance).thePlantMaxHealth * 0.15f)
			{
				return false;
			}
			List<Zombie> zombies = __instance.GetZombies();
			if (zombies.Count > 0)
			{
				var enumerator = zombies.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Zombie current = enumerator.Current;
					Vector3 position = ((Plant)__instance).shoot.position;
					BulletType val = (BulletType)55;
					bool flag = (int)((Plant)__instance).PotType == 978;
					if (Random.Range(1, 101) <= (flag ? 50 : 25))
					{
						val = ((ID)(UltimateCornFume.BulletID));
					}
					Bullet val2 = CreateBullet.Instance.SetBullet(position.x, position.y, current.theZombieRow, val, (BulletMoveWay)8, false);
					val2.Damage = ((Plant)__instance).attackDamage;
					val2.fromType = ((Plant)__instance).thePlantType;
					val2.ThrowTo(current, new Nullable<Vector2>(), Il2CppExtensions.GetNullable<float>(1.5f));
				}
				GameAPP.PlaySound(106, 0.5f, 1f);
				((Plant)__instance).thePlantHealth = ((Plant)__instance).thePlantHealth - (CoreTools.TravelAdvanced("尸愁之路II") ? 10 : 30);
				((Plant)__instance).FlashOnce();
				((Plant)__instance).UpdateText();
				((Plant)__instance).attributeCountdown = 2f;
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("GetZombies")]
	[HarmonyPrefix]
	public static bool PreGetZombies(CornFume __instance, ref List<Zombie> __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(UltimateCornFume.PlantID)))
		{
			__result = new List<Zombie>();
			Zombie val = default;
			foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)((Entity)__instance).axis).transform.position)), CoreTools.ColumnX * 3.7f, LayerMask.GetMask(new string[1] { "Zombie" })))
			{
				if (CoreTools.IsObjExist((Component)(object)item) && ((Component)item).TryGetComponent<Zombie>(out val) && CoreTools.IsObjExist((Component)(object)val) && ((Plant)__instance).SearchUniqueZombie(val) && Mathf.Abs(((Plant)__instance).thePlantRow - val.theZombieRow) <= 1)
				{
					__result.Add(val);
				}
			}
			return false;
		}
		return true;
	}
}
