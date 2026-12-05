using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace PuffHypnoSuperGatling.BepInEx;

[BepInPlugin("salmon.puffhypnosupergatling", "PuffHypnoSuperGatling", "1.0")]
public class Core : CorePlugin
{
	public override void OnStart()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puffhypnosupergatling");
		CustomCore.RegisterCustomParticle((ParticleType)Bullet_puffHypnoPea.ParticleID, Extensions.GetAsset<GameObject>(assetBundle, "PuffHypnoPeaSplat"));
		CustomCore.RegisterCustomBullet<Bullet_puffPea, Bullet_puffHypnoPea>((BulletType)Bullet_puffHypnoPea.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_puffHypnoPea"));
		CustomCore.RegisterCustomBullet<Bullet_firePea, Bullet_puffHypnoPea_fire>((BulletType)Bullet_puffHypnoPea_fire.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_puffHypnoPea_fire"));
		CustomCore.RegisterCustomPlant<SuperGatling, PuffHypnoSuperGatling>(PuffHypnoSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuffHypnoSuperGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuffHypnoSuperGatlingPreview"), new List<(int, int)>
		{
			(1907, 8),
			(6, 1292),
			(1022, 1168)
		}, 1.5f, 0f, 30, 300, 0f, 275);
		CustomCore.AddPlantAlmanacStrings(PuffHypnoSuperGatling.PlantID, $"超级魅惑小喷菇机枪射手({PuffHypnoSuperGatling.PlantID})", "一次发射六颗小魅惑豌豆，有概率一次性发射大量小魅惑豌豆\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>30x6/1.5秒</color>\n<color=#3D1400>特点：</color><color=red>①每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发魅惑小豌豆\n②杀死僵尸时，召唤一个植物方的迷你魅惑豌豆射手僵尸</color>\n<color=#3D1400>迷你魅惑豌豆射手僵尸：</color><color=red>韧性135。每1.5秒发射一个伤害为20的魅惑豌豆</color>\n<color=#3D1400>融合配方：</color><color=red>小喷菇（底座）+超级机枪射手+魅惑菇</color>\n\n<color=#3D1400>“如果你魅惑了一千种僵尸，你就会发现，这个世界上，压根没有素食的僵尸，”超级魅惑机枪小喷菇扶了下眼镜“研究发现，僵尸大都是依据自身的生存本能在行动，不管在它对面的是植物还是其它僵尸，只要是挡到它的，它都会慢慢吃掉，这样的生存本能并非饥饿，而是像底层代码一样，印刻在了僵尸的意识里边，”超级魅惑机枪小喷菇继续说道“但是在他们的意识不是不是单一的，更像是一种参杂体，而我们正在做的，就是让它的另外一个意识占据身体，并服务于我们，”</color>");
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)PuffHypnoSuperGatling.PlantID);
	}
}
