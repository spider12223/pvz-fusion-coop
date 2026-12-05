using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace TrebleSunflower.BepInEx;

public class TrebleSunflowerComponent : MonoBehaviour
{
	private SunFlower Plant => gameObject.GetComponent<SunFlower>();

	public TrebleSunflowerComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public TrebleSunflowerComponent()
		: base(ClassInjector.DerivedConstructorPointer<TrebleSunflowerComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	private void Awake()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)Plant == null) && (int)((Plant)Plant).thePlantType != 1827)
		{
			((Plant)Plant).thePlantType = (PlantType)1827;
		}
	}
}
