using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Il2CppInterop.Runtime;
using MengxiLib.MelonLoader.Patch;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader;

public class SelectCustomPlants : MonoBehaviour
{
	public static SelectCustomPlants Instance;

	public static GameObject CustomButton;

	public static GameObject CustomPage;

	public bool init;

	public static int PageCardMax => 54;

	public static Board board => Board.Instance;

	public static List<PlantType> GetPlants()
	{
		return GameAPP.resourcesManager.allPlants.ToArray().Where((PlantType t) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return !Enum.IsDefined<PlantType>(t);
		}).ToList();
	}

	public static void InitButton()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
			if ((UnityEngine.Object)(object)board == null)
			{
				return;
			}
			Transform transform;
			Transform transform2;
			if (!board.boardTag.isIZ)
			{
				transform = ((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/ShowCardLayout");
				transform2 = ((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/ShowCardLayout/ColorCards");
			}
			else
			{
				transform = IZBottomMenu.Instance.plantLibrary.transform.FindChild("Buttons");
				transform2 = IZBottomMenu.Instance.plantLibrary.transform.FindChild("Buttons/NextPage");
			}
			if (transform == null || transform2 == null)
			{
				return;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				if (transform.GetChild(i).name == "SelectCustomMengxi")
				{
					return;
				}
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(transform2.gameObject, transform).gameObject;
			gameObject.name = "SelectCustomMengxi";
			gameObject.SetActive(value: true);
			CustomTabLabel.MarkSelect(gameObject);
			UnityEngine.Object.Destroy((UnityEngine.Object)(object)gameObject.GetComponent<UIButton>());
			Instance = gameObject.AddComponent<SelectCustomPlants>();
			CustomButton = gameObject;
		}
		catch (Exception)
		{
		}
	}

	public void OpenPlantsCard()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Expected I4, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Expected I4, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)board == null)
			{
				return;
			}
			if (init && CustomPage != null)
			{
				if (!board.boardTag.isIZ)
				{
					for (int i = 0; i < ((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer").childCount; i++)
					{
						((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer").GetChild(i).gameObject.SetActive(value: false);
					}
				}
				else
				{
					for (int j = 0; j < IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid").childCount; j++)
					{
						IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid").GetChild(j).gameObject.SetActive(value: false);
					}
				}
				CustomPage.SetActive(value: true);
				return;
			}
			if (!board.boardTag.isIZ)
			{
				for (int k = 0; k < ((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer").childCount; k++)
				{
					((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer").GetChild(k).gameObject.SetActive(value: false);
				}
				GameObject gameObject = (CustomPage = UnityEngine.Object.Instantiate(((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer/ColorCards"), ((Component)(object)InGameUI.Instance).transform.FindChild("Bottom/SeedLibrary/Grid/CardPagesContainer")).gameObject);
				gameObject.name = "CustomCards";
				gameObject.SetActive(value: true);
				List<PlantType> plants = GetPlants();
				int count = plants.Count;
				int num = count / PageCardMax + ((count % PageCardMax > 0) ? 1 : 0);
				for (int num2 = gameObject.transform.childCount - 1; num2 >= 1; num2--)
				{
					UnityEngine.Object.DestroyImmediate(gameObject.transform.GetChild(num2).gameObject);
				}
				for (int num3 = gameObject.transform.GetChild(0).childCount - 1; num3 >= 1; num3--)
				{
					UnityEngine.Object.DestroyImmediate(gameObject.transform.GetChild(0).GetChild(num3).gameObject);
				}
				GameObject gameObject2 = gameObject.transform.GetChild(0).GetChild(0).gameObject;
				int num4 = count;
				gameObject.transform.GetChild(0).gameObject.name = "SampleGrid_1";
				for (int l = 1; l < num; l++)
				{
					UnityEngine.Object.Instantiate(gameObject.transform.GetChild(0).gameObject, gameObject.transform).name = $"SampleGrid_{l + 1}";
				}
				int num5 = 0;
				for (int m = 0; m < num; m++)
				{
					Transform child = gameObject.transform.GetChild(m);
					for (int n = 0; n < PageCardMax; n++)
					{
						PlantType val = plants[num5];
						GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2, child);
						CardUI component = gameObject3.transform.GetChild(1).GetComponent<CardUI>();
						Transform child2 = gameObject3.transform.GetChild(0);
						child2.localPosition = ((Component)(object)component).transform.localPosition;
						child2.localRotation = ((Component)(object)component).transform.localRotation;
						child2.localScale = ((Component)(object)component).transform.localScale;
						gameObject3.SetActive(value: true);
						Mouse.Instance.ChangeCardSprite(val, component);
						Image component2 = ((Component)(object)component).transform.GetChild(0).GetComponent<Image>();
						component2.sprite = GameAPP.resourcesManager.plantPreviews[val].GetComponent<SpriteRenderer>().sprite;
						child2.GetChild(0).GetComponent<Image>().sprite = component2.sprite;
						child2.GetChild(0).GetComponent<RectTransform>().sizeDelta = ((Component)(object)component).transform.GetChild(0).GetComponent<RectTransform>().sizeDelta;
						((TMP_Text)((Component)(object)component).transform.GetChild(1).GetComponent<TextMeshProUGUI>()).text = PlantDataManager.PlantData_Default[val].cost.ToString();
						((TMP_Text)child2.GetChild(1).GetComponent<TextMeshProUGUI>()).text = PlantDataManager.PlantData_Default[val].cost.ToString();
						gameObject3.gameObject.SetActive(value: true);
						((Component)(object)component).GetComponent<BoxCollider2D>().enabled = true;
						component.thePlantType = val;
						component.theSeedType = (int)val;
						component.theSeedCost = PlantDataManager.PlantData_Default[val].cost;
						component.fullCD = PlantDataManager.PlantData_Default[val].cd;
						gameObject3.name = ((object)val/*cast due to constrained. prefix*/).ToString();
						num5++;
						num4--;
						if (num4 == 0)
						{
							break;
						}
					}
				}
				UnityEngine.Object.DestroyImmediate(gameObject2);
			}
			else
			{
				for (int num6 = 0; num6 < IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid").childCount; num6++)
				{
					IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid").GetChild(num6).gameObject.SetActive(value: false);
				}
				GameObject gameObject4 = (CustomPage = UnityEngine.Object.Instantiate(IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid/全部植物"), IZBottomMenu.Instance.plantLibrary.transform.FindChild("Grid")).gameObject);
				gameObject4.name = "梦汐植物";
				gameObject4.SetActive(value: true);
				List<PlantType> plants2 = GetPlants();
				int count2 = plants2.Count;
				int num7 = count2 / PageCardMax + ((count2 % PageCardMax > 0) ? 1 : 0);
				for (int num8 = gameObject4.transform.childCount - 1; num8 >= 1; num8--)
				{
					UnityEngine.Object.DestroyImmediate(gameObject4.transform.GetChild(num8).gameObject);
				}
				for (int num9 = gameObject4.transform.GetChild(0).childCount - 1; num9 >= 1; num9--)
				{
					UnityEngine.Object.DestroyImmediate(gameObject4.transform.GetChild(0).GetChild(num9).gameObject);
				}
				GameObject gameObject5 = gameObject4.transform.GetChild(0).GetChild(0).gameObject;
				int num10 = count2;
				gameObject4.transform.GetChild(0).gameObject.name = "PlantCardPage_1";
				for (int num11 = 1; num11 < num7; num11++)
				{
					UnityEngine.Object.Instantiate(gameObject4.transform.GetChild(0).gameObject, gameObject4.transform).name = $"PlantCardPage_{num11 + 1}";
				}
				int num12 = 0;
				for (int num13 = 0; num13 < num7; num13++)
				{
					Transform child3 = gameObject4.transform.GetChild(num13);
					for (int num14 = 0; num14 < PageCardMax; num14++)
					{
						PlantType val2 = plants2[num12];
						GameObject gameObject6 = UnityEngine.Object.Instantiate(gameObject5, child3);
						CardUI component3 = gameObject6.transform.GetChild(0).GetComponent<CardUI>();
						gameObject6.SetActive(value: true);
						Image component4 = ((Component)(object)component3).transform.GetChild(0).GetComponent<Image>();
						component4.sprite = GameAPP.resourcesManager.plantPreviews[val2].GetComponent<SpriteRenderer>().sprite;
						component4.SetNativeSize();
						((TMP_Text)((Component)(object)component3).transform.GetChild(1).GetComponent<TextMeshProUGUI>()).text = PlantDataManager.PlantData_Default[val2].cost.ToString();
						((Component)(object)component3).gameObject.SetActive(value: true);
						Mouse.Instance.ChangeCardSprite(val2, component3);
						((Component)(object)component3).GetComponent<BoxCollider2D>().enabled = true;
						component3.thePlantType = val2;
						component3.theSeedType = (int)val2;
						component3.theSeedCost = 0;
						component3.fullCD = 0f;
						gameObject6.name = ((object)val2/*cast due to constrained. prefix*/).ToString();
						num12++;
						num10--;
						if (num10 == 0)
						{
							break;
						}
					}
				}
				UnityEngine.Object.DestroyImmediate(gameObject5);
			}
			init = true;
		}
		catch (Il2CppException)
		{
		}
	}

	public void Update()
	{
		RaycastHit2D raycastHit2D = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		if (Input.GetMouseButtonDown(0) && CustomButton != null && raycastHit2D.collider != null && raycastHit2D.collider.gameObject == CustomButton)
		{
			OpenPlantsCard();
		}
		if (CustomButton != null && raycastHit2D.collider != null && raycastHit2D.collider.gameObject == CustomButton)
		{
			CursorChange.SetClickCursor();
		}
	}
}
