using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NuclearDoomSniperPeaMod;

public class NuclearDoomSniperPea : MonoBehaviour
{
	private class RadiationCell
	{
		public Vector3 CenterWorldPos;

		public int Row;

		public float RemainingTime;

		public float TotalAttack;

		public GameObject RadiationObj;

		public RadiationCell(Vector3 center, int row, float duration, float atk, GameObject obj = null)
		{
			CenterWorldPos = center;
			Row = row;
			RemainingTime = duration;
			TotalAttack = atk;
			RadiationObj = obj;
		}
	}

	private DoomSniper _plant;

	private int _charge;

	private float _frenzyTimer;

	private Zombie _markedZombie;

	private float _markTimer;

	internal float AccumulatedMarkDamage;

	private Zombie _buffMarkedZombie;

	private float _buffMarkTimer;

	internal float BuffAccumulatedMarkDamage;

	private readonly System.Collections.Generic.List<RadiationCell> _radiations = new System.Collections.Generic.List<RadiationCell>();

	private TextMesh _chargeText;

	private TextMeshPro _chargeTextPro;

	private TextMeshPro _chargeTextProShadow;

	private bool _chargeTextProInitialized;

	private bool _chargeTextProInitFailed;

	private float _chargeTextProRetryTimer;

	private const float ChargeTextProRetryInterval = 1f;

	private int _lastDisplayedCharge = -1;

	private Transform _heart;

	private Transform _lineEffect;

	private Transform _shootOrigin;

	private float _radiationTickTimer;

	private float _shootCooldown;

	private float _lastShootTime = -999f;

	private float _autoShootCheckTimer;

	private float _buffSearchTimer;

	private readonly System.Collections.Generic.List<Zombie> _cachedValidZombies = new System.Collections.Generic.List<Zombie>();

	private readonly System.Collections.Generic.HashSet<Zombie> _cachedValidZombiesSet = new System.Collections.Generic.HashSet<Zombie>();

	private float _zombieCacheTimer;

	private const float ZombieCacheInterval = 0.3f;

	private const int MaxZombiesPerFrame = 20;

	private const int MaxZombiesPerFrameForFullScreen = 10;

	private int _fullScreenDamageBatchIndex;

	private readonly System.Collections.Generic.Queue<(Zombie, int)> _delayedDamageQueue = new System.Collections.Generic.Queue<(Zombie, int)>();

	private const int MaxDelayedDamagePerFrame = 5;

	private const int MaxDelayedDamageQueueSize = 100;

	private const float BaseShootInterval = 3f;

	private const float RadiationBaseDamage = 1800f;

	private const float RadiationRadius = 5f;

	private const float RadiationRadiusSqr = 25f;

	private const float RadiationAABBHalfSize = 5.5f;

	private const int MaxRadiationCells = 1;

	private const int MaxDoomInstances = 1;

	private readonly System.Collections.Generic.List<GameObject> _activeDooms = new System.Collections.Generic.List<GameObject>();

	private readonly System.Collections.Generic.Dictionary<Zombie, float> _radiationDmgMapCache = new System.Collections.Generic.Dictionary<Zombie, float>();

	private Transform _cachedPlantHeart;

	private bool _plantHeartSearched;

	private float _chargeTextRecreateTimer;

	private const float ChargeTextRecreateInterval = 2f;

