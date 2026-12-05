using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using MengxiLib.MelonLoader.UnmanagedTools;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader.Patch;

public static class PatchMgr
{
	public struct CustomSkinData
	{
		public System.Collections.Generic.Dictionary<PlantType, int>? PlantSkinDic { get; set; }

		public System.Collections.Generic.Dictionary<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>>? _plantPrefabs { get; set; }

		public System.Collections.Generic.Dictionary<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>>? _plantPreviews { get; set; }

		public CustomSkinData()
		{
			PlantSkinDic = null;
			_plantPrefabs = null;
			_plantPreviews = null;
			PlantSkinDic = null;
			_plantPrefabs = null;
			_plantPreviews = null;
		}
	}

	internal static class TravelData
	{
		internal static bool load;

		internal static void SetBuffArr()
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string> dictionary = new Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, string>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, string> item5 in TravelDictionary.advancedBuffsText)
			{
				dictionary[item5.Key] = item5.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, System.Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
			{
				dictionary[(AdvBuff)customAdvancedBuff.Key] = customAdvancedBuff.Value.Item2;
			}
			TravelDictionary.advancedBuffsText = dictionary;
			Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, PlantType> dictionary2 = new Il2CppSystem.Collections.Generic.Dictionary<AdvBuff, PlantType>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, PlantType> advBuffPlantPair in TravelDictionary.AdvBuffPlantPairs)
			{
				dictionary2[advBuffPlantPair.Key] = advBuffPlantPair.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, System.Func<bool>, int)> customAdvancedBuff2 in CustomCore.CustomAdvancedBuffs)
			{
				dictionary2[(AdvBuff)customAdvancedBuff2.Key] = customAdvancedBuff2.Value.Item1;
			}
			TravelDictionary.AdvBuffPlantPairs = dictionary2;
			Il2CppSystem.Collections.Generic.Dictionary<UltiBuff, string> dictionary3 = new Il2CppSystem.Collections.Generic.Dictionary<UltiBuff, string>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<UltiBuff, string> item6 in TravelDictionary.ultimateBuffsText)
			{
				dictionary3[item6.Key] = item6.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, int)> customUltimateBuff in CustomCore.CustomUltimateBuffs)
			{
				dictionary3[(UltiBuff)customUltimateBuff.Key] = customUltimateBuff.Value.Item2;
			}
			TravelDictionary.ultimateBuffsText = dictionary3;
			Il2CppSystem.Collections.Generic.Dictionary<TravelUnlocks, string> dictionary4 = new Il2CppSystem.Collections.Generic.Dictionary<TravelUnlocks, string>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<TravelUnlocks, string> item7 in TravelDictionary.unlocksText)
			{
				dictionary4[item7.Key] = item7.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, int)> customUnlockBuff in CustomCore.CustomUnlockBuffs)
			{
				dictionary4[(TravelUnlocks)customUnlockBuff.Key] = customUnlockBuff.Value.Item2;
			}
			TravelDictionary.unlocksText = dictionary4;
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, TravelUnlocks> dictionary5 = new Il2CppSystem.Collections.Generic.Dictionary<PlantType, TravelUnlocks>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, TravelUnlocks> item8 in TravelDictionary.PlantToUnlock)
			{
				dictionary5[item8.Key] = item8.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, int)> customUnlockBuff2 in CustomCore.CustomUnlockBuffs)
			{
				dictionary5[customUnlockBuff2.Value.Item1] = (TravelUnlocks)customUnlockBuff2.Key;
			}
			TravelDictionary.PlantToUnlock = dictionary5;
			Il2CppSystem.Collections.Generic.Dictionary<TravelUnlocks, PlantType> dictionary6 = new Il2CppSystem.Collections.Generic.Dictionary<TravelUnlocks, PlantType>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<TravelUnlocks, PlantType> item9 in TravelDictionary.UnlockToPlant)
			{
				dictionary6[item9.Key] = item9.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, int)> customUnlockBuff3 in CustomCore.CustomUnlockBuffs)
			{
				dictionary6[(TravelUnlocks)customUnlockBuff3.Key] = customUnlockBuff3.Value.Item1;
			}
			TravelDictionary.UnlockToPlant = dictionary6;
			Il2CppSystem.Collections.Generic.Dictionary<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>> dictionary7 = new Il2CppSystem.Collections.Generic.Dictionary<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>> debuffDatum in TravelDictionary.debuffData)
			{
				dictionary7.DictionarySetItem<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>>(debuffDatum.Key, new Il2CppSystem.ValueTuple<string, ZombieType>(debuffDatum.Value.Pointer));
			}
			foreach (System.Collections.Generic.KeyValuePair<int, (string, ZombieType, System.Func<bool>)> customDebuff in CustomCore.CustomDebuffs)
			{
				dictionary7.DictionarySetItem<TravelDebuff, Il2CppSystem.ValueTuple<string, ZombieType>>((TravelDebuff)customDebuff.Key, new Il2CppSystem.ValueTuple<string, ZombieType>(customDebuff.Value.Item1, customDebuff.Value.Item2));
			}
			TravelDictionary.debuffData = dictionary7;
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>> dic = new Il2CppSystem.Collections.Generic.Dictionary<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>> item10 in TravelDictionary.PlantInfo)
			{
				dic.DictionarySetItem<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>(item10.Key, item10.Value);
			}
			foreach (var (key, tuple2) in CustomCore.CustomPlantInfos)
			{
				Il2CppSystem.Nullable<PlantType> item = (tuple2.Item1.HasValue ? new Il2CppSystem.Nullable<PlantType>(tuple2.Item1.Value) : new Il2CppSystem.Nullable<PlantType>());
				Il2CppSystem.Object item2 = null;
				if (tuple2.Item2 != null)
				{
					Il2CppExtensions.BoxEnumToIl2Object(tuple2.Item2, tuple2.Item2.GetType());
				}
				Il2CppSystem.Object item3 = null;
				if (tuple2.Item3 != null)
				{
					Il2CppExtensions.BoxEnumToIl2Object(tuple2.Item3, tuple2.Item3.GetType());
				}
				bool item4 = tuple2.Item4;
				Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool> value = new Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>(item, item2, item3, item4);
				dic.DictionarySetItem<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>(key, value);
			}
		}

		internal static void RegisterTypes()
		{
		}
	}

	public static CustomSkinData SkinData = new CustomSkinData();

	public static bool Load = false;

	public static void SaveEndlessData(int level, int id)
	{
		SaveEndlessBuffArray(level, id);
		SaveDataArray(level, id);
	}

	public static void SaveEndlessBuffArray(int level, int id)
	{
		if ((UnityEngine.Object)(object)TravelMgr.Instance == null)
		{
			return;
		}
		int[] array = (int[])((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel");
		if (array == null)
		{
			array = new int[CustomCore.CustomBuffsLevel.Count];
			((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", array);
		}
		else
		{
			if (array.SequenceEqual(new int[CustomCore.CustomBuffsLevel.Count]))
			{
				return;
			}
			string contents = JsonSerializer.Serialize(array);
			string path = SaveInfo.Instance.GetPath(level, id);
			string directoryName = Path.GetDirectoryName(path);
			if (directoryName != null)
			{
				string fileName = Path.GetFileName(path);
				string path2 = Path.Combine(directoryName, fileName + ".extra.json");
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				if (!File.Exists(path2))
				{
					File.Create(path2).Dispose();
				}
				File.WriteAllText(path2, contents);
			}
		}
	}

	public static void SaveDataArray(int level, int id)
	{
	}

	public static object? GetValueByName(Component comp, string name)
	{
		if (comp == null)
		{
			return null;
		}
		PropertyInfo property = comp.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null && property.CanRead)
		{
			return property?.GetValue(comp);
		}
		FieldInfo field = comp.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			return field.GetValue(comp);
		}
		return null;
	}

	public static void SetValueByName(Component comp, string name, object? val)
	{
		if (comp == null)
		{
			return;
		}
		PropertyInfo property = comp.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null && property.CanWrite)
		{
			property?.SetValue(comp, val);
			return;
		}
		FieldInfo field = comp.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			field.SetValue(comp, val);
		}
	}

	public static void LoadEndlessData(int level, int id, int idG)
	{
		LoadEndlessBuffArray(level, idG);
	}

	public static void LoadEndlessBuffArray(int level, int id)
	{
		string path = SaveInfo.Instance.GetPath(level, id);
		string directoryName = Path.GetDirectoryName(path);
		if (directoryName != null)
		{
			string fileName = Path.GetFileName(path);
			string path2 = Path.Combine(directoryName, fileName + ".extra.json");
			if (!File.Exists(path2))
			{
				File.Create(path2).Dispose();
			}
			string text = File.ReadAllText(path2);
			if (text == null || text == "")
			{
				text = JsonSerializer.Serialize(new int[CustomCore.CustomAdvancedBuffs.Count]);
			}
			int[] array = JsonSerializer.Deserialize<int[]>(text);
			if (array != null)
			{
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", array);
				((Component)(object)TravelMgr.Instance).SetData("LoadByEndless", true);
				((Component)(object)SaveInfo.Instance).SetData("endlessID", null);
			}
		}
	}

	public static void OnChangeSkin(PlantType almanacType, int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomBulletSkinReplace.ContainsKey((almanacType, index)))
		{
			foreach (var (item, list2) in CustomCore.CustomBulletSkinReplace[(almanacType, index)])
			{
				foreach (BulletType item2 in list2)
				{
					_ = item2;
					CustomCore.CustomBulletsSkinID[(almanacType, item, GameAPP.resourcesManager.plantSkinDic[almanacType])] = list2;
				}
			}
		}
		SetEnableSkin();
	}

	public static void RunSkinScript(PlantType pt, int oldIndex, int newIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SkinMgr.RunScript(pt, oldIndex, "OnDisable");
		SkinMgr.RunScript(pt, newIndex, "OnEnable");
	}

	public static void UpdateSkin()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		foreach (System.Collections.Generic.KeyValuePair<(PlantType, int), System.Collections.Generic.Dictionary<BulletType, System.Collections.Generic.List<BulletType>>> item2 in CustomCore.CustomBulletSkinReplace)
		{
			item2.Deconstruct(out var key, out var value);
			var (val, num) = key;
			foreach (var (item, value2) in value)
			{
				if (GameAPP.resourcesManager.plantSkinDic.ContainsKey(val) && GameAPP.resourcesManager.plantSkinDic[val] == num)
				{
					CustomCore.CustomBulletsSkinID[(val, item, GameAPP.resourcesManager.plantSkinDic[val])] = value2;
				}
			}
		}
		SetEnableSkin();
	}

	public static void SetEnableSkin()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		System.Collections.Generic.List<PlantType> list = new System.Collections.Generic.List<PlantType>();
		PlantType key;
		foreach (System.Collections.Generic.KeyValuePair<PlantType, System.Collections.Generic.List<int>> item in CustomCore.CustomPlantSkinIndex)
		{
			item.Deconstruct(out key, out var value);
			PlantType val = key;
			foreach (int item2 in value)
			{
				if (GameAPP.resourcesManager.plantSkinDic.ContainsKey(val) && GameAPP.resourcesManager.plantSkinDic[val] == item2)
				{
					list.Add(val);
				}
			}
		}
		System.Collections.Generic.Dictionary<PlantType, bool> dictionary = new System.Collections.Generic.Dictionary<PlantType, bool>();
		foreach (System.Collections.Generic.KeyValuePair<PlantType, System.Collections.Generic.List<CustomPlantData>> item3 in CustomCore.CustomPlantsSkin)
		{
			item3.Deconstruct(out key, out var _);
			PlantType val2 = key;
			if (list.Contains(val2))
			{
				if (dictionary.ContainsKey(val2))
				{
					dictionary[val2] = true;
				}
				else
				{
					dictionary.Add(val2, value: true);
				}
			}
			else if (dictionary.ContainsKey(val2))
			{
				dictionary[val2] = false;
			}
			else
			{
				dictionary.Add(val2, value: false);
			}
		}
		CustomCore.EnableSkin.Clear();
		foreach (System.Collections.Generic.KeyValuePair<PlantType, bool> item4 in dictionary)
		{
			CustomCore.EnableSkin[item4.Key] = item4.Value;
		}
	}

	public static System.Collections.Generic.Dictionary<TKey, TValue>? Clone<TKey, TValue>(this Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> dic1) where TKey : notnull
	{
		System.Collections.Generic.Dictionary<TKey, TValue> dictionary = new System.Collections.Generic.Dictionary<TKey, TValue>();
		foreach (var (key, value) in dic1)
		{
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>? Clone<TKey, TValue>(this System.Collections.Generic.Dictionary<TKey, TValue> dic1) where TKey : notnull
	{
		Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> dictionary = new Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>();
		foreach (var (key, value) in dic1)
		{
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void InitWithValue<T>(this System.Collections.Generic.List<T> list, T value)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list[num] = value;
		}
	}

	public static void InitWithValue<TKey, TValue>(this System.Collections.Generic.Dictionary<TKey, TValue> dic, TValue value) where TKey : notnull
	{
		foreach (TKey item in dic.Keys.ToList())
		{
			dic[item] = value;
		}
	}

	public static IEnumerator RegisterSkin()
	{
		int value;
		foreach (System.Collections.Generic.KeyValuePair<PlantType, System.Collections.Generic.List<CustomPlantData>> item3 in CustomCore.CustomPlantsSkin)
		{
			PlantType key = item3.Key;
			if (CustomCore.CustomPlantsSkinActive[key])
			{
				continue;
			}
			if (!GameAPP.resourcesManager.plantSkinDic.TryGetValue(key, out value))
			{
				GameAPP.resourcesManager.plantSkinDic.Add(key, 0);
			}
			foreach (CustomPlantData item4 in item3.Value)
			{
				GameObject prefab = item4.Prefab;
				GameObject preview = item4.Preview;
				if (prefab != null)
				{
					if (GameAPP.resourcesManager._plantPrefabs.ContainsKey(key))
					{
						GameAPP.resourcesManager._plantPrefabs[key].Add(prefab);
					}
					else
					{
						Il2CppSystem.Collections.Generic.List<GameObject> list = new Il2CppSystem.Collections.Generic.List<GameObject>();
						list.Add(GameAPP.resourcesManager.plantPrefabs[key]);
						list.Add(prefab);
						GameAPP.resourcesManager._plantPrefabs.Add(key, list);
					}
				}
				if (preview != null)
				{
					if (GameAPP.resourcesManager._plantPreviews.ContainsKey(key))
					{
						GameAPP.resourcesManager._plantPreviews[key].Add(preview);
					}
					else
					{
						Il2CppSystem.Collections.Generic.List<GameObject> list2 = new Il2CppSystem.Collections.Generic.List<GameObject>();
						list2.Add(GameAPP.resourcesManager.plantPreviews[key]);
						list2.Add(preview);
						GameAPP.resourcesManager._plantPreviews.Add(key, list2);
					}
				}
				int num = GameAPP.resourcesManager._plantPrefabs[key].IndexOf(prefab);
				int num2 = GameAPP.resourcesManager._plantPreviews[key].IndexOf(preview);
				if (num == -1 || num2 == -1 || num != num2)
				{
					continue;
				}
				if (CustomCore.CustomPlantSkinIndex.ContainsKey(key))
				{
					CustomCore.CustomPlantSkinIndex[key].Add(num);
				}
				else
				{
					CustomCore.CustomPlantSkinIndex.Add(key, new System.Collections.Generic.List<int> { num });
				}
				CustomCore.CustomPlantsSkinActive[key] = true;
				int num3 = GameAPP.resourcesManager._plantPrefabs[key].IndexOf(prefab);
				if (num3 == -1 || item4.BulletList == null)
				{
					continue;
				}
				foreach (var (val, list3) in item4.BulletList)
				{
					if ((int)val == -1)
					{
						continue;
					}
					foreach (GameObject item5 in list3)
					{
						if (!(item5 != null))
						{
							continue;
						}
						if (!CustomCore.CustomBulletSkinReplace.ContainsKey((key, num3)))
						{
							CustomCore.CustomBulletSkinReplace.Add((key, num3), new System.Collections.Generic.Dictionary<BulletType, System.Collections.Generic.List<BulletType>> { 
							{
								val,
								CustomCore.CustomBulletsSkinID[(key, val, num3)]
							} });
						}
						else if (CustomCore.CustomBulletSkinReplace[(key, num3)].ContainsKey(val))
						{
							for (int num4 = CustomCore.CustomBulletsSkinID[(key, val, num3)].Count - 1; num4 >= 0; num4--)
							{
								BulletType item = CustomCore.CustomBulletsSkinID[(key, val, num3)][num4];
								CustomCore.CustomBulletSkinReplace[(key, num3)][val].Add(item);
							}
						}
						else
						{
							CustomCore.CustomBulletSkinReplace[(key, num3)].Add(val, CustomCore.CustomBulletsSkinID[(key, val, num3)]);
						}
					}
				}
			}
		}
		string text = Directory.GetParent(Application.dataPath)?.FullName;
		if (text != null)
		{
			string path = Path.Combine(text, "BepInEx", "plugins", "Skin");
			if (Directory.Exists(path))
			{
				Regex regex = new Regex("^skin_(\\d+)(?!\\d).*$", RegexOptions.IgnoreCase);
				string[] files = Directory.GetFiles(path);
				foreach (string path2 in files)
				{
					Match match = regex.Match(Path.GetFileNameWithoutExtension(path2));
					if (!match.Success || !int.TryParse(match.Groups[1].Value, out var id))
					{
						continue;
					}
					PlantType plantType = (PlantType)id;
					if (CustomCore.CustomPlantsSkinActive.ContainsKey(plantType) && CustomCore.CustomPlantsSkinActive[plantType])
					{
						continue;
					}
					AssetBundle ab = AssetBundle.LoadFromFile(path2);
					SkinConfig skinConfig = new SkinConfig();
					if (ab.TryGetAsset<TextAsset>("config", out var obj))
					{
						skinConfig = JsonSerializer.Deserialize<SkinConfig>(obj.text);
					}
					CustomCore.LoadedSkinAssetBundle.Add(ab);
					System.Collections.Generic.List<(BulletType, GameObject?)> bullets = new System.Collections.Generic.List<(BulletType, GameObject)>();
					GameObject prefab2;
					try
					{
						prefab2 = ab.GetAsset<GameObject>("Prefab");
						prefab2.tag = "Plant";
					}
					catch
					{
						continue;
					}
					GameObject preview2;
					try
					{
						preview2 = ab.GetAsset<GameObject>("Preview");
						preview2.tag = "Preview";
					}
					catch
					{
						continue;
					}
					if (skinConfig.SaveMaterial)
					{
						prefab2.SetSaveMaterial();
						preview2.SetSaveMaterial();
					}
					try
					{
						Regex regex2 = new Regex("Bullet_(\\d+)");
						foreach (string assetBundleAssetName in ab.GetAssetBundleAssetNames())
						{
							Match match2 = regex2.Match(assetBundleAssetName);
							if (!match2.Success)
							{
								continue;
							}
							BulletType val2 = (BulletType)int.Parse(match2.Groups[1].Value);
							GameObject asset = ab.GetAsset<GameObject>(assetBundleAssetName);
							foreach (Component component4 in GameAPP.resourcesManager.bulletPrefabs[val2].GetComponents<Component>())
							{
								if (!asset.TryGetComponent(component4.GetIl2CppType(), out var component) && component == null)
								{
									asset.AddComponent(component4.GetIl2CppType());
								}
							}
							asset.GetComponent<Bullet>().theBulletType = val2;
							bullets.Add((val2, asset));
						}
					}
					catch
					{
						continue;
					}
					while (!PlantDataManager.PlantData_Default.ContainsKey(plantType))
					{
						yield return new WaitForSeconds(0.1f);
					}
					while (!GameAPP.resourcesManager.plantPrefabs.ContainsKey(plantType))
					{
						yield return new WaitForSeconds(0.1f);
					}
					while (!GameAPP.resourcesManager.plantPreviews.ContainsKey(plantType))
					{
						yield return new WaitForSeconds(0.1f);
					}
					CustomPlantData item2 = new CustomPlantData
					{
						ID = id,
						PlantData = PlantDataManager.PlantData_Default[plantType],
						Prefab = GameAPP.resourcesManager.plantPrefabs[plantType],
						Preview = GameAPP.resourcesManager.plantPreviews[plantType]
					};
					if (!GameAPP.resourcesManager.plantSkinDic.TryGetValue(plantType, out value))
					{
						GameAPP.resourcesManager.plantSkinDic.Add(plantType, 0);
					}
					if (prefab2 != null)
					{
						foreach (Component component5 in GameAPP.resourcesManager.plantPrefabs[plantType].GetComponents<Component>())
						{
							if (!prefab2.TryGetComponent(component5.GetIl2CppType(), out var component2) && component2 == null)
							{
								prefab2.AddComponent(component5.GetIl2CppType());
							}
						}
						prefab2.GetComponent<Plant>().thePlantType = plantType;
						if (GameAPP.resourcesManager._plantPrefabs.ContainsKey(plantType))
						{
							GameAPP.resourcesManager._plantPrefabs[plantType].Add(prefab2);
						}
						else
						{
							Il2CppSystem.Collections.Generic.List<GameObject> list4 = new Il2CppSystem.Collections.Generic.List<GameObject>();
							list4.Add(GameAPP.resourcesManager.plantPrefabs[plantType]);
							list4.Add(prefab2);
							GameAPP.resourcesManager._plantPrefabs.Add(plantType, list4);
						}
						prefab2.GetComponent<Plant>().FindShoot(((Component)(object)prefab2.GetComponent<Plant>()).transform);
						item2.Prefab = prefab2;
					}
					if (preview2 != null)
					{
						foreach (Component component6 in GameAPP.resourcesManager.plantPreviews[plantType].GetComponents<Component>())
						{
							if (!preview2.TryGetComponent(component6.GetIl2CppType(), out var component3) && component3 == null)
							{
								preview2.AddComponent(component6.GetIl2CppType());
							}
						}
						if (GameAPP.resourcesManager._plantPreviews.ContainsKey(plantType))
						{
							GameAPP.resourcesManager._plantPreviews[plantType].Add(preview2);
						}
						else
						{
							Il2CppSystem.Collections.Generic.List<GameObject> list5 = new Il2CppSystem.Collections.Generic.List<GameObject>();
							list5.Add(GameAPP.resourcesManager.plantPreviews[plantType]);
							list5.Add(preview2);
							GameAPP.resourcesManager._plantPreviews.Add(plantType, list5);
						}
						item2.Preview = preview2;
					}
					if (CustomCore.CustomPlantsSkin.ContainsKey(plantType))
					{
						CustomCore.CustomPlantsSkin[plantType].Add(item2);
					}
					else
					{
						CustomCore.CustomPlantsSkin.Add(plantType, new System.Collections.Generic.List<CustomPlantData> { item2 });
					}
					int num5 = GameAPP.resourcesManager._plantPrefabs[plantType].IndexOf(prefab2);
					int num6 = GameAPP.resourcesManager._plantPreviews[plantType].IndexOf(preview2);
					if (num5 == -1 || num6 == -1 || num5 != num6)
					{
						continue;
					}
					if (CustomCore.CustomPlantSkinIndex.ContainsKey(plantType))
					{
						CustomCore.CustomPlantSkinIndex[plantType].Add(num5);
					}
					else
					{
						CustomCore.CustomPlantSkinIndex.Add(plantType, new System.Collections.Generic.List<int> { num5 });
					}
					if (ab.TryGetAsset<TextAsset>("script", out var obj5))
					{
						SkinMgr.AddScript(plantType, num5, obj5.text);
					}
					int num7 = GameAPP.resourcesManager._plantPrefabs[plantType].IndexOf(prefab2);
					foreach (var (val3, gameObject) in bullets)
					{
						if (gameObject == null)
						{
							continue;
						}
						BulletType val4 = (BulletType)(CustomCore.CustomBulletSkinStartID + CustomCore.RegisteredSkinBulletCount);
						CustomCore.RegisterCustomSkinBullet(val3, val4, gameObject);
						if ((int)val3 != -1 && bullets != null && num7 != -1)
						{
							if (!CustomCore.CustomBulletSkinReplace.ContainsKey((plantType, num7)))
							{
								CustomCore.CustomBulletSkinReplace.Add((plantType, num7), new System.Collections.Generic.Dictionary<BulletType, System.Collections.Generic.List<BulletType>> { 
								{
									val3,
									new System.Collections.Generic.List<BulletType> { val4 }
								} });
							}
							else if (CustomCore.CustomBulletSkinReplace[(plantType, num7)].ContainsKey(val3))
							{
								CustomCore.CustomBulletSkinReplace[(plantType, num7)][val3].Add(val4);
							}
							else
							{
								CustomCore.CustomBulletSkinReplace[(plantType, num7)].Add(val3, new System.Collections.Generic.List<BulletType> { val4 });
							}
						}
					}
				}
			}
		}
		string text2 = Path.Combine(Application.persistentDataPath, "Skin");
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		string path3 = Path.Combine(text2, "skin.json");
		PlantType key2;
		if (!File.Exists(path3))
		{
			File.Create(path3).Dispose();
		}
		else
		{
			string json = File.ReadAllText(path3);
			try
			{
				System.Collections.Generic.Dictionary<PlantType, int> dictionary = JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<PlantType, int>>(json);
				if (dictionary != null)
				{
					foreach (System.Collections.Generic.KeyValuePair<PlantType, int> item6 in dictionary)
					{
						item6.Deconstruct(out key2, out value);
						PlantType val5 = key2;
						int num8 = value;
						if (!GameAPP.resourcesManager.plantSkinDic.ContainsKey(val5))
						{
							continue;
						}
						if (GameAPP.resourcesManager._plantPrefabs.ContainsKey(val5) && GameAPP.resourcesManager._plantPrefabs[val5].Count > num8 && GameAPP.resourcesManager._plantPreviews.ContainsKey(val5) && GameAPP.resourcesManager._plantPreviews[val5].Count > num8)
						{
							GameAPP.resourcesManager.plantPrefabs[val5] = GameAPP.resourcesManager._plantPrefabs[val5][num8];
							GameAPP.resourcesManager.plantPreviews[val5] = GameAPP.resourcesManager._plantPreviews[val5][num8];
							GameAPP.resourcesManager.plantSkinDic[val5] = num8;
						}
						else
						{
							try
							{
								GameAPP.resourcesManager.plantPrefabs[val5] = GameAPP.resourcesManager._plantPrefabs[val5][0];
								GameAPP.resourcesManager.plantPreviews[val5] = GameAPP.resourcesManager._plantPreviews[val5][0];
								GameAPP.resourcesManager.plantSkinDic[val5] = 0;
							}
							catch (System.Exception)
							{
							}
						}
						OnChangeSkin(val5, num8);
					}
				}
			}
			catch (JsonException)
			{
			}
		}
		UpdateSkin();
		SetEnableSkin();
		if (SkinData.PlantSkinDic == null)
		{
			SkinData.PlantSkinDic = GameAPP.resourcesManager.plantSkinDic.Clone();
		}
		Il2CppSystem.Collections.Generic.List<GameObject> value2;
		if (SkinData._plantPrefabs == null)
		{
			SkinData._plantPrefabs = new System.Collections.Generic.Dictionary<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>> plantPrefab in GameAPP.resourcesManager._plantPrefabs)
			{
				plantPrefab.Deconstruct(out key2, out value2);
				PlantType key3 = key2;
				Il2CppSystem.Collections.Generic.List<GameObject> value3 = value2;
				SkinData._plantPrefabs.Add(key3, value3);
			}
		}
		if (SkinData._plantPreviews == null)
		{
			SkinData._plantPreviews = new System.Collections.Generic.Dictionary<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>>();
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, Il2CppSystem.Collections.Generic.List<GameObject>> plantPreview in GameAPP.resourcesManager._plantPreviews)
			{
				plantPreview.Deconstruct(out key2, out value2);
				PlantType key4 = key2;
				Il2CppSystem.Collections.Generic.List<GameObject> value4 = value2;
				SkinData._plantPreviews.Add(key4, value4);
			}
		}
	}

	public static void ShowCustomCards(MonoBehaviour mono)
	{
		mono.StartCoroutine(ShowCardCoroutine());
	}

	public static IEnumerator ShowCardCoroutine()
	{
		yield return new WaitForSeconds(1.5f);
		ShowCards();
	}

	public static void ShowCards()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected I4, but got Unknown
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Expected I4, but got Unknown
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected I4, but got Unknown
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		GameObject colorfulCardGameObject = Utils.GetColorfulCardGameObject();
		System.Collections.Generic.List<PlantType> list = new System.Collections.Generic.List<PlantType>();
		System.Collections.Generic.Dictionary<PlantType, System.Collections.Generic.List<bool>> dictionary = new System.Collections.Generic.Dictionary<PlantType, System.Collections.Generic.List<bool>>();
		GameObject gameObject = null;
		if ((UnityEngine.Object)(object)Board.Instance != null && !Board.Instance.boardTag.isIZ)
		{
			gameObject = InGameUI.Instance.SeedBank.transform.GetChild(0).gameObject;
		}
		else if ((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.boardTag.isIZ)
		{
			gameObject = ((Component)(object)InGameUI_IZ.Instance).transform.FindChild("SeedBank/SeedGroup").gameObject;
		}
		if (gameObject == null)
		{
			return;
		}
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
			if (gameObject2.transform.childCount > 0)
			{
				list.Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType);
				if (!dictionary.ContainsKey(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType))
				{
					dictionary.Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType, new System.Collections.Generic.List<bool> { gameObject2.transform.GetChild(0).GetComponent<CardUI>().isExtra });
				}
				else
				{
					dictionary[gameObject2.transform.GetChild(0).GetComponent<CardUI>().thePlantType].Add(gameObject2.transform.GetChild(0).GetComponent<CardUI>().isExtra);
				}
			}
		}
		if (colorfulCardGameObject == null)
		{
			return;
		}
		bool isIZ = Board.Instance.boardTag.isIZ;
		PlantType key;
		(System.Collections.Generic.List<System.Func<Transform>>, int) value;
		foreach (System.Collections.Generic.KeyValuePair<PlantType, (System.Collections.Generic.List<System.Func<Transform>>, int)> customCard in CustomCore.CustomCards)
		{
			customCard.Deconstruct(out key, out value);
			(System.Collections.Generic.List<System.Func<Transform>>, int) tuple = value;
			PlantType val = key;
			System.Collections.Generic.List<System.Func<Transform>> item = tuple.Item1;
			int item2 = tuple.Item2;
			int num = (isIZ ? item2 : (item2 + 1));
			foreach (System.Func<Transform> item5 in item)
			{
				Transform parent = item5();
				GameObject gameObject3 = UnityEngine.Object.Instantiate(colorfulCardGameObject, parent);
				if (!(gameObject3 != null))
				{
					continue;
				}
				gameObject3.SetActive(value: true);
				gameObject3.transform.position = colorfulCardGameObject.transform.position;
				gameObject3.transform.localPosition = colorfulCardGameObject.transform.localPosition;
				gameObject3.transform.localScale = colorfulCardGameObject.transform.localScale;
				gameObject3.transform.localRotation = colorfulCardGameObject.transform.localRotation;
				Image component = gameObject3.transform.GetChild(0).GetChild(0).GetComponent<Image>();
				component.sprite = GameAPP.resourcesManager.plantPreviews[val].GetComponent<SpriteRenderer>().sprite;
				component.SetNativeSize();
				((TMP_Text)gameObject3.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>()).text = PlantDataManager.PlantData_Default[val].cost.ToString();
				RectTransform component2 = gameObject3.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>();
				for (int j = 0; j < num; j++)
				{
					Transform transform = UnityEngine.Object.Instantiate(gameObject3.transform.GetChild(1), gameObject3.transform);
					CardUI component3 = transform.GetComponent<CardUI>();
					((Component)(object)component3).gameObject.SetActive(value: true);
					Mouse.Instance.ChangeCardSprite(val, component3);
					transform.GetComponent<BoxCollider2D>().enabled = true;
					RectTransform component4 = transform.GetChild(0).GetComponent<RectTransform>();
					component2.localScale = component4.localScale;
					component2.sizeDelta = component4.sizeDelta;
					component3.thePlantType = val;
					component3.theSeedType = (int)val;
					component3.theSeedCost = PlantDataManager.PlantData_Default[val].cost;
					component3.fullCD = PlantDataManager.PlantData_Default[val].cd;
					component3.CD = component3.fullCD;
					component3.parent = gameObject3;
					if (list.Contains(val))
					{
						transform.gameObject.SetActive(value: false);
					}
					CheckCardState orAddComponent = gameObject3.GetOrAddComponent<CheckCardState>();
					if (!(orAddComponent == null))
					{
						orAddComponent.card = gameObject3;
						orAddComponent.cardType = component3.thePlantType;
					}
				}
				UnityEngine.Object.Destroy(gameObject3.transform.GetChild(1).gameObject);
			}
		}
		GameObject normalCardGameObject = Utils.GetNormalCardGameObject();
		if (normalCardGameObject == null)
		{
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<PlantType, (System.Collections.Generic.List<System.Func<Transform>>, int)> customNormalCard in CustomCore.CustomNormalCards)
		{
			customNormalCard.Deconstruct(out key, out value);
			(System.Collections.Generic.List<System.Func<Transform>>, int) tuple2 = value;
			PlantType val2 = key;
			System.Collections.Generic.List<System.Func<Transform>> item3 = tuple2.Item1;
			int item4 = tuple2.Item2;
			int num2 = (isIZ ? item4 : (item4 + 1));
			foreach (System.Func<Transform> item6 in item3)
			{
				Transform parent2 = item6();
				GameObject gameObject4 = UnityEngine.Object.Instantiate(normalCardGameObject, parent2);
				if (!(gameObject4 != null))
				{
					continue;
				}
				gameObject4.SetActive(value: true);
				gameObject4.transform.position = normalCardGameObject.transform.position;
				gameObject4.transform.localPosition = normalCardGameObject.transform.localPosition;
				gameObject4.transform.localScale = normalCardGameObject.transform.localScale;
				gameObject4.transform.localRotation = normalCardGameObject.transform.localRotation;
				Image component5 = gameObject4.transform.GetChild(0).GetChild(0).GetComponent<Image>();
				component5.sprite = GameAPP.resourcesManager.plantPreviews[val2].GetComponent<SpriteRenderer>().sprite;
				component5.SetNativeSize();
				((TMP_Text)gameObject4.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>()).text = PlantDataManager.PlantData_Default[val2].cost.ToString();
				RectTransform component6 = gameObject4.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>();
				for (int k = 0; k < num2; k++)
				{
					Transform transform2 = UnityEngine.Object.Instantiate(gameObject4.transform.GetChild(2), gameObject4.transform);
					Transform transform3 = UnityEngine.Object.Instantiate(gameObject4.transform.GetChild(1), gameObject4.transform);
					CardUI component7 = transform2.GetComponent<CardUI>();
					((Component)(object)component7).gameObject.SetActive(value: true);
					CardUI component8 = transform3.GetComponent<CardUI>();
					((Component)(object)component8).gameObject.SetActive(value: true);
					Mouse.Instance.ChangeCardSprite(val2, component7);
					Mouse.Instance.ChangeCardSprite(val2, component8);
					transform2.GetComponent<BoxCollider2D>().enabled = true;
					transform3.GetComponent<BoxCollider2D>().enabled = true;
					RectTransform component9 = transform2.GetChild(0).GetComponent<RectTransform>();
					component6.localScale = component9.localScale;
					component6.sizeDelta = component9.sizeDelta;
					component7.thePlantType = val2;
					component7.theSeedType = (int)val2;
					component7.theSeedCost = PlantDataManager.PlantData_Default[val2].cost;
					component7.fullCD = PlantDataManager.PlantData_Default[val2].cd;
					component8.thePlantType = val2;
					component8.theSeedType = (int)val2;
					component8.theSeedCost = PlantDataManager.PlantData_Default[val2].cost * 2;
					component8.fullCD = PlantDataManager.PlantData_Default[val2].cd;
					if (dictionary.ContainsKey(val2) && dictionary[val2].Contains(item: true))
					{
						transform3.gameObject.SetActive(value: false);
					}
					if (dictionary.ContainsKey(val2) && dictionary[val2].Contains(item: false))
					{
						transform2.gameObject.SetActive(value: false);
					}
					CheckCardState checkCardState = gameObject4.AddComponent<CheckCardState>();
					checkCardState.card = gameObject4;
					checkCardState.cardType = component7.thePlantType;
					checkCardState.isNormalCard = true;
				}
				UnityEngine.Object.Destroy(gameObject4.transform.GetChild(1).gameObject);
			}
		}
	}

	public static void SaveSkin()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		System.Collections.Generic.Dictionary<PlantType, int> dictionary = new System.Collections.Generic.Dictionary<PlantType, int>();
		foreach (var (key, value) in GameAPP.resourcesManager.plantSkinDic)
		{
			if (CustomCore.CustomPlantsSkin.ContainsKey(key))
			{
				dictionary.Add(key, value);
			}
		}
		string contents = JsonSerializer.Serialize(dictionary);
		string text = Path.Combine(Application.persistentDataPath, "Skin");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string path = Path.Combine(text, "skin.json");
		if (!File.Exists(path))
		{
			File.Create(path).Dispose();
		}
		File.WriteAllText(path, contents);
	}
}
