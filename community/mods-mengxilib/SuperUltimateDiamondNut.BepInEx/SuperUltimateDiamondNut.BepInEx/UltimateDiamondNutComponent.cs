using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

public class UltimateDiamondNutComponent : MonoBehaviour
{
	private class PendingRoll
	{
		public BigSunNut ball;

		public float start;
	}

	private BigSunNut clickBall;

	private float clickRollStartTime;

	private System.Collections.Generic.List<PendingRoll> autoPending;

	private const float RollDelay = 1f;

	private const float AxisSpawnYOffset = 3.15f;

	private const float SmokeYOffset = 0.22f;

	private const float AutoAxisSpawnYOffset = 18f;

	private float energy;

	private const int MaxSummonsPerFrame = 3;

	private int amplifyClicks;

	public UltimateSunNut Plant => gameObject.GetComponent<UltimateSunNut>();

	public UltimateDiamondNutComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateDiamondNutComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateDiamondNutComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private static bool IsMouseHoldingPlant()
	{
		try
		{
			Mouse val = Mouse.Instance ?? UnityEngine.Object.FindObjectOfType<Mouse>();
			if ((UnityEngine.Object)(object)val == null)
			{
				return false;
			}
			string[] array = new string[5] { "isHolding", "isHold", "isPlanting", "isHaveSeed", "holding" };
			Type type = ((object)val).GetType();
			string[] array2 = array;
			foreach (string text in array2)
			{
				try
				{
					FieldInfo field = type.GetField(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null && field.FieldType == typeof(bool) && (bool)field.GetValue(val))
					{
						return true;
					}
					PropertyInfo property = type.GetProperty(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (property != null && property.PropertyType == typeof(bool) && (bool)property.GetValue(val, null))
					{
						return true;
					}
				}
				catch
				{
				}
			}
			array2 = new string[7] { "holdPlant", "holdingPlant", "theHoldingPlant", "curSeed", "theSeed", "seed", "dragObj" };
			foreach (string text2 in array2)
			{
				try
				{
					FieldInfo field2 = type.GetField(text2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field2 != null && field2.GetValue(val) != null)
					{
						return true;
					}
					PropertyInfo property2 = type.GetProperty(text2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (property2 != null && property2.GetValue(val, null) != null)
					{
						return true;
					}
				}
				catch
				{
				}
			}
			array2 = new string[3] { "curSeedType", "theSeedType", "selectedSeedType" };
			foreach (string text3 in array2)
			{
				try
				{
					FieldInfo field3 = type.GetField(text3, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field3 != null)
					{
						object value = field3.GetValue(val);
						if (value != null && !value.Equals(null))
						{
							return true;
						}
					}
					PropertyInfo property3 = type.GetProperty(text3, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (property3 != null)
					{
						object value2 = property3.GetValue(val, null);
						if (value2 != null && !value2.Equals(null))
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static UltimateDiamondNutComponent EnsureComponent(Plant plant)
	{
		UltimateDiamondNutComponent component = ((Component)(object)plant).GetComponent<UltimateDiamondNutComponent>();
		if (component != null)
		{
			return component;
		}
		return ((Component)(object)plant).gameObject.AddComponent<UltimateDiamondNutComponent>();
	}

	public void Awake()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UltimateSunNut plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		autoPending = new System.Collections.Generic.List<PendingRoll>(4);
		_ = GameAPP.theGameStatus;
		((Plant)(object)plant).DisableDisMix();
		try
		{
			((Plant)plant).attackDamage = 0;
		}
		catch
		{
		}
	}

	public void Update()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		if (energy >= 100f)
		{
			int num = Mathf.Min((int)(energy / 100f), 3);
			if (num > 0)
			{
				energy -= (float)num * 100f;
				SyncEnergyText();
				for (int i = 0; i < num; i++)
				{
					AutoSummonBigBallWithAmplify();
				}
			}
		}
		if ((UnityEngine.Object)(object)clickBall != null && (int)((Plant)clickBall).theStatus != 27 && Time.time >= clickRollStartTime)
		{
			((Plant)clickBall).theStatus = (PlantStatus)27;
		}
		if (autoPending == null || autoPending.Count <= 0)
		{
			return;
		}
		for (int num2 = autoPending.Count - 1; num2 >= 0; num2--)
		{
			PendingRoll pendingRoll = autoPending[num2];
			if (pendingRoll == null || (UnityEngine.Object)(object)pendingRoll.ball == null)
			{
				autoPending.RemoveAt(num2);
			}
			else if ((int)((Plant)pendingRoll.ball).theStatus == 27)
			{
				autoPending.RemoveAt(num2);
			}
			else if (Time.time >= pendingRoll.start)
			{
				((Plant)pendingRoll.ball).theStatus = (PlantStatus)27;
				autoPending.RemoveAt(num2);
			}
		}
	}

	public static void OnClick(Plant plant)
	{
		EnsureComponent(plant).HandleClick(plant);
	}

	private void HandleClick(Plant plant)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		try
		{
			if (IsMouseHoldingPlant())
			{
				return;
			}
		}
		catch
		{
		}
		Board board = ((Entity)plant).board;
		if ((UnityEngine.Object)(object)board == null)
		{
			return;
		}
		int thePlantColumn = plant.thePlantColumn;
		int num = plant.thePlantColumn + 1;
		int num2 = 3000;
		if (Lawnf.TravelAdvanced((AdvBuff)4))
		{
			num2 = (int)((float)num2 * 0.4f);
		}
		if (board.theMoney < num2)
		{
			return;
		}
		Money instance = Money.Instance;
		if ((UnityEngine.Object)(object)instance != null)
		{
			instance.UsedEvent(plant.thePlantColumn, plant.thePlantRow, num2);
		}
		plant.Recover(4000f, (DamageType)0, true, false);
		AddEnergy(10f);
		try
		{
			GameAPP.PlaySound(22, 0.5f, 1f);
		}
		catch
		{
		}
		if ((UnityEngine.Object)(object)clickBall != null && (int)((Plant)clickBall).theStatus != 27)
		{
			clickBall.Larger();
			try
			{
				if (((Component)(object)clickBall).gameObject != null && amplifyClicks < 13)
				{
					Il2CppArrayBase<Transform> componentsInChildren = ((Component)(object)clickBall).gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
					bool flag = false;
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						Transform transform = componentsInChildren[i];
						if (!(transform == null))
						{
							string text = transform.name;
							if (!string.IsNullOrEmpty(text) && text.StartsWith("Wallnut_body", StringComparison.Ordinal))
							{
								Vector3 localPosition = transform.localPosition;
								localPosition.y += 0.05f;
								transform.localPosition = localPosition;
								flag = true;
							}
						}
					}
					if (flag)
					{
						amplifyClicks++;
					}
				}
			}
			catch
			{
			}
			BigSunNut val = clickBall;
			((Plant)val).attackDamage = ((Plant)val).attackDamage + 1200;
			DiamondBallRollComponent component = ((Component)(object)clickBall).GetComponent<DiamondBallRollComponent>();
			if (component != null)
			{
				component.Amplify(1, alsoIncreaseKnockback: true);
			}
		}
		else
		{
			BigSunNut val2 = null;
			try
			{
				Plant val3 = CreatePlant.Instance.SetPlant(thePlantColumn, plant.thePlantRow, (PlantType)5129, (Plant)null, default(Vector2), false, true, (Plant)null);
				val2 = (((UnityEngine.Object)(object)val3 != null) ? ((Component)(object)val3).GetComponent<BigSunNut>() : null);
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)val2 == null)
			{
				try
				{
					Plant val4 = CreatePlant.Instance.SetPlant(thePlantColumn, plant.thePlantRow, (PlantType)251, (Plant)null, default(Vector2), false, true, (Plant)null);
					val2 = (((UnityEngine.Object)(object)val4 != null) ? ((Component)(object)val4).GetComponent<BigSunNut>() : null);
				}
				catch
				{
				}
			}
			if ((UnityEngine.Object)(object)val2 == null && SuperUltimateDiamondNutCore.s_bigNutPrefab2 != null)
			{
				try
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(SuperUltimateDiamondNutCore.s_bigNutPrefab2);
					if (gameObject != null)
					{
						Mouse val5 = UnityEngine.Object.FindObjectOfType<Mouse>();
						float num3 = ((Component)(object)plant).transform.position.x;
						float y = ((Component)(object)plant).transform.position.y;
						if ((UnityEngine.Object)(object)val5 != null)
						{
							num3 = val5.GetBoxXFromColumn(num);
							y = val5.GetLandY(num3, plant.thePlantRow) + 0.8f;
						}
						gameObject.transform.position = new Vector3(num3, y, 0f);
						try
						{
							BottomFixUtil.AlignShadowToRowGround(gameObject, plant.thePlantRow);
						}
						catch
						{
						}
						Plant component2 = gameObject.GetComponent<Plant>();
						if ((UnityEngine.Object)(object)component2 != null)
						{
							component2.thePlantColumn = thePlantColumn;
							component2.thePlantRow = plant.thePlantRow;
							((Entity)component2).board = board;
						}
						val2 = gameObject.GetComponent<BigSunNut>();
					}
				}
				catch
				{
				}
			}
			if ((UnityEngine.Object)(object)val2 != null)
			{
				clickBall = val2;
				((Plant)clickBall).attackDamage = Mathf.Max(((Plant)clickBall).attackDamage, 1800);
				amplifyClicks = 0;
				UltimateSunNut component3 = base.gameObject.GetComponent<UltimateSunNut>();
				if ((UnityEngine.Object)(object)component3 != null)
				{
					((Plant)component3).targetPlant = (Plant)(object)clickBall;
				}
				try
				{
					BottomFixUtil.KeepBottomFixed(clickBall);
				}
				catch
				{
				}
				if (((Entity)clickBall).axis != null)
				{
					Vector3 position = ((Entity)clickBall).axis.position;
					try
					{
						Mouse val6 = UnityEngine.Object.FindObjectOfType<Mouse>();
						if ((UnityEngine.Object)(object)val6 != null)
						{
							position.x = val6.GetBoxXFromColumn(num);
							position.y = val6.GetLandY(position.x, plant.thePlantRow) + 3.15f;
							((Entity)clickBall).axis.position = position;
							try
							{
								BottomFixUtil.AlignShadowToRowGround(((Component)(object)clickBall).gameObject, plant.thePlantRow);
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					try
					{
						Mouse val7 = Mouse.Instance ?? UnityEngine.Object.FindObjectOfType<Mouse>();
						float num4 = (((UnityEngine.Object)(object)val7 != null) ? val7.GetLandY(position.x, plant.thePlantRow) : position.y);
						ParticleManager.Instance.SetParticle((ParticleType)11, new Vector2(position.x, num4 + 0.08f), ((Plant)clickBall).thePlantRow, true, 0f);
					}
					catch
					{
					}
				}
				((Component)(object)clickBall).gameObject.AddComponent<DiamondBallRollComponent>().Initialize(withKnockback: true, coinPerNewHit: true, 0.02f, 1800);
			}
		}
		clickRollStartTime = Time.time + 1f;
	}

	private void AutoSummonBigBallWithAmplify()
	{
		UltimateSunNut plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		int num = ((Plant)plant).thePlantColumn + 1;
		GameObject gameObject = null;
		try
		{
			Plant val = CreatePlant.Instance.SetPlant(thePlantColumn, ((Plant)plant).thePlantRow, (PlantType)5129, (Plant)null, default(Vector2), false, true, (Plant)null);
			if ((UnityEngine.Object)(object)val != null)
			{
				gameObject = ((Component)(object)val).gameObject;
			}
		}
		catch
		{
		}
		if (gameObject == null)
		{
			try
			{
				Plant val2 = CreatePlant.Instance.SetPlant(thePlantColumn, ((Plant)plant).thePlantRow, (PlantType)251, (Plant)null, default(Vector2), false, true, (Plant)null);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					gameObject = ((Component)(object)val2).gameObject;
				}
			}
			catch
			{
			}
		}
		if (gameObject == null && SuperUltimateDiamondNutCore.s_bigNutPrefab2 != null)
		{
			try
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(SuperUltimateDiamondNutCore.s_bigNutPrefab2);
				if (gameObject2 != null)
				{
					Mouse val3 = UnityEngine.Object.FindObjectOfType<Mouse>();
					float num2 = ((Component)(object)plant).transform.position.x;
					float y = ((Component)(object)plant).transform.position.y;
					if ((UnityEngine.Object)(object)val3 != null)
					{
						num2 = val3.GetBoxXFromColumn(num);
						y = val3.GetLandY(num2, ((Plant)plant).thePlantRow) + 18f;
					}
					gameObject2.transform.position = new Vector3(num2, y, 0f);
					Plant component = gameObject2.GetComponent<Plant>();
					if ((UnityEngine.Object)(object)component != null)
					{
						component.thePlantColumn = thePlantColumn;
						component.thePlantRow = ((Plant)plant).thePlantRow;
						((Entity)component).board = ((Entity)plant).board;
					}
					gameObject = gameObject2;
				}
			}
			catch
			{
			}
		}
		if (gameObject == null)
		{
			return;
		}
		BigSunNut component2 = gameObject.GetComponent<BigSunNut>();
		if ((UnityEngine.Object)(object)component2 == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			component2.Larger();
			try
			{
				BottomFixUtil.KeepBottomFixed(component2);
			}
			catch
			{
			}
		}
		Vector3 vector = ((Component)(object)component2).transform.position;
		try
		{
			BottomFixUtil.KeepBottomFixed(component2);
			Mouse val4 = UnityEngine.Object.FindObjectOfType<Mouse>();
			if ((UnityEngine.Object)(object)val4 != null && ((Entity)component2).axis != null)
			{
				Vector3 position = ((Entity)component2).axis.position;
				position.x = val4.GetBoxXFromColumn(num);
				position.y = val4.GetLandY(position.x, ((Plant)plant).thePlantRow) + 18f;
				((Entity)component2).axis.position = position;
				vector = position;
				try
				{
					BottomFixUtil.AlignShadowToRowGround(((Component)(object)component2).gameObject, ((Plant)plant).thePlantRow);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		try
		{
			Mouse val5 = Mouse.Instance ?? UnityEngine.Object.FindObjectOfType<Mouse>();
			float num3 = vector.x;
			float y2 = vector.y;
			if ((UnityEngine.Object)(object)val5 != null)
			{
				num3 = val5.GetBoxXFromColumn(num);
				y2 = val5.GetLandY(num3, ((Plant)plant).thePlantRow) + 0.08f;
			}
			ParticleManager instance = ParticleManager.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.SetParticle((ParticleType)11, new Vector2(num3, y2), ((Plant)plant).thePlantRow, true, 0f);
			}
		}
		catch
		{
		}
		((Plant)component2).attackDamage = Mathf.Max(((Plant)component2).attackDamage, 1800);
		((Plant)component2).attackDamage = ((Plant)component2).attackDamage + 6000;
		DiamondBallRollComponent diamondBallRollComponent = ((Component)(object)component2).gameObject.AddComponent<DiamondBallRollComponent>();
		diamondBallRollComponent.Initialize(withKnockback: true, coinPerNewHit: true, 0.02f, 1800);
		diamondBallRollComponent.SetShadowDownOffset(0.1f);
		if (autoPending == null)
		{
			autoPending = new System.Collections.Generic.List<PendingRoll>(4);
		}
		autoPending.Add(new PendingRoll
		{
			ball = component2,
			start = Time.time + 1f
		});
	}

	private void AddEnergy(float value)
	{
		energy += value;
		if (energy < 0f)
		{
			energy = 0f;
		}
		SyncEnergyText();
	}

	private void SyncEnergyText()
	{
		UltimateSunNut plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		((Plant)plant).attributeCount = Mathf.RoundToInt(energy);
		try
		{
			((Plant)plant).UpdateText();
		}
		catch (Exception)
		{
		}
	}

	public void OnMoneyIncreased()
	{
		OnMoneyIncreased(1);
	}

	public void OnMoneyIncreased(int moneyDelta)
	{
		OnMoneyIncreased((long)moneyDelta);
	}

	public void OnMoneyIncreased(long moneyDelta)
	{
		if (moneyDelta > 0)
		{
			AddEnergy(moneyDelta);
		}
	}

	public static void TickMoneyIncreaseWatcher()
	{
	}

	public static void NotifyMoneyObtained(long amount)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (amount <= 0)
		{
			return;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.dying && (int)item.thePlantType == 5128)
				{
					EnsureComponent(item).OnMoneyIncreased(amount);
				}
			}
		}
		catch
		{
		}
	}
}
