using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateSunChomper.BepInEx;

public class UltimateSunChomperComponent : MonoBehaviour
{
	private Plant _plant;

	public int SacredDevour;

	public bool isInvincible;

	private float _guardUntil;

	public float LastSacredGuardTime = -999f;

	public float AccumulatedDamage;

	public float LastSwallowTime = -999f;

	public bool HasTraitFinalWill;

	public bool HasTraitBigStomach;

	public static int AliveCount;

	private static readonly System.Collections.Generic.List<UltimateSunChomperComponent> LivePlants = new System.Collections.Generic.List<UltimateSunChomperComponent>();

	private bool _counted;

	private float _lastBiteTime;

	private float _lastSunDrop;

	private float _digestUntil;

	public static bool IsSpittingNativeCherry;

	public TextMeshPro extraText;

	public TextMeshPro extraTextShadow;

	private int _lastShownDevour = -1;

	private string _lastTextContent;

	private bool _textVisible = true;

	private float _lastPurge;

	private float _lastScatterStart = -99f;

	public float SacredDevourReduction => (float)SacredDevour * 0.015f;

	public float DamageReduction => Mathf.Clamp01(SacredDevourReduction + (HasTraitFinalWill ? 0.15f : 0f));

	public float TotalHealMultiplier
	{
		get
		{
			float num = 4f;
			num *= 1f + (float)SacredDevour * 0.1f;
			if (HasTraitBigStomach)
			{
				num *= 3f;
			}
			return num;
		}
	}

	public float AttackMultiplier => 1f + (float)SacredDevour * 0.1f;

	public Transform ShootPoint { get; private set; }

	public Plant plant
	{
		get
		{
			if (!((UnityEngine.Object)(object)_plant != null))
			{
				return _plant = GetComponent<Plant>();
			}
			return _plant;
		}
	}

