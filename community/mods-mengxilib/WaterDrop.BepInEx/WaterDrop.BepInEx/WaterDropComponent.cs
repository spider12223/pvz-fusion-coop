using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterDrop.BepInEx;

public class WaterDropComponent : MonoBehaviour
{
	private CherryJalapeno _plant;

	private const int PLANT_ID = 1743;

	private const float WAIT_TIME = 1f;

	private const float FLY_SPEED = 10f;

	private const int DAMAGE = 300;

	private const float KNOCKBACK_DISTANCE = 2f;

	private const float TURN_SPEED = 5f;

	private float _plantTime = -1f;

	private bool _isFlying;

	private bool _isFlyingOffScreen;

	private Vector3 _flyDirection = Vector3.right;

	private Vector3 _targetDirection = Vector3.right;

	private Zombie _currentTarget;

	private Transform _headTransform;

	private float _targetLockTime;

	private const float MAX_TARGET_LOCK_TIME = 1f;

	private float _lastZombieCheckTime;

	private const float ZOMBIE_CHECK_INTERVAL = 0.1f;

	private bool _cachedHasZombies = true;

	private static readonly Vector3[] RANDOM_DIRECTIONS = new Vector3[8]
	{
		Vector3.right,
		Vector3.left,
		Vector3.up,
		Vector3.down,
		new Vector3(1f, 1f).normalized,
		new Vector3(1f, -1f).normalized,
		new Vector3(-1f, 1f).normalized,
		new Vector3(-1f, -1f).normalized
	};

	private bool _startInitialized;

