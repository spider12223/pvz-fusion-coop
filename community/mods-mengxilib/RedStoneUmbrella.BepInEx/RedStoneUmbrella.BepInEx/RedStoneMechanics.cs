using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

public static class RedStoneMechanics
{
	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	private static class PlantTakeDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Invalid comparison between Unknown and I4
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Invalid comparison between Unknown and I4
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance == null || damage <= 0)
			{
				return true;
			}
			if ((int)__instance.thePlantType == 5121 && !_isSharingDamage)
			{
				_isSharingDamage = true;
				try
				{
					damage = Math.Min(damage, 8000);
					Plant[] array = UnityEngine.Object.FindObjectsOfType<Plant>();
					int num = 0;
					foreach (Plant val in array)
					{
						if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 5121 && val.thePlantHealth > 0)
						{
							num++;
						}
					}
					if (num <= 1)
					{
						return true;
					}
					int num2 = Mathf.Max(1, Mathf.CeilToInt((float)damage / (float)num));
					foreach (Plant val2 in array)
					{
						if ((UnityEngine.Object)(object)val2 != null && (int)val2.thePlantType == 5121 && val2.thePlantHealth > 0)
						{
							val2.thePlantHealth = Math.Max(0, val2.thePlantHealth - num2);
							val2.UpdateText();
						}
					}
					return false;
				}
				finally
				{
					_isSharingDamage = false;
				}
			}
			if ((int)__instance.thePlantType != 5123)
			{
				return true;
			}
			RedStoneUmbrellaComponent component = ((Component)(object)__instance).GetComponent<RedStoneUmbrellaComponent>();
			if (component == null)
			{
				return true;
			}
			if (Time.time - component.WindowStart >= 1f)
			{
				component.WindowStart = Time.time;
				component.DamageInWindow = 0;
			}
			int a = Mathf.Min(damage, 1000);
			int num3 = 1000 - component.DamageInWindow;
			if (num3 <= 0)
			{
				damage = 0;
				return true;
			}
			damage = Mathf.Min(a, num3);
			component.DamageInWindow += damage;
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	private static class PlantCrashedPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
		{
			if (!((UnityEngine.Object)(object)__instance == null))
			{
				return !IsRedStonePlant(__instance);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	private static class PlantDiePatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance, Plant.DieReason reason)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5122)
			{
				ExplodeRepeater(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(RedEmeraldUmbrella), "Block")]
	private static class BlockBulletPatch
	{
		[HarmonyPrefix]
		private static void Prefix(RedEmeraldUmbrella __instance, Bullet bullet)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)bullet == null)
			{
				return;
			}
			if ((int)((Plant)__instance).thePlantType == 5123)
			{
				RedStoneUmbrellaComponent component = ((Component)(object)__instance).GetComponent<RedStoneUmbrellaComponent>();
				if (component != null)
				{
					component.StoredEnergy += Mathf.Max(0, bullet._damage);
				}
			}
			PlantType thePlantType = ((Plant)__instance).thePlantType;
			if (((int)thePlantType == 923 || (int)thePlantType == 5123) && UnityEngine.Random.value <= 0.01f && ((Entity)__instance).axis != null)
			{
				Lawnf.SetDroppedCard((Vector2)((Entity)__instance).axis.position, (PlantType)5121, 0);
			}
		}
	}

	[HarmonyPatch(typeof(SuperUmbrella), "BlockEffect")]
	private static class BlockZombiePatch
	{
		[HarmonyPostfix]
		private static void Postfix(SuperUmbrella __instance, Zombie zombie)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && (int)((Plant)__instance).thePlantType == 5123)
			{
				RedStoneUmbrellaComponent component = ((Component)(object)__instance).GetComponent<RedStoneUmbrellaComponent>();
				if (!(component == null) && !(component.StoredEnergy <= 0f))
				{
					int num = Mathf.RoundToInt(component.StoredEnergy);
					component.StoredEnergy = 0f;
					zombie.BodyTakeDamage(num);
				}
			}
		}
	}

	private static bool _isSharingDamage;

	public static bool IsRedStonePlant(Plant p)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p == null)
		{
			return false;
		}
		PlantType thePlantType = p.thePlantType;
		if ((int)thePlantType != 5121 && (int)thePlantType != 5122)
		{
			return (int)thePlantType == 5123;
		}
		return true;
	}

	public static void CastSuper(Plant plant)
	{
		if (!((UnityEngine.Object)(object)plant == null) && !(((Entity)plant).axis == null) && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			HealMagnetChain(plant);
			ConvertLowHpZombiesNear(plant, 3.5f);
			plant.flashCountDown = 0f;
		}
	}

	private static void HealMagnetChain(Plant source)
	{
		if ((UnityEngine.Object)(object)source == null)
		{
			return;
		}
		try
		{
			List<Plant> plants = MagnetSystem.GetPlants(source);
			if (plants == null)
			{
				return;
			}
			for (int i = 0; i < plants.Count; i++)
			{
				Plant val = plants[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && val.thePlantHealth > 0)
				{
					val.Recover(999999f, (DamageType)0, true, false);
				}
			}
		}
		catch
		{
		}
	}

	private static void ConvertLowHpZombiesNear(Plant source, float radius)
	{
		if (((Entity)source).axis == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		foreach (Collider2D item in Physics2D.OverlapCircleAll(((Entity)source).axis.position, radius, ((Entity)source).zombieLayer))
		{
			if (item == null)
			{
				continue;
			}
			Zombie component = item.GetComponent<Zombie>();
			if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled)
			{
				int num = (int)(component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth);
				int num2 = (int)(component.theMaxHealth + component.theFirstArmorMaxHealth + component.theSecondArmorMaxHealth);
				if (num2 > 0 && num * 2 < num2)
				{
					int theZombieRow = component.theZombieRow;
					int value = (((UnityEngine.Object)(object)Mouse.Instance != null) ? Mouse.Instance.GetColumnFromX(((Component)(object)component).transform.position.x) : 0);
					value = Mathf.Clamp(value, 0, Board.Instance.columnNum - 1);
					component.Die(2);
					CreatePlant.Instance.SetPlant(value, theZombieRow, (PlantType)5122, (Plant)null, default(Vector2), false, true, (Plant)null);
				}
			}
		}
	}

	public static void ExplodeRepeater(Plant repeater)
	{
		if ((((UnityEngine.Object)(object)repeater != null) ? ((Entity)repeater).axis : null) == null)
		{
			return;
		}
		Vector3 position = ((Entity)repeater).axis.position;
		try
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(position: new Vector3(position.x + 0.3f, position.y, position.z), original: GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(2)], rotation: Quaternion.identity);
			BombCherry val = ((gameObject != null) ? gameObject.GetComponent<BombCherry>() : null);
			if (val != null)
			{
				val.bombRow = repeater.thePlantRow;
				try
				{
					Type type = ((object)val).GetType();
					BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
					FieldInfo fieldInfo;
					if ((fieldInfo = type.GetField("explodeDamage", bindingAttr)) == null)
					{
						fieldInfo = type.GetField("<explodeDamage>k__BackingField", bindingAttr) ?? type.GetField("_explodeDamage", bindingAttr);
					}
					FieldInfo fieldInfo2 = fieldInfo;
					if (fieldInfo2 != null)
					{
						if (fieldInfo2.FieldType == typeof(int))
						{
							fieldInfo2.SetValue(val, 0);
						}
						else if (fieldInfo2.FieldType == typeof(float))
						{
							fieldInfo2.SetValue(val, 0f);
						}
					}
					else
					{
						PropertyInfo property = type.GetProperty("explodeDamage", bindingAttr);
						if (property != null && property.CanWrite)
						{
							if (property.PropertyType == typeof(int))
							{
								property.SetValue(val, 0);
							}
							else if (property.PropertyType == typeof(float))
							{
								property.SetValue(val, 0f);
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(40, 0.3f, 1f);
		}
		catch
		{
		}
		foreach (Collider2D item in Physics2D.OverlapCircleAll(position, 1.6f, ((Entity)repeater).zombieLayer))
		{
			if (!(item == null))
			{
				Zombie component = item.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying)
				{
					component.BodyTakeDamage(2000);
				}
			}
		}
		for (int i = 0; i < 3; i++)
		{
			CreateItem instance = CreateItem.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.SetCoin(repeater.thePlantColumn, repeater.thePlantRow, 34, 0, default(Vector3), false);
			}
		}
	}
}
