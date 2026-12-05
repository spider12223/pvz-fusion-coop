using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[BepInPlugin("salmon.megasupergatling", "MegaSuperGatling", "1.0")]
public class Core : CorePlugin
{
	public static List<BulletType> SuperGatlingBullet = new List<BulletType>
	{
		(BulletType)0,
		(BulletType)15,
		(BulletType)97,
		(BulletType)17,
		(BulletType)206,
		(BulletType)26,
		(BulletType)110,
		(BulletType)27,
		(BulletType)87,
		(BulletType)107,
		(BulletType)25,
		(BulletType)205,
		(BulletType)154,
		(BulletType)124,
		(BulletType)153,
		(BulletType)175,
		(BulletType)177
	};

	public static BuffID BuffID = ((BuffID)(-1));

	public override void OnStart()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		BuffID = ((BuffID)(CustomCore.RegisterCustomBuff("五阶升级：超级机枪射手系列的攻击力x10，其效果大幅加强", (BuffType)1, (Func<bool>)(() => (GameExtensions.ObjectExist<SuperSnowGatling>(Board.Instance) || GameExtensions.ObjectExist<SuperThreeGatling>(Board.Instance)) && (Object)(object)TravelStore.Instance != (Object)null), 15000, (PlantType)1168, 1, default(BuffBgType))));
	}

	static Core()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
	}
}
