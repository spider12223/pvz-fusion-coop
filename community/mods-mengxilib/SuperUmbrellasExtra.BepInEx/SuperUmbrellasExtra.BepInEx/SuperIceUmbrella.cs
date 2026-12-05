using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperUmbrellasExtra.BepInEx;

public class SuperIceUmbrella : MonoBehaviour
{
	public SuperUmbrella plant => gameObject.GetComponent<SuperUmbrella>();

	public SuperIceUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<SuperIceUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperIceUmbrella(IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public static void Register(AssetBundle ab)
	{
		CustomCore.RegisterCustomPlant<SuperUmbrella, SuperIceUmbrella>(173, ab.GetAsset<GameObject>("SuperIceUmbrellaPrefab"), ab.GetAsset<GameObject>("SuperIceUmbrellaPreview"), new List<(int, int)>(8)
		{
			(916, 10),
			(923, 10),
			(170, 10),
			(171, 10),
			(172, 10),
			(174, 10),
			(175, 10),
			(176, 10)
		}, 3f, 0f, 100, 4000, 60f, 900);
		CustomCore.RegisterSuperSkill(173, (Plant _) => 6000, (Plant plant) =>
		{
			Vector3 position = ((Entity)plant).axis.position;
			_ = (LayerMask)((Entity)plant).zombieLayer.m_Mask;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f))
			{
				if ((object)item != null && item.GameObject().TryGetComponent<Zombie>(out var component) && !component.isMindControlled && (component.theZombieRow == plant.thePlantRow || component.theZombieRow == plant.thePlantRow - 1 || component.theZombieRow == plant.thePlantRow + 1))
				{
					component.SetFreeze(20f, 0);
				}
			}
		});
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)173);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)173);
		CustomCore.AddPlantAlmanacStrings(173, "蓝宝石伞(173)", "蓝宝石伞能放大招冻结周围的僵尸\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>僵尸主动靠近蓝宝石伞时将其弹开并使其减速，花费4000钱币释放大招，使周围的僵尸冻结20s</color>\n<color=#3D1400>融合配方：</color><color=red>其他宝石伞+寒冰菇</color>\n<color=#3D1400>词条1：</color><color=red>彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500(解锁条件：场上同时存在9种宝石伞)</color>\n<color=#3D1400>请你们看看我的商品，然而别靠我太近，我怕会冻住你，害你留在原地，或者头盔黏在头上，还有可以帮我找找橙宝石伞吗，或是其他火热的东西，火热才能融化我的冰</color>");
	}

	[HideFromIl2Cpp]
	public static bool SuperBlockEffect(SuperUmbrella __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 173 && !zombie.isMindControlled)
		{
			zombie.SetCold(15f, 0, false);
			zombie.KnockBack(1.5f * (float)((((Umbrellaleaf)__instance).UmbrellaPot == null) ? 1 : 2), (Zombie.KnockBackReason)0);
			return false;
		}
		return true;
	}

	public void Awake()
	{
		((Plant)(object)plant).DisableDisMix();
	}
}
