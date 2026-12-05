using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateDeathObsidianFume.BepInEx;

public class ZombieDecayStatus : MonoBehaviour
{
	private const float RefreshInterval = 0.15f;

	private Zombie _zombie;

	private TextMeshPro _text;

	private float _timer;

	public int Stacks { get; private set; }

	public ZombieDecayStatus()
		: base(ClassInjector.DerivedConstructorPointer<ZombieDecayStatus>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ZombieDecayStatus(IntPtr ptr)
		: base(ptr)
	{
	}

	public static ZombieDecayStatus From(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return null;
		}
		if (((Component)(object)zombie).gameObject == null || ((Component)(object)zombie).transform == null)
		{
			return null;
		}
		if (!((Component)(object)zombie).gameObject.activeInHierarchy)
		{
			return null;
		}
		try
		{
			if (!((Component)(object)zombie).TryGetComponent(out ZombieDecayStatus component) || component == null)
			{
				component = ((Component)(object)zombie).gameObject.AddComponent<ZombieDecayStatus>();
			}
			component._zombie = zombie;
			component.EnsureText();
			return component;
		}
		catch
		{
			return null;
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_zombie == null || ((Component)(object)_zombie).gameObject == null || ((Component)(object)_zombie).transform == null)
		{
			DestroyText();
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!((Component)(object)_zombie).gameObject.activeInHierarchy)
		{
			DestroyText();
			UnityEngine.Object.Destroy(this);
			return;
		}
		_timer -= Time.deltaTime;
		if (_timer <= 0f)
		{
			_timer = 0.15f;
			UpdateText();
		}
	}

	public void AddStacks(int delta)
	{
		Stacks = Math.Max(0, Stacks + delta);
		UpdateText();
	}

	private void EnsureText()
	{
		if ((UnityEngine.Object)(object)_text != null || (UnityEngine.Object)(object)_zombie == null || ((Component)(object)_zombie).gameObject == null || ((Component)(object)_zombie).transform == null)
		{
			return;
		}
		Transform transform = ((Component)(object)_zombie).transform;
		if (!(transform == null) && !(transform.gameObject == null) && transform.gameObject.activeInHierarchy)
		{
			GameObject gameObject = new GameObject("DecayCounter");
			try
			{
				gameObject.transform.SetParent(transform, worldPositionStays: false);
			}
			catch
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			gameObject.transform.localPosition = new Vector3(0.8f, 2.1f, 0f);
			_text = gameObject.AddComponent<TextMeshPro>();
			((TMP_Text)_text).alignment = (TextAlignmentOptions)514;
			((TMP_Text)_text).fontSize = 10.5f;
			gameObject.transform.localScale = Vector3.one;
			((Graphic)(object)_text).color = new Color(0.7f, 0.45f, 1f);
			((TMP_Text)_text).text = "0";
			MeshRenderer component = ((Component)(object)_text).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingOrder = 350;
			}
		}
	}

	private void UpdateText()
	{
		if (!((UnityEngine.Object)(object)_text == null))
		{
			string text;
			if (Stacks >= 1000000)
			{
				text = $"{(float)Stacks / 1000000f:F1}M";
			}
			else
			{
				text = ((Stacks < 1000) ? Stacks.ToString() : $"{(float)Stacks / 1000f:F1}K");
			}
			((TMP_Text)_text).text = text;
		}
	}

	private void DestroyText()
	{
		if ((UnityEngine.Object)(object)_text != null)
		{
			UnityEngine.Object.Destroy(((Component)(object)_text).gameObject);
			_text = null;
		}
	}
}
