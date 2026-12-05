using Il2Cpp;
using MelonLoader;
using UnityEngine;

public class BurningStatus(nint ptr) : MonoBehaviour(ptr)
{
	private float _remainTime;

	private int _damagePerSecond;

	private Color _originalColor = Color.white;

	private bool _colorCached;

	private bool _colorApplied;

	public void ResetBurn(int damagePerSecond, float duration)
	{
		_damagePerSecond = damagePerSecond;
		_remainTime = duration;
		if (!_colorCached)
		{
			CacheOriginalColor();
		}
		ApplyBurnColor();
	}

	private void CacheOriginalColor()
	{
		try
		{
			SpriteRenderer componentInChildren = GetComponentInChildren<SpriteRenderer>();
			if (componentInChildren != null)
			{
				_originalColor = componentInChildren.color;
				_colorCached = true;
			}
		}
		catch
		{
		}
	}

	private void ApplyBurnColor()
	{
		try
		{
			SpriteRenderer componentInChildren = GetComponentInChildren<SpriteRenderer>();
			if (componentInChildren != null)
			{
				componentInChildren.color = new Color(0.8f, 0.1f, 0.1f, componentInChildren.color.a);
				_colorApplied = true;
			}
		}
		catch
		{
		}
	}

	private void RestoreColor()
	{
		if (!_colorApplied)
		{
			return;
		}
		try
		{
			SpriteRenderer componentInChildren = GetComponentInChildren<SpriteRenderer>();
			if (componentInChildren != null)
			{
				componentInChildren.color = new Color(_originalColor.r, _originalColor.g, _originalColor.b, componentInChildren.color.a);
			}
		}
		catch
		{
		}
		_colorApplied = false;
	}

	private void Update()
	{
		if (_remainTime <= 0f)
		{
			RestoreColor();
			Object.Destroy(this);
			return;
		}
		float deltaTime = Time.deltaTime;
		_remainTime -= deltaTime;
		try
		{
			Zombie component = GetComponent<Zombie>();
			if ((Object)(object)component != null)
			{
				float f = (float)_damagePerSecond * deltaTime;
				int num = Mathf.Max(1, Mathf.RoundToInt(f));
				component.BodyTakeDamage(num);
			}
		}
		catch
		{
		}
	}
}
