using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

public class DiamondNutComponent : MonoBehaviour
{
	private BigSunNut targetBall;

	private float rollStartTime;

	private const float RollDelay = 1f;

	private int amplifyClicks;

	private const float AxisSpawnYOffset = 3.15f;

	private const float SmokeYOffset = 0.22f;

	public SuperSunNut Plant => gameObject.GetComponent<SuperSunNut>();

	public DiamondNutComponent()
		: base(ClassInjector.DerivedConstructorPointer<DiamondNutComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DiamondNutComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SuperSunNut plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null))
		{
			_ = GameAPP.theGameStatus;
			((Plant)(object)plant).DisableDisMix();
		}
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)targetBall != null && (int)((Plant)targetBall).theStatus != 27 && Time.time >= rollStartTime)
		{
			((Plant)targetBall).theStatus = (PlantStatus)27;
		}
	}

	public static void OnClick(Plant plant)
	{
		DiamondNutComponent component = ((Component)(object)plant).GetComponent<DiamondNutComponent>();
		if (!(component == null))
		{
			component.HandleClick(plant);
		}
	}

	private void HandleClick(Plant plant)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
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
		try
		{
			GameAPP.PlaySound(22, 0.5f, 1f);
		}
		catch
		{
		}
		if ((UnityEngine.Object)(object)targetBall != null && (int)((Plant)targetBall).theStatus != 27)
		{
			targetBall.Larger();
			try
			{
				if (((Component)(object)targetBall).gameObject != null && amplifyClicks < 13)
				{
					Il2CppArrayBase<Transform> componentsInChildren = ((Component)(object)targetBall).gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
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
			BigSunNut val = targetBall;
			((Plant)val).attackDamage = ((Plant)val).attackDamage + 1200;
		}
		else
		{
			BigSunNut val2 = null;
			try
			{
				Plant val3 = CreatePlant.Instance.SetPlant(thePlantColumn, plant.thePlantRow, (PlantType)5127, (Plant)null, default(Vector2), false, true, (Plant)null);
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
			if ((UnityEngine.Object)(object)val2 == null && SuperUltimateDiamondNutCore.s_bigNutPrefab1 != null)
			{
				try
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(SuperUltimateDiamondNutCore.s_bigNutPrefab1);
					if (gameObject != null)
					{
						Mouse val5 = UnityEngine.Object.FindObjectOfType<Mouse>();
						float num3 = ((Component)(object)plant).transform.position.x;
						float y = ((Component)(object)plant).transform.position.y;
						if ((UnityEngine.Object)(object)val5 != null)
						{
							num3 = val5.GetBoxXFromColumn(num);
							y = val5.GetLandY(num3, plant.thePlantRow) + 3.15f;
						}
						gameObject.transform.position = new Vector3(num3, y, 0f);
						try
						{
							BottomFixUtil.AlignShadowToRowGround(gameObject, plant.thePlantRow, 2.5f);
						}
						catch
						{
						}
						Plant component = gameObject.GetComponent<Plant>();
						if ((UnityEngine.Object)(object)component != null)
						{
							component.thePlantColumn = thePlantColumn;
							component.thePlantRow = plant.thePlantRow;
							((Entity)component).board = board;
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
				targetBall = val2;
				((Plant)targetBall).attackDamage = Mathf.Max(((Plant)targetBall).attackDamage, 1800);
				amplifyClicks = 0;
				SuperSunNut component2 = base.gameObject.GetComponent<SuperSunNut>();
				if ((UnityEngine.Object)(object)component2 != null)
				{
					((Plant)component2).targetPlant = (Plant)(object)targetBall;
				}
				try
				{
					Mouse val6 = UnityEngine.Object.FindObjectOfType<Mouse>();
					if ((UnityEngine.Object)(object)val6 != null && ((Entity)targetBall).axis != null)
					{
						Vector3 position = ((Entity)targetBall).axis.position;
						position.x = val6.GetBoxXFromColumn(num);
						position.y = val6.GetLandY(position.x, plant.thePlantRow) + 3.15f;
						((Entity)targetBall).axis.position = position;
						try
						{
							BottomFixUtil.AlignShadowToRowGround(((Component)(object)targetBall).gameObject, plant.thePlantRow, 2.5f);
						}
						catch
						{
						}
						try
						{
							Mouse val7 = Mouse.Instance ?? UnityEngine.Object.FindObjectOfType<Mouse>();
							float num4 = (((UnityEngine.Object)(object)val7 != null) ? val7.GetLandY(position.x, plant.thePlantRow) : position.y);
							ParticleManager instance2 = ParticleManager.Instance;
							if ((UnityEngine.Object)(object)instance2 != null)
							{
								instance2.SetParticle((ParticleType)11, new Vector2(position.x, num4 + 0.08f), ((Plant)targetBall).thePlantRow, true, 0f);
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
				((Component)(object)targetBall).gameObject.AddComponent<DiamondBallRollComponent>().Initialize(withKnockback: false, coinPerNewHit: false, 0.02f, 1800);
			}
		}
		rollStartTime = Time.time + 1f;
	}
}
