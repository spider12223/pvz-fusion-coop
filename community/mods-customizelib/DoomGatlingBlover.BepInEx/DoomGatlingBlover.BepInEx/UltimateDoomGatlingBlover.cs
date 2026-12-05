using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;

namespace DoomGatlingBlover.BepInEx;

public class UltimateDoomGatlingBlover : DoomGatlingBlover
{
	public new static PlantType PlantID = (PlantType)1963;

	public static BuffID BuffID = ((BuffID)(-1));

	public override BulletType GetNormalBulletType()
	{
		return (BulletType)194;
	}

	public override BulletType GetBigBulletType()
	{
		return (BulletType)195;
	}

	static UltimateDoomGatlingBlover()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
