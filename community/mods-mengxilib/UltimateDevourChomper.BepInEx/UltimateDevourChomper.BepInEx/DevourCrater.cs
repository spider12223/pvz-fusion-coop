using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal sealed class DevourCrater : MonoBehaviour
{
	private static readonly List<DevourCrater> Active = new List<DevourCrater>();

	private Board _board;

	private int _row;

	private int _col;

	private float _life;

	private int _kills;

	private DevourChomperComponent _owner;

	private const float TintRedScale = 0.26f;

	private const float TintGreenScale = 0.34f;

	private const float TintBlueScale = 0.55f;

	private const float TintBlueFloor = 0.28f;

	public DevourCrater()
		: base(ClassInjector.DerivedConstructorPointer<DevourCrater>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DevourCrater(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		Active.Add(this);
	}

	private void OnDestroy()
	{
		Active.Remove(this);
	}

	internal void Init(Board board, int col, int row, DevourChomperComponent owner)
	{
		_board = board;
		_col = col;
		_row = row;
		_owner = owner;
		_life = 90f;
		_kills = 0;
	}

	private void Update()
	{
		try
		{
			_life -= Time.deltaTime;
			if (_life <= 0f)
			{
				Core.Verbose($"[究极幽噬战神] 幽匿弹坑（行{_row}）存在 {90f}s 后消失");
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		catch
		{
		}
	}

	internal static void NotifyZombieDied(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || Active.Count == 0)
		{
			return;
		}
		float zombieX;
		int theZombieRow;
		try
		{
			zombieX = DevourCombat.GetZombieX(zombie);
			theZombieRow = zombie.theZombieRow;
		}
		catch
		{
			return;
		}
		for (int num = Active.Count - 1; num >= 0; num--)
		{
			DevourCrater devourCrater = Active[num];
			if (devourCrater == null)
			{
				Active.RemoveAt(num);
			}
			else if (devourCrater._row == theZombieRow)
			{
				float x = devourCrater.transform.position.x;
				if (!(zombieX < x))
				{
					devourCrater._kills++;
					if (devourCrater._kills >= 60)
					{
						devourCrater.Revive();
					}
				}
			}
		}
	}

	private void Revive()
	{
		bool isEnabled = true;
		try
		{
			Core.Verbose($"[究极幽噬战神] 幽匿弹坑（行{_row} 列{_col}）累计 {_kills} 只僵尸死亡 → 复活");
			if (!((UnityEngine.Object)(object)_board != null) || _col < 0 || _row < 0)
			{
				return;
			}
			ManualLogSource log;
			try
			{
				GridItem component = GetComponent<GridItem>();
				if ((UnityEngine.Object)(object)component != null)
				{
					component.Die();
				}
			}
			catch (Exception ex)
			{
				log = Core.Log;
				if (log != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 清除弹坑格失败：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			if (!((UnityEngine.Object)(object)CreatePlant.Instance.SetPlant(_col, _row, (PlantType)5252, (Plant)null, default(Vector2), false, true, (Plant)null) == null))
			{
				return;
			}
			log = Core.Log;
			if (log != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(42, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 弹坑复活：SetPlant 返回 null（列");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(_col);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 行");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(_row);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 可能仍被占用）");
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 弹坑复活失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	internal static DevourCrater Spawn(Plant plant, DevourChomperComponent owner)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return null;
		}
		int thePlantColumn = plant.thePlantColumn;
		int thePlantRow = plant.thePlantRow;
		Board board = ((Entity)plant).board;
		try
		{
			bool flag = false;
			try
			{
				flag = board.boardTag.isNight;
			}
			catch
			{
			}
			GridItemType val = (GridItemType)(flag ? 1 : 0);
			GridItem val2 = GridItem.SetGridItem(thePlantColumn, thePlantRow, val, (GraveType)0);
			if ((UnityEngine.Object)(object)val2 == null)
			{
				Core.Log?.LogWarning("[究极幽噬战神] 弹坑生成失败（SetGridItem 返回 null）");
				return null;
			}
			Crater val3 = ((Il2CppObjectBase)(object)val2).TryCast<Crater>();
			if ((UnityEngine.Object)(object)val3 == null)
			{
				Core.Log?.LogWarning("[究极幽噬战神] 弹坑生成失败（GridItem 不是 Crater）");
				return null;
			}
			try
			{
				val3.maxTimer = 90f;
				val3.existTime = 0f;
			}
			catch
			{
			}
			ApplyDeepBlueTint(((Component)(object)val3).gameObject);
			DevourCrater devourCrater = ((Component)(object)val3).gameObject.GetComponent<DevourCrater>() ?? ((Component)(object)val3).gameObject.AddComponent<DevourCrater>();
			devourCrater.Init(board, thePlantColumn, thePlantRow, owner);
			owner?.AttachCrater(devourCrater);
			Core.Verbose($"[究极幽噬战神] 幽匿弹坑已生成 列{thePlantColumn} 行{thePlantRow}（原生 Crater{(flag ? "Night" : "Day")}，寿命 {90f}s），需 {60} 只僵尸死亡复活");
			return devourCrater;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 弹坑生成异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}

	private static void ApplyDeepBlueTint(GameObject go)
	{
		try
		{
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = go.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SpriteRenderer spriteRenderer = componentsInChildren[i];
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					spriteRenderer.color = new Color(color.r * 0.26f, color.g * 0.34f, Mathf.Clamp01(color.b * 0.55f + 0.28f), color.a);
				}
			}
		}
		catch
		{
		}
	}
}
