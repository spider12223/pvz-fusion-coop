using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SuperIceMachineNut.BepInEx;

public class SuperIceMachineNutComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private WallNut _selfPlant;

	private float _lastFreezeTime;

	private const float FREEZE_COOLDOWN = 5f;

	private const int TOUGHNESS_MULTIPLIER = 5;

	private int _lastHealth;

	private int _totalHealthLost;

	private int _lastSpriteHealth = -1;

	private SpriteRenderer _cachedRenderer;

	private static readonly Collider2D[] BulletOverlapBuffer = new Collider2D[64];

	private static readonly Collider2D[] ZombieOverlapBuffer = new Collider2D[32];

	private HashSet<IntPtr> _processedBullets = new HashSet<IntPtr>();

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
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperIceMachineNut] 初始化失败: " + ex.Message);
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
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperIceMachineNut] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)_selfPlant).isCrashed)
		{
			return;
		}
		int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
		if (thePlantHealth < _lastHealth)
		{
			int num = _lastHealth - thePlantHealth;
			_totalHealthLost += num;
			int num2 = 40000;
			if (_totalHealthLost >= num2)
			{
				float time = Time.time;
				if (time - _lastFreezeTime >= 5f)
				{
					TryCreateFreeze();
					_lastFreezeTime = time;
					_totalHealthLost = 0;
				}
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
			}
			if (_cachedRenderer == null)
			{
				_cachedRenderer = ((Component)(object)_selfPlant).GetComponentInChildren<SpriteRenderer>();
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
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceMachineNut] 更新贴图失败: " + ex.Message);
		}
	}

	private void CheckAndReflectBullets()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)_selfPlant).isCrashed)
			{
				return;
			}
			Il2CppArrayBase<Bullet> il2CppArrayBase = UnityEngine.Object.FindObjectsOfType<Bullet>();
			if (il2CppArrayBase == null || il2CppArrayBase.Length == 0)
			{
				return;
			}
			Vector2 vector = new Vector3(((Plant)_selfPlant).startPos.x, ((Plant)_selfPlant).startPos.y);
			int thePlantRow = ((Plant)_selfPlant).thePlantRow;
			foreach (Bullet item in il2CppArrayBase)
			{
				if ((UnityEngine.Object)(object)item == null || ((Il2CppObjectBase)(object)item).Pointer == IntPtr.Zero || ((Component)(object)item).gameObject == null || !((Component)(object)item).gameObject.activeInHierarchy || item.theBulletRow != thePlantRow)
				{
					continue;
				}
				bool flag = false;
				try
				{
					if ((int)item.theBulletType == 101)
					{
						flag = true;
					}
					else if (((Component)(object)item).gameObject != null)
					{
						string text = ((Component)(object)item).gameObject.name;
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
					Vector2 vector2 = new Vector2(((Component)(object)item).transform.position.x, ((Component)(object)item).transform.position.y);
					float num = vector2.x - vector.x;
					float num2 = Mathf.Abs(vector2.y - vector.y);
					if (num >= -0.5f && num <= 1.5f && num2 <= 0.8f && !_processedBullets.Contains(((Il2CppObjectBase)(object)item).Pointer))
					{
						ReflectBullet(item);
						_processedBullets.Add(((Il2CppObjectBase)(object)item).Pointer);
					}
				}
			}
			if (_processedBullets.Count > 100)
			{
				_processedBullets.Clear();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceMachineNut] 检测子弹碰撞失败: " + ex.Message);
		}
	}

	public void ReflectBullet(Bullet originalBullet)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)originalBullet == null || ((Il2CppObjectBase)(object)originalBullet).Pointer == IntPtr.Zero || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)_selfPlant == null || ((Plant)_selfPlant).isCrashed)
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
			BulletType val = ((!flag) ? ((BulletType)15) : ((BulletType)101));
			Bullet val2 = component.SetBullet(position.x, position.y, theBulletRow, val, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val2.Damage = 20;
				try
				{
					val2.velocity = new Vector2(0f - originalBullet.velocity.x, val2.velocity.y);
					val2.velocity = new Vector2(val2.velocity.x, 0f - originalBullet.velocity.y);
				}
				catch
				{
				}
			}
			if (flag)
			{
				((Plant)_selfPlant).Recover(4000f, (DamageType)0, true, false);
				((Plant)_selfPlant).UpdateText();
				UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
			}
			else
			{
				int num = 1000;
				if (((Plant)_selfPlant).thePlantHealth <= num)
				{
					if ((UnityEngine.Object)(object)val2 != null && ((Component)(object)val2).gameObject != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)val2).gameObject);
					}
					return;
				}
				WallNut selfPlant = _selfPlant;
				((Plant)selfPlant).thePlantHealth = ((Plant)selfPlant).thePlantHealth - num;
				((Plant)_selfPlant).UpdateText();
				UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
			}
			try
			{
				if (((Component)(object)originalBullet).gameObject != null)
				{
					UnityEngine.Object.Destroy(((Component)(object)originalBullet).gameObject);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceMachineNut] 反弹子弹失败: " + ex.Message);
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
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceMachineNut] 释放寒冰菇效果失败: " + ex.Message);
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
					component.AddfreezeLevel(1, 0);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceMachineNut] 为僵尸添加冰冻效果失败: " + ex.Message);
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
