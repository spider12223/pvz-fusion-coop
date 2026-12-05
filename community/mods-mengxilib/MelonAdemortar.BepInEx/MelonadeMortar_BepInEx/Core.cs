using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MelonadeMortar_BepInEx;

[BepInPlugin("com.melonademortar.bepinex", "冰晶金瓜迫击炮 MelonadeMortar (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("MelonadeMortar_BepInEx: 开始加载插件...");
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<MelonadeMortar>();
			LoadAndRegisterPlant();
			Log.LogInfo("MelonadeMortar_BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("MelonadeMortar_BepInEx: 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadAndRegisterPlant()
	{
		AssetBundle assetBundle = null;
		try
		{
			List<string> list = new List<string>
			{
				Application.streamingAssetsPath + "/Mods/melonademortar",
				Application.streamingAssetsPath + "/Mods/melonademortar.unity3d",
				Application.streamingAssetsPath + "/Mods/melonademortar.bundle",
				Application.dataPath + "/StreamingAssets/Mods/melonademortar",
				Application.dataPath + "/StreamingAssets/Mods/melonademortar.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/melonademortar.bundle"
			};
			try
			{
				string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "melonademortar"));
					list.Add(Path.Combine(directoryName, "melonademortar.unity3d"));
					list.Add(Path.Combine(directoryName, "melonademortar.bundle"));
				}
			}
			catch
			{
			}
			try
			{
				string text = "D:\\Web\\二创\\插件项目Code\\自己二创\\MelonAdemortar\\melonademortar";
				if (File.Exists(text))
				{
					list.Insert(0, text);
				}
			}
			catch
			{
			}
			foreach (string item in list.Distinct())
			{
				try
				{
					if (File.Exists(item))
					{
						ManualLogSource log = Log;
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("MelonadeMortar_BepInEx: 尝试从文件加载资源包: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item);
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						assetBundle = AssetBundle.LoadFromFile(item);
						if (assetBundle != null)
						{
							break;
						}
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log2 = Log;
					bool isEnabled2 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(34, 2, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("MelonadeMortar_BepInEx: 资源包加载失败 ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(item);
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(": ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(ex.Message);
					}
					log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("MelonadeMortar_BepInEx: 文件加载过程异常: ");
				bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
		}
		if (assetBundle == null)
		{
			Log.LogInfo("MelonadeMortar_BepInEx: 尝试从嵌入资源加载资源包 melonademortar");
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "melonademortar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex3)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("MelonadeMortar_BepInEx: 嵌入资源加载异常: ");
					bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(ex3.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("MelonadeMortar_BepInEx: 无法加载资源包 melonademortar。请确认：\n1) 文件放置于 游戏目录/PlantsVsZombiesRH_Data/StreamingAssets/Mods/ 下；\n2) 文件名为 melonademortar（无扩展名）或 .unity3d/.bundle；\n3) 若使用内嵌，请将文件作为 EmbeddedResource；");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			foreach (string allAssetName in assetBundle.GetAllAssetNames())
			{
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("MelonadeMortar_BepInEx: 资源包包含: ");
					bepInExInfoLogInterpolatedStringHandler5.AppendFormatted(allAssetName);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			string[] array = new string[5] { "MelonadeMortarPrefab", "melonademortarprefab", "MelonadeMortarPrefab.prefab", "melonademortarprefab.prefab", "assets/melonademortar/melonademortarprefab.prefab" };
			string[] array2 = new string[5] { "MelonadeMortarPreview", "melonademortarpreview", "MelonadeMortarPreview.prefab", "melonademortarpreview.prefab", "assets/melonademortar/melonademortarpreview.prefab" };
			string[] array3 = array;
			foreach (string name in array3)
			{
				try
				{
					gameObject = assetBundle.GetAsset<GameObject>(name);
					if (gameObject != null)
					{
						break;
					}
				}
				catch
				{
				}
			}
			array3 = array2;
			foreach (string name2 in array3)
			{
				try
				{
					gameObject2 = assetBundle.GetAsset<GameObject>(name2);
					if (gameObject2 != null)
					{
						break;
					}
				}
				catch
				{
				}
			}
			if (gameObject == null || gameObject2 == null)
			{
				foreach (UnityEngine.Object item2 in assetBundle.LoadAllAssets())
				{
					GameObject gameObject3 = item2.TryCast<GameObject>();
					if (gameObject3 == null)
					{
						continue;
					}
					string text2 = gameObject3.name.ToLower();
					if (gameObject == null && (text2.Contains("prefab") || text2.Contains("melonademortar")) && !text2.Contains("preview"))
					{
						gameObject = gameObject3.Cast<GameObject>();
						ManualLogSource log6 = Log;
						bool isEnabled6 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler6 = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled6);
						if (isEnabled6)
						{
							bepInExInfoLogInterpolatedStringHandler6.AppendLiteral("MelonadeMortar_BepInEx: 找到 Prefab: ");
							bepInExInfoLogInterpolatedStringHandler6.AppendFormatted(gameObject3.name);
						}
						log6.LogInfo(bepInExInfoLogInterpolatedStringHandler6);
					}
					if (gameObject2 == null && text2.Contains("preview"))
					{
						gameObject2 = gameObject3.Cast<GameObject>();
						ManualLogSource log7 = Log;
						bool isEnabled7 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler7 = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled7);
						if (isEnabled7)
						{
							bepInExInfoLogInterpolatedStringHandler7.AppendLiteral("MelonadeMortar_BepInEx: 找到 Preview: ");
							bepInExInfoLogInterpolatedStringHandler7.AppendFormatted(gameObject3.name);
						}
						log7.LogInfo(bepInExInfoLogInterpolatedStringHandler7);
					}
				}
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log8 = Log;
			bool isEnabled8 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler8 = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled8);
			if (isEnabled8)
			{
				bepInExInfoLogInterpolatedStringHandler8.AppendLiteral("MelonadeMortar_BepInEx: 列举/加载资源时异常: ");
				bepInExInfoLogInterpolatedStringHandler8.AppendFormatted(ex4.Message);
			}
			log8.LogInfo(bepInExInfoLogInterpolatedStringHandler8);
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("MelonadeMortar_BepInEx: 预制体或预览加载失败（MelonadeMortarPrefab / MelonadeMortarPreview）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1142, 1106),
			(1106, 1142)
		};
		CustomCore.RegisterCustomPlant<Thrower, MelonadeMortar>(264, gameObject, gameObject2, fusions, 1f, 0f, 40, 300, 50f, 850);
		CustomCore.AddPlantAlmanacStrings(264, "冰晶金瓜迫击炮(264)", "作者：梧萱梦汐X（重制）\n\n发射金瓜和极地冰豆\n\n<color=#3D1400>伤害：</color><color=red>40*4/1秒+140*4/3秒</color>\n<color=#3D1400>特点：</color><color=red> 向前方不断发射金瓜与极冰豆</color>\n<color=#3D1400>融合配方：</color><color=red>金瓜+寒冰机枪射手</color>\n<color=#3D1400>可用词条：</color>\n<color=#3D1400>词条1</color><color=red>快速重装：水平和垂直攻击的间隔时间分别为0.5秒，而非3秒和1秒</color>\n<color=#3D1400>词条2</color><color=red>冰点之下：冰晶金瓜迫击炮的大招能立即杀死生命值低于1200的僵尸，且每10秒自动释放一次大招</color>\n\n<color=#3D1400> \"冰晶与金瓜的融合得意之作\"融合研究员如此说道，\"谁能拒绝一曲金盏和寒冰的摇滚乐章呢？\"</color>\n");
		MelonadeMortar.buff1 = CustomCore.RegisterCustomBuff("快速重装：水平和垂直攻击的间隔时间分别为0.5秒，而非3秒和1秒", (BuffType)1, () => Board.Instance.ObjectExist<MelonadeMortar>(), 0, (PlantType)264, 1, 0);
		MelonadeMortar.buff2 = CustomCore.RegisterCustomBuff("冰点之下：冰晶金瓜迫击炮的大招能立即杀死生命值低于1200的僵尸，且每10秒自动释放一次大招", (BuffType)1, () => Board.Instance.ObjectExist<MelonadeMortar>(), 0, (PlantType)264, 1, 0);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)264);
		CustomCore.RegisterSuperSkill(264, (Plant _) => 4000, (Plant plant) =>
		{
			if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && Lawnf.GetAllZombies(false) != null)
			{
				Transform transform = ((Component)(object)plant).transform.Find("Cannon");
				Transform transform2 = ((transform != null) ? transform.Find("Shoot") : null);
				Vector2 vector = ((transform2 != null) ? transform2.position : ((Component)(object)plant).transform.position);
				List<Zombie> list2 = new List<Zombie>();
				foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
				{
					if (!((UnityEngine.Object)(object)allZombie == null) && !allZombie.beforeDying && !allZombie.isMindControlled && !(((Component)(object)allZombie).gameObject == null) && ((Component)(object)allZombie).gameObject.activeInHierarchy && allZombie.theHealth > 0)
					{
						list2.Add(allZombie);
					}
				}
				bool flag = MelonadeMortar.buff2 != -1 && Lawnf.TravelAdvanced((AdvBuff)MelonadeMortar.buff2);
				if (flag)
				{
					foreach (Zombie item3 in list2)
					{
						if (!((UnityEngine.Object)(object)item3 == null) && !item3.beforeDying && (float)item3.theHealth <= 1200f)
						{
							item3.Die(1);
						}
					}
					list2 = list2.Where((Zombie z) => (UnityEngine.Object)(object)z != null && !z.beforeDying && z.theHealth > 0).ToList();
				}
				for (int num = 0; num < 9; num++)
				{
					Zombie val = ((list2.Count > 0) ? list2[num % list2.Count] : null);
					int num2 = (((UnityEngine.Object)(object)val != null) ? val.theZombieRow : plant.thePlantRow);
					Bullet val2 = ((Component)(object)((Entity)plant).board).GetComponent<CreateBullet>().SetBullet(vector.x, vector.y, num2, (BulletType)83, (BulletMoveWay)9, false);
					if (!((UnityEngine.Object)(object)val2 == null))
					{
						val2.Damage = 2000;
						val2.from = plant;
						val2.targetPlant = plant;
						if ((UnityEngine.Object)(object)val != null && ((Component)(object)val).transform != null)
						{
							Vector2 cannonPos = ((Component)(object)val).transform.position;
							val2.targetZombie = val;
							val2.cannonPos = cannonPos;
							float b = 1.2f + 0.05f * (float)num;
							b = Mathf.Max(0.6f, b);
							float num3 = 3.5f;
							float num4 = cannonPos.x - vector.x;
							float num5 = cannonPos.y - vector.y;
							float x = num4 / b;
							float y = (num5 + 0.5f * num3 * b * b) / b;
							val2.velocity = new Vector2(x, val2.velocity.y);
							val2.velocity = new Vector2(val2.velocity.x, y);
							val2.acceleration = new Vector2(val2.acceleration.x, 0f - num3);
							if (val2.rb != null)
							{
								val2.rb.velocity = new Vector2(x, y);
							}
						}
						else
						{
							val2.velocity = new Vector2(8f, val2.velocity.y);
							val2.velocity = new Vector2(val2.velocity.x, 4f);
							val2.acceleration = new Vector2(val2.acceleration.x, -3f);
							if (val2.rb != null)
							{
								val2.rb.velocity = new Vector2(8f, 4f);
							}
						}
						if (flag)
						{
							val2.theStatus = (BulletStatus)2;
						}
					}
				}
			}
		});
	}
}
