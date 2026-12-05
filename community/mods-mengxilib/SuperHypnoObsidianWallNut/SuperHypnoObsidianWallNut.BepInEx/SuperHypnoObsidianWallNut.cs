using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppSystem;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuperHypnoObsidianWallNut.BepInEx;

public class SuperHypnoObsidianWallNut(System.IntPtr i) : MonoBehaviour(i)
{
	public static int PlantID = 1600;

	private const int DAMAGE_LIMIT = 200;

	private const int TIRE_CRASH_DAMAGE = 200;

	private const int TIRE_CRASH_ENERGY_MIN = 10;

	private const int TIRE_CRASH_ENERGY_MAX = 20;

	private const float HYPNOSIS_CHANCE = 0.2f;

	private const float DOOM_HYPNOSIS_CHANCE = 0.1f;

	private const int CLICK_ENERGY_COST = 10;

	private ObsidianWallNut _cachedPlant;

	private bool _isInitText;

	private TextMeshPro _energyText;

	private TextMeshPro _energyTextShadow;

	private int _lastTireCrashFrame = -1;

	private float _lastHealth = -1f;

	private int _brokenStage;

	private const int FADE_SHROOM_EXPLOSION_COUNT = 4;

	public ObsidianWallNut Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null)
			{
				_cachedPlant = gameObject.GetComponent<ObsidianWallNut>();
			}
			return _cachedPlant;
		}
	}

	public int Energy { get; set; }

	private void Awake()
	{
		_cachedPlant = gameObject.GetComponent<ObsidianWallNut>();
		Energy = 0;
		if ((UnityEngine.Object)(object)_cachedPlant != null)
		{
			_lastHealth = ((Plant)_cachedPlant).thePlantHealth;
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_cachedPlant == null || ((Plant)_cachedPlant).thePlantHealth <= 0)
		{
			return;
		}
		CheckBrokenState();
		Transform transform = null;
		try
		{
			PropertyInfo property = ((object)_cachedPlant).GetType().GetProperty("textHead");
			if (property != null)
			{
				object value = property.GetValue(_cachedPlant);
				if (value != null)
				{
					GameObject gameObject = value as GameObject;
					if (gameObject != null)
					{
						transform = gameObject.transform;
					}
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)_cachedPlant).transform.FindChild("TextHead");
				if (transform == null)
				{
					transform = ((Component)(object)_cachedPlant).transform.FindChild("textHead");
				}
			}
			catch
			{
			}
		}
		if (_isInitText && transform != null)
		{
			UpdateText();
		}
		if (_isInitText || !(transform != null))
		{
			return;
		}
		try
		{
			transform.GetChild(0);
			InitText();
			_isInitText = true;
		}
		catch (System.Exception)
		{
		}
	}

	public static void OnClick(Plant plant)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null || !((Component)(object)plant).gameObject.activeInHierarchy || (int)plant.thePlantType != PlantID)
		{
			return;
		}
		SuperHypnoObsidianWallNut component = ((Component)(object)plant).gameObject.GetComponent<SuperHypnoObsidianWallNut>();
		if (!(component == null) && component.Energy >= 10)
		{
			component.Energy -= 10;
			int thePlantColumn = plant.thePlantColumn;
			int thePlantRow = plant.thePlantRow;
			int num = thePlantColumn + 1;
			if ((UnityEngine.Object)(object)Board.Instance != null && (num >= Board.Instance.columnNum || num < 0))
			{
				num = thePlantColumn;
			}
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				Board.Instance.boardAction.SetDoom(num, thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
			}
			GameAPP.PlaySound(58, 0.5f, 1f);
		}
	}

	public void HandleTireCrash(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)Plant == null || ((Component)(object)Plant).gameObject == null || !((Component)(object)Plant).gameObject.activeInHierarchy)
		{
			return;
		}
		int frameCount = Time.frameCount;
		if (_lastTireCrashFrame == frameCount)
		{
			return;
		}
		_lastTireCrashFrame = frameCount;
		ApplySelfDamage((Plant)(object)Plant, 200);
		int num = ((Plant)Plant).thePlantColumn + 1;
		if ((UnityEngine.Object)(object)Board.Instance != null && (num >= Board.Instance.columnNum || num < 0))
		{
			num = ((Plant)Plant).thePlantColumn;
		}
		TriggerSuperHypnoDoomExplosion(num, ((Plant)Plant).thePlantRow);
		int num2 = UnityEngine.Random.Range(10, 21);
		Energy += num2;
		if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).gameObject != null && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.isMindControlled && !zombie.beforeDying)
		{
			float value = UnityEngine.Random.value;
			if (value < 0.1f)
			{
				HypnoseZombieToDoomHypnose(zombie);
			}
			else if (value < 0.3f)
			{
				HypnoseZombie(zombie);
			}
		}
		GameAPP.PlaySound(58, 0.5f, 1f);
	}

	private void HypnoseZombie(Zombie zombie)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).gameObject == null) && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying)
		{
			float x = ((Component)(object)zombie).transform.position.x;
			int theZombieRow = zombie.theZombieRow;
			if ((UnityEngine.Object)(object)CreateZombie.Instance.SetZombieWithMindControl(theZombieRow, zombie.theZombieType, x, false) != null)
			{
				zombie.Die(2);
			}
		}
	}

	private void HypnoseZombieToDoomHypnose(Zombie zombie)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null || !((Component)(object)zombie).gameObject.activeInHierarchy || zombie.beforeDying)
		{
			return;
		}
		float x = ((Component)(object)zombie).transform.position.x;
		int theZombieRow = zombie.theZombieRow;
		ZombieType val = (ZombieType)120;
		Zombie val2 = CreateZombie.Instance.SetZombieWithMindControl(theZombieRow, val, x, false);
		if ((UnityEngine.Object)(object)val2 != null)
		{
			Zombie component = ((Component)(object)val2).GetComponent<Zombie>();
			if ((UnityEngine.Object)(object)component != null)
			{
				component.isDoom = true;
				component.doomWithPit = false;
			}
			zombie.Die(2);
		}
	}

	private void InitText()
	{
		if ((UnityEngine.Object)(object)_cachedPlant == null)
		{
			return;
		}
		Transform transform = null;
		try
		{
			PropertyInfo property = ((object)_cachedPlant).GetType().GetProperty("textHead");
			if (property != null)
			{
				object value = property.GetValue(_cachedPlant);
				if (value != null)
				{
					GameObject gameObject = value as GameObject;
					if (gameObject != null)
					{
						transform = gameObject.transform;
					}
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)_cachedPlant).transform.FindChild("TextHead");
				if (transform == null)
				{
					transform = ((Component)(object)_cachedPlant).transform.FindChild("textHead");
				}
			}
			catch
			{
			}
		}
		if (transform == null)
		{
			transform = ((Component)(object)_cachedPlant).transform;
		}
		if ((UnityEngine.Object)(object)_energyText == null)
		{
			_energyText = TrySetPlantText("能量", Color.green, new Vector2(0f, -0.7f), transform, "0", 1);
		}
		if ((UnityEngine.Object)(object)_energyTextShadow == null)
		{
			_energyTextShadow = TrySetPlantText("能量", Color.black, new Vector2(0.02f, -0.72f), transform, "0", 1);
		}
	}

	private void UpdateText()
	{
		if ((UnityEngine.Object)(object)_energyText != null)
		{
			((TMP_Text)_energyText).text = Energy.ToString();
		}
		if ((UnityEngine.Object)(object)_energyTextShadow != null)
		{
			((TMP_Text)_energyTextShadow).text = Energy.ToString();
		}
	}

	private void CheckBrokenState()
	{
		if (!((UnityEngine.Object)(object)_cachedPlant == null))
		{
			float num = ((Plant)_cachedPlant).thePlantHealth;
			float num2 = ((Plant)_cachedPlant).thePlantMaxHealth;
			if (_brokenStage == 0 && num <= num2 * 2f / 3f)
			{
				_brokenStage = 1;
				TriggerFadeShroomExplosions();
			}
			else if (_brokenStage == 1 && num <= num2 * 1f / 3f)
			{
				_brokenStage = 2;
				TriggerFadeShroomExplosions();
			}
			_lastHealth = num;
		}
	}

	private void TriggerFadeShroomExplosions()
	{
		if (!((UnityEngine.Object)(object)_cachedPlant == null))
		{
			int thePlantColumn = ((Plant)_cachedPlant).thePlantColumn;
			int thePlantRow = ((Plant)_cachedPlant).thePlantRow;
			int num = thePlantColumn + 1;
			if ((UnityEngine.Object)(object)Board.Instance != null && (num >= Board.Instance.columnNum || num < 0))
			{
				num = thePlantColumn;
			}
			for (int i = 0; i < 4; i++)
			{
				TriggerSuperHypnoDoomExplosion(num, thePlantRow);
			}
			GameAPP.PlaySound(58, 0.5f, 1f);
		}
	}

	private void TriggerSuperHypnoDoomExplosion(int column, int row)
	{
		if (!((UnityEngine.Object)(object)Board.Instance == null))
		{
			Board.Instance.boardAction.SetDoom(column, row, true, default(Vector2), 1800, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25)) /* 4.0.5 doom effect code 3 dropped */;
			SetZombieForHypnoDoom(column, row);
			if (row > 0)
			{
				SetZombieForHypnoDoom(column, row - 1);
			}
			if (row < Board.Instance.rowNum - 1)
			{
				SetZombieForHypnoDoom(column, row + 1);
			}
		}
	}

	private void SetZombieForHypnoDoom(int column, int row)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && !((UnityEngine.Object)(object)_cachedPlant == null))
		{
			ZombieType val = (((int)Board.Instance.GetBoxType(column, row) != 1) ? ((ZombieType)43) : ((ZombieType)205));
			float x = ((Component)(object)_cachedPlant).transform.position.x;
			CreateZombie instance = CreateZombie.Instance;
			if (!((UnityEngine.Object)(object)instance == null))
			{
				instance.SetZombieWithMindControl(row, val, x, false);
			}
		}
	}

	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 2.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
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
