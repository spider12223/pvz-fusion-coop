using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace PresentImitater.BepInEx;

public class PresentImitater : MonoBehaviour
{
	public static int PlantID = 5084;

	private PlantType? mimickedPlantType;

	private bool hasExploded;

	public DiamondImitater plant => gameObject.GetComponent<DiamondImitater>();

	public PresentImitater(nint ptr)
		: base(ptr)
	{
	}

	public void AnimExplode()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		if (hasExploded)
		{
			return;
		}
		hasExploded = true;
		try
		{
			DiamondImitater plant = this.plant;
			if ((UnityEngine.Object)(object)plant == null)
			{
				Core.Instance?.Log.LogError("[PresentImitater] DiamondImitater 组件为空");
				return;
			}
			int thePlantRow = ((Plant)plant).thePlantRow;
			int thePlantColumn = ((Plant)plant).thePlantColumn;
			Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.transform.position : Vector3.zero);
			Vector2 vector2 = new Vector3(vector.x, vector.y);
			PlantType val;
			if (mimickedPlantType.HasValue)
			{
				val = mimickedPlantType.Value;
			}
			else if ((int)((Plant)plant).thePlantType == PlantID)
			{
				List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow).ToArray().ToList();
				list.Remove((Plant)(object)plant);
				if (list.Count <= 0)
				{
					Lawnf.SetDroppedCard(vector2, (PlantType)PlantID, 0);
					((Plant)plant).Die((Plant.DieReason)2);
					return;
				}
				val = list[0].thePlantType;
			}
			else
			{
				val = ((Plant)plant).thePlantType;
			}
			List<PlantType> upgradeTypes = GetUpgradeTypes(val);
			bool flag = PresentImitaterStar.IsStar((Plant)(object)plant);
			if (flag && upgradeTypes.Count > 0)
			{
				List<PlantType> candidates = upgradeTypes;
				if (FusionSelectWindow.TryOpen(candidates, (PlantType picked) =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					PresentImitaterStar.DropCard(vector2, picked, star: true, refundSun: false);
					PresentImitaterStar.KillMimic((Plant)(object)plant);
				}, () =>
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					PlantType type2 = candidates[UnityEngine.Random.Range(0, candidates.Count)];
					PresentImitaterStar.DropCard(vector2, type2, star: true, refundSun: false);
					PresentImitaterStar.KillMimic((Plant)(object)plant);
				}))
				{
					return;
				}
			}
			if (upgradeTypes.Count > 0)
			{
				PlantType type = upgradeTypes[UnityEngine.Random.Range(0, upgradeTypes.Count)];
				PresentImitaterStar.DropCard(vector2, type, flag, refundSun: false);
			}
			else
			{
				PresentImitaterStar.DropCard(vector2, val, flag, refundSun: true);
			}
			((Plant)plant).Die((Plant.DieReason)2);
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] AnimExplode 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void Update()
	{
		FusionSelectWindow.Tick();
	}

	[HideFromIl2Cpp]
	private List<PlantType> GetUpgradeTypes(PlantType plantType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<PlantType> list = new List<PlantType>();
		try
		{
			foreach (PlantType possibleUpgradeType in ElementUpgrade.GetPossibleUpgradeTypes(plantType, false))
			{
				if (!Lawnf.IsBasicPlant(possibleUpgradeType))
				{
					list.Add(possibleUpgradeType);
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] 获取上位植物失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return list;
	}
}
