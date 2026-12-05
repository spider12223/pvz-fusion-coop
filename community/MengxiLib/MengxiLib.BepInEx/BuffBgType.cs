using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader;

public struct BuffBgType
{
	public int BgType;
	public static BuffBgType Day = new BuffBgType(0);
	public static BuffBgType Night = new BuffBgType(1);
	public static BuffBgType Pool = new BuffBgType(2);
	public BuffBgType() { BgType = 0; }
	public BuffBgType(int bgType) { BgType = bgType; }
	public static implicit operator int(BuffBgType bgType) => bgType.BgType;
	public static implicit operator BuffBgType(int bgType) => new BuffBgType(bgType);
	public BuffBgType(TravelBuffOptionButton.BgType bgType) { BgType = (int)bgType; }
	public static implicit operator TravelBuffOptionButton.BgType(BuffBgType bgType) => (TravelBuffOptionButton.BgType)bgType.BgType;
	public static implicit operator BuffBgType(TravelBuffOptionButton.BgType bgType) => new BuffBgType(bgType);
	public BuffBgType(TravelStoreWindow.BgType bgType) { BgType = (int)bgType; }
	public static implicit operator TravelStoreWindow.BgType(BuffBgType bgType) => (TravelStoreWindow.BgType)bgType.BgType;
	public static implicit operator BuffBgType(TravelStoreWindow.BgType bgType) => new BuffBgType(bgType);
}
