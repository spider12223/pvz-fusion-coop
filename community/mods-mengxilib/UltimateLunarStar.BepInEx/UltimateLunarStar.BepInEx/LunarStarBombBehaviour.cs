using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class LunarStarBombBehaviour : MonoBehaviour
{
	private Vector2 _startPos;

	private Vector2 _targetPos;

	private float _maxTime = 1.6f;

	private float _timer;

	private bool _crashed;

	private int _lightLevel;

	private UltimateLunarStarComponent _owner;

	public LunarStarBombBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<LunarStarBombBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LunarStarBombBehaviour(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Init(UltimateLunarStarComponent owner, int lightLevel, Vector2 targetPos)
	{
		_owner = owner;
		_lightLevel = lightLevel;
		_targetPos = targetPos;
		_startPos = new Vector2(-5f, 15f);
		_maxTime = 1.6f;
		_timer = 0f;
		_crashed = false;
		transform.position = new Vector3(_startPos.x, _startPos.y, 0f);
	}

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0 && !_crashed)
		{
			_timer += Time.deltaTime;
			float t = Mathf.Clamp01(_timer / _maxTime);
			Vector3 position = Vector3.Lerp(new Vector3(_startPos.x, _startPos.y, 0f), new Vector3(_targetPos.x, _targetPos.y, 0f), t);
			transform.position = position;
			transform.Rotate(0f, 0f, -180f * Time.deltaTime);
			if (Vector2.Distance(new Vector2(transform.position.x, transform.position.y), _targetPos) < 0.1f)
			{
				_crashed = true;
				Crash();
			}
		}
	}

	private void Crash()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			Vector2 targetPos = _targetPos;
			int rowFromY = Mouse.Instance.GetRowFromY(targetPos.x, targetPos.y);
			int plantCount = Lawnf.GetPlantCount((PlantType)5083, Board.Instance);
			int num = 2700 * plantCount;
			if (_lightLevel >= 3)
			{
				num *= 2;
			}
			DamageAllZombiesOnScreen(num);
			GameAPP.PlaySound(41, 0.5f, 1f);
			CreateSplitBullets(targetPos, rowFromY);
			HealAllPlants();
			if (_lightLevel >= 4)
			{
				CreateSmallMeteors();
			}
			CreateIceDoomEffect(targetPos);
			UnityEngine.Object.Destroy(gameObject);
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 月神流星落地失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void DamageAllZombiesOnScreen(int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return;
			}
			int count = zombieArray.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = zombieArray[i];
				if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
				{
					val.BodyTakeDamage(damage);
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 全图伤害失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CreateSplitBullets(Vector2 centerPos, int centerRow)
	{
		try
		{
			int num = _lightLevel;
			int num2 = 0;
			if (_owner != null && _owner.gameObject != null)
			{
				try
				{
					UltimateStar component = _owner.gameObject.GetComponent<UltimateStar>();
					if ((UnityEngine.Object)(object)component != null)
					{
						num = ((Plant)component).currentLightLevel;
						num2 = ((Plant)component).magnetCount;
					}
				}
				catch
				{
				}
			}
			int plantCount = Lawnf.GetPlantCount((PlantType)5083, Board.Instance);
			int num3 = 300 * plantCount;
			if (num >= 3)
			{
				num3 *= 2;
			}
			int num4 = num * 50 * plantCount;
			float num5 = 1f + (float)num2 * 0.08f;
			int damage = Mathf.RoundToInt((float)(num3 + num4) * num5);
			for (int i = 0; i < 60; i++)
			{
				float num6 = 6f * (float)i;
				float f = num6 * ((float)Math.PI / 180f);
				float num7 = 2.5f;
				Vector3 vector = new Vector3(centerPos.x + Mathf.Cos(f) * num7, centerPos.y + Mathf.Sin(f) * num7, 0f);
				Bullet val = CreateBullet.Instance.SetBullet(vector.x, vector.y, centerRow, (BulletType)507, (BulletMoveWay)3, false);
				if (!((UnityEngine.Object)(object)val != null))
				{
					continue;
				}
				((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, num6);
				val.Damage = damage;
				val.fromType = (PlantType)5083;
				try
				{
					Patches.SafeInitBullet(val);
				}
				catch (Exception ex)
				{
					Core instance = Core.Instance;
					if (instance != null)
					{
						ManualLogSource log = instance.Log;
						bool isEnabled = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 初始化分裂子弹失败: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 创建分裂子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void HealAllPlants()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			int lightLevel = _lightLevel;
			float num = ((lightLevel >= 2) ? 2f : 1f);
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			int count = allPlants.Count;
			for (int i = 0; i < count; i++)
			{
				Plant val = allPlants[i];
				if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy || val.isCrashed || val.dying)
				{
					continue;
				}
				int a = Mathf.RoundToInt((float)val.thePlantMaxHealth * 0.1f * num);
				a = Mathf.Min(a, 10000);
				if (a <= 0)
				{
					continue;
				}
				int thePlantHealth = val.thePlantHealth;
				int thePlantMaxHealth = val.thePlantMaxHealth;
				if (thePlantHealth > thePlantMaxHealth)
				{
					int num2 = ((lightLevel < 2) ? a : Mathf.RoundToInt((float)a * 0.5f));
					if (num2 > 0)
					{
						num2 = Mathf.Min(num2, 10000);
						val.theShieldHealth += num2;
					}
				}
				else
				{
					int num3 = 0;
					if (thePlantHealth + a > thePlantMaxHealth)
					{
						num3 = thePlantHealth + a - thePlantMaxHealth;
						val.thePlantHealth = thePlantMaxHealth;
					}
					else
					{
						val.thePlantHealth += a;
					}
					int num4 = ((lightLevel < 2) ? num3 : Mathf.RoundToInt((float)a * 0.5f));
					if (num4 > 0)
					{
						num4 = Mathf.Min(num4, 10000);
						val.theShieldHealth += num4;
					}
				}
				try
				{
					val.UpdateText();
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 治疗植物失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CreateSmallMeteors()
	{
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance == null))
			{
				int plantCount = Lawnf.GetPlantCount((PlantType)5083, Board.Instance);
				int damage = 1000 * plantCount;
				GameObject gameObject = new GameObject("SmallMeteorCoroutineRunner");
				gameObject.transform.SetParent(((Component)(object)Board.Instance).transform);
				gameObject.AddComponent<SmallMeteorCoroutineRunner>().StartCoroutine(CreateSmallMeteorsCoroutine(damage, gameObject));
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 创建小流星失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator CreateSmallMeteorsCoroutine(int damage, GameObject runner)
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			if (runner != null)
			{
				UnityEngine.Object.Destroy(runner);
			}
			yield break;
		}
		for (int i = 0; i < 30; i++)
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				break;
			}
			int num = UnityEngine.Random.Range(0, Board.Instance.columnNum);
			int num2 = UnityEngine.Random.Range(0, Board.Instance.rowNum);
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(num);
			float boxYFromRow = Mouse.Instance.GetBoxYFromRow(num2);
			CreateSmallMeteor(new Vector2(boxXFromColumn, boxYFromRow), damage);
			yield return new WaitForSeconds(0.05f);
		}
		if (runner != null)
		{
			UnityEngine.Object.Destroy(runner);
		}
	}

	private void CreateSmallMeteor(Vector2 targetPos, int damage)
	{
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance == null) && Core.LunarStarBombPrefab != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.LunarStarBombPrefab, new Vector3(targetPos.x - 3f, targetPos.y + 8f, 0f), Quaternion.identity, ((Component)(object)Board.Instance).transform);
				gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
				SmallMeteorBehaviour smallMeteorBehaviour = gameObject.GetComponent<SmallMeteorBehaviour>();
				if (smallMeteorBehaviour == null)
				{
					smallMeteorBehaviour = gameObject.AddComponent<SmallMeteorBehaviour>();
				}
				smallMeteorBehaviour.Init(targetPos, damage);
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 创建小流星失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CreateIceDoomEffect(Vector2 position)
	{
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance == null) && !(Core.IceDoomPrefab == null))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.IceDoomPrefab, new Vector3(position.x, position.y, 0f), Quaternion.identity, ((Component)(object)Board.Instance).transform);
				Animator component = gameObject.GetComponent<Animator>();
				if (component != null)
				{
					component.SetBool("shoot", value: true);
					component.Play("doom");
				}
				ParticleSystem component2 = gameObject.GetComponent<ParticleSystem>();
				if (component2 != null && !component2.isPlaying)
				{
					component2.Play();
				}
				UnityEngine.Object.Destroy(gameObject, 6f);
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 创建IceDoom特效失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
