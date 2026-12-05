using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperUmbrellasExtra.BepInEx;

public class SuperChomperUmbrella : MonoBehaviour
{
	public SuperUmbrella plant => gameObject.GetComponent<SuperUmbrella>();

	public SuperChomperUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<SuperChomperUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperChomperUmbrella(IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public static void Register(AssetBundle ab)
	{
		CustomCore.RegisterCustomPlant<SuperUmbrella, SuperChomperUmbrella>(170, ab.GetAsset<GameObject>("SuperChomperUmbrellaPrefab"), ab.GetAsset<GameObject>("SuperChomperUmbrellaPreview"), new List<(int, int)>(8)
		{
			(916, 5),
			(923, 5),
			(174, 5),
			(171, 5),
			(172, 5),
			(173, 5),
			(175, 5),
			(176, 5)
		}, 3f, 0f, 100, 4000, 60f, 1200);
		CustomCore.RegisterSuperSkill(170, (Plant plant) =>
		{
			Vector3 position = ((Entity)plant).axis.position;
			_ = (LayerMask)((Entity)plant).zombieLayer.m_Mask;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f);
			long num = 1L;
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if ((object)item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
				{
					num += component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth;
				}
			}
			return (int)(50000.0 * (1.0 - Math.Pow(Math.E, -3E-05 * (double)num)) - 1.0);
		}, (Plant plant) =>
		{
			Vector3 position = ((Entity)plant).axis.position;
			_ = (LayerMask)((Entity)plant).zombieLayer.m_Mask;
			foreach (Collider2D item2 in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f))
			{
				if ((object)item2 != null && item2.GameObject().TryGetComponent<Zombie>(out var component) && !component.isMindControlled && (component.theZombieRow == plant.thePlantRow || component.theZombieRow == plant.thePlantRow - 1 || component.theZombieRow == plant.thePlantRow + 1))
				{
					component.Die(2);
				}
			}
			plant.flashCountDown = 45f;
			GameAPP.PlaySound(49, 0.5f, 1f);
		});
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)170);
		CustomCore.AddPlantAlmanacStrings(170, "紫宝石伞(170)", "紫宝石伞能放大招吞噬周围的僵尸\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>僵尸主动靠近紫宝石伞时将其吞下，使伞扣除900血量/3999血量(吞下领袖僵尸时)且无法替伤，花费{50000*[1-e^(-0.00003*周围僵尸总血量)]-1}钱币释放大招，无视一切判定秒杀周围全部僵尸，冷却45s</color>\n<color=#3D1400>融合配方：</color><color=red>其他宝石伞+大嘴花</color>\n<color=#3D1400>词条1：</color><color=red>彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500(解锁条件：场上同时存在9种宝石伞)</color>\n<color=#3D1400>词条2：</color><color=red>保护保护伞：紫、黑、魅宝石伞触发被动时受伤大幅减少且可被替伤(解锁条件：场上存在紫、黑、魅宝石伞之一)</color>\n<color=#3D1400>紫宝石伞是一名出色的魔术师，他变的魔术从来不会少人，每次他的魔术秀都会爆满，但是没有哪个僵尸会发现大变活僵的演员其实在他肚子里</color>");
	}

	[HideFromIl2Cpp]
	public static bool SuperBlockEffect(SuperUmbrella __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 170 && !zombie.isMindControlled)
		{
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
			{
				((Plant)(object)__instance).TakeDamage(100);
			}
			else if (TypeMgr.IsBossZombie(zombie.theZombieType))
			{
				((Plant)__instance).thePlantHealth = ((Plant)__instance).thePlantHealth - 3899;
				((Plant)__instance).UpdateText();
			}
			else
			{
				((Plant)__instance).thePlantHealth = ((Plant)__instance).thePlantHealth - 900;
				((Plant)__instance).UpdateText();
			}
			zombie.KnockBack(1.5f * (float)((((Umbrellaleaf)__instance).UmbrellaPot == null) ? 1 : 2), (Zombie.KnockBackReason)0);
			zombie.Die(2);
			GameAPP.PlaySound(49, 0.5f, 1f);
			return false;
		}
		return true;
	}

	public void Awake()
	{
		((Plant)(object)plant).DisableDisMix();
	}
}