	public UltimateSunChomperComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateSunChomperComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateSunChomperComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			Transform transform = base.transform.Find("Chomper_inside/Shoot");
			if (transform != null)
			{
				ShootPoint = transform;
			}
			EnsureShootAndAxis();
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] Awake: " + ex.Message);
		}
	}

	public void EnsureShootAndAxis()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).transform == null)
			{
				return;
			}
			if (ShootPoint != null)
			{
				try
				{
					if (val.shoot == null)
					{
						val.shoot = ShootPoint;
					}
				}
				catch
				{
				}
			}
			try
			{
				if (val.shoot == null)
				{
					Transform transform = ((Component)(object)val).transform.Find("Shoot") ?? ((Component)(object)val).transform.Find("shoot") ?? base.transform.Find("Chomper_inside/Shoot");
					if (transform != null)
					{
						val.shoot = transform;
					}
				}
			}
			catch
			{
			}
			try
			{
				if (((Entity)val).axis == null)
				{
					((Entity)val).axis = ((val.shoot != null) ? val.shoot : ((Component)(object)val).transform);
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

	private void Start()
	{
		try
		{
			int num = Core.ConsumePendingSaintStacks();
			if (num > 0)
			{
				SacredDevour = num;
				Core.LogV("[圣樱战神] 初始圣噬（融合材料）= " + SacredDevour + " 层");
			}
			else if (SacredDevour <= 0)
			{
				SacredDevour = 15;
			}
			RefreshTraits();
			EnsureShootAndAxis();
			Core.SetUncrashable(plant);
			try
			{
				InitText();
			}
			catch
			{
			}
			try
			{
				SaintEntranceEffect.Play(this);
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] 出场特效失败: " + ex.Message);
			}
			AliveCount++;
			_counted = true;
			try
			{
				LivePlants.Add(this);
			}
			catch
			{
			}
		}
		catch (Exception ex2)
		{
			Core.Log?.LogWarning("[圣樱战神] Start: " + ex2.Message);
		}
	}

	public void InitText()
	{
		try
		{
			if (!((UnityEngine.Object)(object)extraText != null) || !((UnityEngine.Object)(object)extraTextShadow != null))
			{
				Transform transform = base.transform.Find("TextHead");
				if (transform == null)
				{
					transform = base.transform;
				}
				float num = 1f;
				try
				{
					num = Mathf.Max(0.01f, base.transform.lossyScale.y);
				}
				catch
				{
				}
				float num2 = 1f / num;
				if ((UnityEngine.Object)(object)extraText == null)
				{
					GameObject gameObject = new GameObject("ExtraText");
					extraText = gameObject.AddComponent<TextMeshPro>();
					gameObject.transform.SetParent(transform, worldPositionStays: false);
					gameObject.transform.localScale = new Vector3(num2, num2, num2);
					gameObject.transform.localPosition = new Vector3(0f, 1.8f * num2, 0f);
					((TMP_Text)extraText).font = GameAPP.font;
					((Graphic)(object)extraText).color = Color.cyan;
					((TMP_Text)extraText).alignment = (TextAlignmentOptions)514;
					((TMP_Text)extraText).fontSize = 3.6f;
					((Component)(object)extraText).GetComponent<RectTransform>().sizeDelta = new Vector2(6f, 1.5f);
					extraText.sortingOrder = 60;
				}
				if ((UnityEngine.Object)(object)extraTextShadow == null)
				{
					GameObject gameObject2 = new GameObject("ExtraTextShadow");
					extraTextShadow = gameObject2.AddComponent<TextMeshPro>();
					gameObject2.transform.SetParent(transform, worldPositionStays: false);
					gameObject2.transform.localScale = new Vector3(num2, num2, num2);
					gameObject2.transform.localPosition = new Vector3(0.02f * num2, 1.8f * num2 - 0.03f * num2, 0f);
					((TMP_Text)extraTextShadow).font = GameAPP.font;
					((Graphic)(object)extraTextShadow).color = Color.black;
					((TMP_Text)extraTextShadow).alignment = (TextAlignmentOptions)514;
					((TMP_Text)extraTextShadow).fontSize = 3.6f;
					((Component)(object)extraTextShadow).GetComponent<RectTransform>().sizeDelta = new Vector2(6f, 1.5f);
					extraTextShadow.sortingOrder = 59;
				}
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] InitText: " + ex.Message);
		}
	}

	private void UpdateDevourText()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			if ((UnityEngine.Object)(object)extraText == null || (UnityEngine.Object)(object)extraTextShadow == null)
			{
				InitText();
				if ((UnityEngine.Object)(object)extraText == null || (UnityEngine.Object)(object)extraTextShadow == null)
				{
					return;
				}
			}
			bool show = ResolveTextVisible();
			string text = BuildDevourText();
			if (text != _lastTextContent)
			{
				try
				{
					((TMP_Text)extraText).text = text;
				}
				catch
				{
				}
				try
				{
					((TMP_Text)extraTextShadow).text = text;
				}
				catch
				{
				}
				_lastTextContent = text;
				_lastShownDevour = SacredDevour;
			}
			ApplyTextVisible(show);
		}
		catch
		{
		}
	}

	private string BuildDevourText()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(48);
			stringBuilder.Append("Devour:").Append(SacredDevour).Append('/')
				.Append(50);
			float time = Time.time;
			if (_digestUntil > time)
			{
				float num = _digestUntil - time;
				stringBuilder.Append('\n').Append("Digest:").Append(num.ToString("0.0"))
					.Append('s');
			}
			else
			{
				float num2 = 15f - (time - LastSwallowTime);
				if (LastSwallowTime < 0f || num2 <= 0f)
				{
					stringBuilder.Append('\n').Append("Swallow: ready");
				}
				else
				{
					stringBuilder.Append('\n').Append("Swallow:").Append(num2.ToString("0.0"))
						.Append('s');
				}
			}
			return stringBuilder.ToString();
		}
		catch
		{
			return "Devour:" + SacredDevour + "/" + 50;
		}
	}

	private bool ResolveTextVisible()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val != null)
			{
				Board board = ((Entity)val).board;
				if ((UnityEngine.Object)(object)board != null)
				{
					return board.showPlantHealth != 0;
				}
			}
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				return Board.Instance.showPlantHealth != 0;
			}
		}
		catch
		{
		}
		return true;
	}

	private void ApplyTextVisible(bool show)
	{
		try
		{
			if (_textVisible == show)
			{
				return;
			}
			_textVisible = show;
			try
			{
				((Component)(object)extraText).gameObject.SetActive(show);
			}
			catch
			{
			}
			try
			{
				((Component)(object)extraTextShadow).gameObject.SetActive(show);
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	public void UpdateText()
	{
		UpdateDevourText();
	}

	public void RefreshTraits()
	{
		bool hasTraitFinalWill = HasTraitFinalWill;
		bool hasTraitBigStomach = HasTraitBigStomach;
		try
		{
			if (Core.TraitFinalWillID > 0)
			{
				HasTraitFinalWill = Lawnf.TravelUltimate((UltiBuff)Core.TraitFinalWillID);
			}
		}
		catch
		{
		}
		try
		{
			if (Core.TraitBigStomachID > 0)
			{
				HasTraitBigStomach = Lawnf.TravelUltimate((UltiBuff)Core.TraitBigStomachID);
			}
		}
		catch
		{
		}
		if (HasTraitFinalWill != hasTraitFinalWill || HasTraitBigStomach != hasTraitBigStomach)
		{
			Core.Log?.LogInfo("[圣樱战神] 词条状态变化：终焉意志=" + HasTraitFinalWill + "，大胃袋=" + HasTraitBigStomach + "（ID " + Core.TraitFinalWillID + " / " + Core.TraitBigStomachID + "）");
		}
	}

	private void OnDestroy()
	{
		if (_counted)
		{
			AliveCount--;
			if (AliveCount < 0)
			{
				AliveCount = 0;
			}
		}
		try
		{
			LivePlants.Remove(this);
		}
		catch
		{
		}
	}

	private void Update()
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			Core.SetUncrashable(plant);
			try
			{
				Patches.FootballBossStopPatch.Tick();
			}
			catch
			{
			}
			if (!HasTraitFinalWill && LivePlants.Count > 1)
			{
				int num = LivePlants.IndexOf(this);
				if (num >= 1)
				{
					Core.LogV("[圣樱战神] 场上超过 " + 1 + " 株（本株序号 " + num + "）→ 自动退场");
					try
					{
						plant.Die((Plant.DieReason)2);
						return;
					}
					catch
					{
						return;
					}
				}
			}
			HandleCrushRecovery();
			ApplyOverhealDecay();
			if (Time.time - _lastPurge >= 0.2f)
			{
				_lastPurge = Time.time;
				PurgeDebuffs();
			}
			UpdateDevourText();
			if (!(_digestUntil > 0f) || !(Time.time >= _digestUntil))
			{
				return;
			}
			_digestUntil = 0f;
			try
			{
				plant.attributeCountdown = 0f;
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	public void PurgeDebuffs()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			EffectType[] plantDebuffs = Core.PlantDebuffs;
			foreach (EffectType val2 in plantDebuffs)
			{
				try
				{
					if (((Entity)val).HasBuff(val2))
					{
						((Entity)val).RemoveBuff(val2);
					}
				}
				catch
				{
				}
			}
			try
			{
				if (val.disableCount != 0)
				{
					val.disableCount = 0;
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

	public bool TryConsumeSwallow()
	{
		try
		{
			if (Time.time - LastSwallowTime < 15f)
			{
				return false;
			}
			LastSwallowTime = Time.time;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool DoSwallow()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			System.Collections.Generic.List<Zombie> list = CollectFrontZombies(val, 3f);
			int num = 0;
			int num2 = Mathf.RoundToInt(16000f * AttackMultiplier);
			foreach (Zombie item in list)
			{
				if (!IsZombieUsable(item))
				{
					continue;
				}
				if (IsLeaderOrBoss(item))
				{
					for (int i = 0; i < 5; i++)
					{
						if (!IsZombieUsable(item))
						{
							break;
						}
						try
						{
							item.BodyTakeDamage(num2);
						}
						catch
						{
						}
						OnBiteZombie(item);
					}
					continue;
				}
				try
				{
					long theHealth = item.theHealth;
					item.BodyTakeDamage(ClampToInt((double)theHealth + 1.0));
					if (!item.beforeDying && item.theHealth > 0)
					{
						ApplyDirectDamage(item, ClampToInt((double)item.theHealth + 1.0));
					}
				}
				catch
				{
				}
				num++;
			}
			PlayBiteAnim();
			Recover(288000);
			if (SacredDevour < 50)
			{
				SacredDevour++;
				_lastTextContent = null;
			}
			if (num > 0)
			{
				Core.LogV("[圣樱战神] 吞食发动：吞掉 " + num + " 只，圣噬 " + SacredDevour);
			}
			float num3 = (HasTraitBigStomach ? 5f : 15f);
			_digestUntil = Time.time + num3;
			try
			{
				val.attributeCountdown = num3;
			}
			catch
			{
			}
			try
			{
				val.theStatus = (PlantStatus)0;
			}
			catch
			{
			}
			return true;
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 吞食失败: " + ex.Message);
			return true;
		}
	}

	public bool HandleTakeDamage(Plant p, ref int damage, DamageType damageType, IDamageMaker damageFrom = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (damage <= 0)
		{
			return true;
		}
		if (Time.time < _guardUntil)
		{
			try
			{
				if (p.thePlantHealth < 1)
				{
					p.thePlantHealth = 1;
				}
			}
			catch
			{
			}
			damage = 0;
			return false;
		}
		if ((int)damageType == 20)
		{
			try
			{
				if (damageFrom != null)
				{
					Core.KnockBackZombie(((Il2CppObjectBase)(object)damageFrom).TryCast<Zombie>());
				}
			}
			catch
			{
			}
			TryDropSun(p);
			damage = 0;
			return false;
		}
		if (IsCherryExplode(damageType))
		{
			Recover(2000);
			TryDropSun(p);
			damage = 0;
			return false;
		}
		if (IsNonPhysicalExplosion(damageType))
		{
			TryDropSun(p);
			damage = 0;
			return false;
		}
		damage = Mathf.Max(1, Mathf.RoundToInt((float)damage * (1f - DamageReduction)));
		if (damage > 200)
		{
			damage = 200;
		}
		if (p.thePlantHealth - damage <= 0 && TryTriggerSaintGuard(p))
		{
			p.thePlantHealth = 1;
			try
			{
				p.UpdateText();
			}
			catch
			{
			}
			damage = 0;
			return false;
		}
		AccumulatedDamage += damage;
		if (p.thePlantMaxHealth > 0 && AccumulatedDamage >= (float)p.thePlantMaxHealth * 5f)
		{
			AccumulatedDamage = 0f;
			TryTriggerSaintGuard(p);
		}
		TryDropSun(p);
		return true;
	}

	private static bool IsExplosionType(DamageType t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		int num = (int)t;
		if (num != 10)
		{
			return num == 16;
		}
		return true;
	}

	private static bool IsNonPhysicalExplosion(DamageType t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		return (int)t == 18;
	}

	private static bool IsCherryExplode(DamageType t)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		return (int)t == 15;
	}

	public void Recover(int amount)
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || amount <= 0)
			{
				return;
			}
			double val2 = (double)amount * (double)TotalHealMultiplier;
			long num = val.thePlantHealth + (long)Math.Min(val2, 2147483646.0);
			if (num > 2147483646)
			{
				num = 2147483646L;
			}
			if (num < 0)
			{
				num = 0L;
			}
			val.thePlantHealth = (int)num;
			try
			{
				val.UpdateText();
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 回血失败: " + ex.Message);
		}
	}

	public void ApplyOverhealDecay()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || val.thePlantMaxHealth <= 0 || val.thePlantHealth <= val.thePlantMaxHealth)
			{
				return;
			}
			int num = Mathf.Max(1, Mathf.RoundToInt((float)val.thePlantMaxHealth * 0.1f * Time.deltaTime));
			val.thePlantHealth = Mathf.Max(val.thePlantMaxHealth, val.thePlantHealth - num);
			try
			{
				val.UpdateText();
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	public void TryDropSun(Plant p)
	{
		try
		{
			if ((UnityEngine.Object)(object)p == null || (UnityEngine.Object)(object)Board.Instance == null || Time.time - _lastSunDrop < 0.15f)
			{
				return;
			}
			_lastSunDrop = Time.time;
			CreateItem instance = CreateItem.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				Board.Instance.GetSun(50f, false);
				return;
			}
			Vector3 position = ((Component)(object)p).transform.position;
			try
			{
				if (((Entity)p).axis != null)
				{
					position = ((Entity)p).axis.position;
				}
			}
			catch
			{
			}
			try
			{
				Vector2 vector = UnityEngine.Random.insideUnitCircle * 0.25f;
				position.x += vector.x;
				position.y += vector.y;
			}
			catch
			{
			}
			position.z = 0f;
			GameObject gameObject = instance.SetCoin(p.thePlantColumn, p.thePlantRow, 0, 0, position, false);
			if (gameObject == null)
			{
				return;
			}
			try
			{
				CoinSun component = gameObject.GetComponent<CoinSun>();
				if ((UnityEngine.Object)(object)component != null)
				{
					component.realCost = 0;
					component.sunPrice = 50;
				}
			}
			catch
			{
			}
		}
		catch
		{
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					Board.Instance.GetSun(50f, false);
				}
			}
			catch
			{
			}
		}
	}

	public bool TryTriggerSaintGuard(Plant p)
	{
		try
		{
			if ((UnityEngine.Object)(object)p == null)
			{
				return false;
			}
			if (SacredDevour <= 0)
			{
				Core.LogV("[圣樱战神] 圣御无法触发：圣噬已耗尽");
				return false;
			}
			SacredDevour--;
			_lastTextContent = null;
			LastSacredGuardTime = Time.time;
			_guardUntil = Time.time + 5f;
			try
			{
				if (p.thePlantHealth < 1)
				{
					p.thePlantHealth = 1;
				}
			}
			catch
			{
			}
			try
			{
				p.UpdateText();
			}
			catch
			{
			}
			AccumulatedDamage = 0f;
			SpawnBigCherrySunNut(p);
			Core.LogV("[圣樱战神] 圣御触发（生成坚果，剩余圣噬 " + SacredDevour + "）");
			return true;
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 圣御触发失败: " + ex.Message);
			return false;
		}
	}

	public void StartGuardWindow()
	{
		try
		{
			_guardUntil = Time.time + 5f;
			LastSacredGuardTime = Time.time;
			Plant val = plant;
			if ((UnityEngine.Object)(object)val != null && val.thePlantHealth < 1)
			{
				val.thePlantHealth = 1;
			}
			Core.LogV("[圣樱战神] 强制碾压 → 开启 " + 5f + " 秒无敌（剩余圣噬 " + SacredDevour + "）");
		}
		catch
		{
		}
	}

	public bool ConsumeForBossCrush()
	{
		try
		{
			if (SacredDevour < 3)
			{
				return false;
			}
			SacredDevour -= 3;
			_lastTextContent = null;
			Core.LogV("[圣樱战神] boss 碾压 → 消耗 " + 3 + " 层圣噬免疫（剩余 " + SacredDevour + "）");
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void ConsumeCrushLenient()
	{
		try
		{
			int num = ((SacredDevour >= 3) ? 3 : ((SacredDevour > 0) ? SacredDevour : 0));
			SacredDevour -= num;
			if (SacredDevour < 0)
			{
				SacredDevour = 0;
			}
			_lastTextContent = null;
			Core.LogV("[圣樱战神] 强制碾压 → 消耗 " + num + " 层圣噬免疫（剩余 " + SacredDevour + "）");
		}
		catch
		{
		}
	}

	private void HandleCrushRecovery()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || !val.isCrashed)
			{
				return;
			}
			try
			{
				val.isCrashed = false;
			}
			catch
			{
			}
			ConsumeCrushLenient();
			try
			{
				if (val.thePlantHealth < 1)
				{
					val.thePlantHealth = 1;
				}
			}
			catch
			{
			}
			try
			{
				float[] array = val.Timers;
				if (array != null && array.Length > 3)
				{
					array[3] = 5f;
				}
			}
			catch
			{
			}
			StartGuardWindow();
			try
			{
				val.UpdateText();
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	public void EndSaintGuard()
	{
		isInvincible = false;
	}

	private void OnMouseDown()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		try
		{
			Mouse val = UnityEngine.Object.FindObjectOfType<Mouse>();
			if (!((UnityEngine.Object)(object)val != null) || (!((UnityEngine.Object)(object)val.theCardOnMouse != null) && !(val.theItemOnMouse != null) && (int)val.thePlantTypeOnMouse < 0 && !((UnityEngine.Object)(object)val.thePlantOnGlove != null) && !((UnityEngine.Object)(object)val.theGardenPlantOnGlove != null) && !((UnityEngine.Object)(object)val.cannonPlant != null)))
			{
				DoClickEffect();
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] OnMouseDown 失败: " + ex.Message);
		}
	}

	public void SpitSunCherry(int count = 1, bool scatter = false)
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			EnsureShootAndAxis();
			float num;
			float num2;
			try
			{
				Transform shootPoint = ShootPoint;
				if (shootPoint != null)
				{
					num = shootPoint.position.x;
					num2 = shootPoint.position.y;
				}
				else if (val.shoot != null)
				{
					num = val.shoot.position.x;
					num2 = val.shoot.position.y;
				}
				else
				{
					num = ((Component)(object)val).transform.position.x + 0.3f;
					num2 = ((Component)(object)val).transform.position.y + 1f;
				}
			}
			catch
			{
				num = 0f;
				num2 = 0f;
			}
			CreateBullet val2 = null;
			try
			{
				val2 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)val2 == null)
			{
				try
				{
					val2 = CreateBullet.Instance;
				}
				catch
				{
				}
			}
			if ((UnityEngine.Object)(object)val2 == null)
			{
				Core.LogV("[圣樱战神] 吐弹跳过：CreateBullet 为 null");
				return;
			}
			int num3 = 0;
			try
			{
				IsSpittingNativeCherry = true;
				for (int i = 0; i < count; i++)
				{
					float num4 = (scatter ? UnityEngine.Random.Range(-0.1f, 0.1f) : 0f);
					float num5 = (scatter ? UnityEngine.Random.Range(-0.1f, 0.1f) : 0f);
					Bullet val3 = null;
					try
					{
						val3 = val2.SetBullet(num + num4, num2 + num5, val.thePlantRow, (BulletType)5247, (BulletMoveWay)(scatter ? 5 : 0), false);
					}
					catch (Exception ex)
					{
						Core.Log?.LogWarning("[圣樱战神] SetBullet 调用失败: " + ex.Message);
						break;
					}
					if ((UnityEngine.Object)(object)val3 == null)
					{
						break;
					}
					try
					{
						val3.Damage = 9000;
					}
					catch
					{
					}
					try
					{
						val3.fromType = val.thePlantType;
					}
					catch
					{
					}
					if (scatter)
					{
						try
						{
							float num6 = UnityEngine.Random.Range(-30f, 30f) * ((float)Math.PI / 180f);
							((Component)(object)val3).transform.rotation = Quaternion.Euler(0f, 0f, num6 * 57.29578f);
						}
						catch
						{
						}
						try
						{
							val3.normalSpeed = UnityEngine.Random.Range(12f, 14f);
						}
						catch
						{
						}
					}
					num3++;
				}
			}
			finally
			{
				IsSpittingNativeCherry = false;
			}
			if (num3 == 0)
			{
				Core.LogV("[圣樱战神] 吐弹返回 null（BulletType " + 5247 + " 可能未注册）");
			}
		}
		catch (Exception ex2)
		{
			Core.Log?.LogWarning("[圣樱战神] 吐圣光樱桃失败: " + ex2.Message);
		}
	}

	public void SpitSunCherryScatter()
	{
		try
		{
			if (!(Time.unscaledTime - _lastScatterStart < 0.05f))
			{
				_lastScatterStart = Time.unscaledTime;
				MelonCoroutines.Start(ScatterRoutine());
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 散射吐弹失败: " + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator ScatterRoutine()
	{
		Plant p = plant;
		try
		{
			for (int round = 0; round < 5; round++)
			{
				if ((UnityEngine.Object)(object)plant == null)
				{
					break;
				}
				for (int i = 0; i < 5; i++)
				{
					try
					{
						EnsureShootAndAxis();
						Transform shootPoint = ShootPoint;
						float num = ((shootPoint != null) ? shootPoint.position.x : (((Component)(object)p).transform.position.x + 0.3f));
						float num2 = ((shootPoint != null) ? shootPoint.position.y : (((Component)(object)p).transform.position.y + 1f));
						CreateBullet val = null;
						try
						{
							val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
						}
						catch
						{
						}
						if ((UnityEngine.Object)(object)val == null)
						{
							try
							{
								val = CreateBullet.Instance;
							}
							catch
							{
							}
						}
						if ((UnityEngine.Object)(object)val == null)
						{
							break;
						}
						IsSpittingNativeCherry = true;
						Bullet val2 = val.SetBullet(num + UnityEngine.Random.Range(-0.3f, 0.3f), num2 + UnityEngine.Random.Range(-0.3f, 0.3f), p.thePlantRow, (BulletType)5247, (BulletMoveWay)8, false);
						IsSpittingNativeCherry = false;
						if (!((UnityEngine.Object)(object)val2 == null))
						{
							try
							{
								val2.Damage = 9000;
							}
							catch
							{
							}
							try
							{
								val2.fromType = p.thePlantType;
							}
							catch
							{
							}
							try
							{
								float num3 = UnityEngine.Random.Range(6f, 10f);
								val2.velocity = new Vector2(num3, UnityEngine.Random.Range(0.2f, 0.5f) * (0f - num3));
							}
							catch
							{
							}
						}
						continue;
					}
					catch
					{
						continue;
					}
				}
				yield return new WaitForFixedUpdate();
			}
		}
		finally
		{
			IsSpittingNativeCherry = false;
		}
	}

	public static void OnPlantClicked(Plant plant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)plant == null))
			{
				UltimateSunChomperComponent component = ((Component)(object)plant).GetComponent<UltimateSunChomperComponent>();
				if (component != null)
				{
					component.DoClickEffect();
				}
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 点击处理失败: " + ex.Message);
		}
	}

	public void DoClickEffect()
	{
		try
		{
			Plant val = plant;
			if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)Board.Instance == null) && Board.Instance.theSun >= 400)
			{
				Board.Instance.UseSun(400f);
				Recover(96000);
				SpawnBigCherrySunNut(val);
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 点击效果失败: " + ex.Message);
		}
	}

	public void SpawnBigCherrySunNut(Plant p)
	{
		try
		{
			if (!((UnityEngine.Object)(object)p == null) && !(Core.BigCherrySunNutPrefab == null) && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				int thePlantRow = p.thePlantRow;
				int num = p.thePlantColumn + 1;
				if (num < 0)
				{
					num = 0;
				}
				if (num >= Board.Instance.columnNum)
				{
					num = Board.Instance.columnNum - 1;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.BigCherrySunNutPrefab);
				gameObject.transform.position = new Vector3(((Component)(object)p).transform.position.x + 1f, ((Component)(object)p).transform.position.y, 0f);
				BigCherrySunNutRollComponent bigCherrySunNutRollComponent = gameObject.GetComponent<BigCherrySunNutRollComponent>();
				if (bigCherrySunNutRollComponent == null)
				{
					bigCherrySunNutRollComponent = gameObject.AddComponent<BigCherrySunNutRollComponent>();
				}
				bigCherrySunNutRollComponent.CreatorAttackDamage = Mathf.RoundToInt((float)p.attackDamage * AttackMultiplier);
				bigCherrySunNutRollComponent.InitialRow = thePlantRow;
				bigCherrySunNutRollComponent.StartRolling();
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 生成巨型圣樱坚果失败: " + ex.Message);
		}
	}

	private static bool IsZombieUsable(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return false;
		}
		try
		{
			return !z.beforeDying && !z.isMindControlled;
		}
		catch
		{
			return false;
		}
	}

	private static float ZombieX(Zombie z)
	{
		try
		{
			return (((Entity)z).axis != null) ? ((Entity)z).axis.position.x : ((Component)(object)z).transform.position.x;
		}
		catch
		{
			return 0f;
		}
	}

	private static long ZombieToughness(Zombie z)
	{
		try
		{
			long theMaxHealth = z.theMaxHealth;
			if (theMaxHealth > 0)
			{
				return theMaxHealth;
			}
		}
		catch
		{
		}
		try
		{
			return z.theHealth;
		}
		catch
		{
			return 0L;
		}
	}

	[HideFromIl2Cpp]
	private System.Collections.Generic.List<Zombie> CollectFrontZombies(Plant p, float range)
	{
		System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
		try
		{
			float x = ((Component)(object)p).transform.position.x;
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return list;
			}
			int count = allZombies.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = null;
				try
				{
					if (i < allZombies.Count)
					{
						val = allZombies[i];
					}
				}
				catch
				{
				}
				if (IsZombieUsable(val) && val.theZombieRow == p.thePlantRow)
				{
					float num = ZombieX(val) - x;
					if (!(num < -0.5f) && !(num > range))
					{
						list.Add(val);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static void ApplyDirectDamage(Zombie z, int damage)
	{
		if ((UnityEngine.Object)(object)z == null || damage <= 0)
		{
			return;
		}
		try
		{
			long num = damage;
			try
			{
				if (num > 0 && z.theSecondArmorHealth > 0)
				{
					long num2 = Math.Min(num, z.theSecondArmorHealth);
					z.theSecondArmorHealth -= (int)num2;
					num -= num2;
				}
			}
			catch
			{
			}
			try
			{
				if (num > 0 && z.theFirstArmorHealth > 0)
				{
					long num3 = Math.Min(num, z.theFirstArmorHealth);
					z.theFirstArmorHealth -= (int)num3;
					num -= num3;
				}
			}
			catch
			{
			}
			if (num <= 0)
			{
				return;
			}
			z.theHealth -= num;
			if (z.theHealth <= 0)
			{
				z.theHealth = 0L;
				try
				{
					z.Die(0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static void DealSplashDamage(Vector3 center, int damage, float radius)
	{
		if (damage <= 0)
		{
			return;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			float num = radius * radius;
			int count = allZombies.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = null;
				try
				{
					if (i < allZombies.Count)
					{
						val = allZombies[i];
					}
				}
				catch
				{
				}
				if (!IsZombieUsable(val))
				{
					continue;
				}
				Vector3 vector;
				try
				{
					vector = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
				}
				catch
				{
					continue;
				}
				float num2 = vector.x - center.x;
				float num3 = vector.y - center.y;
				if (!(num2 * num2 + num3 * num3 > num))
				{
					try
					{
						val.BodyTakeDamage(damage);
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

	public bool PerformGroupAttack()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			SpitSunCherryScatter();
			if (Time.time < _digestUntil)
			{
				try
				{
					val.targetZombie = null;
				}
				catch
				{
				}
				try
				{
					val.theStatus = (PlantStatus)0;
				}
				catch
				{
				}
				return true;
			}
			System.Collections.Generic.List<Zombie> list = CollectFrontZombies(val, 2.5f);
			if (list.Count == 0)
			{
				try
				{
					val.theStatus = (PlantStatus)0;
					val.attributeCountdown = 0f;
				}
				catch
				{
				}
				return true;
			}
			if (TryConsumeSwallow())
			{
				return DoSwallow();
			}
			int num = Mathf.RoundToInt(16000f * AttackMultiplier);
			foreach (Zombie item in list)
			{
				if (IsZombieUsable(item))
				{
					try
					{
						item.BodyTakeDamage(num);
					}
					catch
					{
					}
					OnBiteZombie(item);
				}
			}
			PlayBiteAnim();
			try
			{
				val.theStatus = (PlantStatus)0;
			}
			catch
			{
			}
			return true;
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] PerformGroupAttack 异常: " + ex.Message);
			return true;
		}
	}

	public void TickBite()
	{
		PerformGroupAttack();
	}

	private void PlayBiteAnim()
	{
		try
		{
			Animator component = GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger("bite");
			}
		}
		catch
		{
		}
	}

	private static bool IsLeaderOrBoss(Zombie z)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)z == null)
		{
			return false;
		}
		try
		{
			if (TypeMgr.IsLeaderZombie(z.theZombieType))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (TypeMgr.IsBossZombie(z.theZombieType))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (TypeMgr.IsDriverZombie(z.theZombieType))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public void OnBiteZombie(Zombie z)
	{
		try
		{
			if (!IsZombieUsable(z))
			{
				return;
			}
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			int num;
			if (IsLeaderOrBoss(z))
			{
				num = SafeMul(val.thePlantHealth, 0.2f);
			}
			else
			{
				num = ClampToInt((double)ZombieToughness(z) * (0.02 * (double)SacredDevour));
				try
				{
					if (z.theHealth > 0 && z.theHealth < val.thePlantHealth)
					{
						ApplyDirectDamage(z, ClampToInt((double)z.theHealth + 1.0));
					}
				}
				catch
				{
				}
			}
			if (num > 0)
			{
				ApplyDirectDamage(z, num);
				Recover(num);
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 啃咬附加结算失败: " + ex.Message);
		}
	}

	private static int SafeMul(int value, float ratio)
	{
		return ClampToInt((double)value * (double)ratio);
	}

	private static int ClampToInt(double v)
	{
		if (double.IsNaN(v) || v <= 0.0)
		{
			return 0;
		}
		if (v >= 2147483646.0)
		{
			return 2147483646;
		}
		return (int)v;
	}
}
