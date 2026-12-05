using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Networking;

namespace StarSwordKnight;

[BepInPlugin("xingchen.swordknight", "邪剑仙", "3.1")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(GameAPP), "LoadResources")]
	public static class LoadResourcesFix
	{
		[HarmonyPostfix]
		public static void Postfix()
		{
			try
			{
				UpgradePrefab();
			}
			catch (Exception ex)
			{
				Err("[邪剑仙] LoadResourcesFix: " + ex.Message);
			}
		}
	}

	public const int PlantID = 2100;

	public const int BasePlantID = 249;

	public const int SunCost = 400;

	public static Core Instance;

	public static bool Registered;

	public static Sprite OurSprite;

	public static Sprite BodySprite;

	public static Texture2D HairLeftTex;

	public static Texture2D HuluTex;

	public static Texture2D YupeiTex;

	public static Texture2D JianTex;

	public static Texture2D JianqiaoTex;

	public static Texture2D JianSheathTex;

	public static Texture2D JianLightTex;

	public static Texture2D EnergyTex;

	public static AudioClip SlashClip;

	private static FieldInfo _plantDataField;

	private static AudioSource[] _slashSources;

	private static int _slashIdx;

	public override void Load()
	{
		Instance = this;
		Console.OutputEncoding = Encoding.UTF8;
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] Harmony失败: " + ex.Message);
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<StarSwordKnightBehaviour>();
		}
		catch (Exception ex2)
		{
			Err("[邪剑仙] 类型注册失败: " + ex2.Message);
		}
		OurSprite = LoadEmbeddedSprite("star_full.png", new Vector2(0.5f, 0.5f), 100f);
		BodySprite = LoadEmbeddedSprite("body.png", new Vector2(0.5f, 0.5f), 100f);
		HairLeftTex = LoadEmbeddedTexture("hair_left.png");
		HuluTex = LoadEmbeddedTexture("hulu.png");
		YupeiTex = LoadEmbeddedTexture("yupei.png");
		JianTex = LoadEmbeddedTexture("jian.png");
		JianqiaoTex = LoadEmbeddedTexture("jianqiao.png");
		JianSheathTex = LoadEmbeddedTexture("jian_sheath.png");
		JianLightTex = LoadEmbeddedTexture("jian_light.png");
		EnergyTex = LoadEmbeddedTexture("energy_blast.png");
		if (!ClassInjector.IsTypeRegisteredInIl2Cpp<RegisterWaiter>())
			ClassInjector.RegisterTypeInIl2Cpp<RegisterWaiter>();
		var go = new GameObject(typeof(RegisterWaiter).Name);
		UnityEngine.Object.DontDestroyOnLoad(go);
		go.hideFlags = HideFlags.HideAndDontSave;
		go.AddComponent<RegisterWaiter>();
	}

	public static void Info(string msg)
	{
		Instance?.Log?.LogInfo(msg);
	}

	public static void Err(string msg)
	{
		Instance?.Log?.LogError(msg);
	}

	private static void InjectPlantDataToManager(PlantType pt, PlantDataManager.PlantData pdata)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_plantDataField == null)
			{
				Type typeFromHandle = typeof(PlantDataManager);
				_plantDataField = typeFromHandle.GetField("PlantData_Modified", BindingFlags.Static | BindingFlags.NonPublic);
				if (_plantDataField == null)
				{
					_plantDataField = typeFromHandle.GetField("PlantData_Default", BindingFlags.Static | BindingFlags.NonPublic);
				}
			}
			if (!(_plantDataField == null) && _plantDataField.GetValue(null) is Il2CppSystem.Collections.Generic.Dictionary<PlantType, PlantDataManager.PlantData> dictionary && !dictionary.ContainsKey(pt))
			{
				dictionary.Add(pt, pdata);
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 注入植物数据失败: " + ex.Message);
		}
	}

	public static void UpgradePrefab()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (Registered)
			{
				return;
			}
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager == null || resourcesManager.plantPrefabs == null || !resourcesManager.plantPrefabs.ContainsKey((PlantType)249))
			{
				Err("[邪剑仙] 249还没准备好");
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(resourcesManager.plantPrefabs[(PlantType)249]);
			ExportOriginalParts();
			gameObject.name = "StarSwordKnightPrefab";
			gameObject.tag = "Plant";
			gameObject.transform.position = new Vector3(0f, -5000f, 0f);
			SwordStarfruit component = gameObject.GetComponent<SwordStarfruit>();
			if ((UnityEngine.Object)(object)component != null)
			{
				((Plant)component).thePlantType = (PlantType)2100;
				((Behaviour)(object)component).enabled = false;
			}
			Shooter component2 = gameObject.GetComponent<Shooter>();
			if ((UnityEngine.Object)(object)component2 != null)
			{
				((Behaviour)(object)component2).enabled = false;
			}
			if (gameObject.GetComponent<StarSwordKnightBehaviour>() == null)
			{
				gameObject.AddComponent<StarSwordKnightBehaviour>();
			}
			SpriteRenderer component3 = gameObject.GetComponent<SpriteRenderer>();
			if (component3 != null)
			{
				component3.enabled = false;
				component3.sprite = null;
			}
			GameObject gameObject2 = new GameObject("StarSwordKnightPreview");
			gameObject2.tag = "Preview";
			gameObject2.transform.position = new Vector3(0f, -5000f, 0f);
			gameObject2.transform.localScale = Vector3.one * 0.25f;
			gameObject2.AddComponent<SpriteRenderer>().sprite = null;
			PlantDataManager.PlantData val = new PlantDataManager.PlantData
			{
				thePlantType = (PlantType)2100,
				attackInterval = 1.8f,
				produceInterval = 0f,
				attackDamage = 0,
				maxHealth = 10000,
				cd = 20f,
				cost = 400
			};
			PlantType val2 = (PlantType)2100;
			if (!CustomCore.CustomPlantTypes.Contains(val2))
			{
				CustomCore.CustomPlantTypes.Add(val2);
				CustomCore.CustomPlants.Add(val2, new CustomPlantData
				{
					ID = 2100,
					Prefab = gameObject,
					Preview = gameObject2,
					PlantData = val
				});
			}
			resourcesManager.plantPrefabs[val2] = gameObject;
			resourcesManager.plantPrefabs[val2].tag = "Plant";
			if (!resourcesManager.allPlants.Contains(val2))
			{
				resourcesManager.allPlants.Add(val2);
			}
			if (gameObject2 != null)
			{
				resourcesManager.plantPreviews[val2] = gameObject2;
				resourcesManager.plantPreviews[val2].tag = "Preview";
			}
			InjectPlantDataToManager(val2, val);
			CustomCore.AddPlantAlmanacStrings(2100, "邪剑仙", "邪剑仙\n\n<color=#3D1400>作者：</color><color=red>悦动awa</color>\n\n<color=#3D1400>获取方式：</color><color=red>彩色卡牌</color>\n<color=#3D1400>基础伤害：</color><color=red>1800（攻击间隔0.15秒）</color>\n<color=#3D1400>韧性：</color><color=red>10000</color>\n<color=#3D1400>诅咒：</color><color=red>被斩击僵尸减速至40%；被诅咒僵尸攻击植物时植物回血并反伤100%</color>\n<color=#3D1400>斩杀：</color><color=red>同一目标第15刀直接死亡</color>\n<color=#3D1400>免疫碾压：</color><color=red>不惧碾压压扁</color>\n\n<color=#3D1400>特点：</color><color=red>锁敌5秒后进入强化（全屏斩击、攻击间隔大幅缩短）；斩击3×3内其他植物可直接进入强化</color>\n\n<color=#8B5A2B>“邪剑仙常常以‘稀有紫色的杨桃’自居，在剑仙面前耀武扬威，有一天邪剑仙正好斩杀了一个领袖，对着埃德加的基地就喊‘我可是稀有的紫色杨桃，准备受死吧！’埃德加在机甲里打了个喷嚏‘杨桃根本没有紫色的！’”</color>");
			if (CustomCore.PlantsAlmanac.ContainsKey(val2))
			{
				PlantAlmanac value = CustomCore.PlantsAlmanac[val2];
				value.cost = 400.ToString();
				CustomCore.PlantsAlmanac[val2] = value;
			}
			try
			{
				CustomCore.RegisterCustomCardToColorfulCards(val2);
			}
			catch (Exception ex)
			{
				Err("[邪剑仙] 彩卡注册: " + ex.Message);
			}
			ReplaceBody(gameObject);
			HideFaceParts(gameObject);
			ReplacePart(gameObject, "Starfruit_body/Starfruit_stem/Starfruit_leaf2", HairLeftTex, 1.8f);
			ReplacePart(gameObject, "Starfruit_body/hulu_1", HuluTex, 1f, 35f, 1.3f);
			ReplacePart(gameObject, "Starfruit_body/yupei_1", YupeiTex, 1f, 15f, 2.7f);
			ReplacePart(gameObject, "Starfruit_body/jianqiao_2", JianqiaoTex);
			ReplacePart(gameObject, "Starfruit_body/jianqiao_2/jian_2", JianTex);
			ReplacePart(gameObject, "Starfruit_body/jianqiao_3", JianqiaoTex);
			ReplacePart(gameObject, "Starfruit_body/jianqiao_3/jian_3", JianTex);
			if (gameObject2 != null)
			{
				try
				{
					System.Collections.Generic.List<SpriteRenderer> list = HideUnreplacedParts(gameObject);
					Transform transform = gameObject.transform.Find("Starfruit_body");
					Vector3 vector = Vector3.one;
					if (transform != null)
					{
						vector = transform.localScale;
					}
					if (transform != null)
					{
						transform.localScale = vector * 8f;
					}
					Sprite sprite = RenderPrefabSnapshot(gameObject, 14f, 512, 0.6f);
					if (transform != null)
					{
						transform.localScale = vector;
					}
					foreach (SpriteRenderer item in list)
					{
						if (item != null)
						{
							item.enabled = true;
						}
					}
					SpriteRenderer component4 = gameObject2.GetComponent<SpriteRenderer>();
					if (component4 != null && sprite != null)
					{
						component4.sprite = sprite;
					}
				}
				catch (Exception ex2)
				{
					Err("[邪剑仙] 快照设置失败: " + ex2.Message);
				}
			}
			Registered = true;
			Info("[邪剑仙] 加载成功");
		}
		catch (Exception value2)
		{
			Err($"[邪剑仙] 注册失败: {value2}");
		}
	}

	public static void LoadSlashClipSync()
	{
		try
		{
			byte[] array = ReadEmbedded("assets.sounds.slash.wav");
			if (array == null || array.Length < 44)
			{
				Err("[邪剑仙] 音效资源为空");
				return;
			}
			int i = 12;
			int num = 1;
			int frequency = 44100;
			int num2 = 16;
			int num3 = -1;
			int num4;
			for (; i + 8 <= array.Length; i += 8 + num4 + num4 % 2)
			{
				string text = Encoding.ASCII.GetString(array, i, 4);
				num4 = BitConverter.ToInt32(array, i + 4);
				if (text == "fmt ")
				{
					try
					{
						num = BitConverter.ToInt16(array, i + 10);
					}
					catch
					{
					}
					try
					{
						frequency = BitConverter.ToInt32(array, i + 12);
					}
					catch
					{
					}
					try
					{
						num2 = BitConverter.ToInt16(array, i + 22);
					}
					catch
					{
					}
				}
				else if (text == "data")
				{
					num3 = i + 8;
					break;
				}
			}
			if (num3 < 0 || num2 <= 0)
			{
				Err("[邪剑仙] 音效WAV解析失败");
				return;
			}
			int num5 = num2 / 8;
			int num6 = (array.Length - num3) / num5 / num;
			if (num6 <= 0)
			{
				Err("[邪剑仙] 音效样本为空");
				return;
			}
			float[] array2 = new float[num6];
			for (int j = 0; j < num6; j++)
			{
				int startIndex = num3 + j * num * num5;
				short num7 = BitConverter.ToInt16(array, startIndex);
				array2[j] = (float)num7 / 32768f;
			}
			AudioClip audioClip = AudioClip.Create("slash", num6, 1, frequency, stream: false);
			if (audioClip == null)
			{
				Err("[邪剑仙] 音效AudioClip.Create空");
				return;
			}
			Il2CppStructArray<float> il2CppStructArray = new Il2CppStructArray<float>(num6);
			for (int k = 0; k < num6; k++)
			{
				il2CppStructArray[k] = array2[k];
			}
			if (!audioClip.SetData(il2CppStructArray, 0))
			{
				Err("[邪剑仙] 音效SetData失败");
				return;
			}
			SlashClip = audioClip;
			Info("[邪剑仙] 切割音效加载成功 " + num6 + " 样本");
		}
		catch (RuntimeWrappedException ex)
		{
			Err("[邪剑仙] 音效加载RWE: " + ex.Message + " | " + ex.WrappedException);
		}
		catch (Exception ex2)
		{
			Err("[邪剑仙] 音效加载: " + ex2.ToString());
		}
	}

	public static void LoadSlashClipSyncWait()
	{
		try
		{
			string text = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "slash.wav");
			UnityWebRequest audioClip = UnityWebRequestMultimedia.GetAudioClip("file://" + text.Replace('\\', '/'), AudioType.WAV);
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = audioClip.SendWebRequest();
			int num = 0;
			while (!unityWebRequestAsyncOperation.isDone && num++ < 2000)
			{
				Thread.Sleep(5);
			}
			if (!string.IsNullOrEmpty(audioClip.error) || !unityWebRequestAsyncOperation.isDone)
			{
				Err("[邪剑仙] 音效同步加载失败: " + (audioClip.error ?? "超时"));
				return;
			}
			AudioClip content = DownloadHandlerAudioClip.GetContent(audioClip);
			if (content == null)
			{
				Err("[邪剑仙] 音效同步GetContent空");
				return;
			}
			SlashClip = content;
			Info("[邪剑仙] 切割音效同步加载成功");
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 音效同步加载: " + ex.ToString());
		}
	}

	public static void WriteSlashClipFile()
	{
		try
		{
			byte[] array = ReadEmbedded("assets.sounds.slash.wav");
			if (array == null || array.Length < 44)
			{
				Err("[邪剑仙] 音效资源为空");
				return;
			}
			File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "slash.wav"), array);
			Info("[邪剑仙] 音效文件已写入 " + array.Length + "B");
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 音效写入: " + ex.ToString());
		}
	}

	public static void EnsureSlashSources()
	{
		if (_slashSources == null || !(_slashSources[0] != null))
		{
			GameObject gameObject = new GameObject("XieJianXian_Sfx");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_slashSources = new AudioSource[8];
			for (int i = 0; i < 8; i++)
			{
				AudioSource audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.spatialBlend = 0f;
				_slashSources[i] = audioSource;
			}
		}
	}

	public static void PlaySlash()
	{
		try
		{
			EnsureSlashSources();
			if (SlashClip == null)
			{
				GameAPP.PlaySound((SoundType)138, 0.5f, 1.2f);
				return;
			}
			_slashIdx = (_slashIdx + 1) % 8;
			_slashSources[_slashIdx].pitch = 1f;
			_slashSources[_slashIdx].PlayOneShot(SlashClip, 0.6f);
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 全局音效: " + ex.ToString());
		}
	}

	public static void PlayCrushSfx()
	{
		try
		{
			EnsureSlashSources();
			if (SlashClip == null)
			{
				GameAPP.PlaySound((SoundType)138, 0.7f, 0.6f);
				return;
			}
			_slashIdx = (_slashIdx + 1) % 8;
			_slashSources[_slashIdx].pitch = 0.65f;
			_slashSources[_slashIdx].PlayOneShot(SlashClip, 0.8f);
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 碾压音效: " + ex.ToString());
		}
	}

	public static Sprite LoadEmbeddedSprite(string fileName, Vector2 pivot, float ppu)
	{
		try
		{
			byte[] array = ReadEmbedded(fileName);
			if (array == null)
			{
				Err("[邪剑仙] PNG为空");
				return null;
			}
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
			if (!ImageConversion.LoadImage(texture2D, array))
			{
				Err("[邪剑仙] LoadImage失败");
				return null;
			}
			texture2D.filterMode = FilterMode.Bilinear;
			return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), pivot, ppu);
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] LoadSprite: " + ex.Message);
			return null;
		}
	}

	public static void ReplaceBody(GameObject prefab)
	{
		try
		{
			if (BodySprite == null)
			{
				Err("[邪剑仙] BodySprite 为空");
				return;
			}
			Transform transform = prefab.transform.Find("Starfruit_body");
			if (transform == null)
			{
				Err("[邪剑仙] 找不到 body 节点");
				return;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component == null)
			{
				Err("[邪剑仙] body 无 SpriteRenderer");
			}
			else if (component.sprite == null)
			{
				component.sprite = BodySprite;
			}
			else
			{
				component.sprite = BodySprite;
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] ReplaceBody: " + ex.Message);
		}
	}

	public static void ReplacePart(GameObject prefab, string nodePath, Texture2D tex, float scale = 1f, float rotZ = 0f, float scaleMul = 1f, bool pivotCenter = false)
	{
		try
		{
			if (tex == null)
			{
				Err("[邪剑仙] 贴图为空: " + nodePath);
				return;
			}
			Transform transform = prefab.transform.Find(nodePath);
			if (transform == null)
			{
				Err("[邪剑仙] 找不到节点: " + nodePath);
				return;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component == null)
			{
				Err("[邪剑仙] 无SpriteRenderer: " + nodePath);
				return;
			}
			Sprite sprite = component.sprite;
			if (!(sprite == null))
			{
				float pixelsPerUnit = sprite.pixelsPerUnit;
				float num = (float)tex.width / (float)tex.height;
				int num2 = Mathf.Max(1, Mathf.RoundToInt(sprite.bounds.size.y * pixelsPerUnit * scale));
				int num3 = Mathf.Max(1, Mathf.RoundToInt((float)num2 * num));
				Texture2D texture = ScaleTexture(tex, num3, num2);
				float x = (pivotCenter ? 0.5f : (sprite.pivot.x / sprite.rect.width));
				Sprite sprite2 = Sprite.Create(pivot: new Vector2(x, pivotCenter ? 0.5f : (sprite.pivot.y / sprite.rect.height)), texture: texture, rect: new Rect(0f, 0f, num3, num2), pixelsPerUnit: pixelsPerUnit);
				component.sprite = sprite2;
				if (rotZ != 0f)
				{
					transform.localRotation = Quaternion.Euler(0f, 0f, transform.localRotation.eulerAngles.z + rotZ);
				}
				if (scaleMul != 1f)
				{
					transform.localScale = new Vector3(transform.localScale.x * scaleMul, transform.localScale.y * scaleMul, transform.localScale.z);
				}
				Info($"   [邪剑仙] 替换 {nodePath}: 原b={sprite.bounds.size.x:F2}x{sprite.bounds.size.y:F2} scale={scale:F2} rot={rotZ:F0} mul={scaleMul:F1} 新={num3}x{num2}px");
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] ReplacePart " + nodePath + ": " + ex.Message);
		}
	}

	public static string GetPath(Transform t, Transform root)
	{
		System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
		Transform transform = t;
		while (transform != null && transform != root)
		{
			list.Insert(0, transform.name);
			transform = transform.parent;
		}
		return string.Join("/", list);
	}

	public static System.Collections.Generic.List<SpriteRenderer> HideUnreplacedParts(GameObject prefab)
	{
		System.Collections.Generic.List<SpriteRenderer> list = new System.Collections.Generic.List<SpriteRenderer>();
		try
		{
			SpriteRenderer component = prefab.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.enabled = false;
				list.Add(component);
			}
			string[] array = new string[7] { "Starfruit_body", "Starfruit_body/Starfruit_stem", "Starfruit_body/Starfruit_stem/Starfruit_leaf2", "Starfruit_body/hulu_1", "Starfruit_body/yupei_1", "Starfruit_body/jianqiao_2", "Starfruit_body/jianqiao_2/jian_2" };
			foreach (SpriteRenderer componentsInChild in prefab.GetComponentsInChildren<SpriteRenderer>(includeInactive: true))
			{
				if (componentsInChild == null)
				{
					continue;
				}
				string path = GetPath(componentsInChild.transform, prefab.transform);
				bool flag = false;
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (text == path || text.StartsWith(path + "/"))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					componentsInChild.enabled = false;
					list.Add(componentsInChild);
				}
				else
				{
					componentsInChild.gameObject.SetActive(value: true);
				}
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] HideUnreplacedParts: " + ex.Message);
		}
		return list;
	}

	public static Sprite RenderPrefabSnapshot(GameObject target, float viewHeight, int texSize, float camUp = 0f, float camOffsetX = 0f)
	{
		try
		{
			GameObject gameObject = new GameObject("StarSnapCam");
			gameObject.transform.position = new Vector3(target.transform.position.x + camOffsetX, target.transform.position.y + camUp, -20f);
			Camera camera = gameObject.AddComponent<Camera>();
			camera.orthographic = true;
			camera.orthographicSize = viewHeight / 2f;
			camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
			camera.clearFlags = CameraClearFlags.Color;
			RenderTexture renderTexture = (camera.targetTexture = RenderTexture.GetTemporary(texSize, texSize, 24, RenderTextureFormat.ARGB32));
			camera.Render();
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = renderTexture;
			Texture2D texture2D = new Texture2D(texSize, texSize, TextureFormat.RGBA32, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, texSize, texSize), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			renderTexture.Release();
			UnityEngine.Object.Destroy(gameObject);
			try
			{
				string text = Path.Combine(Application.dataPath, "..", "exported_parts");
				Directory.CreateDirectory(text);
				File.WriteAllBytes(Path.Combine(text, "star_snap.png"), texture2D.EncodeToPNG());
			}
			catch
			{
			}
			return Sprite.Create(texture2D, new Rect(0f, 0f, texSize, texSize), new Vector2(0.5f, 0.5f), 80f);
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 快照渲染失败: " + ex.Message);
			return null;
		}
	}

	public static void ExportOriginalParts()
	{
		try
		{
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager == null || !resourcesManager.plantPrefabs.ContainsKey((PlantType)249))
			{
				return;
			}
			GameObject gameObject = resourcesManager.plantPrefabs[(PlantType)249];
			string text = Path.Combine(Application.dataPath, "..", "exported_parts");
			Directory.CreateDirectory(text);
			string[] array = new string[4] { "Starfruit_body/jianqiao_2", "Starfruit_body/jianqiao_2/jian_2", "Starfruit_body/jianqiao_3", "Starfruit_body/jianqiao_3/jian_3" };
			foreach (string text2 in array)
			{
				Transform transform = gameObject.transform.Find(text2);
				if (!(transform == null))
				{
					SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
					if (!(component == null) && !(component.sprite == null))
					{
						Sprite sprite = component.sprite;
						RenderTexture temporary = RenderTexture.GetTemporary(sprite.texture.width, sprite.texture.height, 0, RenderTextureFormat.ARGB32);
						Graphics.Blit(sprite.texture, temporary);
						RenderTexture active = RenderTexture.active;
						RenderTexture.active = temporary;
						Texture2D texture2D = new Texture2D(sprite.texture.width, sprite.texture.height, TextureFormat.RGBA32, mipChain: false);
						texture2D.ReadPixels(new Rect(0f, 0f, sprite.texture.width, sprite.texture.height), 0, 0);
						texture2D.Apply();
						RenderTexture.active = active;
						temporary.Release();
						int num = (int)sprite.rect.width;
						int num2 = (int)sprite.rect.height;
						Texture2D texture2D2 = new Texture2D(num, num2, TextureFormat.RGBA32, mipChain: false);
						texture2D2.SetPixels(texture2D.GetPixels((int)sprite.rect.x, (int)sprite.rect.y, num, num2));
						texture2D2.Apply();
						string text3 = text2.Replace('/', '_');
						File.WriteAllBytes(Path.Combine(text, text3 + ".png"), texture2D2.EncodeToPNG());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] 导出失败: " + ex.Message);
		}
	}

	public static void ReplacePartFixed(GameObject prefab, string nodePath, Texture2D tex, int targetW, int targetH)
	{
		try
		{
			if (tex == null)
			{
				Err("[邪剑仙] 贴图为空: " + nodePath);
				return;
			}
			Transform transform = prefab.transform.Find(nodePath);
			if (transform == null)
			{
				Err("[邪剑仙] 找不到节点: " + nodePath);
				return;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component == null)
			{
				Err("[邪剑仙] 无SpriteRenderer: " + nodePath);
				return;
			}
			Sprite sprite = Sprite.Create(ScaleTexture(tex, targetW, targetH), new Rect(0f, 0f, targetW, targetH), new Vector2(0.5f, 0.5f), 100f);
			component.sprite = sprite;
			Info($"   [邪剑仙] 固定替换 {nodePath}: {targetW}x{targetH}px => {(float)targetW / 100f:F2}x{(float)targetH / 100f:F2}单位");
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] ReplacePartFixed " + nodePath + ": " + ex.Message);
		}
	}

	public static Texture2D ScaleTexture(Texture2D src, int w, int h)
	{
		try
		{
			Texture2D texture2D = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
			float num = (float)src.width / (float)w;
			float num2 = (float)src.height / (float)h;
			Color32[] array = new Color32[w * h];
			for (int i = 0; i < h; i++)
			{
				float num3 = ((float)i + 0.5f) * num2 - 0.5f;
				int num4 = Mathf.Clamp((int)Mathf.Floor(num3), 0, src.height - 1);
				int y = Mathf.Clamp(num4 + 1, 0, src.height - 1);
				float t = num3 - (float)num4;
				for (int j = 0; j < w; j++)
				{
					float num5 = ((float)j + 0.5f) * num - 0.5f;
					int num6 = Mathf.Clamp((int)Mathf.Floor(num5), 0, src.width - 1);
					int x = Mathf.Clamp(num6 + 1, 0, src.width - 1);
					float t2 = num5 - (float)num6;
					Color pixel = src.GetPixel(num6, num4);
					Color pixel2 = src.GetPixel(x, num4);
					Color pixel3 = src.GetPixel(num6, y);
					Color pixel4 = src.GetPixel(x, y);
					Color a = Color.Lerp(pixel, pixel2, t2);
					Color b = Color.Lerp(pixel3, pixel4, t2);
					array[i * w + j] = Color.Lerp(a, b, t);
				}
			}
			texture2D.SetPixels32(array);
			texture2D.Apply();
			texture2D.filterMode = FilterMode.Bilinear;
			return texture2D;
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] ScaleTexture: " + ex.Message);
			return src;
		}
	}

	public static Texture2D LoadEmbeddedTexture(string fileName)
	{
		try
		{
			byte[] array = ReadEmbedded(fileName);
			if (array == null)
			{
				Err("[邪剑仙] PNG为空: " + fileName);
				return null;
			}
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
			if (!ImageConversion.LoadImage(texture2D, array))
			{
				Err("[邪剑仙] LoadImage失败: " + fileName);
				return null;
			}
			texture2D.filterMode = FilterMode.Bilinear;
			return texture2D;
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] LoadEmbeddedTexture: " + ex.Message);
			return null;
		}
	}

	public static void HideFaceParts(GameObject prefab)
	{
		try
		{
			string[] array = new string[4] { "Starfruit_eyes1", "Starfruit_eyes2", "Starfruit_smile", "Starfruit_mouth" };
			foreach (string text in array)
			{
				Transform transform = prefab.transform.Find("Starfruit_body/" + text);
				if (transform != null)
				{
					SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
					if (component != null)
					{
						component.enabled = false;
						component.sprite = null;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] HideFaceParts: " + ex.Message);
		}
	}

	public static void DumpTree(Transform t, int depth)
	{
		try
		{
			string text = "";
			SpriteRenderer component = t.GetComponent<SpriteRenderer>();
			if (component != null && component.sprite != null)
			{
				text = "  [SR=" + component.sprite.name + "]";
			}
			Info("[邪剑仙] " + "  ".Repeat(depth) + t.gameObject.name + text);
			for (int i = 0; i < t.childCount; i++)
			{
				DumpTree(t.GetChild(i), depth + 1);
			}
		}
		catch
		{
		}
	}

	public static byte[] ReadEmbedded(string fileName)
	{
		try
		{
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			foreach (string text in manifestResourceNames)
			{
				if (!text.EndsWith(fileName))
				{
					continue;
				}
				using Stream stream = executingAssembly.GetManifestResourceStream(text);
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
		}
		catch (Exception ex)
		{
			Err("[邪剑仙] ReadEmbedded: " + ex.Message);
		}
		return null;
	}
}
