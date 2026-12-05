using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

[BepInPlugin("salmon.doomgatlingblover", "DoomGatlingBlover", "1.0")]
public class Core : CorePlugin
{
	public override void OnGameInit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		CustomCore.RegisterCustomBanMix(UltimateDoomGatlingBlover.PlantID, (Func<bool>)(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("枕戈待旦")) && Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("核能威慑")) && Utils.EnableTravelPlant()) || Utils.IsCheat();
		}), (Action)null, (Action)null);
		UltimateDoomGatlingBlover.BuffID = ((BuffID)(CustomCore.RegisterCustomBuff("轰炸火力：究极浮空毁灭射手的子弹会寄生毁灭炸弹。究极樱桃射手的子弹附带究极浮空毁灭射手的追加效果，给予寄生毁灭炸弹的充能x5", (BuffType)1, (Func<bool>)(() => CoreTools.TravelAdvanced("枕戈待旦") && CoreTools.TravelAdvanced("核能威慑") && CoreTools.TravelUltimate("力大砖飞") && CoreTools.TravelUltimate("快速填装") && (Object)(object)TravelStore.Instance != (Object)null), 15000, (PlantType)254, 1, default(BuffBgType))));
	}

	public override void OnStart()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected I4, but got Unknown
		//IL_00d2: Expected I4, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected I4, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected I4, but got Unknown
		//IL_0183: Expected I4, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		ClassInjector.RegisterTypeInIl2Cpp<DoomGatlingBlover>();
		ClassInjector.RegisterTypeInIl2Cpp<UltimateDoomGatlingBlover>();
		ClassInjector.RegisterTypeInIl2Cpp<DoomBomb>();
		ClassInjector.RegisterTypeInIl2Cpp<DoomDoom>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "doomgatlingblover");
		CustomCore.RegisterCustomPlant<UltimateGatlingBlover, DoomGatlingBlover>((int)DoomGatlingBlover.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "DoomGatlingBloverPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "DoomGatlingBloverPreview"), new List<(int, int)> { (907, 22) }, 1.5f, 0f, 300, 300, 7.5f, 525);
		CustomCore.AddPlantAlmanacStrings((int)DoomGatlingBlover.PlantID, $"浮空毁灭射手({(int)DoomGatlingBlover.PlantID})", "毁灭爆破浮游炮，会与攻速更快的植物协同攻击提升火力\n<color=#0000FF>毁灭机枪射手同人亚种</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>融合配方：</color><color=red>毁灭机枪射手（底座）+三叶草</color>\n<color=#3D1400>转化配方：</color><color=red>铲除←→三叶草</color>\n<color=#3D1400>伤害：</color><color=red>300/1.5秒</color>\n<color=#3D1400>特性：</color><color=red>飞行</color>\n<color=#3D1400>特点：</color><color=red>①下方植物攻击间隔低于1.5秒时，自身攻击改为与其一致。\n②每8发子弹改为大毁灭菇子弹。</color>\n<color=#3D1400>词条1:</color><color=red>枕戈待旦：攻击速度+100%</color>\n<color=#3D1400>词条2:</color><color=red>核能威慑：每4发必为大毁灭菇</color>\n\n<color=#3D1400>浮空毁灭射手的家里有很多花，他喜欢养花，奔放的杜鹃，高洁的百合，坚韧的腊梅，“如你所见，这些花朵都在盛开，同一时间，就在我的家里，我喜欢他们盛开的样子，我喜欢花香充满鼻腔的感觉，我没有强制控制它们盛开，只是给了它们一个选择，它们选择为我而开，我也喜欢它们绽放自我，不论是花朵还是植物，都要有一颗勇敢坚强的心，不惧风雪，不畏挫折。”</color>");
		CustomCore.TypeMgrExtra.FlyingPlants.Add(DoomGatlingBlover.PlantID);
		CustomCore.RegisterCustomPlant<UltimateGatlingBlover, UltimateDoomGatlingBlover>((int)UltimateDoomGatlingBlover.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "UltimateDoomGatlingBloverPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateDoomGatlingBloverPreview"), new List<(int, int)> { (971, 22) }, 1.5f, 0f, 300, 300, 7.5f, 650);
		CustomCore.AddPlantAlmanacStrings((int)UltimateDoomGatlingBlover.PlantID, $"究极浮空毁灭射手({(int)UltimateDoomGatlingBlover.PlantID})", "毁灭爆破浮游炮，发射的余烬子弹会根据异常状态追加效果\n<color=#0000FF>浮空毁灭射手进阶形态</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>使用条件：</color><color=red>集齐基础形态双词条</color>\n<color=#3D1400>融合配方：</color><color=red>究极毁灭机枪射手（底座）+三叶草</color>\n<color=#3D1400>转化配方：</color><color=red>铲除←→三叶草</color>\n<color=#3D1400>伤害：</color><color=red>300/1.5秒</color>\n<color=#3D1400>特性：</color><color=red>飞行</color>\n<color=#3D1400>特点：</color><color=red>①下方植物攻击间隔低于1.5秒时，自身攻击改为与其一致。\n②发射余烬毁灭菇子弹，每8发子弹变为6倍伤害的余烬大毁灭菇子弹\n③子弹会强化余烬状态对特定状态的增益：\n寒冷状态：施加1秒冻结，使本次伤害x4\n红温状态：改为引发一次等量伤害的红温爆炸\n中毒状态：造成伤害前，追加（子弹攻击力x0.5x蒜值）的伤害</color>\n<color=#3D1400>余烬毁灭菇子弹：</color><color=red>施加余烬状态。能穿透二类防具。大型子弹会造成2次半径3格的范围伤害，仅第2次触发追击效果</color>\n<color=#3D1400>词条1:</color><color=red>枕戈待旦：攻击速度+100%</color>\n<color=#3D1400>词条2:</color><color=red>核能威慑：每4发必为大毁灭菇</color>\n<color=#3D1400>连携词条：</color><color=red>轰炸火力：究极浮空毁灭射手直击目标会挂上寄生毁灭炸弹。究极樱桃射手的子弹附带究极浮空毁灭射手的追加效果，给予寄生毁灭炸弹的充能x5</color>\n<color=#3D1400>寄生毁灭炸弹：</color><color=red>持续5秒，期间受到究极樱桃射手和究极浮空毁灭射手的伤害将等额储存在内，随后引爆，对半径3.5格的目标造成伤害并施加余烬效果，若目标死亡时将提前引爆。双方的子弹击中时携带寄生毁灭炸弹的目标会产生半径0.5格基于10%毁灭炸弹的伤害</color>\n\n<color=#3D1400>究极浮空毁灭射手是植物界的大师，他一生都在研究“炁”，“不管是植物还是僵尸，他们的身上都有不同的‘炁’，我们可以根据‘炁’所散发的颜色来判断他们的状态，他们的心情，他们的过去和未来”究极浮空毁灭射手闭上了眼睛“我们透过眼睛只能看到事物的表面，真正的世界需要我们用心去看，去观察，有的时候，闭上眼睛，才能看到事物的本相”</color>");
		CustomCore.TypeMgrExtra.FlyingPlants.Add(UltimateDoomGatlingBlover.PlantID);
		DoomBomb.bomb = Extensions.GetAsset<GameObject>(assetBundle, "DoomBomb");
		DoomBomb.bomb.AddComponent<DoomBomb>();
		Extensions.GetAsset<GameObject>(assetBundle, "Doom").AddComponent<DoomDoom>();
		CustomCore.RegisterCustomParticle(((ID)(DoomBomb.doomID)), Extensions.GetAsset<GameObject>(assetBundle, "Doom"));
		CustomCore.RegisterCustomParticle(((ID)(DoomBomb.doomSplatID)), Extensions.GetAsset<GameObject>(assetBundle, "DoomSplat"));
	}
}
