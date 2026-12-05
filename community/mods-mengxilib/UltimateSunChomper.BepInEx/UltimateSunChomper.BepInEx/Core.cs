using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateSunChomper.BepInEx;

[BepInPlugin("wuxuanmengxi.ultimatesunchomper", "终焉级圣樱战神", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5247;

	public const int CherryWarGodID = 903;

	public const int SunNutEmperorID = 963;

	public const int SunNutID = 905;

	public const bool StrictImmunity = false;

	internal static readonly EffectType[] PlantDebuffs;

	internal static int PendingSaintStacks;

	public const int BulletID = 5247;

	public const float ScaleValue = 0.36f;

	public const int SunCherryDamage = 9000;

	public const int MaxOnField = 1;

	public const int Toughness = 32000;

	public const int DamageLimitPerHit = 200;

	public const int AttackDamage = 16000;

	public const float AttackInterval = 1.75f;

	public const float Cooldown = 20f;

	public const int SunCost = 900;

	public const int ClickSunCost = 400;

	public const int MaxSacredDevour = 50;

	public const float SacredDevourMeleeBonus = 0.1f;

	public const float SacredDevourDamageReduce = 0.015f;

	public const int InjuredSunDrop = 50;

	public const float SelfHealBonus = 3f;

	public const int CherryExplodeHeal = 2000;

	public const float OverhealDecayRatio = 0.1f;

	public const float BiteRange = 2.5f;

	public const float SacredGuardDamageFactor = 5f;

	public const float SacredGuardDuration = 5f;

	public const float SacredGuardCD = 5f;

	public const int SacredGuardBossCrushCost = 3;

	public const float SwallowInterval = 15f;

	public const float SwallowDigestTime = 5f;

	internal new static ManualLogSource Log;

	internal static AssetBundle Bundle;

	internal static GameObject BigCherrySunNutPrefab;

	internal static GameObject BulletPrefab;

	public const bool VerboseLog = false;

	public const float KnockBackDistance = 2f;

	public const float KnockBackImmunePush = 0.5f;

	public const float KnockBackImmunePushInterval = 0.5f;

	private static readonly System.Collections.Generic.Dictionary<Type, bool> KnockBackOverrideCache;

	private static readonly System.Collections.Generic.Dictionary<int, float> LastImmunePushTime;

	public static int TraitFinalWillID;

	public static int TraitBigStomachID;

	public const string AlmanacText = "What is that? This body of holy light and explosions looks like... a war god from legend!\n\n<color=#3D1400>Authors:</color><color=red>梧萱梦汐X、星星之a-星a</color>\n<color=#3D1400>Fusion recipe:</color><color=red>Ultimate Cherry War God + Ultimate Sun Emperor Fruit / Sun Emperor Fruit</color>\n<color=#3D1400>Toughness:</color><color=red>32000</color>, damage capped at <color=red>200</color>\n<color=#3D1400>Damage:</color><color=red>16000</color> (bite) / <color=red>1.75 s</color>\n<color=#3D1400>Seed slot:</color>Sun <color=red>900</color>, cooldown <color=red>20</color> s\n<color=#3D1400>Property:</color><color=red>Tall</color>\n\n<color=#3D1400>[Traits]</color>\n<color=red>① At most 1 on the field.</color>\n<color=red>② Immune to crushing and knockback. Forced crushing consumes its Devour stacks and grants 5 s of invincibility;</color>\n<color=red>drops 50 sun each time it takes damage; self-heal amount +300%;</color>\n<color=red>immune to non-physical explosions; when hit by a cherry bomb effect, heals 2000 (and takes reduced damage);</color>\n<color=red>immune to all effects except buffs.</color>\n<color=red>③ HP can exceed toughness with no cap; the excess drains at 10% of toughness per second.</color>\n<color=red>④ Clicking costs 400 sun, then:</color>\n<color=red>· Restores HP equal to 3× its toughness</color>\n<color=red>· Spawns 1 Giant Sacred Cherry Nut in front</color>\n<color=red>Giant Sacred Cherry Nut: rolls straight right; damage = creator's attack / 0.02 s;</color>\n<color=red>each tile crossed releases a sun cherry bomb effect at 5× attack;</color>\n<color=red>⑤ Bites zombies within 2.5 tiles ahead: deals damage equal to (2 × Devour)% of the zombie's toughness, and instantly kills zombies with less HP than itself. Against Leader / Boss / vehicle zombies it instead deals 0.2× its current HP as damage (no instant kill). Then restores HP equal to the damage dealt, and spits 25 Holy-Light Cherries.</color>\n<color=red>Holy-Light Cherry: deals 9000 damage, 1.5-tile radius splash without falloff, plus true damage equal to 30% of current sun.</color>\n<color=red>⑥ Every 15 s grants a Swallow effect, once per use. The bite changes to swallowing all non-Leader zombies within 3 tiles ahead, and deals 5 bite checks to Leader zombies; restores 9× toughness HP and gains 1 Devour stack;</color>\n<color=red>⑦ Sacred Guard: whenever it takes 5× toughness damage or lethal damage, spawns a Giant Sacred Cherry Nut in front, granting 5 s of immunity to all damage with HP at least 1. 5 s cooldown. Each trigger consumes 1 Devour stack (including the first); cannot trigger at 0 stacks. When hit by a boss-level forced crush, consumes up to 3 Devour stacks to be immune to that crush and gains 5 s of invincibility.</color>\n<color=red>Devour: ① Up to 50 stacks. Initial stacks depend on the plants consumed in fusion: Sun Emperor Fruit 10; Ultimate Sun Emperor Fruit 15.</color>\n<color=red>② Each Devour stack increases its self-heal and attack by 10%, and grants 1.5% damage reduction.</color>\n<color=red>③ Each Swallow grants 1 extra stack.</color>\n\n<color=#3D1400>Buff 1 Final Will·Sacred Cherry:</color><color=red>Removes the planting cap and grants 15% damage reduction.</color>\n<color=#3D1400>Buff 2 Sacred Cherry Big Stomach:</color><color=red>Swallow digestion time reduced to 5 s; healing ×3.</color>\n\n<color=#3D1400>The Terminal-Class Sacred Cherry War God is the champion of an eating contest. A diary page slapped on the table: \"Honestly it's not that much trouble, since my big brother Sun Emperor Fruit helps me digest.\" The organizers found the two brothers. \"If you want to find me, you'd better find proof that I ate something.\" Sun Emperor Fruit glanced down and said so. \"If you want to call him a cheater, you'll have to beat me first.\" The War God opened his mouth and sat down beside them.</color>";

	internal static bool IsAllowedEffect(EffectType t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		int num = (int)t;
		if (num != 104 && num != 106)
		{
			return num == 107;
		}
		return true;
	}

	public static int CalcInitialSaintStacks(int boardParentType, int cardParentType)
	{
		int result = 0;
		if (boardParentType == 963 || cardParentType == 963)
		{
			result = 15;
		}
		else if (boardParentType == 905 || cardParentType == 905)
		{
			result = 10;
		}
		return result;
	}

	internal static int ConsumePendingSaintStacks()
	{
		int pendingSaintStacks = PendingSaintStacks;
		PendingSaintStacks = 0;
		return pendingSaintStacks;
	}

	public static bool IsTraitFinalWillUnlocked()
	{
		try
		{
			if (TraitFinalWillID <= 0)
			{
				return false;
			}
			return Lawnf.TravelUltimate((UltiBuff)TraitFinalWillID);
		}
		catch
		{
			return false;
		}
	}

	internal static void LogV(string msg)
	{
	}

	internal static bool IsKnockBackImmune(Zombie z)
	{
		try
		{
			if (z == null)
			{
				return false;
			}
			Type type = ((object)z).GetType();
			if (KnockBackOverrideCache.TryGetValue(type, out var value))
			{
				return value;
			}
			bool flag = false;
			try
			{
				MethodInfo method = type.GetMethod("KnockBack", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
				{
					typeof(float),
					typeof(Zombie.KnockBackReason)
				}, null);
				if (method != null && method.DeclaringType != null)
				{
					flag = method.DeclaringType != typeof(Zombie);
				}
			}
			catch
			{
			}
			if (!flag)
			{
				try
				{
					MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
					foreach (MethodInfo methodInfo in methods)
					{
						if (!(methodInfo.Name != "KnockBack") && !(methodInfo.DeclaringType == null) && methodInfo.DeclaringType != typeof(Zombie))
						{
							flag = true;
							break;
						}
					}
				}
				catch
				{
				}
			}
			KnockBackOverrideCache[type] = flag;
			LogV($"[圣樱战神] 击退判定：{type.Name}.KnockBack 覆写={flag}（true=原生空实现，走兜底位移）");
			return flag;
		}
		catch
		{
			return false;
		}
	}

	internal static void SetUncrashable(Plant p)
	{
		try
		{
			if (p != null && !p.uncrashable)
			{
				p.uncrashable = true;
			}
		}
		catch
		{
		}
	}

	internal static void PushZombieRight(Zombie z, float distance)
	{
		try
		{
			if (z == null || distance == 0f)
			{
				return;
			}
			int instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
			float time = Time.time;
			if (!LastImmunePushTime.TryGetValue(instanceID, out var value) || !(time - value < 0.5f))
			{
				if (LastImmunePushTime.Count > 256)
				{
					LastImmunePushTime.Clear();
				}
				LastImmunePushTime[instanceID] = time;
				Transform transform = ((((Entity)z).axis != null) ? ((Entity)z).axis : ((Component)(object)z).transform);
				if (!(transform == null))
				{
					transform.Translate(distance, 0f, 0f);
					z.AdjustPosition(transform.position);
				}
			}
		}
		catch
		{
		}
	}

	internal static void KnockBackZombie(Zombie z, float distance = 2f)
	{
		if (z != null)
		{
			try
			{
				z.KnockBack(distance, (Zombie.KnockBackReason)2);
			}
			catch
			{
			}
			if (IsKnockBackImmune(z))
			{
				PushZombieRight(z, 0.5f);
			}
		}
	}

	public override void Load()
	{
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		Log = base.Log;
		Log.LogInfo("[圣樱战神] 插件加载中...");
		HarmonyLib.Harmony harmony = HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		try
		{
			System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
			foreach (MethodBase patchedMethod in harmony.GetPatchedMethods())
			{
				list.Add((patchedMethod.DeclaringType?.Name ?? "?") + "." + patchedMethod.Name);
			}
			list.Sort();
			Log.LogInfo("[圣樱战神] Harmony 已补丁 " + list.Count + " 个方法：" + string.Join(", ", list.ToArray()));
		}
		catch (Exception ex)
		{
			Log.LogWarning("[圣樱战神] 列补丁清单失败：" + ex.Message);
		}
		ClassInjector.RegisterTypeInIl2Cpp<UltimateSunChomperComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<BigCherrySunNutRollComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<SunCherrySplashComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<SaintEntranceEffect>();
		try
		{
			Bundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatesunchomper" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex2)
		{
			Log.LogError("[圣樱战神] 资源包加载失败：" + ex2.Message);
			return;
		}
		if (Bundle == null)
		{
			Log.LogError("[圣樱战神] 资源包 ultimatesunchomper 为 null");
			return;
		}
		GameObject asset = Bundle.GetAsset<GameObject>("UltimateSunChomperPrefab");
		GameObject asset2 = Bundle.GetAsset<GameObject>("UltimateSunChomperPreview");
		BigCherrySunNutPrefab = Bundle.GetAsset<GameObject>("BigCherrySunNutPrefab");
		BulletPrefab = Bundle.GetAsset<GameObject>("Bullet_supersunCherry");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[圣樱战神] 缺少 UltimateSunChomperPrefab / UltimateSunChomperPreview");
			return;
		}
		if (BigCherrySunNutPrefab == null)
		{
			Log.LogWarning("[圣樱战神] 缺少 BigCherrySunNutPrefab，④/⑦ 生成巨型圣樱坚果将不可用");
		}
		if (BulletPrefab == null)
		{
			Log.LogWarning("[圣樱战神] 缺少 Bullet_supersunCherry，⑤ 吐出圣光樱桃将不可用");
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		asset.transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
		asset2.transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
		try
		{
			CustomCore.RegisterCustomPlant<UltimateChomper, UltimateSunChomperComponent>(5247, asset, asset2, new System.Collections.Generic.List<(int, int)>
			{
				(903, 963),
				(963, 903),
				(903, 905),
				(905, 903)
			}, 1.75f, 0f, 16000, 32000, 20f, 900);
		}
		catch (Exception ex3)
		{
			Log.LogError("[圣樱战神] 注册植物失败：" + ex3.Message);
			return;
		}
		try
		{
			if (BulletPrefab != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_superCherry, SunCherrySplashComponent>((BulletType)5247, BulletPrefab);
				Log.LogInfo("[圣樱战神] 子弹注册完成，BulletID: " + 5247);
			}
		}
		catch (Exception ex4)
		{
			Log.LogWarning("[圣樱战神] 子弹注册失败：" + ex4.Message);
		}
		try
		{
			CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5247);
		}
		catch (Exception ex5)
		{
			Log.LogWarning("[圣樱战神] UncrashablePlants 标记失败：" + ex5.Message);
		}
		try
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5247);
		}
		catch (Exception ex6)
		{
			Log.LogWarning("[圣樱战神] IsTallNut 标记失败：" + ex6.Message);
		}
		try
		{
			foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
			{
				CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5247, value, (Action<Plant>)UltimateSunChomperComponent.OnPlantClicked);
			}
		}
		catch (Exception ex7)
		{
			Log.LogWarning("[圣樱战神] 点击事件注册失败：" + ex7.Message);
		}
		RegisterTraits();
		CustomCore.AddPlantAlmanacStrings(5247, "Terminal-Class Sacred Cherry War God", "What is that? This body of holy light and explosions looks like... a war god from legend!\n\n<color=#3D1400>Authors:</color><color=red>梧萱梦汐X、星星之a-星a</color>\n<color=#3D1400>Fusion recipe:</color><color=red>Ultimate Cherry War God + Ultimate Sun Emperor Fruit / Sun Emperor Fruit</color>\n<color=#3D1400>Toughness:</color><color=red>32000</color>, damage capped at <color=red>200</color>\n<color=#3D1400>Damage:</color><color=red>16000</color> (bite) / <color=red>1.75 s</color>\n<color=#3D1400>Seed slot:</color>Sun <color=red>900</color>, cooldown <color=red>20</color> s\n<color=#3D1400>Property:</color><color=red>Tall</color>\n\n<color=#3D1400>[Traits]</color>\n<color=red>① At most 1 on the field.</color>\n<color=red>② Immune to crushing and knockback. Forced crushing consumes its Devour stacks and grants 5 s of invincibility;</color>\n<color=red>drops 50 sun each time it takes damage; self-heal amount +300%;</color>\n<color=red>immune to non-physical explosions; when hit by a cherry bomb effect, heals 2000 (and takes reduced damage);</color>\n<color=red>immune to all effects except buffs.</color>\n<color=red>③ HP can exceed toughness with no cap; the excess drains at 10% of toughness per second.</color>\n<color=red>④ Clicking costs 400 sun, then:</color>\n<color=red>· Restores HP equal to 3× its toughness</color>\n<color=red>· Spawns 1 Giant Sacred Cherry Nut in front</color>\n<color=red>Giant Sacred Cherry Nut: rolls straight right; damage = creator's attack / 0.02 s;</color>\n<color=red>each tile crossed releases a sun cherry bomb effect at 5× attack;</color>\n<color=red>⑤ Bites zombies within 2.5 tiles ahead: deals damage equal to (2 × Devour)% of the zombie's toughness, and instantly kills zombies with less HP than itself. Against Leader / Boss / vehicle zombies it instead deals 0.2× its current HP as damage (no instant kill). Then restores HP equal to the damage dealt, and spits 25 Holy-Light Cherries.</color>\n<color=red>Holy-Light Cherry: deals 9000 damage, 1.5-tile radius splash without falloff, plus true damage equal to 30% of current sun.</color>\n<color=red>⑥ Every 15 s grants a Swallow effect, once per use. The bite changes to swallowing all non-Leader zombies within 3 tiles ahead, and deals 5 bite checks to Leader zombies; restores 9× toughness HP and gains 1 Devour stack;</color>\n<color=red>⑦ Sacred Guard: whenever it takes 5× toughness damage or lethal damage, spawns a Giant Sacred Cherry Nut in front, granting 5 s of immunity to all damage with HP at least 1. 5 s cooldown. Each trigger consumes 1 Devour stack (including the first); cannot trigger at 0 stacks. When hit by a boss-level forced crush, consumes up to 3 Devour stacks to be immune to that crush and gains 5 s of invincibility.</color>\n<color=red>Devour: ① Up to 50 stacks. Initial stacks depend on the plants consumed in fusion: Sun Emperor Fruit 10; Ultimate Sun Emperor Fruit 15.</color>\n<color=red>② Each Devour stack increases its self-heal and attack by 10%, and grants 1.5% damage reduction.</color>\n<color=red>③ Each Swallow grants 1 extra stack.</color>\n\n<color=#3D1400>Buff 1 Final Will·Sacred Cherry:</color><color=red>Removes the planting cap and grants 15% damage reduction.</color>\n<color=#3D1400>Buff 2 Sacred Cherry Big Stomach:</color><color=red>Swallow digestion time reduced to 5 s; healing ×3.</color>\n\n<color=#3D1400>The Terminal-Class Sacred Cherry War God is the champion of an eating contest. A diary page slapped on the table: \"Honestly it's not that much trouble, since my big brother Sun Emperor Fruit helps me digest.\" The organizers found the two brothers. \"If you want to find me, you'd better find proof that I ate something.\" Sun Emperor Fruit glanced down and said so. \"If you want to call him a cheater, you'll have to beat me first.\" The War God opened his mouth and sat down beside them.</color>");
		Log.LogInfo("[圣樱战神] 注册完成，植物 ID: " + 5247);
	}

	private void RegisterTraits()
	{
		try
		{
			TraitFinalWillID = CustomCore.RegisterCustomBuff("Final Will·Sacred Cherry: removes the planting cap and grants 15% damage reduction", (BuffType)2, () => true, 0, (PlantType)5247, 1, 0);
			TraitBigStomachID = CustomCore.RegisterCustomBuff("Sacred Cherry Big Stomach: swallow digestion time reduced to 5 s, healing ×3", (BuffType)2, () => true, 0, (PlantType)5247, 1, 0);
			Log.LogInfo("[圣樱战神] 词条注册完成：终焉意志=" + TraitFinalWillID + "，大胃袋=" + TraitBigStomachID);
		}
		catch (Exception ex)
		{
			TraitFinalWillID = -1;
			TraitBigStomachID = -1;
			Log.LogWarning("[圣樱战神] 词条注册失败（降级为仅组件效果）：" + ex.Message);
		}
		try
		{
			EnsureAllStrongUltimatePlant();
		}
		catch (Exception ex2)
		{
			Log.LogWarning("[圣樱战神] allStrongUltimtePlant 补齐失败：" + ex2.Message);
		}
		try
		{
			CustomCore.RegisterCustomPlantInfo((PlantType)5247, null, null, null, isStrongUltimate: true);
			Log.LogInfo("[圣樱战神] 已登记为强究植物");
		}
		catch (Exception ex3)
		{
			Log.LogWarning("[圣樱战神] 强究登记失败：" + ex3.Message);
		}
	}

	private void EnsureAllStrongUltimatePlant()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Il2CppSystem.Collections.Generic.List<PlantType> list = TravelDictionary.allStrongUltimtePlant;
		if (list == null)
		{
			list = (TravelDictionary.allStrongUltimtePlant = new Il2CppSystem.Collections.Generic.List<PlantType>());
		}
		PlantType item = (PlantType)5247;
		if (!list.Contains(item))
		{
			list.Add(item);
		}
		int num = 0;
		if (TraitFinalWillID > num)
		{
			num = TraitFinalWillID;
		}
		if (TraitBigStomachID > num)
		{
			num = TraitBigStomachID;
		}
		if (num > 0)
		{
			int num2 = num / 2 + 1;
			int num3 = 0;
			while (list.Count < num2 && num3++ < 20000)
			{
				list.Add(item);
			}
			Log.LogInfo("[圣樱战神] allStrongUltimtePlant 已补齐：长度=" + list.Count + "（需要 " + num2 + "，词条ID上限 " + num + "）");
		}
	}

	static Core()
	{
		EffectType[] array = new EffectType[] { (EffectType)101, (EffectType)102, (EffectType)103, (EffectType)105 }; // data read from the original DLL
		PlantDebuffs = array;
		PendingSaintStacks = 0;
		KnockBackOverrideCache = new System.Collections.Generic.Dictionary<Type, bool>();
		LastImmunePushTime = new System.Collections.Generic.Dictionary<int, float>();
		TraitFinalWillID = -1;
		TraitBigStomachID = -1;
	}
}
