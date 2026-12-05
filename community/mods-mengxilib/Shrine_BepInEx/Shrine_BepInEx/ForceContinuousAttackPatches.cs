using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace Shrine_BepInEx;

public static class ForceContinuousAttackPatches
{
	public class SnowLotusEssenceComponent : MonoBehaviour
	{
		private Plant shrinePlant;

		private float fallTimer;

		private bool hasFallen;

		private float maxHeight;

		private float currentHeight;

		public SnowLotusEssenceComponent()
			: base(ClassInjector.DerivedConstructorPointer<SnowLotusEssenceComponent>())
		{
			ClassInjector.DerivedConstructorBody(this);
		}

		public SnowLotusEssenceComponent(IntPtr ptr)
			: base(ptr)
		{
		}

		public void Initialize(Plant shrine)
		{
			shrinePlant = shrine;
			maxHeight = transform.position.y + 5f;
			currentHeight = transform.position.y;
		}

		private void Update()
		{
			try
			{
				if (!hasFallen)
				{
					currentHeight += Time.deltaTime * 3f;
					transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);
					if (currentHeight >= maxHeight)
					{
						hasFallen = true;
						fallTimer = 0f;
					}
				}
				else
				{
					currentHeight -= Time.deltaTime * 2f;
					transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);
					if (currentHeight <= transform.position.y)
					{
						TriggerHealingEffect();
						UnityEngine.Object.Destroy(gameObject);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(58, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: SnowLotusEssenceComponent Update 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void TriggerHealingEffect()
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				Vector3 position = transform.position;
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType != 820 && Vector3.Distance(((Component)(object)allPlant).transform.position, position) <= 3f)
					{
						HealPlant(allPlant);
						TemporarilyBoostAttackSpeed(allPlant);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(46, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: TriggerHealingEffect 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}

		private void HealPlant(Plant plant)
		{
			try
			{
				FieldInfo field = ((object)plant).GetType().GetField("thePlantHealth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					int num = (int)field.GetValue(plant);
					FieldInfo field2 = ((object)plant).GetType().GetField("thePlantMaxHealth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field2 != null)
					{
						int val = (int)field2.GetValue(plant);
						field.SetValue(plant, Math.Min(val, num + 100));
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: HealPlant 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}

		private void TemporarilyBoostAttackSpeed(Plant plant)
		{
			try
			{
				TemporaryAttackSpeedBoost temporaryAttackSpeedBoost = ((Component)(object)plant).gameObject.AddComponent<TemporaryAttackSpeedBoost>();
				if (temporaryAttackSpeedBoost != null)
				{
					temporaryAttackSpeedBoost.Initialize(plant, 10f);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(53, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: TemporarilyBoostAttackSpeed 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public class TemporaryAttackSpeedBoost : MonoBehaviour
	{
		private Plant targetPlant;

		private float duration;

		private float timer;

		private float originalAnimSpeed = 1f;

		public TemporaryAttackSpeedBoost()
			: base(ClassInjector.DerivedConstructorPointer<TemporaryAttackSpeedBoost>())
		{
			ClassInjector.DerivedConstructorBody(this);
		}

		public TemporaryAttackSpeedBoost(IntPtr ptr)
			: base(ptr)
		{
		}

		public void Initialize(Plant plant, float boostDuration)
		{
			targetPlant = plant;
			duration = boostDuration;
			Animator component = ((Component)(object)plant).GetComponent<Animator>();
			if (component != null)
			{
				originalAnimSpeed = component.speed;
				component.speed = 3f;
			}
		}

		private void Update()
		{
			try
			{
				timer += Time.deltaTime;
				if (!(timer >= duration))
				{
					return;
				}
				if ((UnityEngine.Object)(object)targetPlant != null)
				{
					Animator component = ((Component)(object)targetPlant).GetComponent<Animator>();
					if (component != null)
					{
						component.speed = originalAnimSpeed;
					}
				}
				UnityEngine.Object.Destroy(this);
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Instance.Logger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(58, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: TemporaryAttackSpeedBoost Update 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	private static float iceBulletTimer;

	private const float ICE_BULLET_INTERVAL = 5f;

	public static void PlantUpdatePostfix(Plant __instance)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		try
		{
			if (CheckShrineOnField() && (UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType != 820 && (int)__instance.thePlantType != 909)
			{
				ForceContinuousAttack(__instance);
			}
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 820)
			{
				ProcessSnowLotusSkill(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantUpdatePostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ProcessSnowLotusSkill(Plant shrinePlant)
	{
		try
		{
			iceBulletTimer += Time.deltaTime;
			if (iceBulletTimer >= 5f)
			{
				iceBulletTimer = 0f;
				LaunchSnowLotusEssence(shrinePlant);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(47, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ProcessSnowLotusSkill 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void LaunchSnowLotusEssence(Plant shrinePlant)
	{
		try
		{
			Vector3 position = ((Component)(object)shrinePlant).transform.position;
			GameObject gameObject = new GameObject("SnowLotusEssence");
			gameObject.transform.position = position;
			SnowLotusEssenceComponent snowLotusEssenceComponent = gameObject.AddComponent<SnowLotusEssenceComponent>();
			if (snowLotusEssenceComponent != null)
			{
				snowLotusEssenceComponent.Initialize(shrinePlant);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: LaunchSnowLotusEssence 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ForceContinuousAttack(Plant plant)
	{
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(plant, 0f);
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(plant, 0f);
			}
			string[] array = new string[5] { "thePlantAttackInterval", "attackInterval", "theAttackInterval", "shootInterval", "fireInterval" };
			foreach (string name in array)
			{
				FieldInfo field3 = ((object)plant).GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field3 != null && field3.FieldType == typeof(float))
				{
					field3.SetValue(plant, 0f);
				}
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				array = new string[4] { "theAttackInterval", "attackInterval", "shootInterval", "fireInterval" };
				foreach (string name2 in array)
				{
					FieldInfo field4 = ((object)val).GetType().GetField(name2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field4 != null && field4.FieldType == typeof(float))
					{
						field4.SetValue(val, 0f);
					}
				}
			}
			Animator component = ((Component)(object)plant).GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 5f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(47, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ForceContinuousAttack 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static bool CheckShrineOnField()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return false;
			}
			if (Time.frameCount % 10 == 0)
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: CheckShrineOnField 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			return false;
		}
	}
}
