using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateMachineStar;

public class UltimateMachineStar : MonoBehaviour
{
	public static int PlantID = 5189;

	public static int BulletID = 9999;

	public static GameObject Meteorite;

	public List<Transform> listShoot = new List<Transform>();

	public UltimateStar plant => gameObject.GetComponent<UltimateStar>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public UltimateMachineStar()
		: base(ClassInjector.DerivedConstructorPointer<UltimateMachineStar>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public UltimateMachineStar(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		((Plant)plant).thePlantHealth = 640000;
		((Plant)plant).UpdateText();
		listShoot.Add(((Component)(object)plant).gameObject.transform.FindChild("Shoot1"));
		listShoot.Add(((Component)(object)plant).gameObject.transform.FindChild("Shoot2"));
		listShoot.Add(((Component)(object)plant).gameObject.transform.FindChild("Shoot3"));
		listShoot.Add(((Component)(object)plant).gameObject.transform.FindChild("Shoot4"));
		listShoot.Add(((Component)(object)plant).gameObject.transform.FindChild("Shoot5"));
	}

	public void AnimShoot()
	{
		MyAnimShoot();
	}

	public void MyAnimShoot()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant != null && (int)((Plant)plant).thePlantType == PlantID)
		{
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance != null && Meteorite != null)
				{
					Mouse val = Mouse.Instance ?? UnityEngine.Object.FindObjectOfType<Mouse>();
					Vector3 position = new Vector3(((Component)(object)plant).transform.position.x - 3.5f, ((Component)(object)plant).transform.position.y + 9.5f, 0f);
					if ((UnityEngine.Object)(object)val != null)
					{
						int num = Mathf.Clamp(((Plant)plant).thePlantColumn + 3, 0, Board.Instance.columnNum - 1);
						float boxXFromColumn = val.GetBoxXFromColumn(num);
						val.GetLandY(boxXFromColumn, ((Plant)plant).thePlantRow);
					}
					GameObject gameObject = UnityEngine.Object.Instantiate(Meteorite, ((Component)(object)Board.Instance).transform);
					if (gameObject != null)
					{
						gameObject.name = "UltimateMachineStartMeteorite";
						try
						{
							gameObject.transform.position = position;
						}
						catch
						{
						}
						if ((UnityEngine.Object)(object)gameObject.GetComponent<BigStar>() == null)
						{
							gameObject.AddComponent<BigStar>();
						}
					}
				}
				return;
			}
			catch
			{
				return;
			}
		}
		if ((UnityEngine.Object)(object)plant != null)
		{
			Console.WriteLine($"警告：植物ID {((Plant)plant).thePlantType} 调用了装甲杨桃的MyAnimShoot方法");
		}
	}

	public static void OnFertilizerClick(Plant plant)
	{
		plant.thePlantHealth = 640000;
		plant.UpdateText();
		GameAPP.PlaySound(47, 0.8f, 1f);
	}
}
