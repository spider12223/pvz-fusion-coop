using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

public class IFVPotatoPumpkinComponent : MonoBehaviour
{
	private int _lastHealth;

	private int _damageState;

	private bool _hasDied;

	private bool _initialized;

	private IFVPotatoPumpkinVisualHelper.VisualCache _visualCache;

	private IFVPumpkin Pumpkin
	{
		get
		{
			try
			{
				if (this == null || gameObject == null)
				{
					return null;
				}
				return gameObject.GetComponent<IFVPumpkin>();
			}
			catch
			{
				return null;
			}
		}
	}

	public IFVPotatoPumpkinComponent()
		: base(ClassInjector.DerivedConstructorPointer<IFVPotatoPumpkinComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public IFVPotatoPumpkinComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Start()
	{
	}

	private void InitializeIfNeeded()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (_initialized)
		{
			return;
		}
		IFVPumpkin pumpkin = Pumpkin;
		if ((UnityEngine.Object)(object)pumpkin == null)
		{
			return;
		}
		try
		{
			PlantType thePlantType;
			try
			{
				thePlantType = ((Plant)pumpkin).thePlantType;
			}
			catch
			{
				return;
			}
			if ((int)thePlantType != 1791)
			{
				try
				{
					((Plant)pumpkin).thePlantType = (PlantType)1791;
				}
				catch
				{
					return;
				}
			}
			try
			{
				((Plant)pumpkin).thePlantMaxHealth = 8000;
			}
			catch
			{
				return;
			}
			try
			{
				((Plant)pumpkin).isShort = true;
			}
			catch
			{
			}
			int num;
			try
			{
				num = ((Plant)pumpkin).thePlantHealth;
			}
			catch
			{
				return;
			}
			if (num <= 0 || num < 8000)
			{
				try
				{
					((Plant)pumpkin).thePlantHealth = 8000;
					num = 8000;
				}
				catch
				{
				}
			}
			_lastHealth = num;
			_damageState = 0;
			_hasDied = false;
			try
			{
				_visualCache = IFVPotatoPumpkinVisualHelper.BuildCache(((Component)(object)pumpkin).transform);
				IFVPotatoPumpkinVisualHelper.ConfigureShell(pumpkin);
			}
			catch
			{
			}
			_initialized = true;
			try
			{
				if (((Component)(object)pumpkin).gameObject != null && ((Component)(object)pumpkin).gameObject.activeInHierarchy)
				{
					((Plant)pumpkin).UpdateText();
				}
			}
			catch
			{
			}
			RefreshVisualImmediate();
		}
		catch
		{
		}
	}

	private void Update()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (!_initialized)
		{
			InitializeIfNeeded();
		}
		else
		{
			if (!IFVPotatoPumpkinVisualHelper.IsInGame())
			{
				return;
			}
			IFVPumpkin pumpkin = Pumpkin;
			if ((UnityEngine.Object)(object)pumpkin == null)
			{
				return;
			}
			try
			{
				if ((int)((Plant)pumpkin).thePlantType != 1791)
				{
					return;
				}
			}
			catch
			{
				return;
			}
			try
			{
				HandleDamageExplosion(pumpkin);
				HandleDeathExplosion(pumpkin);
			}
			catch
			{
			}
			try
			{
				UpdateDamageVisuals(pumpkin);
			}
			catch
			{
			}
		}
	}

	private void HandleDamageExplosion(IFVPumpkin p)
	{
		int num;
		try
		{
			num = ((Plant)p).thePlantHealth;
		}
		catch
		{
			return;
		}
		if (num < 0)
		{
			num = 0;
		}
		int num2 = ((Plant)p).thePlantMaxHealth;
		if (num2 <= 0)
		{
			num2 = 8000;
		}
		if (_damageState == 0 && num < num2 * 2 / 3)
		{
			_damageState = 1;
			Explode(p, 1800);
		}
		else if (_damageState == 1 && num < num2 / 3)
		{
			_damageState = 2;
			Explode(p, 1800);
		}
		_lastHealth = num;
	}

	private void Explode(IFVPumpkin p, int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)p == null || ((Component)(object)p).transform == null)
			{
				return;
			}
			Vector3 position = ((Component)(object)p).transform.position;
			int num = ((Plant)p).thePlantRow;
			if (num < 0)
			{
				num = 0;
			}
			LayerMask zombieLayer = ((Entity)p).zombieLayer;
			AoeDamage.SmallBombPotato(position, 1f, zombieLayer, num, damage, (PlantType)1791, (Il2CppSystem.Action<Zombie>)null);
			try
			{
				if ((UnityEngine.Object)(object)ParticleManager.Instance != null)
				{
					ParticleManager.Instance.SetParticle((ParticleType)8, new Vector2(position.x, position.y), 11, true, 0f);
				}
				else
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(8, position, num, true);
				}
			}
			catch
			{
			}
			GameAPP.PlaySound(47, 0.5f, 1f);
		}
		catch
		{
		}
	}

	private void HandleDeathExplosion(IFVPumpkin p)
	{
		if (!_hasDied)
		{
			int thePlantHealth;
			try
			{
				thePlantHealth = ((Plant)p).thePlantHealth;
			}
			catch
			{
				return;
			}
			if (thePlantHealth <= 0 && _lastHealth > 0)
			{
				_hasDied = true;
				Explode(p, 1800);
			}
		}
	}

	internal void RefreshVisualImmediate()
	{
		IFVPumpkin pumpkin = Pumpkin;
		if ((UnityEngine.Object)(object)pumpkin == null)
		{
			return;
		}
		if (_visualCache == null)
		{
			try
			{
				_visualCache = IFVPotatoPumpkinVisualHelper.BuildCache(((Component)(object)pumpkin).transform);
			}
			catch
			{
				return;
			}
		}
		try
		{
			IFVPotatoPumpkinVisualHelper.Refresh(pumpkin, _visualCache);
		}
		catch
		{
		}
	}

	private void UpdateDamageVisuals(IFVPumpkin p)
	{
		RefreshVisualImmediate();
	}
}
