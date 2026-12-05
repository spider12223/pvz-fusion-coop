using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperDiamondNut.BepInEx;

[HarmonyPatch(typeof(SuperSunNut), "TakeDamage")]
public static class SuperSunNutPatch
{
	public static MethodInfo TakeDamage => typeof(Plant).GetMethod("TakeDamage");

	[HarmonyPrefix]
	public unsafe static bool PreTakeDamage(SuperSunNut __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 161)
		{
			int num = (Lawnf.TravelAdvanced((AdvBuff)5) ? 10 : 50);
			CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 34, 0, default(Vector3), false);
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)__instance);
			IntPtr* ptr = stackalloc IntPtr[2];
			*ptr = (nint)(&num);
			int num2 = 0;
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &num2;
			Unsafe.SkipInit<IntPtr>(out var value);
			IL2CPP.il2cpp_runtime_invoke((IntPtr)typeof(Plant).GetField("NativeMethodInfoPtr_TakeDamage_Public_Virtual_New_Void_Int32_Int32_0", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)__instance), (void**)ptr, ref value);
			Il2CppException.RaiseExceptionIfNecessary(value);
			((Plant)__instance).ReplaceSprite();
			return false;
		}
		return true;
	}
}
