using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MelonadeMortar_BepInEx;

public class MelonadeMortar : MonoBehaviour
{
	public static int buff1 = -1;

	public static int buff2 = -1;

	private const float AutoSuperInterval = 10f;

	private float autoSuperTimer = 10f;

	private TextMeshPro countdownText;

	private TextMeshPro countdownShadow;

	private Transform countdownAnchor;

	private bool countdownInitialized;

	private string _lastDisplayedText;

	private static readonly Color CountdownColor = new Color32(173, 216, byte.MaxValue, byte.MaxValue);

	private static readonly Color CountdownShadowColor = new Color32(20, 35, 60, byte.MaxValue);

	private static readonly Vector2 CountdownOffset = new Vector2(0f, -0.6f);

	private static readonly Vector2 CountdownShadowOffset = new Vector2(0.02f, -0.62f);

	public Thrower plant => gameObject.GetComponent<Thrower>();

	public MelonadeMortar()
		: base(ClassInjector.DerivedConstructorPointer<MelonadeMortar>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MelonadeMortar(IntPtr ptr)
		: base(ptr)
	{
	}

	public void AnimShoot()
	{
		if (buff1 != -1 && Lawnf.TravelAdvanced((AdvBuff)buff1))
		{
			((Plant)plant).thePlantAttackCountDown = 0.5f;
			((Plant)plant).thePlantAttackInterval = 0.5f;
		}
		Vector3 position = transform.Find("Head").Find("Golden_Barrel-1").Find("Shoot")
			.transform.position;
		Vector3 position2 = transform.Find("Head").Find("Golden_Barrel-2").Find("Shoot")
			.transform.position;
		Vector3 position3 = transform.Find("Cannon").Find("Shoot").transform.position;
		Thrower val = plant;
		int attributeCount = ((Plant)val).attributeCount;
		((Plant)val).attributeCount = attributeCount + 1;
		for (int i = 1; i < 5; i++)
		{
			Vector3 vector = position;
			if (i > 2)
			{
				vector = position2;
			}
			Bullet val2 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(vector.x + 0.1f, vector.y + ((float)i + 1f) % 2f / 10f, ((Plant)plant).thePlantRow, (BulletType)97, (BulletMoveWay)0, false);
			val2.Damage = 40;
			val2.theBulletRow = ((Plant)plant).thePlantRow;
			if (((Plant)plant).attributeCount >= 3 || (buff1 != -1 && Lawnf.TravelAdvanced((AdvBuff)buff1)))
			{
				plant.ThrowerSearchZombie();
				Bullet val3 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(position3.x + 0.1f, position3.y, ((Plant)plant).thePlantRow, (BulletType)82, (BulletMoveWay)8, false);
				val3.acceleration = new Vector2(val3.acceleration.x, 0f - (float)i + 1.2f);
				val3.velocity = new Vector2(12f, val3.velocity.y);
				val3.Damage = 140;
				val3.theBulletRow = ((Plant)plant).thePlantRow;
			}
		}
		if (((Plant)plant).attributeCount >= 3)
		{
			((Plant)plant).attributeCount = 0;
		}
	}

	private void OnEnable()
	{
		ResetAutoSuperTimer();
	}

	private void OnDisable()
	{
		ResetAutoSuperTimer();
	}

	private void Update()
	{
		if (gameObject.activeInHierarchy)
		{
			HandleAutoSuperLogic();
			UpdateCountdownVisual();
		}
	}

	private void HandleAutoSuperLogic()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if (!IsBuff2Active())
		{
			ResetAutoSuperTimer();
			return;
		}
		autoSuperTimer -= Time.deltaTime;
		if (autoSuperTimer <= 0f)
		{
			autoSuperTimer += 10f;
			TriggerSuperSkill();
		}
	}

	private void TriggerSuperSkill()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)plant == null))
			{
				PlantType thePlantType = ((Plant)plant).thePlantType;
				if (CustomCore.SuperSkills.TryGetValue(thePlantType, out (Func<Plant, int>, Action<Plant>, int) value))
				{
					value.Item2?.Invoke((Plant)(object)plant);
					((Plant)plant).AnimSuperShoot();
				}
			}
		}
		catch
		{
		}
	}

	private void UpdateCountdownVisual()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if (!IsBuff2Active())
		{
			string text = "--";
			if (_lastDisplayedText != text)
			{
				if ((UnityEngine.Object)(object)countdownText != null)
				{
					((TMP_Text)countdownText).text = text;
				}
				if ((UnityEngine.Object)(object)countdownShadow != null)
				{
					((TMP_Text)countdownShadow).text = text;
				}
				_lastDisplayedText = text;
			}
			return;
		}
		EnsureCountdownText();
		if (!countdownInitialized)
		{
			return;
		}
		float num = Mathf.Clamp(autoSuperTimer, 0f, 10f);
		string text2 = ((num >= 1f) ? Mathf.CeilToInt(num).ToString() : num.ToString("0.0"));
		if (_lastDisplayedText != text2)
		{
			if ((UnityEngine.Object)(object)countdownText != null)
			{
				((TMP_Text)countdownText).text = text2;
			}
			if ((UnityEngine.Object)(object)countdownShadow != null)
			{
				((TMP_Text)countdownShadow).text = text2;
			}
			_lastDisplayedText = text2;
		}
	}

	private void EnsureCountdownText()
	{
		if (countdownInitialized || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		Transform transform = ResolveTextAnchor();
		if (transform == null)
		{
			return;
		}
		try
		{
			TextMeshPro val = TrySetPlantText("MelonadeMortarCountdown", CountdownColor, CountdownOffset, transform, 10f.ToString("0"), 1);
			TextMeshPro val2 = TrySetPlantText("MelonadeMortarCountdownShadow", CountdownShadowColor, CountdownShadowOffset, transform, 10f.ToString("0"), 0);
			countdownText = val;
			countdownShadow = val2;
			if ((UnityEngine.Object)(object)countdownText != null && (UnityEngine.Object)(object)countdownShadow != null)
			{
				countdownInitialized = true;
				countdownAnchor = transform;
				_lastDisplayedText = null;
			}
		}
		catch
		{
			countdownText = null;
			countdownShadow = null;
			countdownInitialized = false;
		}
	}

	private Transform ResolveTextAnchor()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		if (countdownAnchor != null)
		{
			return countdownAnchor;
		}
		Transform transform = null;
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("textHead");
			if (field != null)
			{
				GameObject gameObject = field.GetValue(plant) as GameObject;
				if (gameObject != null && gameObject != null)
				{
					transform = gameObject.transform;
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				PropertyInfo property = ((object)plant).GetType().GetProperty("textHead");
				if (property != null)
				{
					GameObject gameObject2 = property.GetValue(plant) as GameObject;
					if (gameObject2 != null && gameObject2 != null)
					{
						transform = gameObject2.transform;
					}
				}
			}
			catch
			{
			}
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)plant).transform.Find("TextHead");
				if (transform == null)
				{
					transform = ((Component)(object)plant).transform.Find("textHead");
				}
			}
			catch
			{
				transform = ((Component)(object)plant).transform;
			}
		}
		return transform ?? ((Component)(object)plant).transform;
	}

	private void ResetAutoSuperTimer()
	{
		autoSuperTimer = 10f;
		_lastDisplayedText = null;
	}

	private static bool IsBuff2Active()
	{
		if (buff2 != -1)
		{
			return Lawnf.TravelAdvanced((AdvBuff)buff2);
		}
		return false;
	}

	[HideFromIl2Cpp]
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
