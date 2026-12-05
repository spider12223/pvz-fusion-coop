using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace NullNut.BepInEx;

public class NullNut : MonoBehaviour
{
	public static int PlantID = 1919;

	public WallNut plant => ((Component)this).gameObject.GetComponent<WallNut>();

	public NullNut()
		: base(ClassInjector.DerivedConstructorPointer<NullNut>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public NullNut(nint i)
		: base(i)
	{
	}
}
