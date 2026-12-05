using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using BepInEx;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

[BepInPlugin("salmon.ultimatecornfume", "UltimateCornFume", "1.0")]
public class Core : CorePlugin
{
	public override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		AssetBundle assetBundle = CustomCore.GetAssetBundle(Tools.GetAssembly(), "ultimatecornfume");
		CustomCore.RegisterCustomPlant<CornFume, UltimateCornFume>(((ID)(UltimateCornFume.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "UltimateCornFumePrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateCornFumePreview"), new List<(int, int)>
		{
			(970, 7),
			(7, 970)
		}, 2f, 0f, 100, 300, 7.5f, 350);
		CustomCore.AddPlantAlmanacStrings(((ID)(UltimateCornFume.PlantID)), "窝油帝菇", "黏糊糊的黄油蘑菇，令大范围僵尸感受“醍醐灌顶”\n<color=#0000FF>窝油帝刺同人亚种</color>\n\n<color=#3D1400>使用条件：</color><color=red>旅行模式</color>\n<color=#3D1400>贴图作者：@屑红leong、@林秋-AutumnLin</color>\n<color=#3D1400>转化配方：</color><color=red>大喷菇←→地刺</color>\n<color=#3D1400>伤害：</color><color=red>100</color>\n<color=#3D1400>攻击范围：</color><color=red>本行及邻行半径3.7格内</color>\n<color=#3D1400>特点：</color><color=red>①自动索敌，受伤或僵尸在攻击范围内时，攻击一次\n②攻击时，损失30血量，并对周围每个僵尸各投射1个黄油，使其定身4秒，若血量低于15%时则不再攻击\n③血量低于1倍韧性且无攻击行为1秒后，每1秒，回复3%韧性的血量\n④攻击时有25%概率投射黄油窝瓜，对周围的目标施加4秒定身，随后向最近的僵尸跳跃最远1.5格后落地，对压到的每个僵尸施加1秒定身，弹跳6次后消失</color>\n<color=#3D1400>词条1:</color><color=red>尸愁之路II：攻击时固定损失的韧性减至10</color>\n<color=#3D1400>词条2:</color><color=red>滑滑梯：待机回复的韧性x3，黄油窝瓜攻击僵尸时对免疫黄油定身的非车类僵尸强制定身1秒</color>\n\n<color=#3D1400>黄油帝菇不喜欢别人叫他大叔，刚上植物高中的黄油帝菇，年纪轻轻就“一把年纪”，“太糟糕了，和我一起到校的老师问我教务处在哪里，我才第一天到学校！”黄油帝菇气呼呼的，像是一个充满气的气球！</color>");
		CustomCore.RegisterCustomBullet<Bullet_butter>(((ID)(UltimateCornFume.BulletID)), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_superCornSquash"));
		CustomCore.AddFusion(970, ((ID)(UltimateCornFume.PlantID)), 17);
	}
}
