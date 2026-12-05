using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

public class ChargeTextFollower : MonoBehaviour
{
	private TextMeshPro _text;

	private MeshRenderer _renderer;

	private Plant _plant;

	private HealthSlider _slider;

	private float _halfHeightWorld = -1f;

	private GameObject _healthContainer;

	public ChargeTextFollower()
		: base(ClassInjector.DerivedConstructorPointer<ChargeTextFollower>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ChargeTextFollower(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(TextMeshPro text, Plant plant, MeshRenderer renderer)
	{
		_text = text;
		_plant = plant;
		_renderer = renderer;
		_slider = null;
		_healthContainer = null;
		_halfHeightWorld = -1f;
	}

	private bool ResolveVisible()
	{
		if (!HolyStarGatling.ShowChargeTextEnabled)
		{
			return false;
		}
		try
		{
			if (_healthContainer != null)
			{
				return _healthContainer.activeInHierarchy;
			}
		}
		catch
		{
		}
		try
		{
			Board val = (((UnityEngine.Object)(object)_plant != null) ? ((Entity)_plant).board : null);
			if ((UnityEngine.Object)(object)val != null && val.showPlantHealth == 0)
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private void CacheHealthContainer()
	{
		if (_healthContainer != null || (UnityEngine.Object)(object)_slider == null)
		{
			return;
		}
		try
		{
			RectTransform healthTextContainer = _slider.healthTextContainer;
			if (healthTextContainer != null)
			{
				_healthContainer = healthTextContainer.gameObject;
			}
		}
		catch
		{
		}
	}

	internal void Tick()
	{
		try
		{
			if ((UnityEngine.Object)(object)_text == null || (UnityEngine.Object)(object)_plant == null)
			{
				return;
			}
			Transform transform = ((Component)(object)_plant).transform;
			if (transform == null)
			{
				return;
			}
			if (_renderer == null)
			{
				try
				{
					_renderer = ((Component)(object)_text).GetComponent<MeshRenderer>();
				}
				catch
				{
				}
			}
			bool flag = ResolveVisible();
			if (_renderer != null && _renderer.enabled != flag)
			{
				_renderer.enabled = flag;
			}
			if (flag && ChargeTextBinder.TryGetNumberAnchor(_plant, ref _slider, out var target))
			{
				CacheHealthContainer();
				Vector3 vector = transform.InverseTransformPoint(target);
				float num = 1f;
				try
				{
					Vector3 localScale = _text.transform.localScale;
					num = ((localScale.x > 0.0001f) ? (1f / localScale.x) : 1f);
				}
				catch
				{
				}
				float num2 = ResolveHalfHeightWorld();
				_text.transform.localPosition = new Vector3(vector.x, vector.y - num2 / num, 0f);
			}
		}
		catch
		{
		}
	}

	private float ResolveHalfHeightWorld()
	{
		try
		{
			if (_renderer != null)
			{
				float y = _renderer.bounds.extents.y;
				if (y > 0.0005f)
				{
					_halfHeightWorld = y;
					return y;
				}
			}
		}
		catch
		{
		}
		if (_halfHeightWorld > 0f)
		{
			return _halfHeightWorld;
		}
		return Mathf.Max(0.05f, HolyStarGatling.ChargeTextWorldFontSize * 0.5f);
	}

	private void Update()
	{
		Tick();
	}
}
