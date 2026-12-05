using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

public class UltimateFireHypnoComponent : MonoBehaviour
{
	private UltimateHypno _plant;

	private bool _spawned;

	private bool _deathHandled;

	private static readonly System.Collections.Generic.List<Zombie> ZombieBuffer = new System.Collections.Generic.List<Zombie>(16);

	private static readonly string[] ShootTriggers = new string[6] { "shoot", "shoot2", "shoot3", "shoot4", "shoot5", "shoot6" };

	public int Charge { get; private set; }

	public int MindControlCount { get; private set; }

	public UltimateFireHypnoComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateFireHypnoComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateFireHypnoComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		_plant = GetComponent<UltimateHypno>();
		Charge = 0;
		BindShootPointEarly();
		EnsureMagObjects();
		SyncPlantAttributeCount();
	}

	public static int ComputeBulletDamage(Plant plant, int baseDamage = 250)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return baseDamage;
		}
		float num = baseDamage;
		try
		{
			num *= (float)plant.magnetCount * 0.05f + 1f;
		}
		catch
		{
		}
		return Mathf.Max(1, Mathf.RoundToInt(num));
	}

	public Bullet MyAnimShoot()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).dying || (UnityEngine.Object)(object)CreateBullet.Instance == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		EnsureShootPoint();
		if (((Plant)_plant).shoot == null)
		{
			return null;
		}
		try
		{
			Vector3 position = ((Plant)_plant).shoot.position;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)_plant).thePlantRow, (BulletType)51901, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val == null)
			{
				return null;
			}
			int damage = (val._damage = ComputeBulletDamage((Plant)(object)_plant));
			val.Damage = damage;
			val.from = (Plant)(object)_plant;
			val.fromType = ((Plant)_plant).thePlantType;
			val.theBulletType = (BulletType)51901;
			val.hitCount = 0;
			val.maxHitCount = int.MaxValue;
			SafeInitBullet(val);
			return val;
		}
		catch
		{
			return null;
		}
	}

	private static void SafeInitBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				bullet.board = Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			if (((Component)(object)bullet).gameObject.GetComponent<Rigidbody2D>() == null)
			{
				Rigidbody2D rigidbody2D = ((Component)(object)bullet).gameObject.AddComponent<Rigidbody2D>();
				rigidbody2D.gravityScale = 0f;
				rigidbody2D.drag = 0f;
				rigidbody2D.angularDrag = 0f;
				rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
				rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
				rigidbody2D.isKinematic = true;
			}
		}
		catch
		{
		}
	}

	private void BindShootPointEarly()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			Transform transform = ((Component)(object)_plant).gameObject.transform;
			if (transform.childCount > 0)
			{
				Transform child = transform.GetChild(0);
				Transform transform2 = child.FindChild("Shoot") ?? child.FindChild("shoot");
				if (transform2 != null)
				{
					((Plant)_plant).shoot = transform2;
					return;
				}
			}
			Transform transform3 = transform.FindChild("Shoot") ?? transform.FindChild("shoot");
			if (transform3 != null)
			{
				((Plant)_plant).shoot = transform3;
			}
		}
		catch
		{
		}
	}

	private void Start()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			_plant = GetComponent<UltimateHypno>();
		}
		EnsureAnimator();
		EnsureShootPoint();
		if (!((UnityEngine.Object)(object)_plant == null) && !_spawned)
		{
			_spawned = true;
			this.StartCoroutine(CoSummonSpawnZombies());
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).dying && ((Plant)_plant).thePlantHealth > 0)
		{
			UpdateMagnetDamage();
		}
	}

	public void OnPlantDie()
	{
		if (!_deathHandled && !((UnityEngine.Object)(object)_plant == null))
		{
			_deathHandled = true;
			CharmNearbyZombies3x3();
			CastFullScreenFire((Plant)(object)_plant);
			DropFireThreePeaterCard();
		}
	}

	public void AddCharge(int amount)
	{
		Charge = Mathf.Clamp(Charge + amount, 0, 5);
		SyncPlantAttributeCount();
		SyncMagVisuals();
	}

	public void RestoreChargeAfterNativeUpdate()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (((Plant)_plant).attributeCount != Charge)
			{
				((Plant)_plant).attributeCount = Charge;
			}
		}
		catch
		{
		}
		SyncMagVisuals();
	}

	public void OnMindControlSuccess()
	{
		if (Charge >= 5)
		{
			MindControlCount++;
			if (MindControlCount >= 10)
			{
				MindControlCount = 0;
				CastFullScreenFire();
			}
		}
	}

	public void HandlePlantShootUpdate(UltimateHypno plant)
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			_plant = plant;
			EnsureAnimator();
			EnsureShootPoint();
			((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackCountDown - Time.deltaTime;
			if (!(((Plant)plant).thePlantAttackCountDown > 0f) && !(((Entity)plant).anim == null) && HasAttackTarget(plant))
			{
				((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackInterval * UnityEngine.Random.Range(0.8f, 1.2f);
				int num = Mathf.Clamp(Charge, 0, ShootTriggers.Length - 1);
				TryPlayShootTrigger(plant, ShootTriggers[num]);
			}
		}
	}

	private static void TryPlayShootTrigger(UltimateHypno plant, string trigger)
	{
		if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).anim == null || string.IsNullOrEmpty(trigger) || !((Entity)plant).anim.enabled || ((Entity)plant).anim.runtimeAnimatorController == null)
		{
			return;
		}
		try
		{
			((Entity)plant).anim.SetTrigger(trigger);
		}
		catch
		{
		}
	}

	public static void CastFullScreenFire(Plant source = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null))
		{
			int num = ComputeBulletDamage(source);
			PlantType val = (PlantType)((!((UnityEngine.Object)(object)source != null)) ? 5190 : ((int)source.thePlantType));
			for (int i = 0; i < Board.Instance.rowNum; i++)
			{
				Board.Instance.boardAction.CreateFireLine(i, num, false, true, true, (Il2CppSystem.Action<Zombie>)null, val);
			}
		}
	}

	public static bool IsYinHuoBuffActive()
	{
		if (Core.BuffYinHuoId < 0 || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		if (Lawnf.GetPlantCount((PlantType)5190, Board.Instance) <= 0)
		{
			return false;
		}
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)Core.BuffYinHuoId);
		}
		catch
		{
			return false;
		}
	}

	public static void TryApplyYinHuoOnZombieSpawn(Zombie zombie)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (!UltimateFireHypnoZombieUtil.CanCharmZombie(zombie) || !IsYinHuoBuffActive() || (UnityEngine.Object)(object)CreateZombie.Instance == null)
		{
			return;
		}
		try
		{
			if (!zombie.Alive || zombie.theHealth <= 0)
			{
				return;
			}
		}
		catch
		{
		}
		if (UnityEngine.Random.value > 0.05f)
		{
			return;
		}
		int num = zombie.theZombieRow;
		if ((UnityEngine.Object)(object)Board.Instance != null)
		{
			num = Mathf.Clamp(num, 0, Board.Instance.rowNum - 1);
		}
		float num2 = GetLeftmostRowX();
		if (num2 <= -900f)
		{
			try
			{
				num2 = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position.x : ((Component)(object)zombie).transform.position.x);
			}
			catch
			{
				return;
			}
		}
		ZombieType theZombieType = zombie.theZombieType;
		Zombie val = CreateZombie.Instance.SetZombieWithMindControl(num, theZombieType, num2, true);
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		try
		{
			val.theSpeed *= 0.75f;
		}
		catch
		{
		}
		try
		{
			zombie.Die(2);
		}
		catch
		{
		}
	}

	private static float GetLeftmostRowX()
	{
		try
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				return Mouse.Instance.GetBoxXFromColumn(0);
			}
		}
		catch
		{
		}
		try
		{
			return Lawnf.GetBoxXFromColumn(0);
		}
		catch
		{
		}
		return -999f;
	}

	public static void CharmZombie(Zombie zombie, bool notifyPlant = true)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!UltimateFireHypnoZombieUtil.CanCharmZombie(zombie))
		{
			return;
		}
		float x = ((Component)(object)zombie).transform.position.x;
		int theZombieRow = zombie.theZombieRow;
		ZombieType theZombieType = zombie.theZombieType;
		if ((UnityEngine.Object)(object)CreateZombie.Instance.SetZombieWithMindControl(theZombieRow, theZombieType, x, true) != null)
		{
			zombie.Die(2);
			if (notifyPlant)
			{
				NotifyMindControlToPlants();
			}
		}
	}

	public static void NotifyMindControlToPlants()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && (int)item.thePlantType == 5190)
				{
					((Component)(object)item).GetComponent<UltimateFireHypnoComponent>()?.OnMindControlSuccess();
				}
			}
		}
		catch
		{
		}
	}

	public static void CharmZombiesEatingPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		UltimateFireHypnoZombieUtil.CollectZombies((Zombie zombie) =>
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.beforeDying || zombie.isMindControlled || zombie.theAttackTarget == null)
			{
				return false;
			}
			try
			{
				Plant val = ((Il2CppObjectBase)(object)zombie.theAttackTarget).TryCast<Plant>();
				return (UnityEngine.Object)(object)val != null && ((Il2CppObjectBase)(object)val).Pointer == ((Il2CppObjectBase)(object)plant).Pointer;
			}
			catch
			{
				return false;
			}
		}, ZombieBuffer);
		for (int num = 0; num < ZombieBuffer.Count; num++)
		{
			CharmZombie(ZombieBuffer[num]);
		}
	}

	private void UpdateMagnetDamage()
	{
		if (!((UnityEngine.Object)(object)_plant == null))
		{
			((Plant)_plant).attackDamage = ComputeBulletDamage((Plant)(object)_plant);
		}
	}

	private void EnsureMagObjects()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (_plant.mag1 == null)
			{
				_plant.mag1 = CreateMagPlaceholder("mag1");
			}
			if (_plant.mag2 == null)
			{
				_plant.mag2 = CreateMagPlaceholder("mag2");
			}
			if (_plant.mag3 == null)
			{
				_plant.mag3 = CreateMagPlaceholder("mag3");
			}
		}
		catch
		{
		}
	}

	private static GameObject CreateMagPlaceholder(string name)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.SetActive(value: false);
		return gameObject;
	}

	private void SyncPlantAttributeCount()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (((Plant)_plant).attributeCount != Charge)
			{
				((Plant)_plant).attributeCount = Charge;
				((Plant)_plant).UpdateText();
			}
		}
		catch
		{
		}
	}

	private void EnsureAnimator()
	{
		if ((UnityEngine.Object)(object)_plant == null || ((Entity)_plant).anim != null)
		{
			return;
		}
		try
		{
			Animator componentInChildren = ((Component)(object)_plant).GetComponentInChildren<Animator>(true);
			if (componentInChildren != null)
			{
				((Entity)_plant).anim = componentInChildren;
			}
		}
		catch
		{
		}
	}

	private void SyncMagVisuals()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (_plant.mag1 != null)
			{
				_plant.mag1.SetActive(Charge >= 1);
			}
			if (_plant.mag2 != null)
			{
				_plant.mag2.SetActive(Charge >= 2);
			}
			if (_plant.mag3 != null)
			{
				_plant.mag3.SetActive(Charge >= 3);
			}
		}
		catch
		{
		}
	}

	private bool HasAttackTarget(UltimateHypno plant)
	{
		if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).axis == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		float x = ((Entity)plant).axis.position.x;
		int thePlantRow = ((Plant)plant).thePlantRow;
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
		if (zombieArray == null)
		{
			return false;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			if (IsValidShootTarget(zombieArray[i], thePlantRow, x))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsValidShootTarget(Zombie zombie, int row, float plantX)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			if (!zombie.Alive || zombie.beforeDying || zombie.isMindControlled)
			{
				return false;
			}
			if (zombie.theZombieRow != row || ((Entity)zombie).axis == null)
			{
				return false;
			}
			if (!Thrower.ThrowSearchZombie(zombie))
			{
				return false;
			}
			return ((Entity)zombie).axis.position.x > plantX + 0.05f;
		}
		catch
		{
			return false;
		}
	}

	private void EnsureShootPoint()
	{
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).shoot != null)
		{
			return;
		}
		try
		{
			Transform transform = FindShootTransform(((Component)(object)_plant).transform);
			if (transform == null && ((Entity)_plant).axis != null)
			{
				transform = FindShootTransform(((Entity)_plant).axis);
			}
			if (transform != null)
			{
				((Plant)_plant).shoot = transform;
			}
		}
		catch
		{
		}
	}

	public static void EnsureShootReady(UltimateHypno plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		UltimateFireHypnoComponent component = ((Component)(object)plant).GetComponent<UltimateFireHypnoComponent>();
		if (component != null)
		{
			component._plant = plant;
			component.EnsureAnimator();
			component.EnsureShootPoint();
			return;
		}
		try
		{
			if (!(((Plant)plant).shoot != null))
			{
				Transform transform = FindShootTransform(((Component)(object)plant).transform);
				if (transform == null && ((Entity)plant).axis != null)
				{
					transform = FindShootTransform(((Entity)plant).axis);
				}
				if (transform != null)
				{
					((Plant)plant).shoot = transform;
				}
			}
		}
		catch
		{
		}
	}

	public static bool TryGetShootPosition(UltimateHypno plant, out float x, out float y, out int row)
	{
		x = 0f;
		y = 0f;
		row = 0;
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).dying)
		{
			return false;
		}
		EnsureShootReady(plant);
		row = ((Plant)plant).thePlantRow;
		try
		{
			if (((Plant)plant).shoot != null)
			{
				Vector3 position = ((Plant)plant).shoot.position;
				x = position.x + 0.1f;
				y = position.y;
				return true;
			}
			if (((Entity)plant).axis != null)
			{
				Vector3 position2 = ((Entity)plant).axis.position;
				x = position2.x + 0.1f;
				y = position2.y;
				return true;
			}
			Vector3 position3 = ((Component)(object)plant).transform.position;
			x = position3.x + 0.1f;
			y = position3.y;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static Transform FindShootTransform(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		Transform transform = root.FindChild("Shoot") ?? root.FindChild("shoot");
		if (transform != null)
		{
			return transform;
		}
		return root.FindChild("Shoot1") ?? root.FindChild("shoot1");
	}

	private IEnumerator CoSummonSpawnZombies()
	{
		yield return null;
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).dying || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateZombie.Instance == null)
		{
			yield break;
		}
		int thePlantRow = ((Plant)_plant).thePlantRow;
		int[] array = new int[3]
		{
			Mathf.Clamp(thePlantRow - 1, 0, Board.Instance.rowNum - 1),
			thePlantRow,
			Mathf.Clamp(thePlantRow + 1, 0, Board.Instance.rowNum - 1)
		};
		float baseX = GetSummonBaseX();
		int[] array2 = array;
		foreach (int row in array2)
		{
			for (int j = 0; j < 3; j++)
			{
				if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).dying || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateZombie.Instance == null)
				{
					yield break;
				}
				int num = UltimateFireHypnoZombieUtil.PickRandomCharmedZombieId();
				float num2 = baseX + (float)j * 0.35f + UnityEngine.Random.Range(-0.1f, 0.25f);
				try
				{
					CreateZombie.Instance.SetZombieWithMindControl(row, (ZombieType)num, num2, false);
				}
				catch
				{
				}
				yield return new WaitForSeconds(0.06f);
			}
		}
	}

	private float GetSummonBaseX()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return 0f;
		}
		try
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				return Mouse.Instance.GetBoxXFromColumn(((Plant)_plant).thePlantColumn);
			}
		}
		catch
		{
		}
		if (!(((Entity)_plant).axis != null))
		{
			return ((Component)(object)_plant).transform.position.x;
		}
		return ((Entity)_plant).axis.position.x;
	}

	private void CharmNearbyZombies3x3()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			int centerCol = ((Plant)_plant).thePlantColumn;
			int centerRow = ((Plant)_plant).thePlantRow;
			UltimateFireHypnoZombieUtil.CollectZombies((Zombie zombie) => UltimateFireHypnoZombieUtil.CanCharmZombie(zombie) && UltimateFireHypnoZombieUtil.IsInArea3x3(zombie, centerCol, centerRow), ZombieBuffer);
			for (int num = 0; num < ZombieBuffer.Count; num++)
			{
				CharmZombie(ZombieBuffer[num], notifyPlant: false);
			}
		}
	}

	private void DropFireThreePeaterCard()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		Vector3 vector = ((((Entity)_plant).axis != null) ? ((Entity)_plant).axis.position : ((Component)(object)_plant).transform.position);
		try
		{
			Lawnf.SetDroppedCard((Vector2)vector, (PlantType)919, 0);
		}
		catch
		{
		}
	}
}
