using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public class CheckCardState : MonoBehaviour
{
	public GameObject? card;

	public PlantType cardType = (PlantType)(-1);

	public CardUI? movingCardUI;

	public bool isNormalCard;

	public void Start()
	{
		CustomCore.checkBehaviours.Add(this);
	}

	public void CheckState()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		List<PlantType> list = new List<PlantType>();
		Dictionary<PlantType, List<bool>> dictionary = new Dictionary<PlantType, List<bool>>();
		GameObject gameObject = null;
		if ((Object)(object)Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			gameObject = InGameUI.Instance.SeedBank.transform.GetChild(0).gameObject;
		}
		else if ((Object)(object)Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			gameObject = ((Component)(object)InGameUI_IZ.Instance).transform.FindChild("SeedBank/SeedGroup").gameObject;
		}
		if (gameObject == null)
		{
			return;
		}
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
			if (gameObject2.transform.childCount > 0)
			{
				list.Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType);
				if (!dictionary.ContainsKey(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType))
				{
					dictionary.Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType, new List<bool> { gameObject2.transform.GetChild(0).GetComponent<CardUI>().isExtra });
				}
				else
				{
					dictionary[gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType].Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().isExtra);
				}
			}
		}
		if (card != (Object)(object)movingCardUI && card.transform.childCount >= 2 && movingCardUI.thePlantType == cardType && !isNormalCard)
		{
			if (list.Contains(cardType))
			{
				card.transform.GetChild(1).gameObject.SetActive(value: false);
			}
			else
			{
				card.transform.GetChild(1).gameObject.SetActive(value: true);
			}
		}
		if (card != (Object)(object)movingCardUI && card.transform.childCount >= 3 && movingCardUI.thePlantType == cardType && isNormalCard)
		{
			if (dictionary.ContainsKey(cardType) && dictionary[cardType].Contains(item: true))
			{
				card.transform.GetChild(1).gameObject.SetActive(value: false);
			}
			else
			{
				card.transform.GetChild(1).gameObject.SetActive(value: true);
			}
			if (dictionary.ContainsKey(cardType) && dictionary[cardType].Contains(item: false))
			{
				card.transform.GetChild(2).gameObject.SetActive(value: false);
			}
			else
			{
				card.transform.GetChild(2).gameObject.SetActive(value: true);
			}
		}
	}

	public CheckCardState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
