using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GiftMachine.BepInEx;

internal static class GiftMachineVisualScale
{
	internal static void TryApply(Plant plant)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Il2CppObjectBase)(object)plant).Pointer == IntPtr.Zero || (int)plant.thePlantType != 5146)
			{
				return;
			}
			GiftMachineComponent component = ((Component)(object)plant).GetComponent<GiftMachineComponent>();
			if (component != null)
			{
				component.ApplyInstanceVisualScale();
				return;
			}
			Vector3 vector = (((int)GameAPP.theGameStatus == 4) ? Core.BundlePreviewRootLocalScale : Core.BundlePrefabRootLocalScale);
			if (vector.sqrMagnitude < 1E-10f)
			{
				vector = Vector3.one;
			}
			float num = 0.5f;
			((Component)(object)plant).transform.localScale = ((num > 0f && Mathf.Abs(num - 1f) > 0.001f) ? (vector * num) : vector);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] VisualScale: " + ex.Message);
		}
	}
}
