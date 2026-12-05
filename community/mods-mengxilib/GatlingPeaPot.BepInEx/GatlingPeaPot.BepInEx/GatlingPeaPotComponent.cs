using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GatlingPeaPot.BepInEx;

public class GatlingPeaPotComponent : MonoBehaviour
{
	private float _lastVolleyTime = -999f;

	private const float VolleyDebounceSeconds = 0.08f;

	private static readonly int ShootTriggerId = Animator.StringToHash("shoot");

	private Pot _plant;

	private Animator _anim;

	private GatlingPeaPotAnimBridge _wiredBridge;

	internal float CachedPlantAnimSpeed = 1f;

	public GatlingPeaPotComponent()
		: base(ClassInjector.DerivedConstructorPointer<GatlingPeaPotComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GatlingPeaPotComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnDestroy()
	{
		TearDownBridge();
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<Pot>();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).alwaysLightUp = true;
				((Plant)_plant).isShort = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] Awake: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null))
			{
				EnsurePlantTransforms();
				if (((Plant)_plant).thePlantAttackInterval < 0.05f)
				{
					((Plant)_plant).thePlantAttackInterval = 1.5f;
				}
				if (((Plant)_plant).thePlantAttackCountDown < 0.05f)
				{
					((Plant)_plant).thePlantAttackCountDown = Mathf.Min(0.2f, ((Plant)_plant).thePlantAttackInterval);
				}
				if (((Plant)_plant).attackDamage <= 0)
				{
					((Plant)_plant).attackDamage = 20;
				}
				ResolveAnimatorAndBridge();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] Start: " + ex.Message);
		}
	}

	private void LateUpdate()
	{
		if (Time.frameCount <= 8)
		{
			EnsurePlantTransforms();
		}
		if (Time.frameCount <= 120 || (Time.frameCount & 0x7F) == 0)
		{
			ResolveAnimatorAndBridge();
		}
	}

	private void Update()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || !IsInGame())
			{
				return;
			}
			BoostNeighbors();
			SyncDamageFromCell();
			float thePlantAttackCountDown = ((((Plant)_plant).thePlantAttackInterval > 0.05f) ? ((Plant)_plant).thePlantAttackInterval : 1.5f);
			Pot plant = _plant;
			((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackCountDown - Time.deltaTime;
			if (((Plant)_plant).thePlantAttackCountDown <= 0f)
			{
				if (!HasZombieAheadInRow())
				{
					((Plant)_plant).thePlantAttackCountDown = 0.25f;
					return;
				}
				TryPlayShootTrigger();
				SpawnPeaVolley();
				((Plant)_plant).thePlantAttackCountDown = thePlantAttackCountDown;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] Update: " + ex.Message);
		}
	}

	public void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				SpawnPeaVolley();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] AnimShoot: " + ex.Message);
		}
	}

	internal void SpawnPeaVolley()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return;
		}
		float time = Time.time;
		if (!(time - _lastVolleyTime < 0.08f))
		{
			_lastVolleyTime = time;
			Transform transform = ((((Plant)_plant).shoot != null) ? ((Plant)_plant).shoot : ((Entity)_plant).axis);
			if (transform == null)
			{
				transform = ((Component)(object)_plant).transform;
			}
			Vector3 position = transform.position;
			int thePlantRow = ((Plant)_plant).thePlantRow;
			int damage = ComputeStrikeDamage();
			Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow, (BulletType)0, (BulletMoveWay)0, false);
			if (!((UnityEngine.Object)(object)val == null))
			{
				val.from = (Plant)(object)_plant;
				val.Damage = damage;
				val.fromType = ((Plant)_plant).thePlantType;
			}
		}
	}

	private static bool IsInGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)GameAPP.theGameStatus == 0;
	}

	private int ComputeStrikeDamage()
	{
		int num = 20;
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow);
			if (list == null)
			{
				return num;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed)
				{
					int num2 = (((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_plant) ? 20 : val.attackDamage);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
		}
		catch
		{
		}
		return num;
	}

	private void SyncDamageFromCell()
	{
		if ((UnityEngine.Object)(object)_plant != null)
		{
			((Plant)_plant).attackDamage = ComputeStrikeDamage();
		}
	}

	private void BoostNeighbors()
	{
		List<Plant> list = Lawnf.Get1x1Plants(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow);
		if (list == null)
		{
			return;
		}
		float num = Time.deltaTime * 0.4f;
		for (int i = 0; i < list.Count; i++)
		{
			Plant val = list[i];
			if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_plant) && val.thePlantAttackCountDown > 0f)
			{
				val.thePlantAttackCountDown -= num;
			}
		}
	}

	private bool HasZombieAheadInRow()
	{
		try
		{
			Pot plant = _plant;
			if ((((UnityEngine.Object)(object)plant != null) ? ((Entity)plant).axis : null) == null)
			{
				return false;
			}
			Board instance = Board.Instance;
			List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
			if (list == null)
			{
				return false;
			}
			float x = ((Entity)_plant).axis.position.x;
			int thePlantRow = ((Plant)_plant).thePlantRow;
			for (int i = 0; i < list.Count; i++)
			{
				Zombie val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && val.Alive && val.theZombieRow == thePlantRow && !(((Entity)val).axis == null) && ((Entity)val).axis.position.x > x + 0.05f && Thrower.ThrowSearchZombie(val))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void TryPlayShootTrigger()
	{
		if (_anim == null || !_anim.enabled || _anim.runtimeAnimatorController == null)
		{
			return;
		}
		try
		{
			_anim.ResetTrigger(ShootTriggerId);
			_anim.SetTrigger(ShootTriggerId);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] shoot trigger: " + ex.Message);
		}
	}

	private static Animator FindAnimatorUnderThisPlantOnly(Transform node, Plant owner)
	{
		if (node == null || (UnityEngine.Object)(object)owner == null)
		{
			return null;
		}
		Plant component = node.GetComponent<Plant>();
		if ((UnityEngine.Object)(object)component != null && (UnityEngine.Object)(object)component != (UnityEngine.Object)(object)owner)
		{
			return null;
		}
		Animator component2 = node.GetComponent<Animator>();
		if (component2 != null && component2.enabled && component2.runtimeAnimatorController != null)
		{
			return component2;
		}
		for (int i = 0; i < node.childCount; i++)
		{
			Animator animator = FindAnimatorUnderThisPlantOnly(node.GetChild(i), owner);
			if (animator != null)
			{
				return animator;
			}
		}
		return null;
	}

	private void TearDownBridge()
	{
		if (!(_wiredBridge == null) && !(_wiredBridge.Pointer == IntPtr.Zero))
		{
			UnityEngine.Object.Destroy(_wiredBridge);
			_wiredBridge = null;
		}
	}

	private void ResolveAnimatorAndBridge()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		Animator animator = FindAnimatorUnderThisPlantOnly(((Component)(object)_plant).transform, (Plant)(object)_plant);
		if (animator != _anim)
		{
			TearDownBridge();
			_anim = animator;
		}
		if (!(_anim == null) && _anim.enabled && !(_anim.runtimeAnimatorController == null) && !(_anim.gameObject == gameObject))
		{
			GatlingPeaPotAnimBridge gatlingPeaPotAnimBridge = _anim.gameObject.GetComponent<GatlingPeaPotAnimBridge>();
			if (gatlingPeaPotAnimBridge == null)
			{
				gatlingPeaPotAnimBridge = _anim.gameObject.AddComponent<GatlingPeaPotAnimBridge>();
			}
			gatlingPeaPotAnimBridge.SetOwner(this);
			_wiredBridge = gatlingPeaPotAnimBridge;
		}
	}

	private void EnsurePlantTransforms()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				return;
			}
			if (((Entity)_plant).axis == null)
			{
				Transform transform;
				if ((transform = ((Component)(object)_plant).transform.Find("axis")) == null && (transform = ((Component)(object)_plant).transform.Find("Axis")) == null)
				{
					transform = ((Component)(object)_plant).transform.Find("body") ?? ((Component)(object)_plant).transform;
				}
				Transform axis = transform;
				((Entity)_plant).axis = axis;
			}
			if (((Plant)_plant).shoot == null)
			{
				Transform transform2;
				if ((transform2 = ((Component)(object)_plant).transform.Find("GatlingPea_head/Shoot")) == null && (transform2 = ((Component)(object)_plant).transform.Find("GatlingPea_head/shoot")) == null && (transform2 = ((Component)(object)_plant).transform.Find("shoot")) == null)
				{
					transform2 = ((Component)(object)_plant).transform.Find("Shoot") ?? ((Entity)_plant).axis;
				}
				Transform transform3 = transform2;
				if (transform3 != null)
				{
					((Plant)_plant).shoot = transform3;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] EnsurePlantTransforms: " + ex.Message);
		}
	}
}
