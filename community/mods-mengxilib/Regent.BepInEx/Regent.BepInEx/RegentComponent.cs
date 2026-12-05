using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace Regent.BepInEx;

public class RegentComponent : MonoBehaviour
{
	private BigGatling _plant;

	private AudioSource _audioSource;

	private const int SHIELD_AMOUNT = 8000;

	private const int METEOR_DAMAGE = 18000;

	private const int DAMAGE_CAP = 8000;

	private const float SHIELD_INTERVAL = 5f;

	private const float ATTACK_COOLDOWN = 30f;

	private const float ATTACK_DURATION = 30f;

	private const float ATTACK_START_DELAY = 2f;

	private const float METEOR_INTERVAL = 3f;

	private const float DIE_DELAY = 5f;

	private const float METEOR_RADIUS = 1.25f;

	private const float METEOR_FLY_TIME = 0.9f;

	private const float METEOR_SCALE_MULTIPLIER = 0.03f;

	private const float ATTACK_SOUND_VOLUME_MULTIPLIER = 12f;

	private float _shieldTimer = 5f;

	private float _attackCooldownTimer = 30f;

	private float _attackTimer;

	private float _attackStartDelayTimer;

	private float _meteorTimer;

	private bool _isAttacking;

	private bool _isDying;

	private bool _startedAttackLoop;

	private bool _allowFinalDie;

	public bool IsDying => _isDying;

	public bool AllowFinalDie => _allowFinalDie;

	public static int DamageCap => 8000;

