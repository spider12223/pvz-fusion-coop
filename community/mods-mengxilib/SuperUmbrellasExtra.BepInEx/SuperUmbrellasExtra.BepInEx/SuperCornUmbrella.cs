using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperUmbrellasExtra.BepInEx;

public class SuperCornUmbrella : MonoBehaviour
{
	public SuperUmbrella plant => gameObject.GetComponent<SuperUmbrella>();

	public SuperCornUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<SuperCornUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperCornUmbrella(IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public static void Register(AssetBundle ab)
	{
		CustomCore.RegisterCustomPlant<SuperUmbrella, SuperCornUmbrella>(175, ab.GetAsset<GameObject>("SuperCornUmbrellaPrefab"), ab.GetAsset<GameObject>("SuperCornUmbrellaPreview"), new List<(int, int)>(8)
		{
			(916, 28),
			(923, 28),
			(170, 28),
			(171, 28),
			(172, 28),
			(173, 28),
			(174, 28),
			(176, 28)
		}, 3f, 0f, 80, 4000, 60f, 800);
		CustomCore.RegisterSuperSkill(175, (Plant _) => 6000, (Plant plant) =>
		{
			Vector3 position = ((Entity)plant).axis.position;
			_ = (LayerMask)((Entity)plant).zombieLayer.m_Mask;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f))
			{
				if ((object)item != null && item.GameObject().TryGetComponent<Zombie>(out var component) && !component.isMindControlled && (component.theZombieRow == plant.thePlantRow || component.theZombieRow == plant.thePlantRow - 1 || component.theZombieRow == plant.thePlantRow + 1))
				{
					component.KnockBack(1.5f * (float)((((Umbrellaleaf)((Il2CppObjectBase)(object)plant).Cast<SuperUmbrella>()).UmbrellaPot == null) ? 1 : 2), (Zombie.KnockBackReason)0);
					component.Buttered(10f, true);
				}
			}
		});
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)175);
		CustomCore.AddFusion(916, 175, 26);
		CustomCore.AddPlantAlmanacStrings(175, "黄宝石伞(175)", "黄宝石伞能用黄油黏住靠近的僵尸，又能放出大招黏住一定范围的僵尸\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>绿宝石伞亚种，使用玉米投手、卷心菜投手切换。僵尸主动靠近黄宝石伞时特性同黄油伞，花费6000钱币释放大招，对周围僵尸施加黄油效果并击退</color>\n<color=#3D1400>融合配方：</color><color=red>其他宝石伞+玉米投手</color>\n<color=#3D1400>词条1：</color><color=red>彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500(解锁条件：场上同时存在9种宝石伞)</color>\n<color=#3D1400>作为餐厅的主厨，黄宝石伞做的菜一直饱受好评，“这要归功于师傅娴熟的按摩技术，以及作为主要厨具的自我修养。”</color>");
	}

	[HideFromIl2Cpp]
	public static bool SuperBlockEffect(SuperUmbrella __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 175 && !zombie.isMindControlled)
		{
			zombie.TakeDamage(DmgType.Normal, 80, (PlantType)(-1));
			zombie.KnockBack(1.5f * (float)((((Umbrellaleaf)__instance).UmbrellaPot == null) ? 1 : 2), (Zombie.KnockBackReason)0);
			zombie.Buttered(6f, true);
			return false;
		}
		return true;
	}

	public void Awake()
	{
		((Plant)(object)plant).DisableDisMix();
	}
}
