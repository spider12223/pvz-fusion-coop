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

public class SuperGarlicUmbrella : MonoBehaviour
{
	public SuperUmbrella plant => gameObject.GetComponent<SuperUmbrella>();

	public SuperGarlicUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<SuperGarlicUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperGarlicUmbrella(IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public static void Register(AssetBundle ab)
	{
		CustomCore.RegisterCustomPlant<SuperUmbrella, SuperGarlicUmbrella>(172, ab.GetAsset<GameObject>("SuperGarlicUmbrellaPrefab"), ab.GetAsset<GameObject>("SuperGarlicUmbrellaPreview"), new List<(int, int)>(8)
		{
			(916, 29),
			(923, 29),
			(170, 29),
			(171, 29),
			(174, 29),
			(173, 29),
			(175, 29),
			(176, 29)
		}, 3f, 0f, 100, 4000, 60f, 900);
		CustomCore.RegisterSuperSkill(172, (Plant _) => 6000, (Plant plant) =>
		{
			Vector3 position = ((Entity)plant).axis.position;
			_ = (LayerMask)((Entity)plant).zombieLayer.m_Mask;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f);
			int num = 1;
			int num2 = 0;
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if ((object)item != null && item.GameObject().TryGetComponent<Zombie>(out var component) && !component.isMindControlled && (component.theZombieRow == plant.thePlantRow || component.theZombieRow == plant.thePlantRow - 1 || component.theZombieRow == plant.thePlantRow + 1))
				{
					num += component.GetTotalHealth();
					num2++;
					for (int i = 0; i < 30; i++)
					{
						component.SetPoison(10f);
					}
					if ((double)num2 * Math.Log(num) < 10.0)
					{
						component.Die(2);
						CreateZombie.Instance.SetZombie(component.theZombieRow, (ZombieType)42, ((Component)(object)component).transform.position.x, false);
					}
				}
			}
		});
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)172);
		CustomCore.AddPlantAlmanacStrings(172, "白宝石伞(172)", "白宝石伞能放大招使周围的僵尸中毒\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>僵尸主动靠近白宝石伞时将其弹开并叠加10点蒜值，花费6000钱币释放大招，使周围的僵尸增加20点蒜值，部分僵尸在被附加蒜值后变成金雕像僵尸</color>\n<color=#3D1400>融合配方：</color><color=red>其他宝石伞+大蒜</color>\n<color=#3D1400>词条1：</color><color=red>彩虹伞神：当场上同时有9种宝石伞时，所有钱币花费量降为500(解锁条件：场上同时存在9种宝石伞)</color>\n<color=#3D1400>作为一个快退休的商人来说，你应该是我最后一个顾客，我也赚够了，商业界也少一个商人了，尽管他们多希望我留下來，但时代变了，我这个老植物，快跟不上时代变化了，现在是年轻人的时代，总之，你想买什么，我这里什么都有卖</color>");
	}

	[HideFromIl2Cpp]
	public static bool SuperBlockEffect(SuperUmbrella __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 172 && !zombie.isMindControlled)
		{
			for (int i = 0; i < 10; i++)
			{
				zombie.SetPoison(10f);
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