	public RegentComponent()
		: base(ClassInjector.DerivedConstructorPointer<RegentComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public RegentComponent(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		_plant = gameObject.GetComponent<BigGatling>();
		_audioSource = gameObject.GetComponent<AudioSource>();
		if (_audioSource == null)
		{
			_audioSource = gameObject.AddComponent<AudioSource>();
		}
		if ((UnityEngine.Object)(object)_plant != null && ((Entity)_plant).anim != null)
		{
			((Entity)_plant).anim.SetTrigger("idle");
		}
	}

	public void Update()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)_plant == null) && !((UnityEngine.Object)(object)((Entity)_plant).board == null) && !((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0)
		{
			if (_isDying || ((Plant)_plant).thePlantHealth <= 0)
			{
				BeginDeath();
				return;
			}
			UpdateShield();
			UpdateAttackLoop();
		}
	}

	private void UpdateShield()
	{
		_shieldTimer -= Time.deltaTime;
		if (_shieldTimer <= 0f)
		{
			_shieldTimer = 5f;
			BigGatling plant = _plant;
			((Plant)plant).theShieldHealth = ((Plant)plant).theShieldHealth + 8000;
		}
		RefreshShieldUi();
	}

	private void UpdateAttackLoop()
	{
		if (!_isAttacking)
		{
			_attackCooldownTimer -= Time.deltaTime;
			if (_attackCooldownTimer <= 0f)
			{
				EnterAttackState();
			}
			return;
		}
		_attackTimer -= Time.deltaTime;
		_attackStartDelayTimer -= Time.deltaTime;
		if (_attackStartDelayTimer <= 0f)
		{
			_meteorTimer -= Time.deltaTime;
			if (_meteorTimer <= 0f)
			{
				_meteorTimer = 3f;
				DropMeteorsAtAllZombies();
			}
		}
		if (_attackTimer <= 0f)
		{
			ExitAttackState();
		}
	}

	private void EnterAttackState()
	{
		_isAttacking = true;
		_attackTimer = 30f;
		_attackStartDelayTimer = 2f;
		_meteorTimer = 0f;
		if (((Entity)_plant).anim != null)
		{
			((Entity)_plant).anim.SetTrigger("attack");
		}
	}

	private void ExitAttackState()
	{
		_isAttacking = false;
		_attackCooldownTimer = 30f;
		if (((Entity)_plant).anim != null)
		{
			((Entity)_plant).anim.SetTrigger("finish");
			((Entity)_plant).anim.SetTrigger("idle");
		}
	}

	private void DropMeteorsAtAllZombies()
	{
		Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		Zombie val = null;
		float num = float.MaxValue;
		foreach (Zombie item in componentsInChildren)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.beforeDying && !item.isMindControlled && item.theHealth > 0)
			{
				float num2 = ((((Entity)item).axis != null) ? ((Entity)item).axis.position.x : ((Component)(object)item).transform.position.x);
				if (num2 < num)
				{
					num = num2;
					val = item;
				}
			}
		}
		if ((UnityEngine.Object)(object)val != null)
		{
			Vector3 targetPos = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
			targetPos.z = 0f;
			SpawnMeteorAt(targetPos);
			PlayAttackSound();
		}
	}

	private void SpawnMeteorAt(Vector3 targetPos)
	{
		if (!(Core.RegentBoomPrefab == null) && !((UnityEngine.Object)(object)_plant == null) && !((UnityEngine.Object)(object)((Entity)_plant).board == null))
		{
			Vector3 vector = new Vector3(targetPos.x - 5f, targetPos.y + 8f, 0f);
			GameObject gameObject = UnityEngine.Object.Instantiate(Core.RegentBoomPrefab, vector, Quaternion.identity, ((Component)(object)((Entity)_plant).board).transform);
			if (gameObject != null)
			{
				gameObject.transform.localScale = gameObject.transform.localScale * 0.03f;
				Extensions.StartCoroutine((MonoBehaviour)(object)_plant, MeteorFallAndExplode(gameObject, vector, targetPos, 0.9f));
			}
		}
	}

	private void ExplodeAt(Vector3 targetPos)
	{
		try
		{
			int rowFromY = Mouse.Instance.GetRowFromY(targetPos.x, targetPos.y);
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(targetPos.x, targetPos.y, 0f), rowFromY, true);
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(41, 0.6f, 1f);
		}
		catch
		{
		}
		int mask = LayerMask.GetMask("Zombie");
		Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(targetPos, 1.25f, mask);
		if (il2CppReferenceArray == null)
		{
			return;
		}
		foreach (Collider2D item in il2CppReferenceArray)
		{
			if (!(item == null))
			{
				Zombie component = item.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled && component.theHealth > 0)
				{
					component.BodyTakeDamage(18000);
				}
			}
		}
	}

	private void PlayAttackSound()
	{
		if (!(_audioSource == null) && !(Core.RegentAttackClip == null))
		{
			_audioSource.spatialBlend = 0f;
			_audioSource.PlayOneShot(Core.RegentAttackClip, 12f);
		}
	}

	public void PlayShieldFx()
	{
		if (Core.RegentShieldPrefab == null || (UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)((Entity)_plant).board == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(Core.RegentShieldPrefab, ((Component)(object)_plant).transform.position + new Vector3(0f, 0.4f, 0f), Quaternion.identity, ((Component)(object)_plant).transform);
		if (!(gameObject != null))
		{
			return;
		}
		SortingGroup component = ((Component)(object)_plant).GetComponent<SortingGroup>();
		if (component != null)
		{
			SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.AddComponent<SortingGroup>();
			}
			sortingGroup.sortingLayerID = component.sortingLayerID;
			sortingGroup.sortingOrder = component.sortingOrder + 100;
		}
		Extensions.StartCoroutine((MonoBehaviour)(object)_plant, DestroyAfterDelay(gameObject, 1.2f));
	}

	public void BeginDeath()
	{
		if (_isDying || (UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		_isDying = true;
		if (((Entity)_plant).anim != null)
		{
			((Entity)_plant).anim.SetTrigger("die");
		}
		Il2CppArrayBase<Collider2D> componentsInChildren = ((Component)(object)_plant).GetComponentsInChildren<Collider2D>(true);
		if (componentsInChildren != null)
		{
			foreach (Collider2D item in componentsInChildren)
			{
				if (item != null)
				{
					item.enabled = false;
				}
			}
		}
		if (!_startedAttackLoop)
		{
			_startedAttackLoop = true;
			Extensions.StartCoroutine((MonoBehaviour)(object)_plant, DelayDie());
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayDie()
	{
		yield return new WaitForSeconds(5f);
		_allowFinalDie = true;
		if ((UnityEngine.Object)(object)_plant != null)
		{
			((Plant)_plant).Die((Plant.DieReason)0);
		}
	}

	private void RefreshShieldUi()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant != null && (UnityEngine.Object)(object)((Plant)_plant).healthSlider != null)
			{
				((Plant)_plant).UpdateText();
			}
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator MeteorFallAndExplode(GameObject boom, Vector3 startPos, Vector3 targetPos, float flyTime)
	{
		float elapsed = 0f;
		while (elapsed < flyTime)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / flyTime);
			if (boom != null)
			{
				boom.transform.position = Vector3.Lerp(startPos, targetPos, t);
			}
			yield return null;
		}
		if (boom != null)
		{
			UnityEngine.Object.Destroy(boom);
		}
		ExplodeAt(targetPos);
	}

	[HideFromIl2Cpp]
	private IEnumerator DestroyAfterDelay(GameObject go, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (go != null)
		{
			UnityEngine.Object.Destroy(go);
		}
	}
}
