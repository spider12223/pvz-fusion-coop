using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

public class SuperMachineTallNutComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private WallNut _selfPlant;

	private int _lastSpriteHealth = -1;

	private SpriteRenderer _cachedRenderer;

	private GameObject _component2;

	private GameObject _component3;

	private bool _lastComp2State;

	private bool _lastComp3State;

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
				((Plant)_selfPlant).isShort = false;
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
				InitializeComponents();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperMachineTallNut] 初始化失败: " + ex.Message);
		}
	}

	private void InitializeComponents()
	{
		try
		{
			if (!(base.transform == null))
			{
				Transform transform = base.transform.Find("2");
				if (transform != null)
				{
					_component2 = transform.gameObject;
					_component2.SetActive(value: false);
					_lastComp2State = false;
				}
				Transform transform2 = base.transform.Find("3");
				if (transform2 != null)
				{
					_component3 = transform2.gameObject;
					_component3.SetActive(value: false);
					_lastComp3State = false;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] 初始化组件引用失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
				((Plant)_selfPlant).thePlantHealth = 1280000;
				((Plant)_selfPlant).UpdateText();
				UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
				UpdateComponentStates(((Plant)_selfPlant).thePlantHealth);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SuperMachineTallNut] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && !((Plant)_selfPlant).isCrashed)
		{
			UpdateSpriteBasedOnHealth(((Plant)_selfPlant).thePlantHealth);
			UpdateComponentStates(((Plant)_selfPlant).thePlantHealth);
			IronVanishWatcher.Tick();
		}
	}

	private void UpdateComponentStates(int currentHealth)
	{
		try
		{
			bool flag = currentHealth >= 440000 && currentHealth < 880000;
			bool flag2 = currentHealth < 440000;
			if (_component2 != null && _lastComp2State != flag)
			{
				_component2.SetActive(flag);
				_lastComp2State = flag;
			}
			if (_component3 != null && _lastComp3State != flag2)
			{
				_component3.SetActive(flag2);
				_lastComp3State = flag2;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] 更新组件状态失败: " + ex.Message);
		}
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
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] 更新贴图失败: " + ex.Message);
		}
	}

	private void OnDestroy()
	{
		_component2 = null;
		_component3 = null;
	}

	private static void EnsureSpritesLoaded()
	{
		if (!(_spriteIntact != null) || !(_spriteCrackedA != null) || !(_spriteCrackedB != null))
		{
			if (_spriteIntact == null)
			{
				_spriteIntact = Resources.Load<Sprite>("TallNut_body") ?? Resources.Load<Sprite>("Tallnut_body");
			}
			if (_spriteCrackedA == null)
			{
				_spriteCrackedA = Resources.Load<Sprite>("Plants/TallNut/crackedA") ?? Resources.Load<Sprite>("Tallnut_cracked1");
			}
			if (_spriteCrackedB == null)
			{
				_spriteCrackedB = Resources.Load<Sprite>("Plants/TallNut/crackedB") ?? Resources.Load<Sprite>("Tallnut_cracked2");
			}
		}
	}
}
