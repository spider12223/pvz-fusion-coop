using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

public class RedStoneBlockComponent : MonoBehaviour
{
	private GameObject _body;

	private Renderer[] _renderers;

	private Behaviour[] _behaviours;

	private float _nextForceEnableTime;

	public RedStoneBlockComponent()
		: base(ClassInjector.DerivedConstructorPointer<RedStoneBlockComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RedStoneBlockComponent(nint ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		Cache();
		ForceEnable();
	}

	private void Update()
	{
		if (_body == null)
		{
			Cache();
		}
		if (!(_body == null) && Time.time >= _nextForceEnableTime)
		{
			ForceEnable();
			_nextForceEnableTime = Time.time + 0.2f;
		}
	}

	private void Cache()
	{
		try
		{
			Transform transform = base.transform.Find("WallNut_body");
			_body = ((transform != null) ? transform.gameObject : null);
			if (_body != null)
			{
				_renderers = _body.GetComponentsInChildren<Renderer>(includeInactive: true);
				_behaviours = _body.GetComponentsInChildren<Behaviour>(includeInactive: true);
			}
		}
		catch
		{
			_body = null;
			_renderers = null;
			_behaviours = null;
		}
	}

	private void ForceEnable()
	{
		if (_body == null)
		{
			return;
		}
		try
		{
			if (!_body.activeSelf)
			{
				_body.SetActive(value: true);
			}
			if (_renderers != null)
			{
				for (int i = 0; i < _renderers.Length; i++)
				{
					Renderer renderer = _renderers[i];
					if (renderer != null)
					{
						renderer.enabled = true;
					}
				}
			}
			if (_behaviours == null)
			{
				return;
			}
			for (int j = 0; j < _behaviours.Length; j++)
			{
				Behaviour behaviour = _behaviours[j];
				if (behaviour != null)
				{
					behaviour.enabled = true;
				}
			}
		}
		catch
		{
		}
	}
}
