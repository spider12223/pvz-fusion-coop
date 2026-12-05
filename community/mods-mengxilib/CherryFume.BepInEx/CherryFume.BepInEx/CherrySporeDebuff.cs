using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CherryFume.BepInEx;

public class CherrySporeDebuff(IntPtr ptr) : MonoBehaviour(ptr)
{
	private static readonly Color DeepRedTint = new Color(0.72f, 0.08f, 0.08f, 1f);

	private Zombie _zombie;

	private float _duration;

	private readonly List<SpriteRenderer> _renderers = new List<SpriteRenderer>();

	private readonly List<Color> _originalColors = new List<Color>();

	[HideFromIl2Cpp]
	public static void AttachOrRefresh(Zombie zombie, Plant sourcePlant)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).gameObject == null))
		{
			CherrySporeDeathTracker.Mark(zombie, sourcePlant);
			CherrySporeDebuff cherrySporeDebuff = ((Component)(object)zombie).gameObject.GetComponent<CherrySporeDebuff>();
			if (cherrySporeDebuff == null)
			{
				cherrySporeDebuff = ((Component)(object)zombie).gameObject.AddComponent<CherrySporeDebuff>();
			}
			if (cherrySporeDebuff != null)
			{
				cherrySporeDebuff.ResetDebuff(zombie, 3f);
			}
		}
	}

	[HideFromIl2Cpp]
	public void ResetDebuff(Zombie zombie, float duration)
	{
		_zombie = zombie;
		_duration = duration;
		ApplyDeepRedTint();
	}

	[HideFromIl2Cpp]
	public void ForceCleanup()
	{
		_duration = 0f;
		DestroySelf();
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			DestroySelf();
			return;
		}
		try
		{
			if (_zombie.beforeDying)
			{
				return;
			}
		}
		catch
		{
		}
		if (((Component)(object)_zombie).gameObject == null)
		{
			CherrySporeDeathTracker.Unmark(_zombie);
			DestroySelf();
			return;
		}
		try
		{
			if (!((Component)(object)_zombie).gameObject.activeInHierarchy)
			{
				CherrySporeDeathTracker.Unmark(_zombie);
				DestroySelf();
				return;
			}
		}
		catch
		{
			CherrySporeDeathTracker.Unmark(_zombie);
			DestroySelf();
			return;
		}
		_duration -= Time.deltaTime;
		if (_duration <= 0f)
		{
			CherrySporeDeathTracker.Unmark(_zombie);
			DestroySelf();
		}
	}

	[HideFromIl2Cpp]
	private void ApplyDeepRedTint()
	{
		_renderers.Clear();
		_originalColors.Clear();
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)_zombie).GetComponentsInChildren<SpriteRenderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SpriteRenderer spriteRenderer = componentsInChildren[i];
				if (!(spriteRenderer == null))
				{
					_renderers.Add(spriteRenderer);
					_originalColors.Add(spriteRenderer.color);
					spriteRenderer.color = DeepRedTint;
				}
			}
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void RestoreColors()
	{
		for (int i = 0; i < _renderers.Count && i < _originalColors.Count; i++)
		{
			try
			{
				if (_renderers[i] != null)
				{
					_renderers[i].color = _originalColors[i];
				}
			}
			catch
			{
			}
		}
		try
		{
			Zombie zombie = _zombie;
			if ((UnityEngine.Object)(object)zombie != null)
			{
				zombie.UpdateColor((Zombie.ZombieColor)0);
			}
		}
		catch
		{
		}
	}

	private void DestroySelf()
	{
		RestoreColors();
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}
}
