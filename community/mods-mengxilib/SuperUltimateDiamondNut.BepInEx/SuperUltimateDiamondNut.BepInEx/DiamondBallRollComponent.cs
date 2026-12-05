using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SuperUltimateDiamondNut.BepInEx;

public class DiamondBallRollComponent : MonoBehaviour
{
	private Plant plant;

	private Board board;

	private Mouse mouse;

	private float damageInterval = 0.02f;

	private float lastDamageTime;

	private int damagePerTick = 1200;

	private const int MinDamagePerTick = 1800;

	private bool damageConfiguredByInitialize;

	private bool withKnockback;

	private bool coinPerNewHit;

	private int initialRow;

	private Vector3 holdPosition;

	private bool freezeUntilRound = true;

	private Transform shadowTransform;

	private Vector3 shadowLocalPosBase;

	private Vector3 selfLocalScaleBase;

	private bool forceTopLayer;

	private float nextLayerResyncTime;

	private int layerResyncCount;

	private const float baseHoldYOffset = 0.78f;

	private const float defaultShadowDownOffset = 1.3f;

	private float shadowDownOffset = 1.3f;

	private const float collisionRadius = 1.6f;

	private int frameStride = 1;

	private int frameCounter;

	private float knockbackWorldUnitsPerTick = 0.18f;

	private readonly Collider2D[] hitBuffer = new Collider2D[24];

	private readonly System.Collections.Generic.HashSet<Zombie> hitOnce = new System.Collections.Generic.HashSet<Zombie>();

	private readonly System.Collections.Generic.HashSet<int> hitOnceIds = new System.Collections.Generic.HashSet<int>();

	private readonly System.Collections.Generic.HashSet<int> hitSoundOnceIds = new System.Collections.Generic.HashSet<int>();

	private readonly System.Collections.Generic.HashSet<Zombie> frameHitDedup = new System.Collections.Generic.HashSet<Zombie>();

	private const int fallbackScanStride = 6;

	private int fallbackScanCounter;

	private const int coinRewardPerNewHit = 100;

	public DiamondBallRollComponent()
		: base(ClassInjector.DerivedConstructorPointer<DiamondBallRollComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DiamondBallRollComponent(IntPtr i)
		: base(i)
	{
	}

	private static void PlayBigWallNutHitSound()
	{
		try
		{
			GameAPP.PlaySound(UnityEngine.Random.Range(54, 56), 0.5f, 1f);
		}
		catch
		{
		}
	}

	private static void DropCoinOnZombie(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return;
		}
		CreateItem instance = CreateItem.Instance;
		if ((UnityEngine.Object)(object)instance == null)
		{
			return;
		}
		int num = z.Column;
		int num2 = z.theZombieRow;
		try
		{
			Board instance2 = Board.Instance;
			Mouse instance3 = Mouse.Instance;
			if ((UnityEngine.Object)(object)instance3 != null)
			{
				int columnFromX = instance3.GetColumnFromX(((Component)(object)z).transform.position.x);
				if (columnFromX >= 0)
				{
					num = columnFromX;
				}
			}
			if ((UnityEngine.Object)(object)instance2 != null)
			{
				if (num < 0)
				{
					num = 0;
				}
				if (num >= instance2.columnNum)
				{
					num = instance2.columnNum - 1;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num2 >= instance2.rowNum)
				{
					num2 = instance2.rowNum - 1;
				}
			}
		}
		catch
		{
		}
		try
		{
			instance.SetCoin(num, num2, 34, 0, default(Vector3), false);
		}
		catch
		{
			try
			{
				instance.SetCoin(num, num2, 34, 0, ((Component)(object)z).transform.position, false);
			}
			catch
			{
				try
				{
					instance.SetCoin(num, num2, 34, 0, ((Component)(object)z).transform.position, false);
				}
				catch
				{
				}
			}
		}
	}

