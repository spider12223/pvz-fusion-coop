using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace CherryFume.BepInEx;

public class CherryFumeComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private FumeShroom _cachedPlant;

	private int _lastAttackFrame = -1;

	public FumeShroom Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null && gameObject != null)
			{
				_cachedPlant = gameObject.GetComponent<FumeShroom>();
			}
			return _cachedPlant;
		}
	}

	private void Start()
	{
		EnsureShootPoint();
	}

	[HideFromIl2Cpp]
	public void EnsureShootPoint()
	{
		if ((UnityEngine.Object)(object)Plant != null)
		{
			CherryFumePlantUtil.ResolveShootTransform((Plant)(object)Plant);
		}
	}

	[HideFromIl2Cpp]
	public void OnAnimShoot()
	{
		if (!((UnityEngine.Object)(object)Plant == null) && !((UnityEngine.Object)(object)((Entity)Plant).board == null))
		{
			EnsureShootPoint();
			PlayFumeAttackSound();
			SpawnSprayVisual();
			TryPerformAttackOnce();
		}
	}

	[HideFromIl2Cpp]
	public void OnAttackZombie()
	{
		TryPerformAttackOnce();
	}

	[HideFromIl2Cpp]
	public void TryPerformAttackOnce()
	{
		if (Time.frameCount != _lastAttackFrame)
		{
			_lastAttackFrame = Time.frameCount;
			PerformAttackOnZombiesInRange();
		}
	}

	[HideFromIl2Cpp]
	private static void PlayFumeAttackSound()
	{
		try
		{
			GameAPP.PlaySound(58, 0.5f, 1f);
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void SpawnSprayVisual()
	{
		GameObject sprayPrefabTemplate = Core.SprayPrefabTemplate;
		if (sprayPrefabTemplate == null || (UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			return;
		}
		try
		{
			Transform transform = CherryFumePlantUtil.ResolveShootTransform((Plant)(object)Plant);
			if (transform == null)
			{
				return;
			}
			Vector3 position = transform.position;
			Vector3 sprayEndWorldPosition = CherryFumePlantUtil.GetSprayEndWorldPosition((Plant)(object)Plant, position);
			Transform parent = ((Component)(object)((Entity)Plant).board).transform;
			Vector3 localScale = sprayPrefabTemplate.transform.localScale;
			float t = 0.95000005f;
			int num = Mathf.Max(3, 6);
			for (int i = 0; i < num; i++)
			{
				float t2 = ((float)i + 0.35f) / (float)num;
				Vector3 position2 = Vector3.Lerp(position, sprayEndWorldPosition, t2);
				position2.y += UnityEngine.Random.Range(-0.28f, 0.28f);
				GameObject gameObject = UnityEngine.Object.Instantiate(sprayPrefabTemplate, position2, Quaternion.identity, parent);
				if (!(gameObject == null))
				{
					float num2 = Mathf.Lerp(0.75f, 1.35f, t2);
					gameObject.transform.localScale = new Vector3(localScale.x * num2, localScale.y * num2, localScale.z);
					UnityEngine.Object.Destroy(gameObject, t);
				}
			}
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void PerformAttackOnZombiesInRange()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Entity)Plant).axis == null)
		{
			return;
		}
		int thePlantRow = ((Plant)Plant).thePlantRow;
		Vector3 position = ((Entity)Plant).axis.transform.position;
		int damage = ((((Plant)Plant).attackDamage > 0) ? ((Plant)Plant).attackDamage : 60);
		PlantType thePlantType = ((Plant)Plant).thePlantType;
		Board board = ((Entity)Plant).board;
		if (board.zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < board.zombieArray.Count; i++)
		{
			Zombie val = board.zombieArray[i];
			if (!IsValidTarget(val))
			{
				continue;
			}
			try
			{
				if (val.theZombieRow == thePlantRow)
				{
					float num = ((((Entity)val).axis != null) ? ((Entity)val).axis.transform.position.x : ((Component)(object)val).transform.position.x);
					if (num >= position.x && num <= position.x + 7f)
					{
						DealDamage(val, damage, thePlantType);
						CherrySporeDebuff.AttachOrRefresh(val, (Plant)(object)Plant);
					}
				}
			}
			catch
			{
			}
		}
	}

	[HideFromIl2Cpp]
	private static void DealDamage(Zombie zombie, int damage, PlantType fromType)
	{
		try
		{
			zombie.BodyTakeDamage(damage);
		}
		catch
		{
			try
			{
				zombie.BodyTakeDamage(damage);
			}
			catch
			{
			}
		}
	}

	[HideFromIl2Cpp]
	internal static bool IsValidTarget(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).gameObject == null) && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying)
		{
			return !zombie.isMindControlled;
		}
		return false;
	}
}
