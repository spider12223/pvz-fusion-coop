using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

public class RedStoneRepeaterComponent : MonoBehaviour
{
	private GameObject _repeater;

	private Renderer[] _renderers;

	private Behaviour[] _behaviours;

	private float _nextForceEnableTime;

	public RedStoneRepeaterComponent()
		: base(ClassInjector.DerivedConstructorPointer<RedStoneRepeaterComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RedStoneRepeaterComponent(nint ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		Cache();
		ForceEnable();
		try
		{
			Plant component = GetComponent<Plant>();
			if ((Object)(object)component != null)
			{
				component.isShort = true;
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		if (_repeater == null)
		{
			Cache();
		}
		if (!(_repeater == null) && Time.time >= _nextForceEnableTime)
		{
			ForceEnable();
			_nextForceEnableTime = Time.time + 0.2f;
		}
	}

	private void Cache()
	{
		try
		{
			Transform transform = base.transform.Find("Repeater");
			_repeater = ((transform != null) ? transform.gameObject : null);
			if (_repeater != null)
			{
				_renderers = _repeater.GetComponentsInChildren<Renderer>(includeInactive: true);
				_behaviours = _repeater.GetComponentsInChildren<Behaviour>(includeInactive: true);
			}
		}
		catch
		{
			_repeater = null;
			_renderers = null;
			_behaviours = null;
		}
	}

	private void ForceEnable()
	{
		if (_repeater == null)
		{
			return;
		}
		try
		{
			if (!_repeater.activeSelf)
			{
				_repeater.SetActive(value: true);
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
