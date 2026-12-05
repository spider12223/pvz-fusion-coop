using Il2Cpp;
using MelonLoader;
using System;

namespace VolcanicRockFume.BepInEx;

internal static class VolcanicRockFumeFxScope
{
	[ThreadStatic]
	internal static bool InVolcanicShoot;

	[ThreadStatic]
	internal static FireFume CurrentFireFume;
}
