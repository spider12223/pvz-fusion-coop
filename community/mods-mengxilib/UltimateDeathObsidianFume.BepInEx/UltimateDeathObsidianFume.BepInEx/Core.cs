using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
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

namespace UltimateDeathObsidianFume.BepInEx;

[BepInPlugin("udeath.obsidian.fume", "UltimateDeathObsidianFume", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 1665;

	internal static ManualLogSource InstanceLog;

	internal static int BuffOminous = -1;

	internal static int BuffDecay = -1;

	public override void Load()
	{
		InstanceLog = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateDeathObsidianFumePlant>();
		ClassInjector.RegisterTypeInIl2Cpp<ZombieDecayStatus>();
		ClassInjector.RegisterTypeInIl2Cpp<DoomOnDeath>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatedeathobsidianfume" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateDeathObsidianFumePrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateDeathObsidianFumePreview");
		List<(int, int)> fusions = new List<(int, int)>
		{
			(904, 1317),
			(1317, 904)
		};
		CustomCore.RegisterCustomPlant<UltimateFume, UltimateDeathObsidianFumePlant>(1665, asset, asset2, fusions, 0.5f, 0f, 600, 8000, 30f, 900);
		CustomCore.AddPlantAlmanacStrings(1665, $"终极冥渡黑曜石大喷菇({1665})", "<color=#3D1400>身负黑曜石与腐烂物质的死神，通过伤害魅惑僵尸有概率对全场僵尸造成百分比最大生命值伤害</color>\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、NVAT</color>\n<color=#3D1400>韧性：</color><color=#FF0000>8000</color>\n<color=#3D1400>伤害：</color><color=#FF0000>600/0.5秒</color>\n\n<color=#3D1400>特点：</color>\n<color=#FF0000>① 攻击无限穿透，不赋予冻结值，附带轻微击退，并为僵尸附加1层“衰亡”。</color>\n<color=#FF0000>② 对于衰亡层数大于50或韧性低于50%的僵尸必定魅惑，然后在被魅惑僵尸的位置分别制造一次毁灭菇效果与一次火爆辣椒效果，并将被魅惑的僵尸转化为一个寒冰高坚果雪爪僵尸与一个魅惑黑曜石小鬼僵尸，并使其死亡或离场时释放毁灭菇效果。</color>\n<color=#FF0000>③ 攻击会对魅惑僵尸造成10%韧性的伤害，不会击退或附加衰亡，对魅惑僵尸造成伤害时有5%概率对全场僵尸造成5%最大生命值伤害（无视减伤）。</color>\n<color=#FF0000>④ 对于无法魅惑的僵尸，衰亡层数大于僵尸的（当前韧性÷600）且不低于100层时，使得僵尸受到即死效果。</color>\n\n<color=#3D1400>合成配方：</color><color=#FF0000>究极大喷菇 + 毁灭辣椒</color>\n\n<color=#3D1400>词条一：</color><color=#FF0000>不祥之兆：攻击频率×3</color>\n<color=#3D1400>词条二：</color><color=#FF0000>衰变凋零：对魅惑僵尸造成伤害时有5%概率对全场僵尸造成10%最大生命值伤害</color>\n\n<color=#3D1400>传说冥河里曾栖息着一条身躯无比庞大的巨蛇，终极冥渡黑曜石大喷菇斩下了它的头颅，并用巨蛇的血液做成了他理发店里的秘制发胶——他那看似飘逸实则动都不动的头发，就是他的代表作。</color>");
		BuffOminous = RegisterCustomBuffWithReflection("不祥之兆：攻击频率×3", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<UltimateDeathObsidianFumePlant>(), 0, "#6B2CFF", (PlantType)1665, 1, (BuffBgType)1, 0, 431001);
		BuffDecay = RegisterCustomBuffWithReflection("衰变凋零：对魅惑僵尸造成伤害时有5%概率对全场僵尸造成10%最大生命值伤害", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<UltimateDeathObsidianFumePlant>(), 0, "#A200FF", (PlantType)1665, 1, (BuffBgType)1, 0, 431002);
	}

	private int RegisterCustomBuffWithReflection(string text, BuffType buffType, Func<bool> canUnlock, int cost, string color, PlantType plantType, int level, BuffBgType bgType, int zombieType, int buffID)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			MethodInfo methodInfo = (from x in (from m in (from m in typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public)
						where m.Name == "RegisterCustomBuff"
						select m).ToList()
					select new
					{
						Method = m,
						Params = m.GetParameters()
					} into x
					where x.Params.Length >= 5 && x.Params[0].ParameterType == typeof(string)
					select x).OrderByDescending(item =>
				{
					int num5 = 0;
					ParameterInfo[] array2 = item.Params;
					foreach (ParameterInfo obj2 in array2)
					{
						string text3 = (obj2.Name ?? string.Empty).ToLowerInvariant();
						if (text3.Contains("buff") && text3.Contains("id"))
						{
							num5 += 5;
						}
						if (text3.Contains("level"))
						{
							num5 += 3;
						}
						if (text3.Contains("cost"))
						{
							num5 += 3;
						}
						if (text3.Contains("zombie"))
						{
							num5 += 3;
						}
						if (text3.Contains("bg"))
						{
							num5 += 2;
						}
						if (obj2.ParameterType == typeof(BuffType))
						{
							num5 += 2;
						}
						if (obj2.ParameterType == typeof(Func<bool>))
						{
							num5 += 2;
						}
						if (obj2.ParameterType == typeof(PlantType))
						{
							num5++;
						}
					}
					return num5;
				})
				select x.Method).FirstOrDefault();
			if (methodInfo == null)
			{
				Log.LogWarning("[终极冥渡黑曜石大喷菇] 无法找到兼容的 RegisterCustomBuff 方法，词条功能将不可用");
				return -1;
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			object[] array = new object[parameters.Length];
			int num = 0;
			for (int num2 = 0; num2 < parameters.Length; num2++)
			{
				ParameterInfo obj = parameters[num2];
				Type parameterType = obj.ParameterType;
				string text2 = (obj.Name ?? string.Empty).ToLowerInvariant();
				if (parameterType == typeof(string))
				{
					array[num2] = (text2.Contains("color") ? color : text);
				}
				else if (parameterType == typeof(BuffType))
				{
					array[num2] = buffType;
				}
				else if (parameterType == typeof(Func<bool>))
				{
					array[num2] = canUnlock;
				}
				else if (parameterType == typeof(int))
				{
					if (text2.Contains("cost"))
					{
						array[num2] = cost;
					}
					else if (text2.Contains("level"))
					{
						array[num2] = level;
					}
					else if ((text2.Contains("buff") && text2.Contains("id")) || text2 == "id")
					{
						array[num2] = buffID;
					}
					else
					{
						array[num2] = -1;
					}
				}
				else if (parameterType == typeof(bool))
				{
					array[num2] = false;
				}
				else if (parameterType == typeof(PlantType))
				{
					array[num2] = plantType;
					num++;
				}
				else if (parameterType.IsEnum)
				{
					if (text2.Contains("zombie"))
					{
						array[num2] = Enum.ToObject(parameterType, zombieType);
					}
					else if (text2.Contains("bg"))
					{
						array[num2] = Enum.ToObject(parameterType, (int)bgType);
					}
					else
					{
						array[num2] = Enum.ToObject(parameterType, 0);
					}
				}
				else
				{
					array[num2] = (parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null);
				}
			}
			if (buffID > 0 && !array.OfType<int>().Contains(buffID))
			{
				for (int num3 = parameters.Length - 1; num3 >= 0; num3--)
				{
					if (parameters[num3].ParameterType == typeof(int))
					{
						array[num3] = buffID;
						break;
					}
				}
			}
			if (methodInfo.Invoke(null, array) is int num4)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极冥渡黑曜石大喷菇] 词条注册成功，ID: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num4);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				return num4;
			}
			Log.LogWarning("[终极冥渡黑曜石大喷菇] 词条注册返回非整数ID，视为失败");
			return -1;
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[终极冥渡黑曜石大喷菇] 注册词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(19, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[终极冥渡黑曜石大喷菇] 异常类型: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			return -1;
		}
	}
}
