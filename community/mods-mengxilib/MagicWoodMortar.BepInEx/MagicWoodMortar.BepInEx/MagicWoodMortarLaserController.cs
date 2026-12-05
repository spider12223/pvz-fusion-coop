using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.Rendering;

namespace MagicWoodMortar.BepInEx;

public class MagicWoodMortarLaserController : MonoBehaviour
{
	private const float LaserVisualDistance = 18f;

	private MagicWoodMortarBehaviour? _owner;

	private bool _active;

	private float _manaDrainAccumulator;

	private float _damageTickAccumulator;

	private GameObject? _laserObject;

	private LineRenderer? _lineRenderer;

	private Transform? _laserEndFx;

	private SortingGroup? _laserSorting;

	public bool IsActive => _active;

	public MagicWoodMortarLaserController()
		: base(ClassInjector.DerivedConstructorPointer<MagicWoodMortarLaserController>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagicWoodMortarLaserController(IntPtr pointer)
		: base(pointer)
	{
	}

	public void Initialize(MagicWoodMortarBehaviour owner)
	{
		_owner = owner;
	}

	public void BeginLaser()
	{
		if (!(_owner == null) && !_active)
		{
			CabbageCannon plant = _owner.plant;
			if (!((UnityEngine.Object)(object)plant == null) && _owner.Mana > 0 && !(_owner.Shoot2Transform == null))
			{
				_active = true;
				_manaDrainAccumulator = 0f;
				_damageTickAccumulator = 0f;
				EnsureLaserVisual(plant);
				UpdateLaserBeam(plant, applyDamage: false);
			}
		}
	}

	private void Update()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!_active || _owner == null)
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				EndLaser();
				return;
			}
			CabbageCannon plant = _owner.plant;
			if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).thePlantHealth <= 0 || _owner.Shoot2Transform == null)
			{
				EndLaser();
				return;
			}
			if (_owner.Mana <= 0)
			{
				EndLaser();
				return;
			}
			float deltaTime = Time.deltaTime;
			_manaDrainAccumulator += deltaTime;
			if (_manaDrainAccumulator >= 1f)
			{
				int num = Mathf.FloorToInt(_manaDrainAccumulator);
				_manaDrainAccumulator -= num;
				for (int i = 0; i < num; i++)
				{
					if (!_owner.TryConsumeMana(20))
					{
						EndLaser();
						return;
					}
				}
			}
			_damageTickAccumulator += deltaTime;
			float num2 = 1f / 6f;
			while (_damageTickAccumulator >= num2)
			{
				_damageTickAccumulator -= num2;
				UpdateLaserBeam(plant, applyDamage: true);
			}
			UpdateLaserBeam(plant, applyDamage: false);
			_owner.MaintainSuperSkillAnimation();
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] 激光更新：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			EndLaser();
		}
	}

	private void UpdateLaserBeam(CabbageCannon plant, bool applyDamage)
	{
		Transform transform = _owner?.Shoot2Transform;
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		Vector3 position2 = position + Vector3.right * 18f;
		if (_lineRenderer != null)
		{
			_lineRenderer.SetPosition(0, position);
			_lineRenderer.SetPosition(1, position2);
			RefreshLaserSorting(plant);
		}
		if (_laserEndFx != null)
		{
			try
			{
				_laserEndFx.position = position2;
			}
			catch
			{
			}
		}
		if (applyDamage)
		{
			ApplyLineDamage(plant, position, Vector2.right);
		}
	}

	private void ApplyLineDamage(CabbageCannon plant, Vector3 start, Vector2 dir)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		float x = start.x;
		float endX = x + 18f;
		int thePlantRow = ((Plant)plant).thePlantRow;
		HashSet<Zombie> hashSet = new HashSet<Zombie>();
		int zombieLayerMask = GetZombieLayerMask(plant);
		if (zombieLayerMask != 0)
		{
			Il2CppStructArray<RaycastHit2D> il2CppStructArray = Physics2D.RaycastAll(start, dir, 18f, zombieLayerMask);
			if (il2CppStructArray != null)
			{
				foreach (RaycastHit2D item in il2CppStructArray)
				{
					TryCollectLaserTarget(item.collider, plant, thePlantRow, x, endX, hashSet);
				}
			}
		}
		CollectRowLaserTargets(plant, thePlantRow, x, endX, hashSet);
		foreach (Zombie item2 in hashSet)
		{
			ApplyLaserDamage(plant, item2);
		}
	}

	private static int GetZombieLayerMask(CabbageCannon plant)
	{
		try
		{
			int mask = ((Entity)plant).zombieLayer.m_Mask;
			if (mask != 0)
			{
				return mask;
			}
		}
		catch
		{
		}
		return LayerMask.GetMask("Zombie");
	}

	private static void TryCollectLaserTarget(Collider2D? collider, CabbageCannon plant, int row, float startX, float endX, HashSet<Zombie> targets)
	{
		if (!(collider == null))
		{
			Zombie componentInParent = collider.GetComponentInParent<Zombie>();
			if (IsValidLaserTarget(componentInParent, plant, row, startX, endX))
			{
				targets.Add(componentInParent);
			}
		}
	}

	private static void CollectRowLaserTargets(CabbageCannon plant, int row, float startX, float endX, HashSet<Zombie> targets)
	{
		Board board = ((Entity)plant).board;
		if (((board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		foreach (Zombie item in board.zombieArray)
		{
			if (IsValidLaserTarget(item, plant, row, startX, endX))
			{
				targets.Add(item);
			}
		}
	}

	private static bool IsValidLaserTarget(Zombie? zombie, CabbageCannon plant, int row, float startX, float endX)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			if (zombie.beforeDying || zombie.isMindControlled || zombie.theHealth <= 0)
			{
				return false;
			}
			if (!((Component)(object)zombie).gameObject.activeInHierarchy)
			{
				return false;
			}
			if (zombie.theZombieRow != row)
			{
				return false;
			}
			float num = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position.x : ((Component)(object)zombie).transform.position.x);
			if (num <= startX + 0.05f || num > endX)
			{
				return false;
			}
			if (!Thrower.ThrowSearchZombie(zombie))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static int GetLaserDamagePerTick(CabbageCannon plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return 20;
		}
		MagicWoodMortarBehaviour component = ((Component)(object)plant).GetComponent<MagicWoodMortarBehaviour>();
		if (!(component != null))
		{
			return 20;
		}
		return component.GetLaserDamagePerTick();
	}

	private static void ApplyLaserDamage(CabbageCannon plant, Zombie zombie)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		int laserDamagePerTick = GetLaserDamagePerTick(plant);
		if (laserDamagePerTick > 0)
		{
			try
			{
				((Entity)zombie).TakeDamage(laserDamagePerTick, (IDamageMaker)null, (DamageType)0, (PlantType)5186, false);
			}
			catch
			{
				try
				{
					zombie.BodyTakeDamage(laserDamagePerTick);
				}
				catch
				{
					ApplyLaserStun(zombie);
					return;
				}
			}
			try
			{
				if ((int)zombie.theZombieType != 54)
				{
					zombie.UpdateHealthText();
				}
			}
			catch
			{
			}
		}
		ApplyLaserStun(zombie);
	}

	private static void ApplyLaserStun(Zombie zombie)
	{
		try
		{
			MagicWoodMortarStiffStun.TryReleaseIfDying(zombie);
			if (!MagicWoodMortarStiffStun.IsDyingOrDead(zombie))
			{
				MagicWoodMortarStiffStun.Apply(zombie, 0.5f);
			}
		}
		catch
		{
		}
	}

	private void EnsureLaserVisual(CabbageCannon plant)
	{
		if (_lineRenderer != null || Core.LaserPrefab == null)
		{
			return;
		}
		Transform parent = (((UnityEngine.Object)(object)((Entity)plant).board != null) ? ((Component)(object)((Entity)plant).board).transform : null);
		_laserObject = UnityEngine.Object.Instantiate(Core.LaserPrefab, parent);
		if (!(_laserObject == null))
		{
			_lineRenderer = _laserObject.GetComponent<LineRenderer>() ?? _laserObject.GetComponentInChildren<LineRenderer>(includeInactive: true);
			if (_lineRenderer == null)
			{
				UnityEngine.Object.Destroy(_laserObject);
				_laserObject = null;
				return;
			}
			_laserEndFx = FindLaserEndFx(_laserObject.transform);
			_laserSorting = _lineRenderer.GetComponent<SortingGroup>() ?? _lineRenderer.gameObject.AddComponent<SortingGroup>();
			_laserSorting.sortAtRoot = true;
			RefreshLaserSorting(plant);
		}
	}

	private static Transform? FindLaserEndFx(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!(child == null))
			{
				string text = child.name;
				if (text.IndexOf("end", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("hit", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("fx", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return child;
				}
				Transform transform = FindLaserEndFx(child);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	private void RefreshLaserSorting(CabbageCannon plant)
	{
		if (_laserSorting == null || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
			if (component != null)
			{
				_laserSorting.sortingLayerID = component.sortingLayerID;
				_laserSorting.sortingLayerName = component.sortingLayerName;
				_laserSorting.sortingOrder = component.sortingOrder + 250;
			}
		}
		catch
		{
		}
	}

	private void EndLaser()
	{
		_active = false;
		_manaDrainAccumulator = 0f;
		_damageTickAccumulator = 0f;
		_owner?.NotifyLaserEnded();
		DestroyLaserVisual();
	}

	private void DestroyLaserVisual()
	{
		if (_laserObject != null)
		{
			try
			{
				UnityEngine.Object.Destroy(_laserObject);
			}
			catch
			{
			}
		}
		_laserObject = null;
		_lineRenderer = null;
		_laserEndFx = null;
		_laserSorting = null;
	}

	private void OnDestroy()
	{
		DestroyLaserVisual();
	}
}
