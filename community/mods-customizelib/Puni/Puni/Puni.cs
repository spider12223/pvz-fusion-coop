using Lawnf = Il2Cpp.Lawnf;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppCore;
using CustomizeLib.MelonLoader;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace Puni;

public class Puni : MonoBehaviour
{
	public static int PlantID = -2018;

	public static int a;

	public static int v = 0;

	public static int w = 0;

	public static bool IsInitText;

	private float attackTimer = 0f;

	private const float attackInterval = 30f;

	public static TextMeshPro ChargeText;

	public static TextMeshPro ChargeTextShadow;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	public static void text()
	{
		if (a == 1)
		{
			((TMP_Text)ChargeText).text = "2010";
		}
	}

	private void Awake()
	{
		((Component)plant).transform.GetChild(0);
		IsInitText = true;
		Extensions.GetOrAddComponent<TravelMgr>((Component)(object)GameAPP.Instance);
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart)
		{
			InGameUI.Instance.MoneyBank.SetActive(true);
			int num = Random.Range(0, 10000);
			if (num == 1338 || num == 3684 || num == 5578 || num == 7716 || num == 9465)
			{
				((Plant)plant).starUp = true;
				((Plant)plant).UpdateStarIcon();
			}
			if (num == 1688 || num == 3764 || num == 5378 || num == 7246 || num == 9765)
			{
				((Plant)plant).Die((Plant.DieReason)8);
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
		if ((Object)(object)plant != (Object)null)
		{
			attackTimer += Time.deltaTime;
			if (attackTimer >= 30f)
			{
				attackTimer = 0f;
				puni();
			}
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
			InGameText.Instance.ShowText("<color=yellow>Void Seal:</color><color=red>Bite damage taken is fixed at 1</color>", 3f, false, -400f);
		}
		if (a == 1)
		{
			InGameText.Instance.ShowText("<color=yellow>Element Seal:</color><color=red>When bitten, randomly inflicts one of [Overheat/Slow/Freeze/Ember/Garlic Poison/Teleport] on the biter</color>", 3f, false, -400f);
		}
		if (a == 2)
		{
			InGameText.Instance.ShowText("<color=yellow>Energy Seal:</color><color=red>Spawns an Ultimate plant at a random spot on the field every 30 s</color>", 3f, false, -400f);
		}
		if (a == 3)
		{
			InGameText.Instance.ShowText("<color=yellow>Life Seal:</color><color=red>Restores 2000 HP every 30 s</color>", 3f, false, -400f);
		}
		if (a == 4)
		{
			InGameText.Instance.ShowText("<color=yellow>Rebirth Seal:</color><color=red>Grants a shield equal to max HP</color>", 3f, false, -400f);
		}
		if (a == 5)
		{
			InGameText.Instance.ShowText("<color=yellow>Eternity Seal:</color><color=red>Checks every 30 s; if HP is below 2000, it is fully restored</color>", 3f, false, -400f);
		}
		if (a == 6)
		{
			InGameText.Instance.ShowText("<color=yellow>Holiness Seal:</color><color=red>Grants all plants 6 s invincibility every 180 s</color>", 3f, false, -400f);
		}
		if (a == 7)
		{
			InGameText.Instance.ShowText("<color=yellow>Puni True Form:</color><color=red>Has all effects of the seven seals</color>", 3f, false, -400f);
		}
	}

	public void puni()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Invalid comparison between Unknown and I4
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Invalid comparison between Unknown and I4
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Invalid comparison between Unknown and I4
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Invalid comparison between Unknown and I4
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Invalid comparison between Unknown and I4
		if (a == 0)
		{
		}
		if (a == 1)
		{
		}
		if (a == 2)
		{
			if (w == 0)
			{
				int num = Random.Range(0, Board.Instance.columnNum);
				int num2 = Random.Range(0, Board.Instance.rowNum);
				System.Collections.Generic.List<PlantType> list = new System.Collections.Generic.List<PlantType>();
				var enumerator = GameAPP.resourcesManager.allPlants.GetEnumerator();
				while (enumerator.MoveNext())
				{
					PlantType current = enumerator.Current;
					if (Lawnf.IsUltiPlant(current) && (int)current != 938 && (int)current != -1 && (int)current != 250 && (int)current != 938 && (int)current != 246 && (int)current != 247 && (int)current != 257 && (int)current != 258 && (int)current != 259 && (int)current != 260)
					{
						list.Add(current);
					}
				}
				PlantType val = list[Random.Range(0, list.Count)];
				CreatePlant.Instance.SetPlant(num, num2, val, (Plant)null, default(Vector2), true, true, (Plant)null);
				w++;
			}
			if (w > 0 && w < 5)
			{
				w++;
			}
			if (w == 5)
			{
				w = 0;
			}
		}
		if (a == 3)
		{
			int num3 = ((Plant)plant).thePlantMaxHealth - ((Plant)plant).thePlantHealth;
			if (num3 <= 2000)
			{
				((Plant)plant).Recover((float)num3, (DamageType)0, true, false);
			}
			else
			{
				((Plant)plant).Recover(2000f, (DamageType)0, true, false);
			}
		}
		if (a == 4)
		{
		}
		if (a == 5 && ((Plant)plant).thePlantHealth < 2000)
		{
			int num4 = ((Plant)plant).thePlantMaxHealth - ((Plant)plant).thePlantHealth;
			((Plant)plant).Recover((float)num4, (DamageType)0, true, false);
		}
		if (a == 6)
		{
			if (v == 0)
			{
				for (int i = 0; i < Board.Instance.columnNum; i++)
				{
					for (int j = 0; j < Board.Instance.rowNum; j++)
					{
						CreatePlant.Instance.SetPlant(i, j, (PlantType)238, (Plant)null, default(Vector2), true, true, (Plant)null);
					}
				}
				v++;
			}
			if (v > 0 && v < 9)
			{
				v++;
			}
			if (v == 3)
			{
				v = 0;
			}
		}
		if (a != 7)
		{
			return;
		}
		int num5 = Random.Range(0, Board.Instance.columnNum);
		int num6 = Random.Range(0, Board.Instance.rowNum);
		System.Collections.Generic.List<PlantType> list2 = new System.Collections.Generic.List<PlantType>();
		var enumerator2 = GameAPP.resourcesManager.allPlants.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			PlantType current2 = enumerator2.Current;
			if (Lawnf.IsUltiPlant(current2) && (int)current2 != 938 && (int)current2 != -1 && (int)current2 != 250 && (int)current2 != 938 && (int)current2 != 246 && (int)current2 != 247 && (int)current2 != 257 && (int)current2 != 258 && (int)current2 != 259 && (int)current2 != 260)
			{
				list2.Add(current2);
			}
		}
		PlantType val2 = list2[Random.Range(0, list2.Count)];
		CreatePlant.Instance.SetPlant(num5, num6, val2, (Plant)null, default(Vector2), true, true, (Plant)null);
		int num7 = ((Plant)plant).thePlantMaxHealth - ((Plant)plant).thePlantHealth;
		if (num7 <= 2000)
		{
			((Plant)plant).Recover((float)num7, (DamageType)0, true, false);
		}
		else
		{
			((Plant)plant).Recover(2000f, (DamageType)0, true, false);
		}
		if (((Plant)plant).thePlantHealth < 2000)
		{
			int num8 = ((Plant)plant).thePlantMaxHealth - ((Plant)plant).thePlantHealth;
			((Plant)plant).Recover((float)num8, (DamageType)0, true, false);
		}
		if (v == 0)
		{
			for (int k = 0; k < Board.Instance.columnNum; k++)
			{
				for (int l = 0; l < Board.Instance.rowNum; l++)
				{
					CreatePlant.Instance.SetPlant(k, l, (PlantType)238, (Plant)null, default(Vector2), true, true, (Plant)null);
				}
			}
			v++;
		}
		if (v > 0 && v < 3)
		{
			v++;
		}
		if (v == 3)
		{
			v = 0;
		}
	}

	public static void Abc(Plant plant)
	{
		plant.thePlantHealth = plant.thePlantMaxHealth / 2;
	}

	public static void InitText(Plant plant)
	{
		if ((Object)(object)ChargeText == (Object)null)
		{
		}
		if (!((Object)(object)ChargeTextShadow == (Object)null))
		{
		}
	}

	public static void UpdateText()
	{
		((TMP_Text)ChargeText).text = "Puni";
		((TMP_Text)ChargeTextShadow).text = "Puni";
	}

	public static void UpdateText1()
	{
		if (a == 0)
		{
			((TMP_Text)ChargeText).text = "Void";
			((TMP_Text)ChargeTextShadow).text = "Void";
		}
		if (a == 1)
		{
			((TMP_Text)ChargeText).text = "Element";
			((TMP_Text)ChargeTextShadow).text = "Element";
		}
		if (a == 2)
		{
			((TMP_Text)ChargeText).text = "Energy";
			((TMP_Text)ChargeTextShadow).text = "Energy";
		}
		if (a == 3)
		{
			((TMP_Text)ChargeText).text = "Life";
			((TMP_Text)ChargeTextShadow).text = "Life";
		}
		if (a == 4)
		{
			((TMP_Text)ChargeText).text = "Rebirth";
			((TMP_Text)ChargeTextShadow).text = "Rebirth";
		}
		if (a == 5)
		{
			((TMP_Text)ChargeText).text = "Eternity";
			((TMP_Text)ChargeTextShadow).text = "Eternity";
		}
		if (a == 6)
		{
			((TMP_Text)ChargeText).text = "Holiness";
			((TMP_Text)ChargeTextShadow).text = "Holiness";
		}
		if (a == 7)
		{
			((TMP_Text)ChargeText).text = "True Form";
			((TMP_Text)ChargeTextShadow).text = "True Form";
		}
	}
}