	public DoomSniper Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = GetComponentInChildren<DoomSniper>();
			}
			return _plant;
		}
	}

	public NuclearDoomSniperPea()
		: base(ClassInjector.DerivedConstructorPointer<NuclearDoomSniperPea>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public NuclearDoomSniperPea(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			ZombieDamagePatch.RegisterInstance(this);
			_plant = GetComponentInChildren<DoomSniper>();
			DoomSniper plant = Plant;
			if ((UnityEngine.Object)(object)plant != null)
			{
				((Plant)plant).isShort = true;
				try
				{
					((Plant)plant).thePlantMaxHealth = 300;
					((Plant)plant).thePlantHealth = 300;
					((Plant)plant).UpdateText();
				}
				catch
				{
				}
				try
				{
					if (((Plant)plant).attackDamage < 1800)
					{
						((Plant)plant).attackDamage = 1800;
					}
				}
				catch
				{
				}
				if (((Plant)plant).shoot == null)
				{
					Transform transform = ((Component)(object)plant).transform.Find("ShootFire");
					if (transform != null)
					{
						((Plant)plant).shoot = transform;
					}
				}
			}
			_heart = base.transform.Find("Accurate_Heart");
			if (_heart != null)
			{
				_heart.localPosition = Vector3.zero;
				_heart.gameObject.SetActive(value: false);
			}
			_lineEffect = base.transform.Find("ShootFire/Line");
			Transform[] array = new System.Collections.Generic.List<Transform>
			{
				((UnityEngine.Object)(object)plant != null) ? ((Component)(object)plant).transform : null,
				base.transform
			}.Where((Transform t) => t != null).Distinct().ToArray();
			Transform[] array2 = array;
			foreach (Transform transform2 in array2)
			{
				Transform transform3 = transform2.Find("PeaShooter_Head");
				if (transform3 == null)
				{
					transform3 = transform2.Find("peashooter_head");
					if (transform3 == null)
					{
						transform3 = transform2.Find("Peashooter_Head");
					}
				}
				if (!(transform3 != null))
				{
					continue;
				}
				Transform transform4 = transform3.Find("gun_lower");
				if (transform4 == null)
				{
					transform4 = transform3.Find("Gun_lower");
					if (transform4 == null)
					{
						transform4 = transform3.Find("Gun_Lower");
					}
				}
				if (transform4 != null)
				{
					_shootOrigin = transform4.Find("Shoot");
					if (_shootOrigin == null)
					{
						_shootOrigin = transform4.Find("shoot");
					}
					if (_shootOrigin != null)
					{
						break;
					}
				}
			}
			if (_shootOrigin == null)
			{
				array2 = array;
				foreach (Transform parent in array2)
				{
					_shootOrigin = FindChildRecursive(parent, "Shoot", "gun_lower", "PeaShooter_Head");
					if (_shootOrigin != null)
					{
						break;
					}
				}
			}
			if (_shootOrigin == null)
			{
				array2 = array;
				foreach (Transform transform5 in array2)
				{
					_shootOrigin = transform5.Find("Shoot");
					if (_shootOrigin == null)
					{
						_shootOrigin = transform5.Find("shoot");
					}
					if (_shootOrigin != null)
					{
						break;
					}
				}
			}
			_shootCooldown = 3f;
			CreateFallbackChargeText();
			UpdateChargeText();
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		try
		{
			ZombieDamagePatch.UnregisterInstance(this);
		}
		catch
		{
		}
	}

	private void LateUpdate()
	{
		try
		{
			DoomSniper plant = Plant;
			if ((UnityEngine.Object)(object)plant == null || _heart == null)
			{
				return;
			}
			Zombie val = _markedZombie ?? _buffMarkedZombie;
			if ((UnityEngine.Object)(object)val == null)
			{
				if (_heart.gameObject.activeSelf)
				{
					_heart.gameObject.SetActive(value: false);
				}
				return;
			}
			if (!_plantHeartSearched)
			{
				_cachedPlantHeart = ((Component)(object)plant).transform.Find("Accurate_Heart");
				_plantHeartSearched = true;
			}
			Transform transform = _cachedPlantHeart ?? _heart;
			if (!(transform == null))
			{
				Vector3 position;
				if (val.col != null)
				{
					position = val.col.bounds.center;
				}
				else
				{
					position = ((!(((Component)(object)val).transform != null)) ? base.transform.position : ((Component)(object)val).transform.position);
				}
				transform.gameObject.SetActive(value: true);
				transform.position = position;
				transform.Rotate(0f, 0f, Time.deltaTime * ((float)System.Math.PI * 30f));
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		try
		{
			UpdateFrenzy();
			UpdateMark();
			UpdateBuffMark(Time.deltaTime);
			UpdateZombieCache(Time.deltaTime);
			UpdateRadiation(Time.deltaTime);
			ProcessDelayedDamage();
			if (_shootCooldown > 0f)
			{
				_shootCooldown -= Time.deltaTime;
			}
			UpdateAutoShootFallback(Time.deltaTime);
			UpdateChargeTextPosition();
			InitializeOrUpdateChargeTextPro();
		}
		catch
		{
		}
	}

	private void ProcessDelayedDamage()
	{
		int num = 0;
		while (_delayedDamageQueue.Count > 0 && num < 5)
		{
			var (val, num2) = _delayedDamageQueue.Dequeue();
			if (!((UnityEngine.Object)(object)val == null))
			{
				try
				{
					val.BodyTakeDamage(num2);
				}
				catch
				{
				}
				num++;
			}
		}
		if (_delayedDamageQueue.Count > 100)
		{
			int num3 = _delayedDamageQueue.Count - 100;
			for (int i = 0; i < num3; i++)
			{
				_delayedDamageQueue.Dequeue();
			}
		}
	}

	private void EnqueueDelayedDamage(Zombie zombie, int damage)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && damage > 0 && _delayedDamageQueue.Count < 100)
		{
			_delayedDamageQueue.Enqueue((zombie, damage));
		}
	}

	private void UpdateZombieCache(float deltaTime)
	{
		_zombieCacheTimer -= deltaTime;
		if (_zombieCacheTimer > 0f)
		{
			return;
		}
		_zombieCacheTimer = 0.3f;
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			_cachedValidZombies.Clear();
			_cachedValidZombiesSet.Clear();
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
		if (allZombies == null)
		{
			_cachedValidZombies.Clear();
			_cachedValidZombiesSet.Clear();
			return;
		}
		_cachedValidZombies.Clear();
		_cachedValidZombiesSet.Clear();
		_cachedValidZombies.Capacity = System.Math.Max(_cachedValidZombies.Capacity, allZombies.Count);
		foreach (Zombie item in allZombies)
		{
			if ((UnityEngine.Object)(object)item != null && SearchUniqueZombie(item))
			{
				_cachedValidZombies.Add(item);
				_cachedValidZombiesSet.Add(item);
			}
		}
	}

	private void UpdateFrenzy()
	{
		if (!(_frenzyTimer <= 0f))
		{
			_frenzyTimer -= Time.deltaTime;
			if (_frenzyTimer <= 0f)
			{
				_frenzyTimer = 0f;
			}
		}
	}

	private void UpdateAutoShootFallback(float deltaTime)
	{
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		_autoShootCheckTimer += deltaTime;
		if (_autoShootCheckTimer < 0.05f)
		{
			return;
		}
		_autoShootCheckTimer = 0f;
		if (!(_shootCooldown > 0f) && !(Time.time - _lastShootTime < 0.05f))
		{
			if ((UnityEngine.Object)(object)((Plant)plant).targetZombie == null)
			{
				((Plant)plant).targetZombie = SearchNearestRightZombie(plant);
			}
			if (!((UnityEngine.Object)(object)((Plant)plant).targetZombie == null))
			{
				DoMainLaserShot();
			}
		}
	}

	private Zombie SearchNearestRightZombie(DoomSniper p)
	{
		if ((UnityEngine.Object)(object)p == null || (UnityEngine.Object)(object)((Entity)p).board == null)
		{
			return null;
		}
		Vector3 vector;
		if (((Plant)p).shoot != null)
		{
			vector = ((Plant)p).shoot.position;
		}
		else
		{
			vector = ((((Entity)p).axis != null) ? ((Entity)p).axis.position : ((Component)(object)p).transform.position);
		}
		Zombie result = null;
		float num = float.MaxValue;
		foreach (Zombie cachedValidZombie in _cachedValidZombies)
		{
			if ((UnityEngine.Object)(object)cachedValidZombie == null)
			{
				continue;
			}
			Transform transform = ((Component)(object)cachedValidZombie).transform;
			if (!(transform == null) && transform.position.x > vector.x)
			{
				Vector3 vector2 = transform.position - vector;
				float num2 = vector2.x * vector2.x + vector2.y * vector2.y;
				if (num2 < num)
				{
					num = num2;
					result = cachedValidZombie;
				}
			}
		}
		return result;
	}

	private void UpdateMark()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)_markedZombie == null))
		{
			_markTimer -= Time.deltaTime;
			if (_markTimer <= 0f || _markedZombie.beforeDying || (int)_markedZombie.theStatus == 1)
			{
				TryExplodeMark();
				_markedZombie = null;
				_markTimer = 0f;
				AccumulatedMarkDamage = 0f;
				UpdateChargeText();
			}
		}
	}

	private void UpdateBuffMark(float deltaTime)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if (!Lawnf.TravelAdvanced((AdvBuff)Core.Buff1))
		{
			_buffMarkedZombie = null;
			_buffMarkTimer = 0f;
			BuffAccumulatedMarkDamage = 0f;
			_buffSearchTimer = 0f;
			return;
		}
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		_buffSearchTimer -= deltaTime;
		if (_buffSearchTimer > 0f && !((UnityEngine.Object)(object)_buffMarkedZombie == null) && !_buffMarkedZombie.beforeDying && (int)_buffMarkedZombie.theStatus != 1)
		{
			_buffMarkTimer -= deltaTime;
			if (_buffMarkTimer <= 0f)
			{
				DealBuffMarkTickDamage();
				_buffMarkTimer = 3f;
			}
			return;
		}
		_buffSearchTimer = 0.25f;
		Zombie val = null;
		float num = -1f;
		foreach (Zombie cachedValidZombie in _cachedValidZombies)
		{
			if (!((UnityEngine.Object)(object)cachedValidZombie == null))
			{
				float num2 = cachedValidZombie.theHealth + cachedValidZombie.theFirstArmorHealth + cachedValidZombie.theSecondArmorHealth;
				if (num2 > num)
				{
					num = num2;
					val = cachedValidZombie;
				}
			}
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			_buffMarkedZombie = null;
			_buffMarkTimer = 0f;
			BuffAccumulatedMarkDamage = 0f;
			return;
		}
		if ((UnityEngine.Object)(object)_buffMarkedZombie != (UnityEngine.Object)(object)val)
		{
			_buffMarkedZombie = val;
			_buffMarkTimer = 3f;
			BuffAccumulatedMarkDamage = 0f;
			return;
		}
		_buffMarkTimer -= deltaTime;
		if (_buffMarkTimer <= 0f)
		{
			DealBuffMarkTickDamage();
			_buffMarkTimer = 3f;
		}
	}

	private void UpdateRadiation(float deltaTime)
	{
		if (_radiations.Count == 0)
		{
			return;
		}
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		_radiationTickTimer += deltaTime;
		bool flag = false;
		if (_radiationTickTimer >= 1f)
		{
			_radiationTickTimer--;
			flag = true;
		}
		if (flag && _cachedValidZombies.Count > 0)
		{
			_radiationDmgMapCache.Clear();
		}
		int num = 0;
		RadiationCell radiationCell = null;
		foreach (RadiationCell radiation in _radiations)
		{
			radiation.RemainingTime -= deltaTime;
			if (flag && radiation.RemainingTime > 0f && _cachedValidZombies.Count > 0)
			{
				AccumulateRadiationDamage(radiation, _radiationDmgMapCache);
			}
			if (radiation.RemainingTime <= 0f)
			{
				if (radiationCell == null)
				{
					radiationCell = radiation;
				}
				num++;
			}
		}
		if (flag && _radiationDmgMapCache.Count > 0)
		{
			int num2 = 0;
			foreach (System.Collections.Generic.KeyValuePair<Zombie, float> item in _radiationDmgMapCache)
			{
				Zombie key = item.Key;
				if (!((UnityEngine.Object)(object)key == null))
				{
					int num3 = Mathf.Max(1, Mathf.RoundToInt(item.Value));
					if (num2 < 20)
					{
						key.BodyTakeDamage(num3);
						num2++;
					}
					else
					{
						EnqueueDelayedDamage(key, num3);
					}
				}
			}
		}
		if (num > 0 && radiationCell != null)
		{
			int num4 = DoRadiationEndExplosion(radiationCell);
			if (num4 > 0)
			{
				int damage = Mathf.Max(1, num4 * num);
				ApplyFullScreenDamageImmediate(damage, _cachedValidZombies);
			}
		}
		_radiations.RemoveAll((RadiationCell cell) =>
		{
			if (cell.RemainingTime <= 0f)
			{
				if (cell.RadiationObj != null)
				{
					try
					{
						UnityEngine.Object.Destroy(cell.RadiationObj);
					}
					catch
					{
					}
				}
				return true;
			}
			return false;
		});
	}

	public void AnimShoot_NuclearDoomSniperPea()
	{
		try
		{
			if (Time.time - _lastShootTime >= 0.05f)
			{
				DoMainLaserShot(forceFromAnimEvent: true);
			}
		}
		catch
		{
		}
	}

	public void DoMainLaserShot(bool forceFromAnimEvent = false)
	{
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		float shootCooldown = ((_frenzyTimer > 0f) ? 1f : 3f);
		if (_shootCooldown > 0f)
		{
			if (!forceFromAnimEvent || Time.time - _lastShootTime < 0.2f)
			{
				return;
			}
		}
		else if (Time.time - _lastShootTime < 0.05f)
		{
			return;
		}
		_shootCooldown = shootCooldown;
		_lastShootTime = Time.time;
		GameAPP.PlaySound(140, 0.5f, UnityEngine.Random.Range(0.9f, 1.1f));
		Transform transform = _shootOrigin;
		if (transform == null)
		{
			Transform transform2 = base.transform.Find("PeaShooter_Head");
			if (transform2 == null)
			{
				transform2 = base.transform.Find("peashooter_head");
				if (transform2 == null)
				{
					transform2 = base.transform.Find("Peashooter_Head");
				}
			}
			if (transform2 != null)
			{
				Transform transform3 = transform2.Find("gun_lower");
				if (transform3 == null)
				{
					transform3 = transform2.Find("Gun_lower");
					if (transform3 == null)
					{
						transform3 = transform2.Find("Gun_Lower");
					}
				}
				if (transform3 != null)
				{
					transform = transform3.Find("Shoot");
					if (transform == null)
					{
						transform = transform3.Find("shoot");
					}
					if (transform != null)
					{
						_shootOrigin = transform;
					}
				}
			}
			if (transform == null)
			{
				transform = ((Plant)plant).shoot;
				if (transform == null)
				{
					transform = ((Entity)plant).axis;
				}
				if (transform == null)
				{
					transform = ((Component)(object)plant).transform;
				}
			}
		}
		Vector3 vector = ((transform != null) ? transform.position : base.transform.position);
		int attackDamage = GetAttackDamage();
		_ = ((Entity)plant).zombieLayer;
		Zombie val = ((Plant)plant).targetZombie;
		if ((UnityEngine.Object)(object)val == null)
		{
			val = SearchNearestRightZombie(plant);
			if ((UnityEngine.Object)(object)val != null)
			{
				((Plant)plant).targetZombie = val;
			}
		}
		Vector2 direction = Vector2.right;
		if ((UnityEngine.Object)(object)val != null)
		{
			Vector3 vector2;
			if (val.col != null)
			{
				vector2 = val.col.bounds.center;
			}
			else
			{
				vector2 = ((!(((Component)(object)val).transform != null)) ? (vector + Vector3.right) : ((Component)(object)val).transform.position);
			}
			Vector3 vector3 = vector2 - vector;
			if (vector3 != Vector3.zero)
			{
				direction = new Vector2(vector3.x, vector3.y).normalized;
				if (_lineEffect != null)
				{
					float z = Mathf.Atan2(direction.y, direction.x) * 57.29578f;
					_lineEffect.rotation = Quaternion.Euler(0f, 0f, z);
				}
			}
		}
		if (Core.ShootFirePrefab != null)
		{
			try
			{
				float z2 = Mathf.Atan2(direction.y, direction.x) * 57.29578f;
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.ShootFirePrefab, vector, Quaternion.Euler(0f, 0f, z2));
				if (gameObject != null && (UnityEngine.Object)(object)((Entity)plant).board != null && ((Component)(object)((Entity)plant).board).transform != null)
				{
					gameObject.transform.SetParent(((Component)(object)((Entity)plant).board).transform);
					UnityEngine.Object.Destroy(gameObject, 3f);
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[NuclearDoomSniperPea] 实例化射线预制体失败：" + ex.Message);
			}
		}
		if ((UnityEngine.Object)(object)val != null)
		{
			((Plant)plant).targetZombie = val;
			Animator anim = ((Entity)plant).anim;
			if (anim != null)
			{
				try
				{
					anim.SetTrigger("shoot");
				}
				catch
				{
				}
			}
		}
		float distance = 50f;
		Il2CppStructArray<RaycastHit2D> il2CppStructArray = Physics2D.RaycastAll(vector, direction, distance);
		if (il2CppStructArray == null || il2CppStructArray.Length == 0)
		{
			return;
		}
		int num = 0;
		foreach (RaycastHit2D item in il2CppStructArray)
		{
			if (num >= 30)
			{
				break;
			}
			Collider2D collider = item.collider;
			if (!(collider == null))
			{
				Zombie component = collider.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component == null) && _cachedValidZombiesSet.Contains(component))
				{
					num++;
					float damage = attackDamage;
					ApplyNuclearHit(component, damage, vector);
				}
			}
		}
	}

	private void ApplyNuclearHit(Zombie zombie, float damage, Vector3 hitOrigin, bool isFromSideLaser = false)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		DoomSniper plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)((Entity)plant).board == null))
		{
			int num = Mathf.Max(1, Mathf.RoundToInt(damage));
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
			{
				num = Mathf.RoundToInt((float)num * 3f);
			}
			Vector3 vector = ((zombie.col != null) ? zombie.col.bounds.center : ((Component)(object)zombie).transform.position);
			int theZombieRow = zombie.theZombieRow;
			if (Core.DoomPrefab != null)
			{
				SpawnLimitedDoom(vector);
			}
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.boardAction.CreateCherryExplode((Vector2)vector, theZombieRow, (CherryBombType)2, num, ((Plant)plant).thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
			}
			AddOrRefreshRadiation(vector, theZombieRow, 10f, 1800);
			_charge++;
			if (_charge >= 100)
			{
				_charge = 0;
				EnterFrenzyAndTryMark();
			}
			UpdateChargeText();
		}
	}

	private Transform FindChildRecursive(Transform parent, string targetName, string parentName = null, string grandParentName = null)
	{
		if (parent == null)
		{
			return null;
		}
		Transform transform = parent;
		if (!string.IsNullOrEmpty(grandParentName))
		{
			Transform transform2 = FindChildRecursive(parent, grandParentName);
			if (!(transform2 != null))
			{
				return null;
			}
			transform = transform2;
		}
		if (!string.IsNullOrEmpty(parentName))
		{
			Transform transform3 = FindChildRecursive(transform, parentName);
			if (!(transform3 != null))
			{
				return null;
			}
			transform = transform3;
		}
		IEnumerator enumerator = transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Transform transform4 = (Transform)(UnityEngine.Object)enumerator.Current;
				if (transform4.name == targetName)
				{
					return transform4;
				}
				Transform transform5 = FindChildRecursive(transform4, targetName);
				if (transform5 != null)
				{
					return transform5;
				}
			}
		}
		finally
		{
			if (enumerator is System.IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	private int GetAttackDamage()
	{
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant != null)
		{
			try
			{
				if (((Plant)plant).attackDamage < 1800)
				{
					((Plant)plant).attackDamage = 1800;
				}
				return ((Plant)plant).attackDamage;
			}
			catch
			{
			}
			return 1800;
		}
		return 1800;
	}

	private void UpdateChargeText()
	{
		string text = $"{_charge}/100";
		if (_chargeText != null)
		{
			_chargeText.text = text;
		}
		if (_chargeTextProInitialized && (UnityEngine.Object)(object)_chargeTextPro != null && (UnityEngine.Object)(object)_chargeTextProShadow != null && _charge != _lastDisplayedCharge)
		{
			((TMP_Text)_chargeTextPro).text = text;
			((TMP_Text)_chargeTextProShadow).text = text;
			_lastDisplayedCharge = _charge;
		}
	}

	private void UpdateChargeTextPosition()
	{
		if (_chargeText == null)
		{
			_chargeTextRecreateTimer -= Time.deltaTime;
			if (_chargeTextRecreateTimer <= 0f)
			{
				_chargeTextRecreateTimer = 2f;
				RecreateChargeText();
			}
		}
		else
		{
			_chargeText.transform.position = transform.position + new Vector3(0f, 1.2f, 0f);
		}
	}

	private void InitializeOrUpdateChargeTextPro()
	{
		if (_chargeTextProInitialized && (UnityEngine.Object)(object)_chargeTextPro != null && (UnityEngine.Object)(object)_chargeTextProShadow != null)
		{
			return;
		}
		if (_chargeTextProInitFailed)
		{
			_chargeTextProRetryTimer -= Time.deltaTime;
			if (_chargeTextProRetryTimer > 0f)
			{
				return;
			}
			_chargeTextProRetryTimer = 1f;
			_chargeTextProInitFailed = false;
		}
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			_chargeTextProInitFailed = true;
			_chargeTextProRetryTimer = 1f;
			return;
		}
		Transform transform = null;
		try
		{
			PropertyInfo property = ((object)plant).GetType().GetProperty("healthSlider");
			if (property != null)
			{
				object value = property.GetValue(plant);
				if (value != null)
				{
					PropertyInfo property2 = value.GetType().GetProperty("textHead");
					if (property2 != null)
					{
						object value2 = property2.GetValue(value);
						if (value2 != null)
						{
							Transform transform2 = value2 as Transform;
							if (transform2 != null)
							{
								transform = transform2;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)plant).transform.Find("textHead");
				if (transform == null)
				{
					transform = ((Component)(object)plant).transform.Find("TextHead");
				}
			}
			catch
			{
			}
		}
		if (transform == null)
		{
			_chargeTextProInitFailed = true;
			_chargeTextProRetryTimer = 1f;
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)_chargeTextPro == null)
			{
				_chargeTextPro = TrySetPlantText("Charge", Color.red, new Vector2(0f, 0.5f), transform, "0/100", 1);
			}
			if ((UnityEngine.Object)(object)_chargeTextProShadow == null)
			{
				_chargeTextProShadow = TrySetPlantText("ChargeShadow", Color.black, new Vector2(0.02f, 0.48f), transform, "0/100", 0);
			}
			if ((UnityEngine.Object)(object)_chargeTextPro != null && (UnityEngine.Object)(object)_chargeTextProShadow != null)
			{
				_chargeTextProInitialized = true;
				_chargeTextProInitFailed = false;
				_lastDisplayedCharge = -1;
				UpdateChargeText();
			}
			else
			{
				_chargeTextProInitFailed = true;
				_chargeTextProRetryTimer = 1f;
			}
		}
		catch
		{
			_chargeTextProInitFailed = true;
			_chargeTextProRetryTimer = 1f;
		}
	}

	private void CreateFallbackChargeText()
	{
		try
		{
			GameObject gameObject = new GameObject("ChargeText");
			gameObject.transform.SetParent(transform);
			gameObject.transform.localPosition = new Vector3(0f, 1.2f, 0f);
			gameObject.transform.localRotation = Quaternion.identity;
			_chargeText = gameObject.AddComponent<TextMesh>();
			_chargeText.text = "";
			_chargeText.fontSize = 40;
			_chargeText.color = Color.red;
			_chargeText.anchor = TextAnchor.MiddleCenter;
			_chargeText.alignment = TextAlignment.Center;
			_chargeText.characterSize = 0.08f;
			_chargeText.transform.localScale = Vector3.one * 0.25f;
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingOrder = 999;
				component.sortingLayerName = "Default";
			}
		}
		catch
		{
		}
	}

	private void RecreateChargeText()
	{
		try
		{
			CreateFallbackChargeText();
			UpdateChargeText();
		}
		catch
		{
		}
	}

	internal bool SearchUniqueZombie(Zombie zombie)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (zombie.isMindControlled || zombie.beforeDying)
		{
			return false;
		}
		switch ((int)zombie.theStatus)
		{
		case 1:
		case 7:
			return false;
		case 12:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
			return false;
		default:
			return true;
		}
	}

	private void AddOrRefreshRadiation(Vector3 center, int row, float duration, int attackDamage)
	{
		foreach (RadiationCell radiation in _radiations)
		{
			if (radiation.Row != row || !(Vector3.Distance(radiation.CenterWorldPos, center) <= 0.1f))
			{
				continue;
			}
			radiation.RemainingTime = 10f;
			radiation.TotalAttack = 1800f;
			if (radiation.RadiationObj != null)
			{
				try
				{
					UnityEngine.Object.Destroy(radiation.RadiationObj);
				}
				catch
				{
				}
				radiation.RadiationObj = null;
			}
			if (!(Core.RadiationPrefab != null) || !((UnityEngine.Object)(object)Plant != null) || !((UnityEngine.Object)(object)((Entity)Plant).board != null))
			{
				return;
			}
			try
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.RadiationPrefab, center, Quaternion.identity);
				if (gameObject != null && ((Component)(object)((Entity)Plant).board).transform != null)
				{
					gameObject.transform.SetParent(((Component)(object)((Entity)Plant).board).transform);
				}
				radiation.RadiationObj = gameObject;
				return;
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[NuclearDoomSniperPea] 刷新辐射雾实例失败：" + ex.Message);
				return;
			}
		}
		EnsureRadiationCapacity();
		DoomSniper plant = Plant;
		GameObject gameObject2 = null;
		if (Core.RadiationPrefab != null && (UnityEngine.Object)(object)plant != null && (UnityEngine.Object)(object)((Entity)plant).board != null)
		{
			try
			{
				gameObject2 = UnityEngine.Object.Instantiate(Core.RadiationPrefab, center, Quaternion.identity);
				if (gameObject2 != null && ((Component)(object)((Entity)plant).board).transform != null)
				{
					gameObject2.transform.SetParent(((Component)(object)((Entity)plant).board).transform);
				}
			}
			catch (System.Exception ex2)
			{
				Debug.LogWarning("[NuclearDoomSniperPea] 实例化辐射雾预制体失败：" + ex2.Message);
			}
		}
		_radiations.Add(new RadiationCell(center, row, 10f, 1800f, gameObject2));
	}

	[HideFromIl2Cpp]
	private void AccumulateRadiationDamage(RadiationCell cell, System.Collections.Generic.Dictionary<Zombie, float> dmgMap)
	{
		if (dmgMap == null || _cachedValidZombies.Count == 0)
		{
			return;
		}
		float num = 1800f * Mathf.Max(0f, cell.RemainingTime);
		Vector3 centerWorldPos = cell.CenterWorldPos;
		float num2 = centerWorldPos.x - 5.5f;
		float num3 = centerWorldPos.x + 5.5f;
		float num4 = centerWorldPos.y - 5.5f;
		float num5 = centerWorldPos.y + 5.5f;
		int num6 = 0;
		foreach (Zombie cachedValidZombie in _cachedValidZombies)
		{
			if ((UnityEngine.Object)(object)cachedValidZombie == null)
			{
				continue;
			}
			if (num6 >= 20)
			{
				break;
			}
			Transform transform = ((Component)(object)cachedValidZombie).transform;
			if (transform == null)
			{
				continue;
			}
			Vector3 position = transform.position;
			if (!(position.x >= num2) || !(position.x <= num3) || !(position.y >= num4) || !(position.y <= num5))
			{
				continue;
			}
			float num7 = position.x - centerWorldPos.x;
			float num8 = position.y - centerWorldPos.y;
			if (num7 * num7 + num8 * num8 <= 25f)
			{
				if (!dmgMap.TryGetValue(cachedValidZombie, out var value))
				{
					value = 0f;
				}
				value = (dmgMap[cachedValidZombie] = value + num);
				num6++;
			}
		}
	}

	[HideFromIl2Cpp]
	private int DoRadiationEndExplosion(RadiationCell cell)
	{
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return 0;
		}
		int num = 3600;
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
		{
			num = Mathf.RoundToInt((float)num * 3f);
		}
		if (Core.DoomPrefab != null)
		{
			SpawnLimitedDoom(cell.CenterWorldPos);
		}
		return num;
	}

	private void EnterFrenzyAndTryMark()
	{
		_frenzyTimer = 10f;
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		Zombie val = null;
		float num = -1f;
		foreach (Zombie cachedValidZombie in _cachedValidZombies)
		{
			if (!((UnityEngine.Object)(object)cachedValidZombie == null))
			{
				float num2 = cachedValidZombie.theHealth + cachedValidZombie.theFirstArmorHealth + cachedValidZombie.theSecondArmorHealth;
				if (num2 > num)
				{
					num = num2;
					val = cachedValidZombie;
				}
			}
		}
		if (!((UnityEngine.Object)(object)val == null))
		{
			_markedZombie = val;
			_markTimer = 10f;
			AccumulatedMarkDamage = 0f;
		}
	}

	private void TryExplodeMark()
	{
		if ((UnityEngine.Object)(object)_markedZombie == null)
		{
			return;
		}
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		float num = AccumulatedMarkDamage;
		if (!(num <= 0f))
		{
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
			{
				num *= 3f;
			}
			int damage = Mathf.Max(1, Mathf.RoundToInt(num));
			Vector3 position = ((_markedZombie.col != null) ? _markedZombie.col.bounds.center : ((Component)(object)_markedZombie).transform.position);
			if (Core.DoomPrefab != null)
			{
				SpawnLimitedDoom(position);
			}
			ApplyFullScreenDamageImmediate(damage, _cachedValidZombies);
		}
	}

	internal void OnZombieDamagedForMark(Zombie z, float deltaHp)
	{
		if (!(deltaHp <= 0f) && (UnityEngine.Object)(object)_markedZombie != null && (UnityEngine.Object)(object)z == (UnityEngine.Object)(object)_markedZombie)
		{
			AccumulatedMarkDamage += deltaHp;
		}
	}

	private void DealBuffMarkTickDamage()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)_buffMarkedZombie == null)
		{
			return;
		}
		DoomSniper plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)((Entity)plant).board == null) && !_buffMarkedZombie.beforeDying && (int)_buffMarkedZombie.theStatus != 1)
		{
			float num = 7200f;
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
			{
				num *= 3f;
			}
			int num2 = Mathf.Max(1, Mathf.RoundToInt(num));
			_buffMarkedZombie.BodyTakeDamage(num2);
		}
	}

	private void EnsureRadiationCapacity()
	{
		_radiations.RemoveAll((RadiationCell r) => r == null);
		while (_radiations.Count >= 1)
		{
			RadiationCell radiationCell = _radiations[0];
			if (radiationCell != null && radiationCell.RadiationObj != null)
			{
				try
				{
					UnityEngine.Object.Destroy(radiationCell.RadiationObj);
				}
				catch
				{
				}
			}
			_radiations.RemoveAt(0);
		}
	}

	private GameObject SpawnLimitedDoom(Vector3 position)
	{
		DoomSniper plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null || Core.DoomPrefab == null)
		{
			return null;
		}
		CleanActiveDooms();
		while (_activeDooms.Count >= 1)
		{
			GameObject gameObject = _activeDooms[0];
			if (gameObject != null)
			{
				try
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				catch
				{
				}
			}
			_activeDooms.RemoveAt(0);
		}
		GameObject gameObject2 = null;
		try
		{
			gameObject2 = UnityEngine.Object.Instantiate(Core.DoomPrefab, position, Quaternion.identity);
			if (gameObject2 != null && ((Component)(object)((Entity)plant).board).transform != null)
			{
				gameObject2.transform.SetParent(((Component)(object)((Entity)plant).board).transform);
				UnityEngine.Object.Destroy(gameObject2, 5f);
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[NuclearDoomSniperPea] 实例化核爆预制体失败：" + ex.Message);
		}
		if (gameObject2 != null)
		{
			_activeDooms.Add(gameObject2);
		}
		return gameObject2;
	}

	private void CleanActiveDooms()
	{
		_activeDooms.RemoveAll((GameObject d) => d == null);
	}

	[HideFromIl2Cpp]
	private void ApplyFullScreenDamageBatch(int damage, System.Collections.Generic.List<Zombie> zombies)
	{
		if (zombies == null || zombies.Count == 0 || damage <= 0)
		{
			return;
		}
		int fullScreenDamageBatchIndex = _fullScreenDamageBatchIndex;
		int num = System.Math.Min(fullScreenDamageBatchIndex + 10, zombies.Count);
		int num2 = 0;
		for (int i = fullScreenDamageBatchIndex; i < num; i++)
		{
			Zombie val = zombies[i];
			if (!((UnityEngine.Object)(object)val == null))
			{
				val.BodyTakeDamage(damage);
				num2++;
			}
		}
		_fullScreenDamageBatchIndex = num;
		if (_fullScreenDamageBatchIndex >= zombies.Count)
		{
			_fullScreenDamageBatchIndex = 0;
		}
	}

	[HideFromIl2Cpp]
	private void ApplyFullScreenDamageImmediate(int damage, System.Collections.Generic.List<Zombie> zombies)
	{
		if (zombies == null || zombies.Count == 0 || damage <= 0)
		{
			return;
		}
		int num = 0;
		foreach (Zombie zombie in zombies)
		{
			if (!((UnityEngine.Object)(object)zombie == null))
			{
				if (num < 10)
				{
					zombie.BodyTakeDamage(damage);
					num++;
				}
				else
				{
					EnqueueDelayedDamage(zombie, damage);
				}
			}
		}
	}

	[HideFromIl2Cpp]
	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 2.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}
}
