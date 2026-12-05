using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace PuffUltimateGatling.BepInEx;

[BepInPlugin("salmon.puffultimategatling", "PuffUltimateGatling", "1.0")]
public class Core : CorePlugin
{
	public override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected I4, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected I4, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected I4, but got Unknown
		//IL_0149: Expected I4, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<PuffUltimateGatling>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_puffSuperCherry>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puffultimategatling");
		CustomCore.RegisterCustomPlant<UltimateGatling, PuffUltimateGatling>((int)PuffUltimateGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateGatlingPreview"), new List<(int, int)> { (6, 901) }, 1.5f, 0f, 200, 300, 7.5f, 950);
		CustomCore.RegisterCustomPlantSkin<UltimateGatling, PuffUltimateGatling>((int)PuffUltimateGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateGatlingPrefabSkin"), Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateGatlingPreviewSkin"), new List<(int, int)> { (6, 901) }, 1.5f, 0f, 200, 300, 7.5f, 950, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.RegisterCustomBullet<Bullet_superCherry, Bullet_puffSuperCherry>((BulletType)PuffUltimateGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_puffSuperCherry"));
		CustomCore.AddPlantAlmanacStrings((int)PuffUltimateGatling.PlantID, $"究极小樱桃射手({(int)PuffUltimateGatling.PlantID})", "每轮发射四颗小型爆炸樱桃子弹，对于缩小的僵尸威力加倍。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>融合配方：</color><color=red>小喷菇（底座）+究极樱桃射手</color>\n<color=#3D1400>伤害：</color><color=red>200x4/1.5秒</color>\n<color=#3D1400>特性：</color><color=red>低矮，可密植</color>\n<color=#3D1400>特点：</color><color=red>①免疫樱桃爆炸伤害。\n②发射迷你爆炸樱桃，造成半径0.5格无衰减溅射，对缩小的僵尸伤害x2。</color>\n<color=#3D1400>词条1:</color><color=red>力大砖飞：植物方的樱桃爆炸伤害x3（樱桃炸弹除外）</color>\n<color=#3D1400>词条2:</color><color=red>快速填装：攻击间隔减半</color>\n<color=#3D1400>连携词条:</color><color=red>火力全开：究极小樱桃射手攻击时发射三行等量子弹，上下子弹将以正余弦函数轨迹飞行，子弹直击或溅射会使僵尸的体型缩小</color>\n\n<color=#3D1400>“我参加过冷笑话大赛，还拿到过第一名！”究极小樱桃射手喜欢讲冷笑话，他想逗其他人开心，但是没人听他讲话，他看起来就像一个暴躁的樱桃，浑身写着生人勿近，实际上他去参加的冷笑话大赛，没有观众，也没有给他颁奖的主持人……</color>");
		CustomCore.TypeMgrExtra.IsPuff.Add(PuffUltimateGatling.PlantID);
	}
}
