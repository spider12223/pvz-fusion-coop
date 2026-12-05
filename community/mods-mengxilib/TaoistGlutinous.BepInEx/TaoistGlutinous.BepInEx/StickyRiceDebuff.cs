using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace TaoistGlutinous.BepInEx;

public class StickyRiceDebuff : MonoBehaviour
{
	private const string IconNamePrefix = "StickyRiceIcon";

	private Zombie _zombie;

	private PlantType _fromType = (PlantType)(-1);

	private int _stacks;

	private float _timer;

	private bool _speedCaptured;

	private float _savedOriginSpeed;

	private float _savedSpeed;

	private bool _released;

	public StickyRiceDebuff()
		: base(ClassInjector.DerivedConstructorPointer<StickyRiceDebuff>())
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ClassInjector.DerivedConstructorBody(this);
	}

	public StickyRiceDebuff(IntPtr pointer)
		: base(pointer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	[HideFromIl2Cpp]
	public static void AttachOrRefresh(Zombie zombie, Plant source)
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null)
		{
			return;
		}
		try
		{
			if (zombie.beforeDying || !zombie.Alive || zombie.theHealth <= 0)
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
			StickyRiceDebuff stickyRiceDebuff = ((Component)(object)zombie).gameObject.GetComponent<StickyRiceDebuff>();
			if (stickyRiceDebuff == null)
			{
				stickyRiceDebuff = ((Component)(object)zombie).gameObject.AddComponent<StickyRiceDebuff>();
			}
			if (stickyRiceDebuff != null)
			{
				stickyRiceDebuff.Refresh(zombie, source);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 附加糯米团失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	[HideFromIl2Cpp]
	public static bool IsBoss(Zombie zombie)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			return (int)zombie.theZombieType == 44 || (int)zombie.theZombieType == 46;
		}
		catch
		{
			return false;
		}
	}

	[HideFromIl2Cpp]
	public void Refresh(Zombie zombie, Plant source)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_zombie = zombie;
		if ((UnityEngine.Object)(object)source != null)
		{
			_fromType = source.thePlantType;
		}
		_timer = 10f;
		_stacks = Math.Min(_stacks + 1, 3);
		bool flag = IsBoss(zombie);
		if (!flag && !_speedCaptured)
		{
			CaptureSpeed();
		}
		UpdateIcons();
		if (!flag)
		{
			EnforceRoot();
		}
		if (_stacks >= 3)
		{
			TriggerExplosion();
		}
	}

	private void Update()
	{
		if (_released)
		{
			return;
		}
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			Release();
			return;
		}
		try
		{
			if (_zombie.beforeDying || !_zombie.Alive || _zombie.theHealth <= 0)
			{
				Release();
				return;
			}
		}
		catch
		{
			Release();
			return;
		}
		_timer -= Time.deltaTime;
		if (_timer <= 0f)
		{
			Release();
			return;
		}
		if (!IsBoss(_zombie))
		{
			EnforceRoot();
		}
		PositionIcons();
	}

	private void CaptureSpeed()
	{
		try
		{
			_savedOriginSpeed = _zombie.theOriginSpeed;
			_savedSpeed = _zombie.theSpeed;
			_speedCaptured = true;
		}
		catch
		{
			_speedCaptured = false;
		}
	}

	private void EnforceRoot()
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		try
		{
			_zombie.theSpeed = 0f;
		}
		catch
		{
		}
		try
		{
			_zombie.theOriginSpeed = 0f;
		}
		catch
		{
		}
		try
		{
			if (((Entity)_zombie).anim != null)
			{
				((Entity)_zombie).anim.SetFloat("Speed", 0f);
			}
		}
		catch
		{
		}
		try
		{
			if (_zombie.rb != null)
			{
				_zombie.rb.velocity = Vector2.zero;
			}
		}
		catch
		{
		}
	}

	private void UpdateIcons()
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			bool flag = i < _stacks;
			Transform transform = ((Component)(object)_zombie).transform.Find("StickyRiceIcon" + i);
			if (flag)
			{
				if (transform == null)
				{
					transform = CreateIcon(i);
				}
				if (transform != null)
				{
					transform.gameObject.SetActive(value: true);
				}
			}
			else if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
		}
		PositionIcons();
	}

	private void PositionIcons()
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		Vector3 feetAnchor = GetFeetAnchor();
		float num = 0.3f;
		int num2 = Math.Min(_stacks, 3);
		float num3 = 0.45f;
		float num4 = feetAnchor.x - (float)(num2 - 1) * num3 * 0.5f;
		for (int i = 0; i < 3; i++)
		{
			Transform transform = ((Component)(object)_zombie).transform.Find("StickyRiceIcon" + i);
			if (transform == null || !transform.gameObject.activeSelf)
			{
				continue;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.sprite != null)
			{
				try
				{
					num = Mathf.Max(0.05f, component.bounds.size.y * 0.5f);
				}
				catch
				{
				}
			}
			transform.position = new Vector3(num4 + (float)i * num3, feetAnchor.y + num, 0f);
		}
	}

	private Vector3 GetFeetAnchor()
	{
		try
		{
			if (_zombie.col != null)
			{
				Bounds bounds = _zombie.col.bounds;
				return new Vector3(bounds.center.x, bounds.min.y, 0f);
			}
		}
		catch
		{
		}
		try
		{
			Vector2 colliderPosition = _zombie.ColliderPosition;
			return new Vector3(colliderPosition.x, colliderPosition.y - 0.5f, 0f);
		}
		catch
		{
		}
		try
		{
			return ((Component)(object)_zombie).transform.position;
		}
		catch
		{
		}
		return Vector3.zero;
	}

	private Transform CreateIcon(int index)
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return null;
		}
		try
		{
			GameObject gameObject = new GameObject("StickyRiceIcon" + index);
			gameObject.transform.SetParent(((Component)(object)_zombie).transform, worldPositionStays: false);
			gameObject.transform.localScale = new Vector3(1.7f, 1.7f, 1f);
			SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			if (Core.StickyRiceIcon != null)
			{
				spriteRenderer.sprite = Core.StickyRiceIcon;
			}
			spriteRenderer.sortingOrder = 10;
			return gameObject.transform;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 创建图标失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}

	private void DestroyIcons()
	{
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			Transform transform = ((Component)(object)_zombie).transform.Find("StickyRiceIcon" + i);
			if (transform != null)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
	}

	private void TriggerExplosion()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_zombie == null)
		{
			Release();
			return;
		}
		bool isEnabled = true;
		try
		{
			Vector3 position = ((Component)(object)_zombie).transform.position;
			int theZombieRow = _zombie.theZombieRow;
			Vector2 vector = new Vector2(position.x, position.y);
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(98, new Vector3(vector.x, vector.y, 0f), theZombieRow, true);
			}
			catch
			{
			}
			try
			{
				GameAPP.PlaySound(41, 1.8f, 1f);
			}
			catch
			{
			}
			try
			{
				ScreenShake.TriggerShake(0.25f);
			}
			catch
			{
			}
			try
			{
				if ((UnityEngine.Object)(object)((Entity)_zombie).board != null && ((Entity)_zombie).board.zombieArray != null)
				{
					foreach (Zombie item in ((Entity)_zombie).board.zombieArray)
					{
						if ((UnityEngine.Object)(object)item == null)
						{
							continue;
						}
						try
						{
							if (!item.beforeDying && item.Alive && item.theHealth > 0 && !item.isMindControlled)
							{
								Vector3 position2 = ((Component)(object)item).transform.position;
								float num = position2.x - vector.x;
								float num2 = position2.y - vector.y;
								if (num * num + num2 * num2 <= 25f)
								{
									item.TakeDamage(DmgType.Carred, 3600, _fromType);
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 毁灭爆炸伤害结算失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			try
			{
				if (!IsBoss(_zombie) && !_zombie.beforeDying && _zombie.Alive)
				{
					_zombie.Die(0);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 毁灭爆炸异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		Release();
	}

	private void Release()
	{
		if (_released)
		{
			return;
		}
		_released = true;
		_timer = 0f;
		if (_speedCaptured && (UnityEngine.Object)(object)_zombie != null)
		{
			try
			{
				_zombie.theOriginSpeed = _savedOriginSpeed;
			}
			catch
			{
			}
			try
			{
				_zombie.theSpeed = _savedSpeed;
			}
			catch
			{
			}
			try
			{
				if (((Entity)_zombie).anim != null)
				{
					Animator anim = ((Entity)_zombie).anim;
					float value;
					if (_savedSpeed > 0.001f)
					{
						value = _savedSpeed;
					}
					else
					{
						value = ((_savedOriginSpeed > 0.001f) ? _savedOriginSpeed : 1f);
					}
					anim.SetFloat("Speed", value);
				}
			}
			catch
			{
			}
			_speedCaptured = false;
		}
		DestroyIcons();
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		DestroyIcons();
		if (_speedCaptured && (UnityEngine.Object)(object)_zombie != null)
		{
			try
			{
				_zombie.theOriginSpeed = _savedOriginSpeed;
			}
			catch
			{
			}
			try
			{
				_zombie.theSpeed = _savedSpeed;
			}
			catch
			{
			}
			_speedCaptured = false;
		}
	}
}