	private static void GrantMoneyDirect(int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null)
		{
			return;
		}
		try
		{
			instance.theMoney += amount;
			if (instance.theMoney < 0)
			{
				instance.theMoney = 0;
			}
		}
		catch
		{
		}
	}

	public void Initialize(bool withKnockback, bool coinPerNewHit, float damageIntervalSeconds, int damagePerTick)
	{
		this.withKnockback = withKnockback;
		this.coinPerNewHit = withKnockback & coinPerNewHit;
		if (damageIntervalSeconds > 0f)
		{
			damageInterval = damageIntervalSeconds;
		}
		if (damagePerTick > 0)
		{
			this.damagePerTick = damagePerTick;
			damageConfiguredByInitialize = true;
		}
		else
		{
			damageConfiguredByInitialize = false;
		}
	}

	private int EffectiveDamagePerTick()
	{
		if (damagePerTick >= 1800)
		{
			return damagePerTick;
		}
		return 1800;
	}

	public void SetShadowDownOffset(float value)
	{
		shadowDownOffset = value;
		SyncShadowTransform();
	}

	public void Amplify(int stacks, bool alsoIncreaseKnockback)
	{
		if (stacks > 0)
		{
			damagePerTick += 1200 * stacks;
			if (alsoIncreaseKnockback)
			{
				withKnockback = true;
			}
			RecalculateHoldPosition();
			SyncShadowTransform();
		}
	}

	private void Start()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		plant = GetComponent<Plant>();
		board = Board.Instance;
		mouse = UnityEngine.Object.FindObjectOfType<Mouse>();
		frameCounter = UnityEngine.Random.Range(0, frameStride);
		if (!((UnityEngine.Object)(object)plant != null))
		{
			return;
		}
		initialRow = plant.thePlantRow;
		if (!damageConfiguredByInitialize && plant.attackDamage > 0)
		{
			damagePerTick = plant.attackDamage;
		}
		holdPosition = transform.position;
		selfLocalScaleBase = transform.localScale;
		shadowTransform = FindShadowTransform(transform);
		if (shadowTransform != null)
		{
			shadowLocalPosBase = shadowTransform.localPosition;
			SpriteRenderer component = shadowTransform.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.enabled = true;
			}
			shadowTransform.gameObject.SetActive(value: true);
		}
		RecalculateHoldPosition();
		SyncShadowTransform();
		forceTopLayer = (int)plant.thePlantType == 5129;
		TryRaiseRenderLayer();
		nextLayerResyncTime = Time.time;
		layerResyncCount = 0;
		if ((int)plant.thePlantType == 5129)
		{
			withKnockback = true;
			coinPerNewHit = true;
		}
	}

	private void TryRaiseRenderLayer()
	{
		try
		{
			int num = 0;
			int num2 = -1;
			int num3 = int.MinValue;
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					for (int i = 0; i < allPlants.Count; i++)
					{
						Plant val = allPlants[i];
						if ((UnityEngine.Object)(object)val == null || val.dying || val.thePlantRow != initialRow)
						{
							continue;
						}
						Il2CppArrayBase<SortingGroup> componentsInChildren = ((Component)(object)val).gameObject.GetComponentsInChildren<SortingGroup>(includeInactive: true);
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							SortingGroup sortingGroup = componentsInChildren[j];
							if (!(sortingGroup == null))
							{
								int layerValueFromID = SortingLayer.GetLayerValueFromID(sortingGroup.sortingLayerID);
								if (layerValueFromID > num3)
								{
									num3 = layerValueFromID;
									num2 = sortingGroup.sortingLayerID;
									num = sortingGroup.sortingOrder;
								}
								else if (layerValueFromID == num3 && sortingGroup.sortingOrder > num)
								{
									num = sortingGroup.sortingOrder;
								}
							}
						}
						Il2CppArrayBase<SpriteRenderer> componentsInChildren2 = ((Component)(object)val).gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
						for (int k = 0; k < componentsInChildren2.Length; k++)
						{
							SpriteRenderer spriteRenderer = componentsInChildren2[k];
							if (spriteRenderer == null)
							{
								continue;
							}
							string text = spriteRenderer.gameObject.name;
							if (string.IsNullOrEmpty(text) || !text.ToLowerInvariant().Contains("shadow"))
							{
								int layerValueFromID2 = SortingLayer.GetLayerValueFromID(spriteRenderer.sortingLayerID);
								if (layerValueFromID2 > num3)
								{
									num3 = layerValueFromID2;
									num2 = spriteRenderer.sortingLayerID;
									num = spriteRenderer.sortingOrder;
								}
								else if (layerValueFromID2 == num3 && spriteRenderer.sortingOrder > num)
								{
									num = spriteRenderer.sortingOrder;
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Il2CppArrayBase<SortingGroup> componentsInChildren3 = gameObject.GetComponentsInChildren<SortingGroup>(includeInactive: true);
				for (int l = 0; l < componentsInChildren3.Length; l++)
				{
					SortingGroup sortingGroup2 = componentsInChildren3[l];
					if (!(sortingGroup2 == null))
					{
						if (num2 != -1 && sortingGroup2.sortingLayerID != num2)
						{
							sortingGroup2.sortingLayerID = num2;
						}
						if (num > 0)
						{
							sortingGroup2.sortingOrder = num + (forceTopLayer ? 50 : 5);
						}
						else
						{
							sortingGroup2.sortingOrder += (forceTopLayer ? 500 : 50);
						}
					}
				}
			}
			catch
			{
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren4 = gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			for (int m = 0; m < componentsInChildren4.Length; m++)
			{
				SpriteRenderer spriteRenderer2 = componentsInChildren4[m];
				if (!(spriteRenderer2 == null))
				{
					string text2 = spriteRenderer2.gameObject.name;
					bool flag = !string.IsNullOrEmpty(text2) && text2.ToLowerInvariant().Contains("shadow");
					if (num2 != -1 && spriteRenderer2.sortingLayerID != num2)
					{
						spriteRenderer2.sortingLayerID = num2;
					}
					if (num > 0)
					{
						spriteRenderer2.sortingOrder = num + ((!forceTopLayer) ? (flag ? 2 : 4) : (flag ? 40 : 60));
					}
					else
					{
						spriteRenderer2.sortingOrder += ((!forceTopLayer) ? (flag ? 20 : 30) : (flag ? 500 : 600));
					}
				}
			}
		}
		catch
		{
		}
	}

	private static Transform FindShadowTransform(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		Transform transform = root;
		while (transform.parent != null)
		{
			transform = transform.parent;
		}
		return FindShadowTransformDfs(transform);
	}

	private void RecalculateHoldPosition()
	{
		if (!((UnityEngine.Object)(object)mouse == null))
		{
			Vector3 vector = holdPosition;
			float landY = mouse.GetLandY(vector.x, initialRow);
			float num = ((selfLocalScaleBase.y == 0f) ? 1f : selfLocalScaleBase.y);
			float y = transform.localScale.y;
			float num2 = Mathf.Max(0f, y / num - 1f) * 0.35f;
			vector.y = landY + 0.78f + num2;
			holdPosition = vector;
		}
	}

	private void SyncShadowTransform()
	{
		if (!(shadowTransform == null))
		{
			float num = ((selfLocalScaleBase.y == 0f) ? 1f : selfLocalScaleBase.y);
			float num2 = Mathf.Clamp(transform.localScale.y / num * 5f, 5f, 8f);
			shadowTransform.localScale = new Vector3(num2, num2, num2);
			Vector3 localPosition = shadowLocalPosBase;
			localPosition.y -= shadowDownOffset;
			shadowTransform.localPosition = localPosition;
		}
	}

	private void Update()
	{
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Invalid comparison between Unknown and I4
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Invalid comparison between Unknown and I4
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Invalid comparison between Unknown and I4
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Invalid comparison between Unknown and I4
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Invalid comparison between Unknown and I4
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (forceTopLayer && layerResyncCount < 10 && Time.time >= nextLayerResyncTime)
			{
				TryRaiseRenderLayer();
				layerResyncCount++;
				nextLayerResyncTime = Time.time + 0.1f;
			}
		}
		catch
		{
		}
		if (ShouldDestroyOutsideBattle())
		{
			try
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			catch
			{
				try
				{
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)board == null)
		{
			return;
		}
		if ((int)plant.theStatus != 27)
		{
			if (freezeUntilRound)
			{
				RecalculateHoldPosition();
				SyncShadowTransform();
				transform.position = holdPosition;
			}
			return;
		}
		freezeUntilRound = false;
		if ((UnityEngine.Object)(object)mouse != null)
		{
			int columnFromX = mouse.GetColumnFromX(transform.position.x);
			if (columnFromX < -2 || columnFromX > board.columnNum + 2)
			{
				try
				{
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		if (frameCounter++ % frameStride != 0)
		{
			return;
		}
		try
		{
			frameHitDedup.Clear();
			Vector3 position = transform.position;
			int num = Physics2D.OverlapCircleNonAlloc(new Vector2(position.x, position.y), 1.6f, hitBuffer, -1);
			int num2 = 0;
			bool flag = Time.time - lastDamageTime >= damageInterval;
			for (int i = 0; i < num; i++)
			{
				Collider2D collider2D = hitBuffer[i];
				if (collider2D == null)
				{
					continue;
				}
				Zombie componentInParent = collider2D.GetComponentInParent<Zombie>();
				if ((UnityEngine.Object)(object)componentInParent == null)
				{
					continue;
				}
				try
				{
					if (TypeMgr.IsAirZombie(componentInParent.theZombieType))
					{
						continue;
					}
				}
				catch
				{
				}
				if (!frameHitDedup.Add(componentInParent) || componentInParent.theZombieRow != initialRow || componentInParent.beforeDying || !((Component)(object)componentInParent).gameObject.activeInHierarchy || ((UnityEngine.Object)(object)((Entity)componentInParent).board != null && (UnityEngine.Object)(object)board != null && (UnityEngine.Object)(object)((Entity)componentInParent).board != (UnityEngine.Object)(object)board))
				{
					continue;
				}
				int num3 = 0;
				try
				{
					num3 = ((((Component)(object)componentInParent).gameObject != null) ? ((Component)(object)componentInParent).gameObject.GetInstanceID() : ((UnityEngine.Object)(object)componentInParent).GetInstanceID());
				}
				catch
				{
					num3 = ((UnityEngine.Object)(object)componentInParent).GetInstanceID();
				}
				if (coinPerNewHit && num3 != 0 && !hitOnceIds.Contains(num3))
				{
					hitOnce.Add(componentInParent);
					hitOnceIds.Add(num3);
					DropCoinOnZombie(componentInParent);
				}
				if (num3 != 0 && !hitSoundOnceIds.Contains(num3))
				{
					hitSoundOnceIds.Add(num3);
					PlayBigWallNutHitSound();
				}
				bool flag2 = false;
				try
				{
					flag2 = (int)componentInParent.theZombieType == 231;
				}
				catch
				{
				}
				if (flag && !flag2)
				{
					try
					{
						componentInParent.ApplyDamage((DamageType)0, EffectiveDamagePerTick());
					}
					catch
					{
						((Entity)componentInParent).TakeDamage(EffectiveDamagePerTick(), (IDamageMaker)null, (DamageType)10, (PlantType)251, false);
					}
					try
					{
						componentInParent.UpdateHealthText();
					}
					catch
					{
					}
				}
				if ((withKnockback & flag) && (int)plant.thePlantType == 5129)
				{
					try
					{
						componentInParent.KnockBack(knockbackWorldUnitsPerTick, (Zombie.KnockBackReason)0);
					}
					catch
					{
					}
					try
					{
						if ((int)componentInParent.theZombieType == 218)
						{
							Vector3 position2 = ((Component)(object)componentInParent).transform.position;
							position2.x += knockbackWorldUnitsPerTick;
							((Component)(object)componentInParent).transform.position = position2;
						}
					}
					catch
					{
					}
				}
				num2++;
				if (num2 >= 3)
				{
					break;
				}
			}
			if (num2 == 0 && fallbackScanCounter++ % 6 == 0)
			{
				try
				{
					Il2CppArrayBase<Zombie> il2CppArrayBase = Resources.FindObjectsOfTypeAll<Zombie>();
					for (int j = 0; j < il2CppArrayBase.Length; j++)
					{
						Zombie val = il2CppArrayBase[j];
						if ((UnityEngine.Object)(object)val == null || val.beforeDying || !((Component)(object)val).gameObject.activeInHierarchy)
						{
							continue;
						}
						try
						{
							if (TypeMgr.IsAirZombie(val.theZombieType))
							{
								continue;
							}
						}
						catch
						{
						}
						if (val.theZombieRow != initialRow || ((UnityEngine.Object)(object)((Entity)val).board != null && (UnityEngine.Object)(object)board != null && (UnityEngine.Object)(object)((Entity)val).board != (UnityEngine.Object)(object)board) || !((((Component)(object)val).transform.position - transform.position).sqrMagnitude <= 2.5600002f) || !frameHitDedup.Add(val))
						{
							continue;
						}
						int num4 = 0;
						try
						{
							num4 = ((((Component)(object)val).gameObject != null) ? ((Component)(object)val).gameObject.GetInstanceID() : ((UnityEngine.Object)(object)val).GetInstanceID());
						}
						catch
						{
							num4 = ((UnityEngine.Object)(object)val).GetInstanceID();
						}
						if (coinPerNewHit && num4 != 0 && !hitOnceIds.Contains(num4))
						{
							hitOnce.Add(val);
							hitOnceIds.Add(num4);
							DropCoinOnZombie(val);
						}
						if (num4 != 0 && !hitSoundOnceIds.Contains(num4))
						{
							hitSoundOnceIds.Add(num4);
							PlayBigWallNutHitSound();
						}
						bool flag3 = false;
						try
						{
							flag3 = (int)val.theZombieType == 231;
						}
						catch
						{
						}
						if (flag && !flag3)
						{
							try
							{
								val.ApplyDamage((DamageType)0, EffectiveDamagePerTick());
							}
							catch
							{
								((Entity)val).TakeDamage(EffectiveDamagePerTick(), (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
							}
							try
							{
								val.UpdateHealthText();
							}
							catch
							{
							}
						}
						if ((withKnockback & flag) && (int)plant.thePlantType == 5129)
						{
							try
							{
								val.KnockBack(knockbackWorldUnitsPerTick, (Zombie.KnockBackReason)0);
							}
							catch
							{
							}
							try
							{
								if ((int)val.theZombieType == 218)
								{
									Vector3 position3 = ((Component)(object)val).transform.position;
									position3.x += knockbackWorldUnitsPerTick;
									((Component)(object)val).transform.position = position3;
								}
							}
							catch
							{
							}
						}
						num2++;
						if (num2 >= 3)
						{
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (flag && num2 > 0)
			{
				lastDamageTime = Time.time;
			}
		}
		catch (Exception)
		{
		}
	}

	private bool ShouldDestroyOutsideBattle()
	{
		try
		{
			if ((UnityEngine.Object)(object)board == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)board != (UnityEngine.Object)(object)Board.Instance)
			{
				return true;
			}
		}
		catch
		{
			return true;
		}
		return false;
	}

	private static Transform FindShadowTransformDfs(Transform n)
	{
		if (n == null)
		{
			return null;
		}
		string text = n.name;
		if (!string.IsNullOrEmpty(text) && text.ToLowerInvariant().Contains("shadow"))
		{
			return n;
		}
		for (int i = 0; i < n.childCount; i++)
		{
			Transform transform = FindShadowTransformDfs(n.GetChild(i));
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
