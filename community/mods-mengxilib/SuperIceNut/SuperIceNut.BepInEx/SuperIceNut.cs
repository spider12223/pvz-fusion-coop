using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuperIceNut.BepInEx;

public class SuperIceNut : MonoBehaviour
{
	public static int PlantID = 1513;

	public int Charge;

	public bool IsInitText;

	public TextMeshPro ChargeText;

	public TextMeshPro ChargeTextShadow;

	public WallNut plant => gameObject.GetComponent<WallNut>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public SuperIceNut(IntPtr i)
		: base(i)
	{
	}

	private Transform GetTextHead()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			if ((UnityEngine.Object)(object)((Plant)plant).healthSlider != null)
			{
				PropertyInfo property = ((object)((Plant)plant).healthSlider).GetType().GetProperty("textHead");
				if (property != null)
				{
					object value = property.GetValue(((Plant)plant).healthSlider);
					Transform transform = value as Transform;
					if (transform != null && transform != null)
					{
						return transform;
					}
					GameObject gameObject = value as GameObject;
					if (gameObject != null && gameObject != null)
					{
						return gameObject.transform;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			PropertyInfo property2 = ((object)plant).GetType().GetProperty("textHead");
			if (property2 != null)
			{
				object value2 = property2.GetValue(plant);
				GameObject gameObject2 = value2 as GameObject;
				if (gameObject2 != null && gameObject2 != null)
				{
					return gameObject2.transform;
				}
				Transform transform2 = value2 as Transform;
				if (transform2 != null && transform2 != null)
				{
					return transform2;
				}
			}
		}
		catch
		{
		}
		try
		{
			Transform transform3 = ((Component)(object)plant).gameObject.transform.FindChild("textHead");
			if (transform3 != null)
			{
				try
				{
					if ((UnityEngine.Object)(object)((Plant)plant).healthSlider != null)
					{
						PropertyInfo property3 = ((object)((Plant)plant).healthSlider).GetType().GetProperty("textHead");
						if (property3 != null && property3.GetValue(((Plant)plant).healthSlider) == null)
						{
							property3.SetValue(((Plant)plant).healthSlider, transform3);
						}
					}
				}
				catch
				{
				}
				return transform3;
			}
		}
		catch
		{
		}
		try
		{
			Transform transform4 = ((Component)(object)plant).transform.Find("TextHead");
			if (transform4 != null)
			{
				return transform4;
			}
			transform4 = ((Component)(object)plant).transform.Find("textHead");
			if (transform4 != null)
			{
				return transform4;
			}
		}
		catch
		{
		}
		return null;
	}

	private void Awake()
	{
		Charge = 0;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)GameAPP.theGameStatus == 4)
		{
			return;
		}
		Transform textHead = GetTextHead();
		if (IsInitText && textHead != null)
		{
			UpdateText();
		}
		if (!IsInitText && textHead != null)
		{
			try
			{
				textHead.GetChild(0);
				InitText();
				IsInitText = true;
			}
			catch (Exception)
			{
			}
		}
		if (Charge >= 10 && Input.GetKeyDown(KeyCode.Mouse0) && IsHitThis())
		{
			SummonBigNut();
		}
	}

	public bool IsHitThis()
	{
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, Vector2.zero);
		if (raycastHit2D.collider != null)
		{
			return raycastHit2D.collider.gameObject == ((Component)(object)plant).gameObject;
		}
		return false;
	}

	public void SummonBigNut()
	{
		if (Charge >= 10)
		{
			Charge -= 10;
			((Component)(object)CreatePlant.Instance.SetPlant(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow, (PlantType)255, (Plant)null, default(Vector2), true, true, (Plant)null)).transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ((Component)(object)plant).gameObject.transform.GetChild(3).GetComponent<SpriteRenderer>().sprite;
		}
	}

	public void InitText()
	{
		Transform textHead = GetTextHead();
		if (!(textHead == null))
		{
			if ((UnityEngine.Object)(object)ChargeText == null)
			{
				ChargeText = TrySetPlantText("充能", Color.green, new Vector2(0f, -0.7f), textHead, "0", 1);
			}
			if ((UnityEngine.Object)(object)ChargeTextShadow == null)
			{
				ChargeTextShadow = TrySetPlantText("充能", Color.black, new Vector2(0.02f, -0.72f), textHead, "0", 1);
			}
		}
	}

	public void UpdateText()
	{
		((TMP_Text)ChargeText).text = Charge.ToString();
		((TMP_Text)ChargeTextShadow).text = Charge.ToString();
	}

	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 2.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}
}
