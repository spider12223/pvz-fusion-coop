using Il2Cpp;

// 4.0.5's SetDoom(iceDoom, action) as 4.2 DoomEffects
internal static class DoomCompat
{
	internal static Il2CppSystem.Collections.Generic.List<DoomEffect> Effects(bool iceDoom, Il2CppSystem.Action<Zombie> action)
	{
		if (!iceDoom && action == null) return null;
		var list = new Il2CppSystem.Collections.Generic.List<DoomEffect>();
		if (iceDoom) list.Add(new DoomEffect(DoomEffectType.Freeze));
		if (action != null) list.Add(new DoomEffect(action));
		return list;
	}
}
