using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MilkyBlover.BepInEx;

[HarmonyPatch(typeof(InitBoard), "RightMoveCamera")]
public static class InitBoardPatch
{
	public static void Postfix()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GameObject gameObject = GameObject.Find("Blover");
			GameObject gameObject2 = Object.Instantiate(gameObject, gameObject.transform.parent.parent.parent.GetChild(1).GetChild(0));
			gameObject2.name = "MilkyBlover";
			GameObject gameObject3 = gameObject2.transform.GetChild(0).gameObject;
			Lawnf.ChangeCardSprite((PlantType)169, gameObject3);
			gameObject3.GetComponent<Image>().sprite = GameAPP.spritePrefab[208];
			((TMP_Text)gameObject3.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>()).text = PlantDataManager.GetPlantData((PlantType)169).cost.ToString();
			if (Board.Instance != null && (Board.Instance.boardTag.enableTravelPlant || Board.Instance.boardTag.enableAllTravelPlant || GameAPP.developerMode))
			{
				GameObject gameObject4 = gameObject2.transform.GetChild(2).gameObject;
				Lawnf.ChangeCardSprite((PlantType)169, gameObject4);
				gameObject4.GetComponent<Image>().sprite = GameAPP.spritePrefab[208];
				gameObject4.GetComponent<CardUI>().CD = PlantDataManager.GetPlantData((PlantType)169).cd;
				gameObject4.GetComponent<CardUI>().theSeedCost = PlantDataManager.GetPlantData((PlantType)169).cost;
				gameObject4.GetComponent<CardUI>().thePlantType = (PlantType)169;
				gameObject4.GetComponent<CardUI>().theSeedType = 169;
				InGameUI.Instance.cards.Add(gameObject4.GetComponent<CardUI>());
				GameObject gameObject5 = gameObject2.transform.GetChild(1).gameObject;
				Lawnf.ChangeCardSprite((PlantType)169, gameObject5);
				gameObject5.GetComponent<Image>().sprite = GameAPP.spritePrefab[208];
				gameObject5.GetComponent<CardUI>().CD = PlantDataManager.GetPlantData((PlantType)169).cd;
				gameObject5.GetComponent<CardUI>().theSeedCost = PlantDataManager.GetPlantData((PlantType)169).cost;
				gameObject5.GetComponent<CardUI>().thePlantType = (PlantType)169;
				gameObject5.GetComponent<CardUI>().theSeedType = 169;
				InGameUI.Instance.cards.Add(gameObject5.GetComponent<CardUI>());
			}
			else
			{
				Object.Destroy(gameObject2.transform.GetChild(1).gameObject);
				Object.Destroy(gameObject2.transform.GetChild(2).gameObject);
			}
		}
		catch
		{
		}
	}
}
