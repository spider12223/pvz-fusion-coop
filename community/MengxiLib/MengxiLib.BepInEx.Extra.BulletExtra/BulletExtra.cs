using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Extra.BulletExtra;

public static class BulletExtra
{
	private enum FilterID
	{
		Any = 17500
	}

	private static readonly Lazy<BulletHitFilter> anyFilter = new Lazy<BulletHitFilter>(() =>
	{
		CustomCore.RegisterCustomBulletHitFilter((BulletHitFilter)17500, (Zombie _) => true);
		return (BulletHitFilter)17500;
	});

	public static BulletHitFilter AnyFilter
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return anyFilter.Value;
		}
	}
}
