using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using UnityEngine;

namespace ObsidianSeed_BepInEx;

internal class ObsidianSeed : MonoBehaviour
{
	public float growTime = 90f;

	private const int DAMAGE_LIMIT = 50;

	private float damageCheckTimer;

	private const float DAMAGE_CHECK_INTERVAL = 0.1f;

	public WallNut plant => gameObject.GetComponent<WallNut>();

	public void Start()
	{
		if (ObsidianMelonpult.Buff != -1 && Lawnf.TravelAdvanced((AdvBuff)ObsidianMelonpult.Buff))
		{
			growTime = 30f;
			Debug.Log("黑曜石西瓜植物BepInEx版本: 检测到buff词条，生长时间缩短至30秒");
		}
		Debug.Log($"黑曜石西瓜植物BepInEx版本: ObsidianSeed组件初始化完成，生长时间: {growTime}秒");
	}

	public void Update()
	{
		damageCheckTimer += Time.deltaTime;
		if (damageCheckTimer >= 0.1f)
		{
			damageCheckTimer = 0f;
			ProtectAllPlants();
		}
		growTime -= Time.deltaTime;
		if (!(growTime <= 0f))
		{
			return;
		}
		Debug.Log("黑曜石西瓜植物BepInEx版本: 黑曜石西瓜生长完成，开始执行效果");
		if (ObsidianMelonpult.Buff != -1 && Lawnf.TravelAdvanced((AdvBuff)ObsidianMelonpult.Buff))
		{
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					MethodInfo method = typeof(Board).GetMethod("CreateFireLine");
					if (method != null)
					{
						object instance = Board.Instance;
						method.Invoke(instance, new object[6]
						{
							((Plant)plant).thePlantRow,
							1800,
							false,
							false,
							true,
							null
						});
						Debug.Log($"黑曜石西瓜植物BepInEx版本: 在行{((Plant)plant).thePlantRow}创建火线效果");
					}
					else
					{
						Debug.Log("黑曜石西瓜植物BepInEx版本: CreateFireLine方法不存在，尝试其他方法创建火线效果");
						for (int i = 0; i < 9; i++)
						{
							Vector3 vector = new Vector3(i, ((Plant)plant).thePlantRow, 0f);
							global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(10, vector, ((Plant)plant).thePlantRow, true);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建火线效果失败: " + ex.Message);
			}
			try
			{
				Vector3 position = ((Component)(object)plant).transform.position;
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(53, position, ((Plant)plant).thePlantRow, true);
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						Vector3 vector2 = position + new Vector3((float)j * 0.5f, (float)k * 0.5f, 0f);
						global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(52, vector2, ((Plant)plant).thePlantRow, true);
					}
				}
				Debug.Log($"黑曜石西瓜植物BepInEx版本: 在位置{position}创建冰冻效果");
			}
			catch (Exception ex2)
			{
				Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建冰冻效果失败: " + ex2.Message);
			}
		}
		try
		{
			((Plant)plant).Die((Plant.DieReason)0);
			Debug.Log("黑曜石西瓜植物BepInEx版本: 黑曜石西瓜死亡");
			if (!PlantPlacementHelper.TrySetPlant(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow, (PlantType)260))
			{
				Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建新植物失败: 未找到兼容的 SetPlant 方法");
			}
			else
			{
				Debug.Log($"黑曜石西瓜植物BepInEx版本: 在位置({((Plant)plant).thePlantColumn}, {((Plant)plant).thePlantRow})创建新的黑曜石西瓜");
			}
		}
		catch (Exception ex3)
		{
			Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建新植物失败: " + ex3.Message);
		}
		UnityEngine.Object.Destroy(this);
	}

	private void ProtectAllPlants()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance != null) || Lawnf.GetAllPlants() == null)
			{
				return;
			}
			for (int i = 0; i < Lawnf.GetAllPlants().Count; i++)
			{
				Plant val = Lawnf.GetAllPlants()[i];
				if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)plant) && val.thePlantHealth < val.thePlantMaxHealth)
				{
					int num = Mathf.Min(50, val.thePlantMaxHealth - val.thePlantHealth);
					if (num > 0)
					{
						ApplySelfDamage((Plant)(object)plant, num);
						val.thePlantHealth = Mathf.Min(val.thePlantHealth + num, val.thePlantMaxHealth);
						Debug.Log($"黑曜石西瓜植物BepInEx版本: 为植物{val.thePlantType}承受{num}点伤害");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("黑曜石西瓜植物BepInEx版本: 承伤逻辑出错: " + ex.Message);
		}
	}

	private static void ApplySelfDamage(Plant plant, int damage)
	{
		MethodInfo[] methods = typeof(Plant).GetMethods(BindingFlags.Instance | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if (!(methodInfo.Name != "TakeDamage"))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == 5 && parameters[0].ParameterType == typeof(int))
				{
					methodInfo.Invoke(plant, new object[5]
					{
						damage,
						null,
						(object)(DamageType)0,
						(object)(PlantType)(-1),
						false
					});
					break;
				}
				if (parameters.Length == 2 && parameters[0].ParameterType == typeof(int) && parameters[1].ParameterType == typeof(int))
				{
					methodInfo.Invoke(plant, new object[2] { damage, 0 });
					break;
				}
			}
		}
	}
}
