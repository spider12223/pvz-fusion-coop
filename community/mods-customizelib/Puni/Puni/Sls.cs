using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using Il2CppSystem;
using Il2CppTMPro;
using UnityEngine;

namespace Puni;

public class Sls : MonoBehaviour
{
	public static int PlantID = -2019;

	public static int a;

	public static int v = 0;

	public static int w = 0;

	public static bool IsInitText;

	private float attackTimer = 0f;

	private const float attackInterval0 = 15f;

	private const float attackInterval1 = 10f;

	public static TextMeshPro ChargeText;

	public static TextMeshPro ChargeTextShadow;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	private void Awake()
	{
		((Component)plant).transform.GetChild(0);
		IsInitText = true;
		Extensions.GetOrAddComponent<TravelMgr>((Component)(object)GameAPP.Instance);
		foreach (BoxCollider2D component in ((Component)plant).GetComponents<BoxCollider2D>())
		{
			Object.Destroy((Object)(object)component);
		}
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart)
		{
			InGameUI.Instance.MoneyBank.SetActive(true);
			int num = Random.Range(0, 10000);
			if (Board.Instance.theSun >= 5000 && (num == 1338 || num == 3684 || num == 5578 || num == 7716 || num == 9465))
			{
				((Plant)plant).starUp = true;
				((Plant)plant).UpdateStarIcon();
			}
		}
	}

	public void Update()
	{
		if (!IsInitText || (Object)(object)plant != (Object)null)
		{
		}
		if (!IsInitText && (Object)(object)plant != (Object)null)
		{
			try
			{
				((Component)plant).transform.GetChild(0);
				IsInitText = true;
			}
			catch (Exception)
			{
			}
		}
		if (!((Object)(object)plant != (Object)null))
		{
			return;
		}
		attackTimer += Time.deltaTime;
		if (((Plant)plant).starUp)
		{
			if (attackTimer >= 10f)
			{
				attackTimer = 0f;
				sls();
			}
		}
		else if (attackTimer >= 15f)
		{
			attackTimer = 0f;
			sls();
		}
	}

	public static void text(Plant plant)
	{
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		int num = Random.Range(0, 1000);
		if (plant.starUp)
		{
			if (a <= 5)
			{
				a++;
				if (a == 1)
				{
					InGameText.Instance.ShowText("First life broken, second life unlocked", 3f, false, -400f);
				}
				if (a == 2)
				{
					InGameText.Instance.ShowText("Second life broken, third life unlocked", 3f, false, -400f);
				}
				if (a == 3)
				{
					InGameText.Instance.ShowText("Third life broken, fourth life unlocked", 3f, false, -400f);
				}
				if (a == 4)
				{
					InGameText.Instance.ShowText("Fourth life broken, fifth life unlocked", 3f, false, -400f);
				}
				if (a == 5)
				{
					InGameText.Instance.ShowText("Fifth life broken, sixth life unlocked", 3f, false, -400f);
				}
				if (a == 6)
				{
					InGameText.Instance.ShowText("Sixth life broken, seventh life unlocked", 3f, false, -400f);
				}
				return;
			}
			if (num == 146 || num == 378 || num == 565 || num == 762 || num == 945)
			{
				DroppedCard val = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), (PlantType)Fy.PlantID, 0);
				((CardUI)val).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant val3) =>
				{
					val3.starUp = true;
					val3.UpdateStarIcon();
				})));
			}
			InGameText.Instance.ShowText("Final life broken; the other Solensen on the field have their lives fully restored", 3f, false, -400f);
			plant.Die((Plant.DieReason)8);
		}
		else if (a <= 3)
		{
			a++;
			if (a == 1)
			{
				InGameText.Instance.ShowText("First life broken, second life unlocked", 3f, false, -400f);
			}
			if (a == 2)
			{
				InGameText.Instance.ShowText("Second life broken, third life unlocked", 3f, false, -400f);
			}
			if (a == 3)
			{
				InGameText.Instance.ShowText("Third life broken, fourth life unlocked", 3f, false, -400f);
			}
			if (a == 4)
			{
				InGameText.Instance.ShowText("Fourth life broken, fifth life unlocked", 3f, false, -400f);
			}
		}
		else
		{
			if (num == 146 || num == 378 || num == 565 || num == 762 || num == 945)
			{
				DroppedCard val2 = Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), (PlantType)Fy.PlantID, 0);
				((CardUI)val2).plantAction = ((System.Action<Plant>)((System.Action<Plant>)((Plant val3) =>
				{
				})));
			}
			InGameText.Instance.ShowText("Final life broken; the other Solensen on the field have their lives fully restored", 3f, false, -400f);
			plant.Die((Plant.DieReason)8);
		}
	}

	public void OnMouseUpAsButton()
	{
		Abc(Mouse.Instance);
	}

	public void Abc(Mouse mouse)
	{
		if ((Object)(object)mouse.theItemOnMouse != (Object)null)
		{
			UpdateText();
			return;
		}
		if (a == 0)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>1st life</color>", 3f, false, -400f);
		}
		if (a == 1)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>2nd life</color>", 3f, false, -400f);
		}
		if (a == 2)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>3rd life</color>", 3f, false, -400f);
		}
		if (a == 3)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>4th life</color>", 3f, false, -400f);
		}
		if (a == 4)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>5th life</color>", 3f, false, -400f);
		}
		if (a == 5)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>6th life</color>", 3f, false, -400f);
		}
		if (a == 6)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>7th life</color>", 3f, false, -400f);
		}
	}

	public void test()
	{
		if (a == 0)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>1st life</color>", 3f, false, -400f);
		}
		if (a == 1)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>2nd life</color>", 3f, false, -400f);
		}
		if (a == 2)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>3rd life</color>", 3f, false, -400f);
		}
		if (a == 3)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>4th life</color>", 3f, false, -400f);
		}
		if (a == 4)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>5th life</color>", 3f, false, -400f);
		}
		if (a == 5)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>6th life</color>", 3f, false, -400f);
		}
		if (a == 6)
		{
			InGameText.Instance.ShowText("<color=yellow>Solensen:</color><color=red>7th life</color>", 3f, false, -400f);
		}
	}

	public void sls()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)plant).starUp)
		{
			float num = Random.Range(0f, 9.9f);
			List<ZombieType> list = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Invalid comparison between Unknown and I4
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Invalid comparison between Unknown and I4
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Invalid comparison between Unknown and I4
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54;
			}).ToList();
			ZombieType val = list[Random.Range(0, list.Count)];
			CreateZombie.Instance.SetZombie(Random.Range(0, Board.Instance.rowNum), val, num, false);
		}
		else
		{
			float num2 = Random.Range(3.9f, 9.9f);
			List<ZombieType> list2 = ((IEnumerable<ZombieType>)GameAPP.resourcesManager.allZombieTypes.ToArray()).ToList().Where((ZombieType x) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Invalid comparison between Unknown and I4
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Invalid comparison between Unknown and I4
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Invalid comparison between Unknown and I4
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Invalid comparison between Unknown and I4
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Invalid comparison between Unknown and I4
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Invalid comparison between Unknown and I4
				return (int)x != -1 && (int)x != 42 && (int)x != 41 && (int)x != 44 && (int)x != 46 && (int)x != 60 && (int)x != 211 && (int)x != 73 && (int)x != 54;
			}).ToList();
			ZombieType val2 = list2[Random.Range(0, list2.Count)];
			CreateZombie.Instance.SetZombie(Random.Range(0, Board.Instance.rowNum), val2, num2, false);
		}
	}

	public static void UpdateText()
	{
		((TMP_Text)ChargeText).text = "Solensen";
		((TMP_Text)ChargeTextShadow).text = "Solensen";
	}
}
