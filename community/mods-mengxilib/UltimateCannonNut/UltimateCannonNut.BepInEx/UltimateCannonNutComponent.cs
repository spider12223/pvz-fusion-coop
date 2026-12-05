using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCannonNut.BepInEx;

public class UltimateCannonNutComponent : MonoBehaviour
{
	private CabbageNut _plant;

	private int _energyCount;

	private int _totalDamageTaken;

	private int _lastDisplayedEnergy = int.MinValue;

	private float _synergyTimer;

	private bool _meteorActive;

	private float _meteorTimer;

	private int _meteorShotsLeft;

	private readonly System.Collections.Generic.Dictionary<System.IntPtr, float> _buffedMelonIntervals = new System.Collections.Generic.Dictionary<System.IntPtr, float>();

	public int EnergyCount => _energyCount;

	public int TotalDamageTaken => _totalDamageTaken;

	public UltimateCannonNutComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateCannonNutComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateCannonNutComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		_plant = GetComponent<CabbageNut>();
		if ((UnityEngine.Object)(object)_plant != null)
		{
			((Plant)_plant).thePlantMaxHealth = 32000;
			if (((Plant)_plant).thePlantHealth <= 0 || ((Plant)_plant).thePlantHealth > 32000)
			{
				((Plant)_plant).thePlantHealth = 32000;
			}
		}
		InitializeShoot();
		RefreshText();
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			TickMeteor();
			TickSynergy();
			RefreshText();
		}
	}

	public void OnSelfDamaged(int actualDamage)
	{
		if ((UnityEngine.Object)(object)_plant == null || actualDamage <= 0)
		{
			return;
		}
		_totalDamageTaken += actualDamage;
		if (_energyCount >= 200)
		{
			ReleaseMeteorRain();
			return;
		}
		int num = 1;
		if (Core.HasFlashCharge())
		{
			num *= 4;
		}
		int energyCount = _energyCount;
		_energyCount = System.Math.Min(200, _energyCount + num);
		RefreshText();
		int num2 = energyCount / 10;
		int num3 = _energyCount / 10;
		if (_energyCount < 200)
		{
			for (int i = num2 + 1; i <= num3; i++)
			{
				ReleaseIceDoomBurst();
			}
		}
	}

	public void OnIceShroomHeal()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
		{
			((Plant)_plant).Recover(1500f, (DamageType)0, true, false);
			if (_energyCount >= 100)
			{
				((Plant)_plant).Recover((float)_totalDamageTaken * 0.5f, (DamageType)0, true, false);
			}
			else if (_energyCount >= 10)
			{
				((Plant)_plant).Recover((float)_totalDamageTaken * 0.3f, (DamageType)0, true, false);
			}
			((Plant)_plant).UpdateText();
		}
	}

	private void ReleaseIceDoomBurst()
	{
		if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)((Entity)_plant).board == null)
		{
			return;
		}
		FireFlatMelonCannon2(1800);
		try
		{
			Vector2 vector = ((((Entity)_plant).axis != null) ? ((Vector2)((Entity)_plant).axis.position) : ((Vector2)((Component)(object)_plant).transform.position));
			((Entity)_plant).board.boardAction.SetDoom(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow, false, vector, 1800, DoomCompat.Effects(true, null), true, (PlantType)5192, (ParticleType)(25));
		}
		catch
		{
			try
			{
				((Entity)_plant).board.boardAction.SetDoom(((Plant)_plant).thePlantColumn, ((Plant)_plant).thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
			}
			catch
			{
			}
		}
	}

	private void ReleaseMeteorRain()
	{
		_energyCount = 0;
		RefreshText();
		try
		{
			if (((Entity)_plant).anim != null)
			{
				((Entity)_plant).anim.SetTrigger("shoot");
			}
		}
		catch
		{
		}
		_meteorActive = true;
		_meteorTimer = 0f;
		_meteorShotsLeft = 24;
		FreezeAllZombies(8f);
	}

	private void TickMeteor()
	{
		if (!_meteorActive || (UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		_meteorTimer -= Time.deltaTime;
		if (!(_meteorTimer > 0f))
		{
			_meteorTimer = 0.08f;
			FireMeteorBullet();
			_meteorShotsLeft--;
			if (_meteorShotsLeft <= 0)
			{
				_meteorActive = false;
			}
		}
	}

	private void FireMeteorBullet()
	{
		Board val = (((UnityEngine.Object)(object)_plant != null) ? (((Entity)_plant).board ?? Board.Instance) : Board.Instance);
		if (!((UnityEngine.Object)(object)val == null))
		{
			int num = UnityEngine.Random.Range(0, System.Math.Max(1, val.columnNum));
			int num2 = UnityEngine.Random.Range(0, System.Math.Max(1, val.rowNum));
			float boxXFromColumn = Lawnf.GetBoxXFromColumn(num);
			float boxYFromRow = Lawnf.GetBoxYFromRow(num2, 5);
			FireMelonCannon2(boxXFromColumn, boxYFromRow, num2, 1800);
		}
	}

	private void FireFlatMelonCannon2(int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return;
			}
			InitializeShoot();
			int thePlantRow = ((Plant)_plant).thePlantRow;
			float num = 0f;
			try
			{
				Transform transform = ((Plant)_plant).shoot;
				num = ((transform != null) ? transform.position.x : ((Component)(object)_plant).transform.position.x);
			}
			catch
			{
				num = ((Component)(object)_plant).transform.position.x;
			}
			Zombie val = FindThrowTargetZombie();
			float num2;
			float targetY;
			if ((UnityEngine.Object)(object)val != null)
			{
				try
				{
					num2 = ((Component)(object)val).transform.position.x;
				}
				catch
				{
					num2 = num + 4f;
				}
				try
				{
					targetY = (((UnityEngine.Object)(object)Mouse.Instance != null) ? Mouse.Instance.GetLandY(num2, thePlantRow) : ((Component)(object)val).transform.position.y);
				}
				catch
				{
					targetY = 0f;
				}
			}
			else
			{
				Vector2 defaultThrowLandPos = GetDefaultThrowLandPos(num, 0f);
				num2 = defaultThrowLandPos.x;
				targetY = defaultThrowLandPos.y;
			}
			Bullet val2 = FireMelonCannon2(num2, targetY, thePlantRow, damage);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				Patches.TrackChargeLobBullet(val2);
			}
		}
		catch
		{
		}
	}

	private Zombie FindThrowTargetZombie()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return null;
		}
		float num = 0f;
		try
		{
			num = ((((Entity)_plant).axis != null) ? ((Entity)_plant).axis.position.x : ((Component)(object)_plant).transform.position.x);
		}
		catch
		{
			return null;
		}
		Zombie result = null;
		float num2 = float.MaxValue;
		try
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((UnityEngine.Object)(object)allZombie == null || allZombie.isMindControlled || allZombie.theHealth <= 0 || allZombie.theZombieRow != ((Plant)_plant).thePlantRow)
				{
					continue;
				}
				try
				{
					if (!Lawnf.InLandStatus(allZombie.theStatus))
					{
						continue;
					}
				}
				catch
				{
				}
				float x;
				try
				{
					x = ((Component)(object)allZombie).transform.position.x;
				}
				catch
				{
					continue;
				}
				if (!(x < num - 0.2f))
				{
					float num3 = x - num;
					if (num3 < num2)
					{
						num2 = num3;
						result = allZombie;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private Vector2 GetDefaultThrowLandPos(float startX, float startY)
	{
		try
		{
			Board val = (((UnityEngine.Object)(object)_plant != null) ? (((Entity)_plant).board ?? Board.Instance) : Board.Instance);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)Mouse.Instance != null && (UnityEngine.Object)(object)_plant != null)
			{
				int num = System.Math.Min(val.columnNum - 1, ((Plant)_plant).thePlantColumn + 4);
				if (num < 0)
				{
					num = 0;
				}
				float boxXFromColumn = Lawnf.GetBoxXFromColumn(num);
				float landY = Mouse.Instance.GetLandY(boxXFromColumn, ((Plant)_plant).thePlantRow);
				return new Vector2(boxXFromColumn, landY);
			}
		}
		catch
		{
		}
		return new Vector2(startX + 6f, startY);
	}

	private Bullet FireMelonCannon2(float targetX, float targetY, int row, int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return null;
			}
			InitializeShoot();
			Transform transform = ((Plant)_plant).shoot;
			if (transform == null)
			{
				return null;
			}
			Vector3 position = transform.position;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, row, (BulletType)187, (BulletMoveWay)9, false);
			if ((UnityEngine.Object)(object)val == null)
			{
				return null;
			}
			val.cannonPos = new Vector2(targetX, targetY);
			val.theStatus = (BulletStatus)1;
			val.fromType = (PlantType)5192;
			val.Damage = damage;
			try
			{
				if (val.rb != null)
				{
					Board val2 = ((Entity)_plant).board ?? Board.Instance;
					float y = 1.5f;
					try
					{
						if ((UnityEngine.Object)(object)val2 != null)
						{
							y = (float)val2.rowNum * 1.5f;
						}
					}
					catch
					{
					}
					val.rb.velocity = new Vector2(0f, y);
				}
			}
			catch
			{
			}
			try
			{
				GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
			}
			catch
			{
			}
			return val;
		}
		catch
		{
			return null;
		}
	}

	private void FreezeAllZombies(float seconds)
	{
		Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
		if (allZombies == null)
		{
			return;
		}
		int num = System.Math.Max(1, (int)((float)((Plant)_plant).thePlantMaxHealth * 0.2f));
		foreach (Zombie item in allZombies)
		{
			if ((UnityEngine.Object)(object)item == null || item.isMindControlled)
			{
				continue;
			}
			bool flag = IsFrozen(item);
			try
			{
				item.SetFreeze(seconds, 0);
			}
			catch
			{
			}
			if (!IsFrozen(item) && !flag)
			{
				try
				{
					((Entity)item).TakeDamage(num, (IDamageMaker)null, (DamageType)3, (PlantType)5192, false);
				}
				catch
				{
				}
			}
		}
	}

	private static bool IsFrozen(Zombie zombie)
	{
		try
		{
			if (zombie.GetAttrTimers().freezeTimer > 0f)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return zombie.freezeLevel > 0;
		}
		catch
		{
			return false;
		}
	}

	private void TickSynergy()
	{
		bool flag = Core.BoardHasSynergyPair();
		ApplyWinterMelonAttackSpeed(flag);
		if (!flag)
		{
			_synergyTimer = 0f;
			return;
		}
		_synergyTimer += Time.deltaTime;
		if (!(_synergyTimer < 1f))
		{
			_synergyTimer = 0f;
			ApplySynergyPulse();
		}
	}

	private void ApplySynergyPulse()
	{
		Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
		if (allZombies == null)
		{
			return;
		}
		foreach (Zombie item in allZombies)
		{
			if ((UnityEngine.Object)(object)item == null || item.isMindControlled)
			{
				continue;
			}
			try
			{
				item.AddfreezeLevel(20, 0);
			}
			catch
			{
			}
			bool flag = IsFreezeImmune(item);
			try
			{
				if (flag)
				{
					int zombieMaxHealth = GetZombieMaxHealth(item);
					int num = System.Math.Max(1, (int)((float)zombieMaxHealth * 0.1f));
					((Entity)item).TakeDamage(num, (IDamageMaker)null, (DamageType)6, (PlantType)5192, false);
				}
				else
				{
					((Entity)item).TakeDamage(500, (IDamageMaker)null, (DamageType)3, (PlantType)5192, false);
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsFreezeImmune(Zombie zombie)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			float num = 0f;
			try
			{
				num = zombie.GetAttrTimers().freezeTimer;
			}
			catch
			{
			}
			zombie.SetFreeze(0.05f, 0);
			float num2 = 0f;
			try
			{
				num2 = zombie.GetAttrTimers().freezeTimer;
			}
			catch
			{
			}
			if (num2 <= num)
			{
				return true;
			}
			try
			{
				zombie.GetAttrTimers().freezeTimer = num;
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			try
			{
				return TypeMgr.IsBossZombie(zombie.theZombieType);
			}
			catch
			{
				return false;
			}
		}
	}

	private static int GetZombieMaxHealth(Zombie zombie)
	{
		int num = (int)System.Math.Max(1L, zombie.theMaxHealth);
		try
		{
			num += System.Math.Max(0, zombie.theFirstArmorMaxHealth);
			num += System.Math.Max(0, zombie.theSecondArmorMaxHealth);
		}
		catch
		{
		}
		return System.Math.Max(1, num);
	}

	private void ApplyWinterMelonAttackSpeed(bool enable)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if ((UnityEngine.Object)(object)item == null || (int)item.thePlantType != 957)
			{
				continue;
			}
			System.IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
			float value;
			if (enable)
			{
				if (!_buffedMelonIntervals.ContainsKey(pointer))
				{
					_buffedMelonIntervals[pointer] = item.thePlantAttackInterval;
					item.thePlantAttackInterval = System.Math.Max(0.05f, item.thePlantAttackInterval * 0.5f);
					try
					{
						item.attackSpeedAdder = System.Math.Max(item.attackSpeedAdder, 1f);
					}
					catch
					{
					}
				}
			}
			else if (_buffedMelonIntervals.TryGetValue(pointer, out value))
			{
				item.thePlantAttackInterval = value;
				_buffedMelonIntervals.Remove(pointer);
			}
		}
		if (!enable)
		{
			_buffedMelonIntervals.Clear();
		}
	}

	public void AnimShoot()
	{
		if (_meteorActive)
		{
			FireMeteorBullet();
		}
		else
		{
			FireFlatMelonCannon2(1800);
		}
	}

	public void AnimShooting()
	{
		AnimShoot();
	}

	public void shoot()
	{
		AnimShoot();
	}

	public void shoot2()
	{
		AnimShoot();
	}

	public void shoot3()
	{
		AnimShoot();
	}

	public void shoot4()
	{
		AnimShoot();
	}

	private void RefreshText()
	{
		if ((UnityEngine.Object)(object)_plant == null || _lastDisplayedEnergy == _energyCount)
		{
			return;
		}
		_lastDisplayedEnergy = _energyCount;
		try
		{
			((Plant)_plant).attributeCount = _energyCount;
		}
		catch
		{
		}
		try
		{
			((Plant)_plant).UpdateText();
		}
		catch
		{
		}
	}

	private void InitializeShoot()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (!(((Plant)_plant).shoot != null))
			{
				((Plant)_plant).shoot = ((Component)(object)_plant).transform.Find("Shoot");
				if (((Plant)_plant).shoot == null)
				{
					((Plant)_plant).shoot = FindTransformRecursive(((Component)(object)_plant).transform, "Shoot") ?? FindTransformRecursive(((Component)(object)_plant).transform, "shoot");
				}
				if (((Plant)_plant).shoot == null)
				{
					GameObject gameObject = new GameObject("Shoot");
					gameObject.transform.SetParent(((Component)(object)_plant).transform);
					gameObject.transform.localPosition = new Vector3(0.4f, 0.9f, 0f);
					((Plant)_plant).shoot = gameObject.transform;
				}
			}
		}
		catch
		{
		}
	}

	private static Transform FindTransformRecursive(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child != null && child.name == name)
			{
				return child;
			}
		}
		for (int j = 0; j < parent.childCount; j++)
		{
			Transform transform = FindTransformRecursive(parent.GetChild(j), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	[HideFromIl2Cpp]
	private void OnDestroy()
	{
		ApplyWinterMelonAttackSpeed(enable: false);
	}
}
