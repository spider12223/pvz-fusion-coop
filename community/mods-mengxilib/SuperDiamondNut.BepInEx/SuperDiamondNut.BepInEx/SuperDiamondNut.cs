using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperDiamondNut.BepInEx;

public class SuperDiamondNut : MonoBehaviour
{
	public SuperSunNut plant => gameObject.GetComponent<SuperSunNut>();

	public SuperDiamondNut()
		: base(ClassInjector.DerivedConstructorPointer<SuperDiamondNut>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SuperDiamondNut(IntPtr i)
		: base(i)
	{
	}

	public static void SummonAndRecover(Plant plant)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		SuperSunNut val = ((Il2CppObjectBase)(object)plant).TryCast<SuperSunNut>();
		if (((Entity)plant).board.theMoney < 3000 || val == null)
		{
			return;
		}
		Money instance = Money.Instance;
		if (instance != null)
		{
			instance.UsedEvent(plant.thePlantColumn, plant.thePlantRow, 3000);
		}
		plant.Recover((float)(Lawnf.TravelAdvanced((AdvBuff)4) ? 4000 : 1500), (DamageType)0, true, false);
		if ((UnityEngine.Object)(object)((Plant)val).targetPlant != null && (int)((Plant)val).targetPlant.theStatus != 27)
		{
			Plant targetPlant = ((Plant)val).targetPlant;
			BigSunNut val2 = (BigSunNut)(object)((targetPlant is BigSunNut) ? targetPlant : null);
			if (val2 != null)
			{
				val2.Larger();
				return;
			}
		}
		Plant val3 = CreatePlant.Instance.SetPlant(((Plant)val).thePlantColumn + 1, ((Plant)val).thePlantRow, (PlantType)162, (Plant)null, default(Vector2), false, true, (Plant)null);
		if ((UnityEngine.Object)(object)val3 != null)
		{
			((Plant)val).targetPlant = (Plant)(object)((Il2CppObjectBase)(object)val3).TryCast<BigSunNut>();
			if ((UnityEngine.Object)(object)((Plant)val).targetPlant != null && ((Entity)((Plant)val).targetPlant).axis != null)
			{
				Vector3 position = ((Entity)((Plant)val).targetPlant).axis.position;
				ParticleManager.Instance.SetParticle((ParticleType)11, new Vector2(position.x, position.y + 0.5f), ((Plant)val).targetPlant.thePlantRow, true, 0f);
			}
		}
	}

	public void Awake()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if ((int)GameAPP.theGameStatus == 0 && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart && (int)((Plant)gameObject.GetComponent<SuperSunNut>()).thePlantType == 161)
		{
			InGameUI.Instance.MoneyBank.SetActive(value: true);
		}
		((Plant)(object)plant).DisableDisMix();
	}
}
