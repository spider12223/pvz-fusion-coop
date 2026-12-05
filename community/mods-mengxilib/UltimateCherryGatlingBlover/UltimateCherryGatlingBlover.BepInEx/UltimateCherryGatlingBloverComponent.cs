using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

public class UltimateCherryGatlingBloverComponent : MonoBehaviour
{
	private UltimateGatlingBlover plant;

	private float chargeTime;

	private const float CHARGE_DURATION = 1.5f;

	private bool isCharged;

	private bool isCharging;

	private bool hasAppliedSpeedBoost;

	private float speedBoostStartTime;

	private const float SPEED_BOOST_DURATION = 20f;

	private Coroutine speedBoostCoroutine;

	private System.Collections.Generic.Dictionary<Plant, float> originalAttackIntervals = new System.Collections.Generic.Dictionary<Plant, float>();

	private static FieldInfo cachedAnimField;

	private static MethodInfo cachedSetTriggerMethod;

	private const float ZOMBIE_CHECK_INTERVAL = 0.1f;

	private float lastZombieCheckTime;

	private bool cachedHasZombieAhead;

	public UltimateGatlingBlover Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				plant = gameObject.GetComponent<UltimateGatlingBlover>();
			}
			return plant;
		}
	}

	public UltimateCherryGatlingBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateCherryGatlingBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateCherryGatlingBloverComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Start()
	{
		plant = gameObject.GetComponent<UltimateGatlingBlover>();
		if (!((UnityEngine.Object)(object)plant != null))
		{
			return;
		}
		((Plant)plant).attackDamage = 450;
		((Plant)plant).thePlantAttackInterval = 0.1f;
		if (!(((Plant)plant).shoot == null) || !(((Component)(object)plant).gameObject != null))
		{
			return;
		}
		try
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.Find("Shoot");
			if (transform == null && ((Component)(object)plant).gameObject.transform.childCount > 0)
			{
				Transform child = ((Component)(object)plant).gameObject.transform.GetChild(0);
				if (child != null && child.childCount > 3)
				{
					transform = child.GetChild(3);
				}
			}
			if (transform != null)
			{
				((Plant)plant).shoot = transform;
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)plant == null || !gameObject.activeInHierarchy)
		{
			return;
		}
		float time = Time.time;
		if (time - lastZombieCheckTime >= 0.1f)
		{
			cachedHasZombieAhead = HasZombieAhead();
			lastZombieCheckTime = time;
		}
		if (cachedHasZombieAhead)
		{
			if (!isCharging && !isCharged)
			{
				isCharging = true;
				chargeTime = 0f;
				SetAnimatorTrigger("idle");
			}
			if (isCharging && !isCharged)
			{
				chargeTime += Time.deltaTime;
				if (chargeTime >= 1.5f)
				{
					isCharged = true;
					isCharging = false;
					CheckAndApplySpeedBoost();
				}
			}
		}
		else if (isCharging || isCharged)
		{
			isCharging = false;
			isCharged = false;
			chargeTime = 0f;
		}
		if (hasAppliedSpeedBoost && Time.time - speedBoostStartTime >= 20f)
		{
			RemoveSpeedBoost();
		}
	}

	private void SetAnimatorTrigger(string triggerName)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (cachedAnimField == null)
			{
				cachedAnimField = typeof(UltimateGatlingBlover).GetField("anim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (!(cachedAnimField != null))
			{
				return;
			}
			object value = cachedAnimField.GetValue(plant);
			if (value != null)
			{
				if (cachedSetTriggerMethod == null)
				{
					cachedSetTriggerMethod = value.GetType().GetMethod("SetTrigger", new Type[1] { typeof(string) });
				}
				if (cachedSetTriggerMethod != null)
				{
					cachedSetTriggerMethod.Invoke(value, new object[1] { triggerName });
				}
			}
		}
		catch
		{
		}
	}

	private bool HasZombieAhead()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return false;
		}
		try
		{
			Vector3 position = ((Component)(object)plant).transform.position;
			if (((Plant)plant).shoot != null)
			{
				position = ((Plant)plant).shoot.position;
			}
			RaycastHit2D[]? array = Physics2D.RaycastAll(position, Vector2.right, 20f, ((Entity)plant).zombieLayer.m_Mask);
			int thePlantRow = ((Plant)plant).thePlantRow;
			float x = position.x;
			RaycastHit2D[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit2D raycastHit2D = array2[i];
				if (!(raycastHit2D.collider == null) && raycastHit2D.collider.transform.position.x > x)
				{
					Zombie component = raycastHit2D.collider.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy && component.theZombieRow == thePlantRow && !component.beforeDying && !component.isMindControlled)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void OnDestroy()
	{
		RemoveSpeedBoost();
	}

	private void OnDisable()
	{
		RemoveSpeedBoost();
	}

	public bool IsCharged()
	{
		return isCharged;
	}

	public Bullet AnimShoot()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			Debug.LogError("[UltimateCherryGatlingBlover] AnimShoot: plant is null");
			return null;
		}
		if (((Plant)plant).shoot == null)
		{
			Debug.LogError("[UltimateCherryGatlingBlover] AnimShoot: plant.shoot is null");
			return null;
		}
		Vector3 position = ((Plant)plant).shoot.transform.position;
		int thePlantRow = ((Plant)plant).thePlantRow;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, thePlantRow, Bullet_UltimateCherryGatlingBlover.BulletID, (BulletMoveWay)0, false);
		if ((UnityEngine.Object)(object)val != null)
		{
			val.Damage = ((Plant)plant).attackDamage;
			val.normalSpeed *= 2f;
		}
		else
		{
			Debug.LogError("[UltimateCherryGatlingBlover] Failed to create bullet");
		}
		GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		return val;
	}

	[HideFromIl2Cpp]
	private void CheckAndApplySpeedBoost()
	{
		if (hasAppliedSpeedBoost || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		System.Collections.Generic.List<Plant> plantsBelow = GetPlantsBelow();
		if (plantsBelow == null || plantsBelow.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (Plant item in plantsBelow)
		{
			if ((UnityEngine.Object)(object)item != null && item.thePlantAttackInterval > 0.5f)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			speedBoostCoroutine = this.StartCoroutine(ApplySpeedBoostAfterDelay());
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator ApplySpeedBoostAfterDelay()
	{
		yield break;
	}

	[HideFromIl2Cpp]
	private void ApplySpeedBoost()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (hasAppliedSpeedBoost || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		System.Collections.Generic.List<Plant> plantsBelow = GetPlantsBelow();
		if (plantsBelow == null)
		{
			return;
		}
		foreach (Plant item in plantsBelow)
		{
			if (!((UnityEngine.Object)(object)item == null) && item.thePlantAttackInterval > 0.5f)
			{
				bool flag = CustomCore.TypeMgrExtra.LevelPlants.ContainsKey(item.thePlantType);
				if (!originalAttackIntervals.ContainsKey(item))
				{
					originalAttackIntervals[item] = item.thePlantAttackInterval;
				}
				float num = (flag ? 2.25f : 3f);
				item.thePlantAttackInterval = originalAttackIntervals[item] / num;
			}
		}
		hasAppliedSpeedBoost = true;
		speedBoostStartTime = Time.time;
	}

	[HideFromIl2Cpp]
	private void RemoveSpeedBoost()
	{
		if (!hasAppliedSpeedBoost)
		{
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<Plant, float> originalAttackInterval in originalAttackIntervals)
		{
			if ((UnityEngine.Object)(object)originalAttackInterval.Key != null)
			{
				originalAttackInterval.Key.thePlantAttackInterval = originalAttackInterval.Value;
			}
		}
		originalAttackIntervals.Clear();
		hasAppliedSpeedBoost = false;
		if (speedBoostCoroutine != null)
		{
			StopCoroutine(speedBoostCoroutine);
			speedBoostCoroutine = null;
		}
	}

	[HideFromIl2Cpp]
	private System.Collections.Generic.List<Plant> GetPlantsBelow()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return new System.Collections.Generic.List<Plant>();
		}
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		int thePlantRow = ((Plant)plant).thePlantRow;
		Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
		if (list == null)
		{
			return new System.Collections.Generic.List<Plant>();
		}
		System.Collections.Generic.List<Plant> list2 = new System.Collections.Generic.List<Plant>();
		foreach (Plant item in list)
		{
			if ((UnityEngine.Object)(object)item != null && (UnityEngine.Object)(object)item != (UnityEngine.Object)(object)plant && (int)item.thePlantType != 1722)
			{
				list2.Add(item);
			}
		}
		return list2;
	}
}
