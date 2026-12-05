using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace HypnoDoomEmperor.BepInEx;

public class HypnoDoomEmperor : MonoBehaviour
{
	[HarmonyPatch(typeof(Zombie), "PlayEatSound")]
	public static class MyClass
	{
		[HarmonyPostfix]
		public static void Postfix(Zombie __instance)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)__instance == null) && __instance.theAttackTarget != null)
			{
				Plant val = ((Il2CppObjectBase)(object)__instance.theAttackTarget).TryCast<Plant>();
				if ((Object)(object)val != null && ((Component)(object)val).TryGetComponent(out HypnoQueen component) && (Object)(object)component != null && (int)((Plant)component).thePlantType == PlantID && !TypeMgr.UltimateZombie(__instance.theZombieType))
				{
					HypnoQueen val2 = component;
					int restHealth = ((HypnoEmperor)val2).restHealth;
					((HypnoEmperor)val2).restHealth = restHealth - 1;
					((Entity)component).TakeDamage(__instance.theAttackDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
					__instance.SetMindControl(0);
				}
			}
		}
	}

	public static int PlantID = 1511;

	public static GameObject DoomPaperZ95 = null;

	public HypnoQueen plant => gameObject.GetComponent<HypnoQueen>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	private void Awake()
	{
		((HypnoEmperor)plant).restHealth = 5;
	}

	public void MySummon()
	{
		if (DoomPaperZ95 != null)
		{
			PaperCherryZ95 component;
			lock (DoomPaperZ95)
			{
				GameObject value = GameAPP.resourcesManager.zombiePrefabs[(ZombieType)203];
				GameAPP.resourcesManager.zombiePrefabs[(ZombieType)203] = DoomPaperZ95;
				component = ((Component)(object)CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)203, ((Component)(object)plant).transform.position.x, false)).GetComponent<PaperCherryZ95>();
				GameAPP.resourcesManager.zombiePrefabs[(ZombieType)203] = value;
			}
			((Zombie)component).theSecondArmorHealth = 1;
			((Zombie)component).BodyTakeDamage(100);
		}
	}
}
