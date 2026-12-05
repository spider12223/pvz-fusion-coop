using Il2Cpp;
using MelonLoader;
using System.Collections;
using Il2CppGameLevel;
using HarmonyLib;
using Il2CppTMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(UIMgr))]
public static class UIMgrPatch
{
	private static Vector3 CalculatePosition(int col, int row)
	{
		return new Vector3(-300f + (float)(col * 150), 160f - (float)(row * 130));
	}

	[HarmonyPatch("EnterChallengeMenu")]
	[HarmonyPostfix]
	public static void PostEnterChallengeMenu()
	{
		((MonoBehaviour)(object)GameAPP.Instance).StartCoroutine(init());
		static IEnumerator init()
		{
			yield return null;
			Transform transform = GameAPP.canvas.GetChild(0).FindChild("Levels");
			Transform transform2 = transform.FindChild("FirstBtns");
			if (transform2.FindChild("CustomLevels") == null || transform2.FindChild("CustomLevels").IsDestroyed())
			{
				GameObject gameObject = Object.Instantiate(transform2.GetChild(0).gameObject, transform2);
				gameObject.name = "CustomLevels";
				gameObject.transform.localPosition = CalculatePosition((transform2.childCount - 1) % 6, (transform2.childCount - 1) / 6);
				Transform transform3 = gameObject.transform.FindChild("Window");
				((TMP_Text)transform3.FindChild("Name").GetComponent<TextMeshProUGUI>()).text = "二创关卡";
				GameObject gameObject2 = Object.Instantiate(transform.FindChild("PageAdvantureLevel").gameObject, transform);
				gameObject2.active = false;
				gameObject2.name = "PageCustomLevel";
				Transform transform4 = gameObject2.transform.FindChild("Pages");
				GameObject gameObject3 = Object.Instantiate(transform4.FindChild("Page1").FindChild("Lv1").gameObject);
				foreach (Transform componentsInChild in transform4.FindChild("Page1").GetComponentsInChildren<Transform>(includeInactive: true))
				{
					Object.Destroy(componentsInChild.gameObject);
				}
				GameObject gameObject4 = Object.Instantiate(transform4.FindChild("Page1").gameObject);
				Object.Destroy(transform4.FindChild("Page1").gameObject);
				Object.Destroy(transform4.FindChild("Page2").gameObject);
				Object.Destroy(transform4.FindChild("Page3").gameObject);
				int num = 0;
				foreach (CustomLevelData customLevel in CustomCore.CustomLevels)
				{
					if (num % 18 == 0)
					{
						Object.Instantiate(gameObject4, transform4).name = $"Pages{num / 18 + 1}";
					}
					int num2 = num % 6;
					int num3 = num / 6;
					_ = num3 / 3;
					GameObject gameObject5 = Object.Instantiate(gameObject3, transform4.FindChild($"Pages{num / 18 + 1}"));
					gameObject5.transform.localPosition = new Vector3(-50 + 150 * num2, 60 - 130 * num3, 0f);
					gameObject5.transform.GetChild(0).GetComponent<Image>().sprite = customLevel.Logo;
					gameObject5.transform.GetChild(1).GetComponent<Advanture_Btn>().levelType = (LevelType)66;
					gameObject5.transform.GetChild(1).GetComponent<Advanture_Btn>().buttonNumber = customLevel.ID;
					((TMP_Text)gameObject5.transform.GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>()).text = customLevel.Name();
					num++;
				}
				transform3.GetComponent<FirstBtns>().pageToOpen = gameObject2;
				((UIBtn)transform3.GetComponent<FirstBtns>()).originPosition = gameObject.transform.localPosition;
				Object.Destroy(gameObject4);
				Object.Destroy(gameObject3);
			}
		}
	}

	[HarmonyPatch("EnterGame")]
	[HarmonyPrefix]
	public static bool PreEnterGame(ref LevelType levelType, ref int levelNumber, ref int id, ref string name)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)levelType != 66)
		{
			return true;
		}
		CustomLevelData customLevelData = CustomCore.CustomLevels[levelNumber];
		SynergyManager.Instance.ClearAllSynergies();
		EventManager.ClearAllEvents();
		GameAPP.UIManager.PopAll();
		CamaraFollowMouse.Instance.ResetCamera();
		Time.timeScale = GameAPP.config.gameSpeed;
		GameAPP.theBoardType = levelType;
		GameAPP.theBoardLevel = levelNumber;
		if ((Object)(object)TravelMgr.Instance != null)
		{
			Object.Destroy((Object)(object)TravelMgr.Instance);
			TravelMgr._instance = null;
		}
		Board val = (GameAPP.board = new GameObject("Board")).AddComponent<Board>();
		Board.BoardTag boardTag = customLevelData.BoardTag;
		boardTag.disableSelectCard = !customLevelData.NeedSelectCard;
		val.boardTag = boardTag;
		val.rowNum = customLevelData.RowCount;
		val.theMaxWave = customLevelData.WaveCount();
		val.theSun = customLevelData.Sun();
		val.config.zombieHealthMultiplier = customLevelData.ZombieHealthRate();
		val.seedPool = customLevelData.SeedRainPlantTypes().ToIl2CppList();
		val.gridSystem.UpdateGrid(customLevelData.ColumnCount, customLevelData.RowCount);
		customLevelData.PostBoard(val);
		if (customLevelData.LevelData != null)
		{
			LevelManager.registry.RegisterPredefinedLevel(customLevelData.LevelData);
		}
		GameObject map = MapData_cs.GetMap(customLevelData.SceneType, val);
		InitZombieList.InitZombie(levelType, levelNumber, (SceneType)0, 0);
		GameAPP.Instance.PlayMusic((MusicType)1);
		GameAPP.theGameStatus = (GameStatus)2;
		customLevelData.PreInitBoard();
		customLevelData.PostInitBoard(((Component)(object)val).gameObject.AddComponent<InitBoard>());
		foreach (var item in customLevelData.PrePlants())
		{
			CreatePlant.Instance.SetPlant(item.Item1, item.Item2, item.Item3, (Plant)null, default(Vector2), false, true, (Plant)null);
		}
		for (int i = 0; i < val.rowNum; i++)
		{
			Transform transform = map.transform.FindChild($"floor{i}");
			val.plane.Add(transform);
			if (val.boardTag.isRoof)
			{
				GameObject gameObject2 = new GameObject("floor_roof");
				gameObject2.transform.SetParent(transform);
				gameObject2.transform.localPosition = new Vector3(0f, 0f, 0f);
			}
			IceRoad component = Object.Instantiate((Object)(GameObject)GamePrefabs.IceRoad, new Vector3(19.7f, 0.8f, 0f), Quaternion.identity, transform).GetComponent<IceRoad>();
			component.theRow = i;
			float roadStartX = (component.x = 19.7f);
			component.roadStartX = roadStartX;
			((Component)(object)component).transform.localPosition = new Vector3(19.7f, 0.8f, 0f);
			val.iceRoads.Add(component);
		}
		return false;
	}
}
