using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuperGoldNut.BepInEx;

public class SuperGoldNut : MonoBehaviour
{
	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	public static class SuperGoldNut_TakeDamage
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)__instance.thePlantType == PlantID)
			{
				Gold += 5;
				GoldByTakeDamage += 5;
				NotifyGoldChanged();
				if (damage > 50)
				{
					damage = 50;
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	public static class SuperGoldNut_Crashed
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)__instance.thePlantType == PlantID)
			{
				zombie.KnockBack(1f, (Zombie.KnockBackReason)0);
				((Entity)__instance).TakeDamage(50, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Board), "StartNextRound")]
	[HarmonyPatch(typeof(Board), "EnterNextRound")]
	[HarmonyPatch(typeof(Board), "TravelNextRound")]
	public static class SuperGoldNut_StartNextRound
	{
		[HarmonyPrefix]
		public static bool Prefix(Board __instance)
		{
			GoldByTakeDamage = 0;
			SummonZombieList.Clear();
			HasSummonZombies[0] = false;
			HasSummonZombies[1] = false;
			HasSummonZombies[2] = false;
			return true;
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	public static class SuperGoldNut_CreatePlant
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __result, PlantType theSeedType)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__result == null) && (int)theSeedType == PlantID)
			{
				EnsureComponent(((Component)(object)__result).gameObject);
			}
		}
	}

	[HarmonyPatch(typeof(StartGameBtn), "OnMouseUp")]
	public static class SuperGoldNut_StartGameBtn
	{
		[HarmonyPrefix]
		public static bool Prefix(StartGameBtn __instance)
		{
			Gold = 0;
			GoldByTakeDamage = 0;
			SummonZombieList.Clear();
			HasSummonZombies[0] = false;
			HasSummonZombies[1] = false;
			HasSummonZombies[2] = false;
			return true;
		}
	}

	private static readonly Color GoldColor = new Color(1f, 0.84f, 0f, 1f);

	private const float PlantTextFontSize = 2f;

	private const float PlantTextLocalScale = 0.9f;

	private const string PlantTextSortingLayer = "particle11";

	private const int PlantTextSortOrder = 10000;

	private static readonly Vector3 OverlayRootLocalPos = Vector3.zero;

	private static readonly Vector3 OverlayStateLocalPos = new Vector3(0f, -0.38f, 0f);

	private static readonly Vector3 OverlayStateShadowLocalPos = new Vector3(0.02f, -0.4f, 0f);

	private static readonly Vector3 OverlayGoldLocalPos = new Vector3(0f, -0.58f, 0f);

	private static readonly Vector3 OverlayGoldShadowLocalPos = new Vector3(0.02f, -0.6f, 0f);

	private static readonly Vector3 OverlayAxisFallbackRootPos = new Vector3(0f, -0.18f, 0f);

	private static readonly Vector3 OverlayAxisStateLocalPos = new Vector3(0f, 0.02f, 0f);

	private static readonly Vector3 OverlayAxisGoldLocalPos = new Vector3(0f, -0.2f, 0f);

	private const float ModeSwitchHoldSeconds = 1.5f;

	private const float ClickHitRadius = 1.35f;

	private bool useTextHeadAnchor;

	public static int PlantID = 1512;

	public static int GoldByTakeDamage = 0;

	public static List<bool> HasSummonZombies = new List<bool> { false, false, false };

	public float MouseDownTime;

	public bool SuperGoldState;

	public bool IsInitText;

	public TextMeshPro StateText;

	public TextMeshPro StateTextShadow;

	public TextMeshPro GoldText;

	public TextMeshPro GoldTextShadow;

	public int hitTimes;

	public float HitCountDown = -9999f;

	public bool IsHitting;

	public static List<(Zombie, int)> SummonZombieList = new List<(Zombie, int)>();

	private GameObject overlayRoot;

	private int cachedGold = -1;

	private float textInitReadyTime;

	private bool cachedState;

	private bool paidForCurrentSummon;

	public static int Gold { get; set; }

	public WallNut plant => gameObject.GetComponent<WallNut>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public int HitTimes
	{
		get
		{
			return hitTimes;
		}
		set
		{
			if (value > 3)
			{
				value = 3;
			}
			hitTimes = value;
		}
	}

	public SuperGoldNut()
		: base(ClassInjector.DerivedConstructorPointer<SuperGoldNut>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SuperGoldNut(IntPtr ptr)
		: base(ptr)
	{
	}

	public static SuperGoldNut EnsureComponent(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		SuperGoldNut component = go.GetComponent<SuperGoldNut>();
		if (component != null)
		{
			return component;
		}
		return go.AddComponent<SuperGoldNut>();
	}

	public void RefreshGoldDisplay()
	{
		cachedGold = Gold - 1;
		UpdateText();
	}

	public static void NotifyGoldChanged()
	{
		try
		{
			SuperGoldNut[] array = UnityEngine.Object.FindObjectsOfType<SuperGoldNut>();
			foreach (SuperGoldNut superGoldNut in array)
			{
				if (superGoldNut != null)
				{
					superGoldNut.RefreshGoldDisplay();
				}
			}
		}
		catch
		{
		}
	}

	private void Awake()
	{
		SuperGoldState = false;
	}

	private void Start()
	{
		textInitReadyTime = Time.time + 0.1f;
		TryInitText();
	}

	private void TryInitText()
	{
		if (!IsInitText && !((UnityEngine.Object)(object)plant == null))
		{
			InitText();
			if ((UnityEngine.Object)(object)StateText != null && (UnityEngine.Object)(object)GoldText != null)
			{
				IsInitText = true;
				cachedGold = Gold - 1;
				cachedState = !SuperGoldState;
				UpdateText();
				ApplyTextLayout();
			}
		}
	}

	private static bool IsInGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)GameAPP.theGameStatus == 0;
	}

	private void Update()
	{
		if (!IsInGame())
		{
			return;
		}
		if (!IsInitText && Time.time >= textInitReadyTime)
		{
			TryInitText();
		}
		if (IsInitText && (Gold != cachedGold || SuperGoldState != cachedState))
		{
			cachedGold = Gold;
			cachedState = SuperGoldState;
			UpdateText();
		}
		if (IsInitText)
		{
			SyncTextVisibility();
		}
		if (Input.GetKey(KeyCode.Mouse1) && IsHitThis())
		{
			MouseDownTime += Time.deltaTime;
		}
		else
		{
			MouseDownTime = 0f;
		}
		if (MouseDownTime >= 1.5f)
		{
			MouseDownTime = 0f;
			SuperGoldState = !SuperGoldState;
			cachedState = !cachedState;
			UpdateText();
		}
		if (SuperGoldState)
		{
			if (IsHitting)
			{
				HitCountDown -= Time.deltaTime;
				if (HitCountDown < 0f)
				{
					IsHitting = false;
					int num = HitTimes;
					if (num > 0 && num <= HasSummonZombies.Count && HasSummonZombies[num - 1])
					{
						if (paidForCurrentSummon)
						{
							Gold += 500;
							paidForCurrentSummon = false;
						}
					}
					else
					{
						SummonZombies(num);
						if (num > 0 && num <= HasSummonZombies.Count)
						{
							HasSummonZombies[num - 1] = true;
						}
						paidForCurrentSummon = false;
					}
					HitTimes = 0;
				}
			}
			if (Input.GetKeyDown(KeyCode.Mouse0) && IsHitThis())
			{
				if (HitCountDown < 0f)
				{
					if (Gold < 500)
					{
						return;
					}
					Gold -= 500;
					paidForCurrentSummon = true;
					cachedGold = Gold;
					UpdateText();
					HitCountDown = 2f;
					HitTimes = 1;
					IsHitting = true;
				}
				else
				{
					HitTimes++;
				}
			}
		}
		if (!SuperGoldState && Input.GetKeyDown(KeyCode.Mouse0) && IsHitThis())
		{
			SummonBigNut();
		}
	}

	private Transform GetOverlayAnchor()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		Transform transform = ResolveTextHead();
		if (transform != null)
		{
			useTextHeadAnchor = true;
			return transform;
		}
		useTextHeadAnchor = false;
		if (((Entity)plant).axis != null)
		{
			return ((Entity)plant).axis;
		}
		return ((Component)(object)plant).transform;
	}

	private Transform ResolveTextHead()
	{
		try
		{
			Transform transform = ((Component)(object)plant).transform.FindChild("textHead");
			if (transform == null)
			{
				transform = ((Component)(object)plant).transform.FindChild("TextHead");
			}
			if (transform != null)
			{
				return transform;
			}
		}
		catch
		{
		}
		return null;
	}

	private Vector3 GetOverlayRootLocalPos()
	{
		if (!useTextHeadAnchor)
		{
			return OverlayAxisFallbackRootPos;
		}
		return OverlayRootLocalPos;
	}

	private Vector3 GetStateLocalPos()
	{
		if (!useTextHeadAnchor)
		{
			return OverlayAxisStateLocalPos;
		}
		return OverlayStateLocalPos;
	}

	private Vector3 GetStateShadowLocalPos()
	{
		if (useTextHeadAnchor)
		{
			return OverlayStateShadowLocalPos;
		}
		return OverlayAxisStateLocalPos + new Vector3(0.02f, -0.02f, 0f);
	}

	private Vector3 GetGoldLocalPos()
	{
		if (!useTextHeadAnchor)
		{
			return OverlayAxisGoldLocalPos;
		}
		return OverlayGoldLocalPos;
	}

	private Vector3 GetGoldShadowLocalPos()
	{
		if (useTextHeadAnchor)
		{
			return OverlayGoldShadowLocalPos;
		}
		return OverlayAxisGoldLocalPos + new Vector3(0.02f, -0.02f, 0f);
	}

	private void HideLegacyPlantText()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		string[] array = new string[6] { "SuperGoldNut_State", "SuperGoldNut_StateShadow", "SuperGoldNut_Gold", "SuperGoldNut_GoldShadow", "SuperGoldNut_FallbackText", "状态" };
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				Transform transform = ((Component)(object)plant).transform.FindChild(array[i]);
				if (transform != null)
				{
					transform.gameObject.SetActive(value: false);
				}
			}
			Transform transform2 = ((Component)(object)plant).transform.FindChild("textHead");
			if (transform2 == null)
			{
				transform2 = ((Component)(object)plant).transform.FindChild("TextHead");
			}
			if (!(transform2 != null))
			{
				return;
			}
			for (int j = 0; j < transform2.childCount; j++)
			{
				Transform child = transform2.GetChild(j);
				if (child == null)
				{
					continue;
				}
				string text = child.name;
				for (int k = 0; k < array.Length; k++)
				{
					if (text == array[k])
					{
						child.gameObject.SetActive(value: false);
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	public void InitText()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		HideLegacyPlantText();
		Transform overlayAnchor = GetOverlayAnchor();
		if (!(overlayAnchor == null))
		{
			if (overlayRoot == null)
			{
				overlayRoot = new GameObject("SuperGoldNut_Overlay");
			}
			overlayRoot.transform.SetParent(overlayAnchor, worldPositionStays: false);
			overlayRoot.transform.localPosition = GetOverlayRootLocalPos();
			overlayRoot.transform.localRotation = Quaternion.identity;
			overlayRoot.transform.localScale = Vector3.one;
			if ((UnityEngine.Object)(object)StateText == null)
			{
				StateText = CreateOverlayText("SuperGoldNut_State", "回收", GetStateLocalPos(), GoldColor, isMainLine: true);
			}
			if ((UnityEngine.Object)(object)StateTextShadow == null)
			{
				StateTextShadow = CreateOverlayText("SuperGoldNut_StateShadow", "回收", GetStateShadowLocalPos(), Color.black, isMainLine: false);
			}
			if ((UnityEngine.Object)(object)GoldText == null)
			{
				GoldText = CreateOverlayText("SuperGoldNut_Gold", "0", GetGoldLocalPos(), GoldColor, isMainLine: true);
			}
			if ((UnityEngine.Object)(object)GoldTextShadow == null)
			{
				GoldTextShadow = CreateOverlayText("SuperGoldNut_GoldShadow", "0", GetGoldShadowLocalPos(), Color.black, isMainLine: false);
			}
			ApplyTextLayout();
		}
	}

	private TextMeshPro CreateOverlayText(string name, string text, Vector3 localPos, Color color, bool isMainLine)
	{
		Transform transform = overlayRoot.transform.Find(name);
		TextMeshPro val;
		if (transform != null)
		{
			val = transform.GetComponent<TextMeshPro>();
			if ((UnityEngine.Object)(object)val == null)
			{
				val = transform.gameObject.AddComponent<TextMeshPro>();
			}
		}
		else
		{
			GameObject gameObject = new GameObject(name);
			gameObject.transform.SetParent(overlayRoot.transform, worldPositionStays: false);
			val = gameObject.AddComponent<TextMeshPro>();
		}
		((TMP_Text)val).text = text;
		((TMP_Text)val).alignment = (TextAlignmentOptions)514;
		ConfigurePlantText(val, color, localPos, isMainLine);
		return val;
	}

	private void SyncTextVisibility()
	{
		bool flag = (UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject.activeInHierarchy;
		SetTmpVisible(StateText, flag);
		SetTmpVisible(StateTextShadow, flag);
		SetTmpVisible(GoldText, flag);
		SetTmpVisible(GoldTextShadow, flag);
		if (overlayRoot != null)
		{
			overlayRoot.SetActive(flag);
		}
	}

	private static void SetTmpVisible(TextMeshPro text, bool visible)
	{
		if ((UnityEngine.Object)(object)text == null)
		{
			return;
		}
		try
		{
			((Component)(object)text).gameObject.SetActive(visible);
		}
		catch
		{
		}
	}

	private void ConfigurePlantText(TextMeshPro textMeshPro, Color color, Vector3 localPos, bool isMainLine)
	{
		if ((UnityEngine.Object)(object)textMeshPro == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)GameAPP.font != null)
			{
				((TMP_Text)textMeshPro).font = GameAPP.font;
			}
			((TMP_Text)textMeshPro).fontSize = 2f;
			((Graphic)(object)textMeshPro).color = color;
			((TMP_Text)textMeshPro).enableWordWrapping = false;
			((Graphic)(object)textMeshPro).raycastTarget = false;
			((TMP_Text)textMeshPro).lineSpacing = 0f;
			((TMP_Text)textMeshPro).margin = new Vector4(0f, 0f, 0f, 0f);
			textMeshPro.transform.localPosition = localPos;
			textMeshPro.transform.localScale = Vector3.one * 0.9f;
			textMeshPro.transform.localRotation = Quaternion.identity;
			ApplyTextSorting(textMeshPro, isMainLine);
		}
		catch
		{
		}
	}

	private void ApplyTextSorting(TextMeshPro textMeshPro, bool isMainLine)
	{
		if ((UnityEngine.Object)(object)textMeshPro == null)
		{
			return;
		}
		int sortingOrder = 10000 + (isMainLine ? 1 : 0);
		try
		{
			textMeshPro.sortingOrder = sortingOrder;
			MeshRenderer component = ((Component)(object)textMeshPro).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = sortingOrder;
			}
		}
		catch
		{
		}
	}

	private void ApplyTextLayout()
	{
		ConfigurePlantText(StateText, GoldColor, GetStateLocalPos(), isMainLine: true);
		ConfigurePlantText(StateTextShadow, Color.black, GetStateShadowLocalPos(), isMainLine: false);
		ConfigurePlantText(GoldText, GoldColor, GetGoldLocalPos(), isMainLine: true);
		ConfigurePlantText(GoldTextShadow, Color.black, GetGoldShadowLocalPos(), isMainLine: false);
	}

	public void UpdateText()
	{
		string text = (SuperGoldState ? "贪欲" : "回收");
		string text2 = Gold.ToString();
		if ((UnityEngine.Object)(object)StateText == null || (UnityEngine.Object)(object)GoldText == null)
		{
			TryInitText();
		}
		if ((UnityEngine.Object)(object)StateText != null)
		{
			((TMP_Text)StateText).text = text;
		}
		if ((UnityEngine.Object)(object)StateTextShadow != null)
		{
			((TMP_Text)StateTextShadow).text = text;
		}
		if ((UnityEngine.Object)(object)GoldText != null)
		{
			((TMP_Text)GoldText).text = text2;
		}
		if ((UnityEngine.Object)(object)GoldTextShadow != null)
		{
			((TMP_Text)GoldTextShadow).text = text2;
		}
	}

	public bool IsHitThis()
	{
		if ((UnityEngine.Object)(object)plant == null || Camera.main == null)
		{
			return false;
		}
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (IsWithinClickRadius(vector))
		{
			return true;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(vector, Vector2.zero, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].collider == null) && IsPlantCollider(array[i].collider))
			{
				return true;
			}
		}
		Collider2D collider2D = Physics2D.OverlapCircle(vector, 0.4725f);
		if (collider2D != null)
		{
			return IsPlantCollider(collider2D);
		}
		return false;
	}

	private bool IsWithinClickRadius(Vector3 mouseWorld)
	{
		try
		{
			Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
			return Vector2.Distance(new Vector2(mouseWorld.x, mouseWorld.y), new Vector2(vector.x, vector.y)) <= 1.35f;
		}
		catch
		{
			return false;
		}
	}

	private bool IsPlantCollider(Collider2D collider)
	{
		if (collider == null)
		{
			return false;
		}
		if (collider.gameObject == ((Component)(object)plant).gameObject)
		{
			return true;
		}
		Plant val = collider.GetComponent<Plant>();
		if ((UnityEngine.Object)(object)val == null)
		{
			val = collider.GetComponentInParent<Plant>();
		}
		return (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)plant;
	}

	public void SummonBigNut()
	{
		if (Gold >= 500)
		{
			Gold -= 500;
			cachedGold = Gold;
			UpdateText();
			((Component)(object)CreatePlant.Instance.SetPlant(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow, (PlantType)255, (Plant)null, default(Vector2), true, true, (Plant)null)).gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ((Component)(object)plant).gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite;
		}
	}

	public void SummonZombies(int times)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		if (times == 1 && !HasSummonZombies[times - 1])
		{
			for (int i = 0; i < 6; i++)
			{
				ZombieType val = (((int)Board.Instance.roadType[i] != 0) ? ((ZombieType)200) : ((ZombieType)204));
				Zombie component = ((Component)(object)CreateZombie.Instance.SetZombie(((Plant)plant).thePlantRow, val, 9.9f, false)).GetComponent<Zombie>();
				StrongZombie(component, 2, 4);
				SummonedZombieTracker.Register(component, 150);
			}
		}
		if (times == 2 && !HasSummonZombies[times - 1])
		{
			for (int j = 0; j < Board.Instance.rowNum; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					ZombieType val2 = (((int)Board.Instance.roadType[j] != 0) ? ((ZombieType)200) : ((ZombieType)204));
					Zombie component2 = ((Component)(object)CreateZombie.Instance.SetZombie(j, val2, 9.9f, false)).GetComponent<Zombie>();
					StrongZombie(component2, 6, 8);
					SummonedZombieTracker.Register(component2, 45);
				}
				for (int l = 0; l < 4; l++)
				{
					ZombieType val3 = (((int)Board.Instance.roadType[j] != 0) ? ((ZombieType)200) : ((ZombieType)209));
					Zombie component3 = ((Component)(object)CreateZombie.Instance.SetZombie(j, val3, 9.9f, false)).GetComponent<Zombie>();
					StrongZombie(component3, 6, 8);
					SummonedZombieTracker.Register(component3, 45);
				}
			}
		}
		if (times < 3 || HasSummonZombies[times - 1])
		{
			return;
		}
		for (int m = 0; m < Board.Instance.rowNum; m++)
		{
			for (int n = 0; n < 3; n++)
			{
				Zombie component4 = ((Component)(object)CreateZombie.Instance.SetZombie(m, (ZombieType)26, 9.9f, false)).GetComponent<Zombie>();
				StrongZombie(component4, 18, 16);
				SummonedZombieTracker.Register(component4, 60);
			}
			for (int num = 0; num < 3; num++)
			{
				ZombieType val4 = (((int)Board.Instance.roadType[m] != 0) ? ((ZombieType)200) : ((ZombieType)209));
				Zombie component5 = ((Component)(object)CreateZombie.Instance.SetZombie(m, val4, 9.9f, false)).GetComponent<Zombie>();
				StrongZombie(component5, 18, 16);
				SummonedZombieTracker.Register(component5, 60);
			}
			for (int num2 = 0; num2 < 3; num2++)
			{
				ZombieType val5 = (((int)Board.Instance.roadType[m] != 0) ? ((ZombieType)200) : ((ZombieType)201));
				Zombie component6 = ((Component)(object)CreateZombie.Instance.SetZombie(m, val5, 9.9f, false)).GetComponent<Zombie>();
				StrongZombie(component6, 18, 16);
				SummonedZombieTracker.Register(component6, 60);
			}
			for (int num3 = 0; num3 < 5; num3++)
			{
				ZombieType val6 = (((int)Board.Instance.roadType[m] != 0) ? ((ZombieType)200) : ((ZombieType)226));
				Zombie component7 = ((Component)(object)CreateZombie.Instance.SetZombie(m, val6, 9.9f, false)).GetComponent<Zombie>();
				StrongZombie(component7, 18, 16);
				SummonedZombieTracker.Register(component7, 60);
			}
		}
	}

	public void StrongZombie(Zombie zombie, int HPTimes, int ATKTimes)
	{
		zombie.theMaxHealth *= HPTimes;
		zombie.theHealth *= HPTimes;
		zombie.theFirstArmorMaxHealth *= HPTimes;
		zombie.theFirstArmorHealth *= HPTimes;
		zombie.theSecondArmorMaxHealth *= HPTimes;
		zombie.theSecondArmorHealth *= HPTimes;
		zombie.theAttackDamage *= ATKTimes;
	}
}
