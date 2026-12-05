using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperUmbrellasExtra.BepInEx;

public class SuperDoomUmbrella : MonoBehaviour
{
	public SuperUmbrella plant => gameObject.GetComponent<SuperUmbrella>();

	public SuperDoomUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<SuperDoomUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperDoomUmbrella(System.IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public static void Register(AssetBundle ab)
	{
		CustomCore.RegisterCustomPlant<SuperUmbrella, SuperDoomUmbrella>(171, ab.GetAsset<GameObject>("SuperDoomUmbrellaPrefab"), ab.GetAsset<GameObject>("SuperDoomUmbrellaPreview"), new List<(int, int)>(8)
		{
			(916, 11),
			(923, 11),
			(170, 11),
			(174, 11),
			(172, 11),
			(173, 11),
			(175, 11),
			(176, 11)
		}, 3f, 0f, 100, 4000, 60f, 1000);
		CustomCore.RegisterSuperSkill(171, (Plant _) => 6000, (Plant plant) =>
		{
			Board.Instance.boardAction.SetDoom(plant.thePlantColumn, plant.thePlantRow, false, default(Vector2), 5400, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
		});
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)171);
		CustomCore.AddPlantAlmanacStrings(171, "黑宝石伞(171)", "黑宝石伞能放大招生成毁灭菇爆炸\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>僵尸主动靠近黑宝石伞时会触发毁灭菇爆炸，使伞扣除700血量且无法替伤，花费6000钱币释放大招，造成5400伤害的毁灭菇爆炸</color>\n<color=#3D1400>融合配方：</color><color=red>其他宝石伞+毁灭菇</color>\n<color=#3D1400>词条1：</color><color=red>彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500(解锁条件：场上同时存在9种宝石伞)</color>\n<color=#3D1400>词条2：</color><color=red>保护保护伞：紫、黑、魅宝石伞触发被动时受伤大幅减少且可被替伤(解锁条件：场上存在紫、黑、魅宝石伞之一)</color>\n<color=#3D1400>你看完我商品就快走吧，我做事低调，都是在半夜才会出现，所以你早上完全找不到我，你別跟其他人说你看過我，也別担心我，我的商品是生活必需品，比如浓缩肥料，这个你就收下，下次见面就是要收钱，拜拜</color>");
	}

	[HideFromIl2Cpp]
	public static bool SuperBlockEffect(SuperUmbrella __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 171 && !zombie.isMindControlled)
		{
			Board.Instance.boardAction.SetDoom(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25)) /* 4.0.5 doom effect code 1 dropped */;
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
			{
				((Plant)(object)__instance).TakeDamage(100);
			}
			else
			{
				((Plant)__instance).thePlantHealth = ((Plant)__instance).thePlantHealth - 700;
				((Plant)__instance).UpdateText();
			}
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
