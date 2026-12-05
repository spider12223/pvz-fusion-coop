using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine;

namespace SuperIceDoomMachineNut.BepInEx;

public class SuperIceDoomMachineNutComponent(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	private WallNut _selfPlant;

	private float _lastFreezeTime;

	private const float FREEZE_COOLDOWN = 3f;

	private const int FREEZE_TOUGHNESS_MULTIPLIER = 3;

	private float _lastDoomTime;

	private const float DOOM_COOLDOWN = 30f;

	private const int DOOM_TOUGHNESS_MULTIPLIER = 10;

	private int _lastHealth;

	private int _totalHealthLost;

	private int _lastSpriteHealth = -1;

	private SpriteRenderer _cachedRenderer;

	private static readonly Collider2D[] BulletOverlapBuffer = new Collider2D[64];

	private static readonly Collider2D[] ZombieOverlapBuffer = new Collider2D[32];

	private static Sprite _spriteIntact;

	private static Sprite _spriteCrackedA;

	private static Sprite _spriteCrackedB;

	private void Awake()
	{
		try
		{
			_selfPlant = GetComponent<WallNut>();
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).alwaysLightUp = true;
				((Plant)_selfPlant).isShort = true;
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
				_lastHealth = ((Plant)_selfPlant).thePlantHealth;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[SuperIceDoomMachineNut] 初始化失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
				((Plant)_selfPlant).thePlantHealth = 640000;
				_lastHealth = ((Plant)_selfPlant).thePlantHealth;
				((Plant)_selfPlant).UpdateText();
				UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[SuperIceDoomMachineNut] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)_selfPlant).isCrashed || ((Plant)_selfPlant).isCrashed)
		{
			return;
		}
		int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
		if (thePlantHealth < _lastHealth)
		{
			int num = _lastHealth - thePlantHealth;
			_totalHealthLost += num;
			float time = Time.time;
			int num2 = 24000;
			if (_totalHealthLost >= num2 && time - _lastFreezeTime >= 3f)
			{
				TryCreateFreeze();
				_lastFreezeTime = time;
			}
			int num3 = 80000;
			if (_totalHealthLost >= num3)
			{
				if (time - _lastDoomTime >= 30f)
				{
					TryCreateDoom();
					_lastDoomTime = time;
					_totalHealthLost = 0;
				}
				else if (time - _lastFreezeTime >= 3f)
				{
					TryCreateFreeze();
					_lastFreezeTime = time;
					_totalHealthLost = 0;
				}
			}
			else if (_totalHealthLost >= num2 && time - _lastFreezeTime >= 3f)
			{
				TryCreateFreeze();
				_lastFreezeTime = time;
				_totalHealthLost = 0;
			}
		}
		_lastHealth = thePlantHealth;
		UpdateSpriteBasedOnHealth(thePlantHealth);
		CheckAndReflectBullets();
	}

	public void UpdateSpriteBasedOnHealth(int currentHealth)
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || ((Plant)_selfPlant).isCrashed)
			{
				return;
			}
			if (_lastSpriteHealth >= 0)
			{
				bool flag = false;
				if ((_lastSpriteHealth < 2000 && currentHealth >= 2000) || (_lastSpriteHealth >= 2000 && currentHealth < 2000) || (_lastSpriteHealth < 4000 && currentHealth >= 4000) || (_lastSpriteHealth >= 4000 && currentHealth < 4000))
				{
					flag = true;
				}
				if (!flag)
				{
					return;
				}
			}
			_lastSpriteHealth = currentHealth;
			EnsureSpritesLoaded();
			Sprite sprite;
			if (currentHealth < 2000)
			{
				sprite = _spriteCrackedB;
			}
			else
			{
				sprite = ((currentHealth >= 4000) ? _spriteIntact : _spriteCrackedA);
			}
			if (!(sprite != null))
			{
				return;
			}
			if (_cachedRenderer == null)
			{
				_cachedRenderer = ((Component)(object)_selfPlant).GetComponent<SpriteRenderer>();
				if (_cachedRenderer == null)
				{
					_cachedRenderer = ((Component)(object)_selfPlant).GetComponentInChildren<SpriteRenderer>();
				}
			}
			if (_cachedRenderer != null)
			{
				_cachedRenderer.sprite = sprite;
				return;
			}
			try
			{
				MethodInfo method = ((object)_selfPlant).GetType().GetMethod("ReplaceSprite");
				if (method != null)
				{
					method.Invoke(_selfPlant, null);
				}
			}
			catch
			{
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 更新贴图失败: " + ex.Message);
		}
	}

	private void CheckAndReflectBullets()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)_selfPlant).isCrashed)
			{
				return;
			}
			Vector2 vector = new Vector3(((Plant)_selfPlant).startPos.x, ((Plant)_selfPlant).startPos.y);
			int num = Physics2D.OverlapAreaNonAlloc(vector - new Vector2(0.5f, 0f), vector + new Vector2(0.5f, 1.5f), BulletOverlapBuffer);
			int thePlantRow = ((Plant)_selfPlant).thePlantRow;
			for (int i = 0; i < num; i++)
			{
				Collider2D collider2D = BulletOverlapBuffer[i];
				if (collider2D == null)
				{
					continue;
				}
				Bullet component = collider2D.GetComponent<Bullet>();
				if ((UnityEngine.Object)(object)component == null || ((Il2CppObjectBase)(object)component).Pointer == System.IntPtr.Zero)
				{
					continue;
				}
				bool flag = false;
				try
				{
					if ((int)component.theBulletType == 101)
					{
						flag = true;
					}
					else if (((Component)(object)component).gameObject != null)
					{
						string text = ((Component)(object)component).gameObject.name;
						if (text.Contains("Bullet_snowBall") || text.Contains("snowBall"))
						{
							flag = true;
						}
					}
				}
				catch
				{
				}
				if (flag && component.theBulletRow == thePlantRow && !(((Component)(object)component).gameObject == null))
				{
					ReflectBullet(component);
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 检测子弹碰撞失败: " + ex.Message);
		}
	}

	private void ReflectBullet(Bullet originalBullet)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)originalBullet == null || ((Il2CppObjectBase)(object)originalBullet).Pointer == System.IntPtr.Zero || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)_selfPlant == null || ((Plant)_selfPlant).isCrashed)
			{
				return;
			}
			bool flag = false;
			try
			{
				if ((int)originalBullet.theBulletType == 101)
				{
					flag = true;
				}
				else if (((Component)(object)originalBullet).gameObject != null)
				{
					string text = ((Component)(object)originalBullet).gameObject.name;
					if (text.Contains("Bullet_snowBall") || text.Contains("snowBall"))
					{
						flag = true;
					}
				}
			}
			catch
			{
			}
			if (flag)
			{
				return;
			}
			CreateBullet component = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			Transform transform = ((Component)(object)originalBullet).transform;
			if (transform == null)
			{
				return;
			}
			Vector3 position = transform.position;
			int theBulletRow = originalBullet.theBulletRow;
			Bullet val = component.SetBullet(position.x, position.y, theBulletRow, (BulletType)24, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = 20;
				try
				{
					val.velocity = new Vector2(0f - originalBullet.velocity.x, val.velocity.y);
					val.velocity = new Vector2(val.velocity.x, 0f - originalBullet.velocity.y);
				}
				catch
				{
				}
			}
			int num = 1000;
			if (((Plant)_selfPlant).thePlantHealth > num)
			{
				WallNut selfPlant = _selfPlant;
				((Plant)selfPlant).thePlantHealth = ((Plant)selfPlant).thePlantHealth - num;
				((Plant)_selfPlant).UpdateText();
				UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
				try
				{
					if (((Component)(object)originalBullet).gameObject != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)originalBullet).gameObject);
					}
					return;
				}
				catch
				{
					return;
				}
			}
			if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject != null)
			{
				UnityEngine.Object.Destroy(((Component)(object)val).gameObject);
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 反弹子弹失败: " + ex.Message);
		}
	}

	private void TryCreateFreeze()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Vector2 vector = new Vector3(((Component)(object)_selfPlant).transform.position.x, ((Component)(object)_selfPlant).transform.position.y);
			try
			{
				Board.Instance.boardAction.CreateFreeze(vector, 4f, true);
			}
			catch
			{
				if (Lawnf.GetAllZombies(false) == null)
				{
					return;
				}
				foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
				{
					if (!((UnityEngine.Object)(object)allZombie == null))
					{
						allZombie.SetFreeze(4f, 0);
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 释放寒冰菇效果失败: " + ex.Message);
		}
	}

	private void TryCreateDoom()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_selfPlant == null) && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				int thePlantColumn = ((Plant)_selfPlant).thePlantColumn;
				int thePlantRow = ((Plant)_selfPlant).thePlantRow;
				Board.Instance.boardAction.SetDoom(thePlantColumn, thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 释放寒冰毁灭菇效果失败: " + ex.Message);
		}
	}

	public void ApplyFreezeToZombies()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Vector2 vector = new Vector3(((Plant)_selfPlant).startPos.x, ((Plant)_selfPlant).startPos.y);
			int num = Physics2D.OverlapAreaNonAlloc(vector - new Vector2(1.5f, 1.5f), vector + new Vector2(1.5f, 1.5f), ZombieOverlapBuffer);
			for (int i = 0; i < num; i++)
			{
				Collider2D collider2D = ZombieOverlapBuffer[i];
				if (collider2D != null && collider2D.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
				{
					component.SetCold(3f, 0, false);
					component.AddfreezeLevel(2, 0);
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] 为僵尸添加冰冻效果失败: " + ex.Message);
		}
	}

	private void OnDestroy()
	{
	}

	private static void EnsureSpritesLoaded()
	{
		if (!(_spriteIntact != null) || !(_spriteCrackedA != null) || !(_spriteCrackedB != null))
		{
			if (_spriteIntact == null)
			{
				_spriteIntact = Resources.Load<Sprite>("Wallnut_body");
			}
			if (_spriteCrackedA == null)
			{
				_spriteCrackedA = Resources.Load<Sprite>("Plants/WallNut/crackedA");
			}
			if (_spriteCrackedB == null)
			{
				_spriteCrackedB = Resources.Load<Sprite>("Plants/WallNut/crackedB");
			}
		}
	}
}
