using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SolarSpruce;

public class SolarSpruce : MonoBehaviour
{
	public static int PlantID = 1904;

	public GameObject back = null;

	public UltimateSpruce plant => ((Component)this).gameObject.GetComponent<UltimateSpruce>();

	public SolarSpruce()
		: base(ClassInjector.DerivedConstructorPointer<SolarSpruce>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SolarSpruce(nint i)
		: base(i)
	{
	}

	public Bullet AnimShoot_SolarSpruce()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Plant)plant).shoot.position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)Bullet_shulkSolarSpruce.BulletID, (BulletMoveWay)12, false);
		int num = ((Plant)plant).attackDamage;
		if (GameAPP.board.GetComponent<Board>().theSun > 15000)
		{
			num *= 3;
			GameAPP.board.GetComponent<Board>().UseSun(200f);
		}
		if (Lawnf.TravelUltimate((UltiBuff)22) && GameAPP.board.GetComponent<Board>().theSun > 15000)
		{
			float num2 = GameAPP.board.GetComponent<Board>().theSun - 15000;
			num2 *= 0.003f;
			if (num2 > 0f)
			{
				GameAPP.board.GetComponent<Board>().UseSun(num2);
				num += (int)(5f * num2);
			}
		}
		val.Damage = num;
		val.from = (Plant)(object)plant;
		int num3 = Random.Range(3, 5);
		GameAPP.PlaySound(num3, 0.5f, 1f);
		return val;
	}

	public void Start()
	{
		PlantExtensions.ClearAllText((Plant)(object)plant);
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.FindChild("body").FindChild("zi_dan").FindChild("Shoot");
		back = ((Component)((Component)plant).gameObject.transform.FindChild("body/t1/t1")).gameObject;
	}

	public void Update()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((Object)(object)back != (Object)null)
		{
			if ((int)GameAPP.theGameStatus != 4 && (Object)(object)plant != (Object)null && !((Plant)plant).isCrashed)
			{
				back.transform.Rotate(0f, 0f, Time.deltaTime * -90f);
			}
			else
			{
				back.transform.Rotate(0f, 0f, Time.unscaledDeltaTime * -90f);
			}
		}
	}

	public static void RegisterSuperSkill()
	{
		CustomCore.RegisterSuperSkill(PlantID, (Func<Plant, int>)((Plant plant) => 1000), (Action<Plant>)((Plant plant) =>
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			plant.Recover((float)plant.thePlantMaxHealth, (DamageType)0, true, false);
			plant.flashCountDown = 3f;
			if ((Object)(object)Solar.Instance == (Object)null)
			{
				GameObject val = ((Il2CppArrayBase<GameObject>)(object)GameAPP.itemPrefab)[46];
				Vector3 val2 = new Vector3(-25f, 33f, 0f);
				GameObject val3 = Object.Instantiate<GameObject>(val, val2, Quaternion.identity, ((Component)GameAPP.board.GetComponent<Board>()).transform);
				Solar component = val3.GetComponent<Solar>();
				if (component != null)
				{
					component.SetDamage();
				}
				GameAPP.PlaySound(95, 0.5f, 1f);
				Solar.Instance = component;
				component.deathTime = 30f;
			}
			else
			{
				Solar instance = Solar.Instance;
				instance.deathTime += 15f;
			}
		}), 1000);
	}
}
