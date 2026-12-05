using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using Il2CppSystem;
using UnityEngine;

namespace NuclearPuffSquash.BepInEx;

public class NuclearPuffSquashComponent(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	private const int CrushDamage = 500;

	private PuffSquash _cachedPuffSquash;

	private bool _initialized;

	private bool _isCrashing;

	private float _lastCrashDamageTime;

	private const float CrashDamageCooldown = 0.5f;

	private string _lastAnimStateName = "";

	private bool _hasHandledCurrentCrash;

	private PuffSquash PuffSquash
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPuffSquash == null)
			{
				_cachedPuffSquash = gameObject.GetComponent<PuffSquash>();
			}
			return _cachedPuffSquash;
		}
	}

	private void InitializeIfNeeded()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (_initialized || (UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private void Awake()
	{
		InitializeIfNeeded();
	}

	private void Start()
	{
		InitializeIfNeeded();
	}

	private void Update()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!(gameObject == null) && !((UnityEngine.Object)(object)PuffSquash == null))
		{
			if (!_initialized)
			{
				InitializeIfNeeded();
			}
			else
			{
				_ = GameAPP.theGameStatus;
			}
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedHandleCrash()
	{
		yield break;
	}

	public void HandleCrashDamage()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		float time = Time.time;
		if (time - _lastCrashDamageTime < 0.5f || _isCrashing)
		{
			return;
		}
		_isCrashing = true;
		_lastCrashDamageTime = time;
		try
		{
			if ((UnityEngine.Object)(object)((Component)(object)PuffSquash).GetComponent<Plant>() == null)
			{
				_isCrashing = false;
				return;
			}
			ExecuteCrushDamage();
			ExecuteNuclearExplosion(atPlantTile: false);
		}
		catch (System.Exception)
		{
		}
		finally
		{
			_isCrashing = false;
		}
	}

	public void HandleDeathExplosion()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			ExecuteNuclearExplosion(atPlantTile: true);
		}
		catch
		{
		}
	}

	private void ExecuteCrushDamage()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)PuffSquash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null || ((Component)(object)component).transform == null)
			{
				return;
			}
			Vector3 position = ((Component)(object)component).transform.position;
			Vector2 point = new Vector3(position.x, position.y);
			float radius = 0.5f;
			int mask = LayerMask.GetMask("Zombie");
			Collider2D[] array = Physics2D.OverlapCircleAll(point, radius, mask);
			if (array == null || array.Length == 0)
			{
				return;
			}
			Collider2D[] array2 = array;
			foreach (Collider2D collider2D in array2)
			{
				if (collider2D == null)
				{
					continue;
				}
				Zombie component2 = collider2D.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component2 != null) || !(((Component)(object)component2).gameObject != null) || !((Component)(object)component2).gameObject.activeInHierarchy)
				{
					continue;
				}
				try
				{
					if (!component2.beforeDying && !component2.isMindControlled && component2.theZombieRow == component.thePlantRow)
					{
						try
						{
							component2.BodyTakeDamage(500);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void ExecuteNuclearExplosion(bool atPlantTile)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)PuffSquash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null || (UnityEngine.Object)(object)((Entity)component).board == null)
			{
				return;
			}
			int num = component.thePlantRow;
			int num2 = component.thePlantColumn;
			if (!atPlantTile)
			{
				try
				{
					Transform transform = ((Component)(object)component).transform;
					Vector3 vector = ((transform != null) ? transform.position : ((Component)(object)component).transform.position);
					Zombie nearestZombie = Lawnf.GetNearestZombie(((Entity)component).board, (Vector2)vector, (Il2CppSystem.Func<Zombie, bool>)null);
					if ((UnityEngine.Object)(object)nearestZombie != null && !nearestZombie.isMindControlled && !nearestZombie.beforeDying)
					{
						num = nearestZombie.theZombieRow;
						num2 = nearestZombie.Column;
					}
					else
					{
						num2++;
					}
				}
				catch
				{
					num2++;
				}
			}
			Vector2 vector2 = new Vector2(Lawnf.GetBoxXFromColumn(num2), Lawnf.GetBoxYFromRow(num, 5));
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(11, (Vector3)vector2, num, true);
			}
			catch
			{
			}
			try
			{
				int attackDamage = component.attackDamage;
				((Entity)component).board.boardAction.SetDoom(num2, num, false, default(Vector2), attackDamage * 6, DoomCompat.Effects(false, null), false, component.thePlantType, (ParticleType)(25));
			}
			catch
			{
			}
			try
			{
				float num3 = UnityEngine.Random.Range(0f, 60f);
				for (int i = 0; i < 6; i++)
				{
					Bullet val = CreateBullet.Instance.SetBullet(vector2.x, vector2.y, num, (BulletType)181, (BulletMoveWay)5, false);
					if ((UnityEngine.Object)(object)val != null)
					{
						val.from = component;
						val.fromType = component.thePlantType;
						try
						{
							val.Damage = component.attackDamage * 6;
						}
						catch
						{
						}
						try
						{
							val.normalSpeed *= 1.5f;
						}
						catch
						{
						}
						try
						{
							val.maxHitCount = 3;
						}
						catch
						{
						}
						try
						{
							((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, num3 + (float)i * 60f);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}
}