	public CherryJalapeno plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<CherryJalapeno>();
			}
			return _plant;
		}
	}

	public WaterDropComponent()
		: base(ClassInjector.DerivedConstructorPointer<WaterDropComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public WaterDropComponent(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = gameObject.GetComponent<CherryJalapeno>();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).theStatus = (PlantStatus)0;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WaterDrop] Awake失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if (!(this == null))
			{
				_ = gameObject == null;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[WaterDrop] Start失败: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void InitializeStart()
	{
		try
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<CherryJalapeno>();
			}
			if ((UnityEngine.Object)(object)_plant == null || ((Component)(object)_plant).gameObject == null)
			{
				return;
			}
			_plantTime = Time.time;
			_isFlying = false;
			try
			{
				if (((Component)(object)_plant).transform != null)
				{
					Transform headTransform;
					if ((headTransform = ((Component)(object)_plant).transform.FindChild("head")) == null && (headTransform = ((Component)(object)_plant).transform.FindChild("Head")) == null && (headTransform = ((Component)(object)_plant).transform.FindChild("body")) == null)
					{
						headTransform = ((Component)(object)_plant).transform.FindChild("Body") ?? ((Component)(object)_plant).transform;
					}
					_headTransform = headTransform;
				}
				else if (transform != null)
				{
					_headTransform = transform;
				}
				else
				{
					_headTransform = null;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[WaterDrop] Start查找头部Transform失败: " + ex.Message);
				_headTransform = transform ?? null;
			}
			_flyDirection = Vector3.right;
			_targetDirection = Vector3.right;
			_startInitialized = true;
		}
		catch (Exception ex2)
		{
			Debug.LogError("[WaterDrop] InitializeStart失败: " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	private void Update()
	{
		try
		{
			if (this == null || gameObject == null)
			{
				return;
			}
			if (!_startInitialized)
			{
				InitializeStart();
				_ = _startInitialized;
				return;
			}
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<CherryJalapeno>();
				if ((UnityEngine.Object)(object)_plant == null)
				{
					return;
				}
			}
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || transform == null || (!(_plantTime > 0f) && !_isFlying))
			{
				return;
			}
			float num = Time.time - _plantTime;
			if (!_isFlying && num >= 1f)
			{
				try
				{
					_isFlying = true;
					if ((UnityEngine.Object)(object)_plant != null)
					{
						((Plant)_plant).theStatus = (PlantStatus)12;
						try
						{
							((Plant)_plant).freeMoving = false;
						}
						catch (Exception ex)
						{
							Debug.LogWarning("[WaterDrop] 设置freeMoving失败: " + ex.Message);
						}
						try
						{
							((Plant)_plant).RemoveFromList();
						}
						catch (Exception ex2)
						{
							Debug.LogWarning("[WaterDrop] RemoveFromList失败: " + ex2.Message);
						}
					}
					_cachedHasZombies = HasZombiesOnBoard();
					_lastZombieCheckTime = Time.time;
					if (!_cachedHasZombies)
					{
						int num2 = UnityEngine.Random.Range(0, RANDOM_DIRECTIONS.Length);
						Vector3 vector = RANDOM_DIRECTIONS[num2];
						_isFlyingOffScreen = true;
						_currentTarget = null;
						_targetLockTime = 0f;
						_flyDirection = vector;
						_targetDirection = vector;
					}
				}
				catch (Exception ex3)
				{
					Debug.LogError("[WaterDrop] 开始飞行时出错: " + ex3.Message + "\n" + ex3.StackTrace);
				}
			}
			if (!_isFlying)
			{
				return;
			}
			if (_isFlyingOffScreen)
			{
				if (Time.time - _lastZombieCheckTime >= 0.1f)
				{
					_cachedHasZombies = HasZombiesOnBoard();
					_lastZombieCheckTime = Time.time;
				}
				if (!_cachedHasZombies)
				{
					_targetDirection = _flyDirection;
					if (_headTransform != null)
					{
						float z = Mathf.Atan2(_flyDirection.y, _flyDirection.x) * 57.29578f;
						_headTransform.rotation = Quaternion.Euler(0f, 0f, z);
					}
					if (!(transform != null))
					{
						return;
					}
					try
					{
						transform.Translate(_flyDirection * 10f * Time.deltaTime, Space.World);
						Vector3 position = transform.position;
						if (position.x > 30f || position.x < -15f || position.y > 15f || position.y < -15f)
						{
							FlyOffScreen();
						}
						return;
					}
					catch (Exception ex4)
					{
						Debug.LogError("[WaterDrop] 飞行时出错: " + ex4.Message + "\n" + ex4.StackTrace);
						return;
					}
				}
				_isFlyingOffScreen = false;
				_currentTarget = FindNextTarget();
				_targetLockTime = 0f;
			}
			if (!_isFlyingOffScreen)
			{
				if (Time.time - _lastZombieCheckTime >= 0.1f)
				{
					_cachedHasZombies = HasZombiesOnBoard();
					_lastZombieCheckTime = Time.time;
				}
				if (!_cachedHasZombies && num > 3f && !_cachedHasZombies)
				{
					int num3 = UnityEngine.Random.Range(0, RANDOM_DIRECTIONS.Length);
					Vector3 vector2 = RANDOM_DIRECTIONS[num3];
					_isFlyingOffScreen = true;
					_currentTarget = null;
					_targetLockTime = 0f;
					_flyDirection = vector2;
					_targetDirection = vector2;
					return;
				}
			}
			Zombie currentTarget = _currentTarget;
			if ((UnityEngine.Object)(object)_currentTarget == null || _currentTarget.theHealth <= 0 || ((Component)(object)_currentTarget).transform == null)
			{
				_currentTarget = FindNextTarget();
				if ((UnityEngine.Object)(object)_currentTarget != (UnityEngine.Object)(object)currentTarget)
				{
					_targetLockTime = 0f;
				}
			}
			else
			{
				_targetLockTime += Time.deltaTime;
				if (_targetLockTime >= 1f)
				{
					_currentTarget = FindNextTarget();
					_targetLockTime = 0f;
				}
			}
			if ((UnityEngine.Object)(object)_currentTarget != null && _currentTarget.theHealth > 0)
			{
				try
				{
					if (((Component)(object)_currentTarget).transform == null)
					{
						_currentTarget = null;
						return;
					}
					if (transform == null)
					{
						return;
					}
					if (((Component)(object)_currentTarget).transform == null || transform == null)
					{
						_currentTarget = null;
						return;
					}
					Vector3 position2 = ((Component)(object)_currentTarget).transform.position;
					Vector3 position3 = transform.position;
					Vector3 targetDirection = position2 - position3;
					if (targetDirection.magnitude > 0.01f)
					{
						targetDirection.Normalize();
						_targetDirection = targetDirection;
					}
					_flyDirection = Vector3.Slerp(_flyDirection, _targetDirection, 5f * Time.deltaTime);
					if (_headTransform != null)
					{
						float z2 = Mathf.Atan2(_flyDirection.y, _flyDirection.x) * 57.29578f;
						_headTransform.rotation = Quaternion.Euler(0f, 0f, z2);
					}
				}
				catch (Exception ex5)
				{
					Debug.LogError("[WaterDrop] 追踪目标失败: " + ex5.Message + "\n" + ex5.StackTrace);
					_currentTarget = null;
				}
			}
			else
			{
				_targetDirection = _flyDirection;
			}
			if (!(transform != null))
			{
				return;
			}
			try
			{
				transform.Translate(_flyDirection * 10f * Time.deltaTime, Space.World);
				Vector3 position4 = transform.position;
				if ((position4.x > 30f || position4.x < -15f || position4.y > 15f || position4.y < -15f) && !_cachedHasZombies)
				{
					int num4 = UnityEngine.Random.Range(0, RANDOM_DIRECTIONS.Length);
					Vector3 vector3 = RANDOM_DIRECTIONS[num4];
					_isFlyingOffScreen = true;
					_flyDirection = vector3;
					_targetDirection = vector3;
				}
			}
			catch (Exception ex6)
			{
				Debug.LogError("[WaterDrop] 飞行时出错: " + ex6.Message + "\n" + ex6.StackTrace);
			}
		}
		catch (Exception ex7)
		{
			Debug.LogError("[WaterDrop] Update失败: " + ex7.Message + "\n" + ex7.StackTrace);
		}
	}

	private bool HasZombiesOnBoard()
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return true;
			}
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
			if (zombieArray == null)
			{
				return true;
			}
			int count = zombieArray.Count;
			if (count == 0)
			{
				return false;
			}
			int num = Math.Min(count, 20);
			for (int i = 0; i < num; i++)
			{
				try
				{
					Zombie val = zombieArray[i];
					if ((UnityEngine.Object)(object)val != null && val.theHealth > 0 && ((Component)(object)val).transform != null)
					{
						return true;
					}
				}
				catch
				{
				}
			}
			if (count > num)
			{
				for (int j = num; j < count; j++)
				{
					try
					{
						Zombie val2 = zombieArray[j];
						if ((UnityEngine.Object)(object)val2 != null && val2.theHealth > 0 && ((Component)(object)val2).transform != null)
						{
							return true;
						}
					}
					catch
					{
					}
				}
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	private Zombie FindNextTarget()
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || instance.zombieArray == null || transform == null)
			{
				return null;
			}
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
			int count = zombieArray.Count;
			if (count == 0)
			{
				return null;
			}
			for (int i = 0; i < Math.Min(count, 10); i++)
			{
				int index = UnityEngine.Random.Range(0, count);
				try
				{
					Zombie val = zombieArray[index];
					if ((UnityEngine.Object)(object)val != null && val.theHealth > 0 && ((Component)(object)val).transform != null)
					{
						return val;
					}
				}
				catch
				{
				}
			}
			for (int j = 0; j < count; j++)
			{
				try
				{
					Zombie val2 = zombieArray[j];
					if ((UnityEngine.Object)(object)val2 != null && val2.theHealth > 0 && ((Component)(object)val2).transform != null)
					{
						return val2;
					}
				}
				catch
				{
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void FlyOffScreen()
	{
		try
		{
			if (!(this == null) && !(gameObject == null))
			{
				if ((UnityEngine.Object)(object)_plant != null && ((Component)(object)_plant).gameObject != null)
				{
					((Plant)_plant).Die((Plant.DieReason)0);
				}
				else if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[WaterDrop] FlyOffScreen失败: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void OnHitZombie(Zombie zombie)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null)
			{
				Debug.LogWarning("[WaterDrop] OnHitZombie: zombie为null");
			}
			else
			{
				if (zombie.theHealth <= 0)
				{
					return;
				}
				if (((Component)(object)zombie).transform == null)
				{
					Debug.LogWarning("[WaterDrop] OnHitZombie: zombie.transform为null");
					return;
				}
				Vector3 position;
				int theZombieRow;
				try
				{
					position = ((Component)(object)zombie).transform.position;
					theZombieRow = zombie.theZombieRow;
				}
				catch (Exception ex)
				{
					Debug.LogError("[WaterDrop] OnHitZombie获取位置失败: " + ex.Message);
					return;
				}
				try
				{
					zombie.BodyTakeDamage(300);
				}
				catch (Exception ex2)
				{
					Debug.LogError("[WaterDrop] OnHitZombie TakeDamage失败: " + ex2.Message);
				}
				try
				{
					zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
				}
				catch (Exception ex3)
				{
					Debug.LogError("[WaterDrop] OnHitZombie KnockBack失败: " + ex3.Message);
				}
				CreateBombParticle(position, theZombieRow);
				try
				{
					GameAPP.PlaySound(40, 0.2f, 1f);
				}
				catch (Exception ex4)
				{
					Debug.LogWarning("[WaterDrop] OnHitZombie PlaySound失败: " + ex4.Message);
				}
				DealAreaDamage(position, theZombieRow);
				_currentTarget = null;
			}
		}
		catch (Exception ex5)
		{
			Debug.LogError("[WaterDrop] OnHitZombie失败: " + ex5.Message + "\n" + ex5.StackTrace);
		}
	}

	private void DealAreaDamage(Vector3 center, int row)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllZombies(false) == null)
			{
				return;
			}
			System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				try
				{
					if ((UnityEngine.Object)(object)allZombie == null || allZombie.theHealth <= 0 || ((Component)(object)allZombie).transform == null)
					{
						continue;
					}
					try
					{
						if (Vector3.Distance(((Component)(object)allZombie).transform.position, center) <= 1.5f)
						{
							list.Add(allZombie);
						}
					}
					catch (Exception ex)
					{
						Debug.LogWarning("[WaterDrop] DealAreaDamage计算距离失败: " + ex.Message);
					}
				}
				catch (Exception ex2)
				{
					Debug.LogWarning("[WaterDrop] DealAreaDamage收集僵尸时出错: " + ex2.Message);
				}
			}
			foreach (Zombie item in list)
			{
				try
				{
					if (!((UnityEngine.Object)(object)item == null) && item.theHealth > 0 && !(((Component)(object)item).transform == null))
					{
						item.BodyTakeDamage(300);
						item.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
				}
				catch (Exception ex3)
				{
					Debug.LogWarning("[WaterDrop] DealAreaDamage处理僵尸伤害失败: " + ex3.Message);
				}
			}
		}
		catch (Exception ex4)
		{
			Debug.LogWarning("[WaterDrop] DealAreaDamage失败: " + ex4.Message);
		}
	}

	private void CreateBombParticle(Vector3 position, int row)
	{
		try
		{
			if (Core.bombParticlePrefab != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.bombParticlePrefab, position, Quaternion.identity);
				if ((UnityEngine.Object)(object)Board.Instance != null && ((Component)(object)Board.Instance).transform != null)
				{
					gameObject.transform.SetParent(((Component)(object)Board.Instance).transform);
				}
				UnityEngine.Object.Destroy(gameObject, 5f);
			}
			else
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(14, position, row, true);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WaterDrop] CreateBombParticle失败: " + ex.Message);
		}
	}
}
