using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SunnyCommando_BepInEx;

public class SunnyCommandoSunStack : MonoBehaviour
{
	private Zombie _zombie;

	private TextMeshPro _textMesh;

	private Transform _textTransform;

	public int Stacks { get; private set; }

	public SunnyCommandoSunStack()
		: base(ClassInjector.DerivedConstructorPointer<SunnyCommandoSunStack>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SunnyCommandoSunStack(IntPtr ptr)
		: base(ptr)
	{
	}

	public static SunnyCommandoSunStack Ensure(Zombie zombie)
	{
		SunnyCommandoSunStack sunnyCommandoSunStack = ((Component)(object)zombie).GetComponent<SunnyCommandoSunStack>();
		if (sunnyCommandoSunStack == null)
		{
			sunnyCommandoSunStack = ((Component)(object)zombie).gameObject.AddComponent<SunnyCommandoSunStack>();
		}
		return sunnyCommandoSunStack;
	}

	private void Awake()
	{
		_zombie = GetComponent<Zombie>();
		CreateText();
		UpdateText();
	}

	private void OnDestroy()
	{
		if (_textTransform != null)
		{
			UnityEngine.Object.Destroy(_textTransform.gameObject);
			_textTransform = null;
			_textMesh = null;
		}
	}

	private void LateUpdate()
	{
		if (_textTransform == null || (UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		_textTransform.position = ((Component)(object)_zombie).transform.position + new Vector3(0.35f, 3f, 0f);
		Camera main = Camera.main;
		if (main != null)
		{
			Vector3 forward = _textTransform.position - main.transform.position;
			if (forward.sqrMagnitude > 0.001f)
			{
				_textTransform.rotation = Quaternion.LookRotation(forward);
			}
		}
	}

	public void AddStacks(int amount)
	{
		if (amount > 0)
		{
			Stacks += amount;
			UpdateText();
		}
	}

	public void ClearStacks()
	{
		Stacks = 0;
		UpdateText();
	}

	private void CreateText()
	{
		_textTransform = new GameObject("SunnySunStackText").transform;
		_textTransform.SetParent(transform, worldPositionStays: false);
		_textTransform.localPosition = new Vector3(0.35f, 3f, 0f);
		_textMesh = _textTransform.gameObject.AddComponent<TextMeshPro>();
		((TMP_Text)_textMesh).text = "0";
		((TMP_Text)_textMesh).fontSize = 12.8f;
		((Graphic)(object)_textMesh).color = new Color(1f, 0.92f, 0.2f);
		((TMP_Text)_textMesh).outlineWidth = 0.32f;
		((TMP_Text)_textMesh).outlineColor = Color.black;
		((TMP_Text)_textMesh).alignment = (TextAlignmentOptions)514;
		((TMP_Text)_textMesh).enableWordWrapping = false;
		((Graphic)(object)_textMesh).raycastTarget = false;
	}

	private void UpdateText()
	{
		if (!((UnityEngine.Object)(object)_textMesh == null))
		{
			((TMP_Text)_textMesh).text = Stacks.ToString();
		}
	}
}
