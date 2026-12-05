using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CatPot.BepInEx;

public class CatPotComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private static readonly int ShootTriggerId = Animator.StringToHash("shoot");

	private Pot _plant;

	private Animator _anim;

	private CatPotAnimBridge _wiredBridge;

	internal float CachedPlantAnimSpeed = 1f;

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
			float num = 0.86f;
			if (num > 0f && Mathf.Abs(num - 1f) > 0.001f)
			{
				transform.localScale *= num;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] 初始化: " + ex.Message);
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
				RefreshStarGlimmerStats();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] Start: " + ex.Message);
		}
	}

	internal void RefreshStarGlimmerStats()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			float num = (((Plant)_plant).starUp ? 0.5f : 1.5f);
			((Plant)_plant).thePlantAttackInterval = num;
			((Plant)_plant).thePlantAttackCountDown = Mathf.Min(((Plant)_plant).thePlantAttackCountDown, num);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] RefreshStarGlimmerStats: " + ex.Message);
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
			CatPotAnimBridge catPotAnimBridge = _anim.gameObject.GetComponent<CatPotAnimBridge>();
			if (catPotAnimBridge == null)
			{
				catPotAnimBridge = _anim.gameObject.AddComponent<CatPotAnimBridge>();
			}
			catPotAnimBridge.SetOwner(this);
			_wiredBridge = catPotAnimBridge;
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
				if ((transform2 = ((Component)(object)_plant).transform.Find("shoot")) == null)
				{
					transform2 = ((Component)(object)_plant).transform.Find("Shoot") ?? ((Entity)_plant).axis;
				}
				Transform transform3 = transform2;
				if (transform3 != null)
				{
					((Plant)_plant).shoot = transform3;
				}
			}
			if (((Plant)_plant).shoot2 == null)
			{
				Transform transform4;
				if ((transform4 = ((Component)(object)_plant).transform.Find("shoot2")) == null && (transform4 = ((Component)(object)_plant).transform.Find("Shoot2")) == null)
				{
					transform4 = ((Plant)_plant).shoot ?? ((Entity)_plant).axis;
				}
				Transform transform5 = transform4;
				if (transform5 != null)
				{
					((Plant)_plant).shoot2 = transform5;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] EnsurePlantTransforms: " + ex.Message);
		}
	}

	private void Update()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			BoostNeighbors();
			SyncCatPotDamageFromCell();
			float thePlantAttackCountDown = ((((Plant)_plant).thePlantAttackInterval > 0.05f) ? ((Plant)_plant).thePlantAttackInterval : 1.5f);
			Pot plant = _plant;
			((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackCountDown - Time.deltaTime;
			if (!(((Plant)_plant).thePlantAttackCountDown <= 0f))
			{
				return;
			}
			if (!BoardHasAliveZombie())
			{
				((Plant)_plant).thePlantAttackCountDown = 0.25f;
				return;
			}
			if (_anim != null && _anim.enabled && _anim.runtimeAnimatorController != null)
			{
				TryPlayShootTrigger();
			}
			else
			{
				SpawnCactusVolley();
			}
			((Plant)_plant).thePlantAttackCountDown = thePlantAttackCountDown;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] Update: " + ex.Message);
		}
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
			Debug.LogWarning("[CatPot] Animator shoot: " + ex.Message);
		}
	}

	private bool HasOtherPlantSameCell()
	{
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow);
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_plant))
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

	private int ComputeCatPotStrikeDamage()
	{
		int num = 20;
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow);
			if (list == null)
			{
				return ScaleCellMaxAttackDamage(num);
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
		return ScaleCellMaxAttackDamage(num);
	}

	private int ScaleCellMaxAttackDamage(int cellMaxAttack)
	{
		int num = (((UnityEngine.Object)(object)_plant != null && ((Plant)_plant).starUp) ? 30 : 10);
		long num2 = (long)cellMaxAttack * (long)num;
		if (num2 >= int.MaxValue)
		{
			num2 = 2147483647L;
		}
		int num3 = (int)num2;
		if ((UnityEngine.Object)(object)_plant == null || !((Plant)_plant).starUp)
		{
			int num4 = 2000;
			if (num3 > num4)
			{
				num3 = num4;
			}
		}
		return num3;
	}

	private void SyncCatPotDamageFromCell()
	{
		if (!((UnityEngine.Object)(object)_plant == null))
		{
			((Plant)_plant).attackDamage = ComputeCatPotStrikeDamage();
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

	private static bool BoardHasAliveZombie()
	{
		try
		{
			Board instance = Board.Instance;
			List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Zombie val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && val.Alive)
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

	public void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				SpawnCactusVolley();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] AnimShoot: " + ex.Message);
		}
	}

	internal void SpawnCactusVolley()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && !((UnityEngine.Object)(object)CreateBullet.Instance == null))
			{
				Transform transform = ((((Plant)_plant).shoot != null) ? ((Plant)_plant).shoot : ((Entity)_plant).axis);
				if (transform == null)
				{
					transform = ((Component)(object)_plant).transform;
				}
				Vector3 position = transform.position;
				int thePlantRow = ((Plant)_plant).thePlantRow;
				Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow, (BulletType)37, (BulletMoveWay)3, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.from = (Plant)(object)_plant;
					val.Damage = ComputeCatPotStrikeDamage();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] AnimShoot: " + ex.Message);
		}
	}
}
