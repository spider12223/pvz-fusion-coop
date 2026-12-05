using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

public class OblivionLunarCabbageComponent : MonoBehaviour
{
	public static int PlantID;

	private LunarCabbage plant;

	private float lastMoonSummonTime;

	private const float MoonSummonInterval = 30f;

	private static Lunar cachedLunarInstance;

	private static float lastLunarCheckTime;

	private const float LunarCheckInterval = 0.5f;

	public OblivionLunarCabbageComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	static OblivionLunarCabbageComponent()
	{
		PlantID = 822;
		cachedLunarInstance = null;
		lastLunarCheckTime = 0f;
		ClassInjector.RegisterTypeInIl2Cpp<OblivionLunarCabbageComponent>();
	}

	private void Awake()
	{
		try
		{
			if (gameObject == null)
			{
				if (Core.Instance != null)
				{
					Core.Instance.Log.LogWarning("OblivionLunarCabbage: Awake() 时 gameObject 为 null");
				}
				return;
			}
			plant = GetComponent<LunarCabbage>();
			if ((UnityEngine.Object)(object)plant == null && Core.Instance != null)
			{
				Core.Instance.Log.LogError("OblivionLunarCabbage: 无法获取LunarCabbage组件");
			}
		}
		catch (Exception ex)
		{
			if (Core.Instance != null)
			{
				ManualLogSource log = Core.Instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: Awake() 初始化失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void Start()
	{
		if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null || ((Component)(object)plant).transform == null)
		{
			if (Core.Instance != null)
			{
				Core.Instance.Log.LogWarning("OblivionLunarCabbage: Start() 时 plant 或其属性为 null");
			}
			return;
		}
		try
		{
			if (((Plant)plant).shoot == null)
			{
				if (((Component)(object)plant).gameObject != null && ((Component)(object)plant).transform != null)
				{
					((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
					if (((Plant)plant).shoot == null)
					{
						((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("shoot");
					}
					if (((Plant)plant).shoot == null)
					{
						((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot1");
					}
				}
				if (((Plant)plant).shoot == null)
				{
					if (((Component)(object)plant).transform != null)
					{
						GameObject gameObject = new GameObject("Shoot");
						gameObject.transform.SetParent(((Component)(object)plant).transform);
						gameObject.transform.localPosition = new Vector3(0f, 0.9f, 0f);
						((Plant)plant).shoot = gameObject.transform;
						if (Core.Instance != null)
						{
							Core.Instance.Log.LogInfo("OblivionLunarCabbage: 创建了默认射击点");
						}
					}
				}
				else if (((Plant)plant).shoot != null)
				{
					Vector3 localPosition = ((Plant)plant).shoot.localPosition;
					localPosition.y += 0.9f;
					((Plant)plant).shoot.localPosition = localPosition;
					if (Core.Instance != null)
					{
						ManualLogSource log = Core.Instance.Log;
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 找到射击点: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Plant)plant).shoot.name);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，已调整Y坐标");
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
			}
			else if (((Plant)plant).shoot != null)
			{
				Vector3 localPosition2 = ((Plant)plant).shoot.localPosition;
				localPosition2.y += 0.9f;
				((Plant)plant).shoot.localPosition = localPosition2;
			}
			if (!(((Entity)plant).axis == null) || !(((Component)(object)plant).transform != null))
			{
				return;
			}
			((Entity)plant).axis = ((((Plant)plant).shoot != null) ? ((Plant)plant).shoot : ((Component)(object)plant).transform);
			if (Core.Instance != null)
			{
				ManualLogSource log2 = Core.Instance.Log;
				bool isEnabled2 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("OblivionLunarCabbage: 设置axis为 ");
					bepInExInfoLogInterpolatedStringHandler2.AppendFormatted((((Plant)plant).shoot != null) ? "shoot" : "transform");
				}
				log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
			}
		}
		catch (Exception ex)
		{
			if (Core.Instance != null)
			{
				ManualLogSource log3 = Core.Instance.Log;
				bool isEnabled3 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(36, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: Start() 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && Time.time - lastMoonSummonTime >= 30f)
		{
			if (Time.time - lastLunarCheckTime >= 0.5f)
			{
				cachedLunarInstance = Lunar.Instance;
				lastLunarCheckTime = Time.time;
			}
			if (!((UnityEngine.Object)(object)cachedLunarInstance != null) || !(((Component)(object)cachedLunarInstance).gameObject != null) || !((Component)(object)cachedLunarInstance).gameObject.activeInHierarchy)
			{
				SummonMoon(((Entity)plant).board);
				lastMoonSummonTime = Time.time;
			}
			else
			{
				lastMoonSummonTime = Time.time;
			}
		}
	}

	public static void SummonMoon(Board board)
	{
		if ((UnityEngine.Object)(object)board == null)
		{
			return;
		}
		try
		{
			Lunar instance = Lunar.Instance;
			if ((UnityEngine.Object)(object)instance != null && ((Component)(object)instance).gameObject != null && ((Component)(object)instance).gameObject.activeInHierarchy)
			{
				LunarDurationHelper.ExtendLunarDuration(instance);
				Core.Instance?.Log.LogInfo("OblivionLunarCabbage: 月亮已存在，延长持续时间");
			}
			else
			{
				LunarCabbage.CreateLunar(board);
				Core.Instance?.Log.LogInfo("OblivionLunarCabbage: 月亮已召唤");
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log = instance2.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 召唤月亮失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	[Obsolete("此方法已不再使用，伤害计算在LunarCabbageUniqueEffectPatch中处理")]
	public int GetLightLevelDamage()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return 3000;
		}
		int currentLightLevel = ((Plant)plant).currentLightLevel;
		return 100 * (currentLightLevel + 6) * 5;
	}

	public static void ShootBulletsToAllZombies(Plant plant)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((plant.shoot != null) ? plant.shoot : ((Component)(object)plant).transform).position;
			float endFlightTime = 1.5f;
			Thrower val = (Thrower)(object)((plant is Thrower) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				endFlightTime = val.flightTime;
			}
			int currentLightLevel = plant.currentLightLevel;
			int num = currentLightLevel;
			if (FrostMoonlightHelper.IsActive())
			{
				num = currentLightLevel * 2;
			}
			int damage = 100 * (num + 6) * 5;
			int num2 = 0;
			foreach (Zombie componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>())
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !(((Component)(object)componentsInChild).gameObject == null) && (int)componentsInChild.theStatus != 1 && (int)componentsInChild.theStatus != 10 && (int)componentsInChild.theStatus != 12 && !componentsInChild.isMindControlled && !(componentsInChild.col == null) && componentsInChild.col.enabled)
				{
					Bounds bounds = componentsInChild.col.bounds;
					Vector2 vector = new Vector2(bounds.center.x, bounds.max.y);
					float[] array = CalculateProjectileParameters(new Vector2(position.x, position.y), 1f, vector, 2f, vector, endFlightTime);
					Bullet val2 = CreateBullet.Instance.SetBullet(position.x, position.y, componentsInChild.theZombieRow, (BulletType)169, (BulletMoveWay)8, false);
					if ((UnityEngine.Object)(object)val2 != null && array != null && array.Length >= 4)
					{
						val2.velocity = new Vector2(array[1], val2.velocity.y);
						val2.velocity = new Vector2(val2.velocity.x, array[2]);
						val2.acceleration = new Vector2(val2.acceleration.x, array[3]);
						val2.targetPlant = plant;
						val2.from = plant;
						val2.Damage = damage;
						num2++;
					}
				}
			}
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 向全场");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("个僵尸散射了");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("颗子弹");
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 散射子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static float[] CalculateProjectileParameters(Vector2 start, float startVy, Vector2 mid, float flightTime, Vector2 end, float endFlightTime)
	{
		float num;
		if (flightTime > 0f)
		{
			num = flightTime;
		}
		else
		{
			num = ((endFlightTime > 0f) ? endFlightTime : 1.2f);
		}
		float num2 = end.x - start.x;
		float num3 = end.y - start.y;
		float num4 = num2 / num;
		float num5 = (num3 + 2f * num * num) / num;
		float num6 = -4f;
		return new float[4] { num, num4, num5, num6 };
	}
}
