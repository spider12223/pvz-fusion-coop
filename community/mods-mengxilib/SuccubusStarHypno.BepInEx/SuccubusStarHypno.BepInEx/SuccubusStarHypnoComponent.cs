using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

public class SuccubusStarHypnoComponent : MonoBehaviour
{
	public StarHypno plant;

	private float _meteorTimer;

	private float _fusionTimer;

	private static int _globalMeteorHitCount = 0;

	private static readonly System.Collections.Generic.List<SuccubusStarHypnoComponent> _allComponents = new System.Collections.Generic.List<SuccubusStarHypnoComponent>(32);

	private static float _globalMeteorTimer = 1f;

	private static float _globalHypnoBombTimer = 5f;

	private float _demonTimer;

	private int _demonHealthSnapshot = -1;

	private static GameObject _globalDemonCornerFx;

	private static int _globalDemonOwners = 0;

	private bool _lastDemonActive;

	public int LastHealthBeforeBite { get; private set; } = -1;

	public SuccubusStarHypnoComponent()
		: base(ClassInjector.DerivedConstructorPointer<SuccubusStarHypnoComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuccubusStarHypnoComponent(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		plant = gameObject.GetComponent<StarHypno>();
		_fusionTimer = 5f;
		_demonTimer = 0f;
		try
		{
			bool flag = _allComponents.Count == 0;
			_allComponents.Add(this);
			if (flag)
			{
				_globalMeteorTimer = 1f;
			}
		}
		catch
		{
		}
		try
		{
			if ((UnityEngine.Object)(object)plant != null)
			{
				LastHealthBeforeBite = ((Plant)plant).thePlantHealth;
			}
		}
		catch
		{
			LastHealthBeforeBite = -1;
		}
		try
		{
			transform.localScale *= 1.25f;
		}
		catch
		{
		}
	}

	public static bool HasAnyPlantOnBoard()
	{
		try
		{
			return _allComponents.Count > 0;
		}
		catch
		{
			return false;
		}
	}

	public void OnDestroy()
	{
		if (_lastDemonActive)
		{
			OnDemonStateChanged(becameActive: false);
			_lastDemonActive = false;
		}
		try
		{
			_allComponents.Remove(this);
		}
		catch
		{
		}
	}

	public void Update()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			plant = gameObject.GetComponent<StarHypno>();
		}
		if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)((Entity)plant).board == null) && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	public bool IsDemonKingActive()
	{
		if (Core.BuffEuphoriaFantasyId < 0 || !Lawnf.TravelAdvanced((AdvBuff)Core.BuffEuphoriaFantasyId))
		{
			return _demonTimer > 0f;
		}
		return true;
	}

	public void OnStarBoomHit(int hitCount)
	{
		if (hitCount > 0)
		{
			_globalMeteorHitCount += hitCount;
			if (_globalMeteorHitCount >= 50)
			{
				_globalMeteorHitCount = 0;
				ActivateDemonKingGlobal(6.6f);
			}
		}
	}

	private static void ActivateDemonKingGlobal(float seconds)
	{
		if (Core.BuffEuphoriaFantasyId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffEuphoriaFantasyId))
		{
			return;
		}
		try
		{
			for (int i = 0; i < _allComponents.Count; i++)
			{
				SuccubusStarHypnoComponent succubusStarHypnoComponent = _allComponents[i];
				if (!(succubusStarHypnoComponent == null))
				{
					succubusStarHypnoComponent._demonTimer = Mathf.Max(succubusStarHypnoComponent._demonTimer, seconds);
				}
			}
			_globalMeteorTimer = 0f;
		}
		catch
		{
		}
	}

	public void ActivateDemonKing(float seconds)
	{
		if (Core.BuffEuphoriaFantasyId < 0 || !Lawnf.TravelAdvanced((AdvBuff)Core.BuffEuphoriaFantasyId))
		{
			_demonTimer = Mathf.Max(_demonTimer, seconds);
			_globalMeteorTimer = 0f;
		}
	}

	public void ExtendDemonKing(float seconds)
	{
		if (!IsDemonKingActive() || (Core.BuffEuphoriaFantasyId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffEuphoriaFantasyId)))
		{
			return;
		}
		try
		{
			for (int i = 0; i < _allComponents.Count; i++)
			{
				SuccubusStarHypnoComponent succubusStarHypnoComponent = _allComponents[i];
				if (!(succubusStarHypnoComponent == null))
				{
					succubusStarHypnoComponent._demonTimer = Mathf.Min(succubusStarHypnoComponent._demonTimer + seconds, 30f);
				}
			}
		}
		catch
		{
		}
	}

	private static void OnDemonStateChanged(bool becameActive)
	{
		try
		{
			if (becameActive)
			{
				_globalDemonOwners++;
				if (_globalDemonOwners == 1)
				{
					TryCreateGlobalDemonCornerFx();
				}
			}
			else
			{
				_globalDemonOwners = Mathf.Max(0, _globalDemonOwners - 1);
				if (_globalDemonOwners == 0)
				{
					DestroyGlobalDemonCornerFx();
				}
			}
		}
		catch
		{
		}
	}

	private static void TryCreateGlobalDemonCornerFx()
	{
		try
		{
			if (!(_globalDemonCornerFx != null) && !(Core.SolarPrefab == null))
			{
				_globalDemonCornerFx = UnityEngine.Object.Instantiate(Core.SolarPrefab);
				_globalDemonCornerFx.name = "DemonKingCornerFx_Solar_Global";
				Camera main = Camera.main;
				if (main != null)
				{
					_globalDemonCornerFx.transform.SetParent(main.transform, worldPositionStays: true);
				}
				try
				{
					_globalDemonCornerFx.SetActive(value: true);
				}
				catch
				{
				}
				UpdateGlobalDemonCornerFxPosition();
			}
		}
		catch
		{
		}
	}

	private static void UpdateGlobalDemonCornerFxPosition()
	{
		try
		{
			if (!(_globalDemonCornerFx == null))
			{
				Camera main = Camera.main;
				if (!(main == null))
				{
					Vector3 vector = main.ViewportToWorldPoint(new Vector3(1.25f, -0.25f, 8f));
					_globalDemonCornerFx.transform.position = new Vector3(vector.x, vector.y, 0f);
					_globalDemonCornerFx.transform.localScale = Vector3.one * 0.65f;
				}
			}
		}
		catch
		{
		}
	}

	private static void DestroyGlobalDemonCornerFx()
	{
		try
		{
			if (_globalDemonCornerFx != null)
			{
				UnityEngine.Object.Destroy(_globalDemonCornerFx);
				_globalDemonCornerFx = null;
			}
		}
		catch
		{
		}
	}

	private void TrySummonStarBoom()
	{
		try
		{
			if (Core.StarBoomPrefab == null || (UnityEngine.Object)(object)Board.Instance == null || (StarBoomBehaviour.ActiveMeteor != null && !StarBoomBehaviour.ActiveMeteor.crashed))
			{
				return;
			}
			StarHypno val = plant;
			Il2CppSystem.Collections.Generic.List<Zombie> list;
			if ((UnityEngine.Object)(object)val == null)
			{
				list = null;
			}
			else
			{
				list = (((UnityEngine.Object)(object)((Entity)val).board != null) ? ((Entity)val).board.zombieArray : null);
			}
			if (list == null || list.Count == 0)
			{
				return;
			}
			Zombie val2 = null;
			float num = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				Zombie val3 = list[i];
				if (!((UnityEngine.Object)(object)val3 == null) && !val3.beforeDying && !val3.isMindControlled && !(((Entity)val3).axis == null))
				{
					float x = ((Entity)val3).axis.transform.position.x;
					if (x < num)
					{
						num = x;
						val2 = val3;
					}
				}
			}
			if (!((UnityEngine.Object)(object)val2 == null) && !(((Entity)val2).axis == null))
			{
				Vector2 vector = new Vector2(((Entity)val2).axis.transform.position.x, ((Entity)val2).axis.transform.position.y + 0.5f);
				float f = UnityEngine.Random.Range(63f, 75f) * ((float)Math.PI / 180f);
				Vector2 vector2 = new Vector2(0f - Mathf.Cos(f), Mathf.Sin(f));
				float num2 = 10f;
				Vector2 startPos = vector + vector2 * num2;
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.StarBoomPrefab, ((Component)(object)Board.Instance).transform);
				gameObject.transform.position = new Vector3(startPos.x, startPos.y, 0f);
				StarBoomBehaviour starBoomBehaviour = gameObject.GetComponent<StarBoomBehaviour>() ?? gameObject.AddComponent<StarBoomBehaviour>();
				starBoomBehaviour.damage = 300;
				starBoomBehaviour.radius = 2f;
				starBoomBehaviour.Init(this, startPos, vector, 0.9f);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void TryTriggerGlobalHypnoBomb(int count)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Board instance = Board.Instance;
			for (int i = 0; i < count; i++)
			{
				Vector3 vector = Vector3.zero;
				bool flag = false;
				try
				{
					Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
					if (zombieArray != null && zombieArray.Count > 0)
					{
						Zombie val = null;
						int num = 0;
						for (int j = 0; j < zombieArray.Count; j++)
						{
							Zombie val2 = zombieArray[j];
							if (!((UnityEngine.Object)(object)val2 == null) && !val2.beforeDying && !val2.isMindControlled && !(((Entity)val2).axis == null))
							{
								num++;
								if (UnityEngine.Random.Range(0, num) == 0)
								{
									val = val2;
								}
							}
						}
						if ((UnityEngine.Object)(object)val != null && ((Entity)val).axis != null)
						{
							Vector3 position = ((Entity)val).axis.transform.position;
							vector = new Vector3(position.x, position.y, 0f);
							flag = true;
						}
					}
				}
				catch
				{
					flag = false;
				}
				if (!flag)
				{
					float x = UnityEngine.Random.Range(-5f, 7f);
					float y = UnityEngine.Random.Range(-4f, 3f);
					vector = new Vector3(x, y, 0f);
				}
				try
				{
					if (Core.HypnoBombPrefab != null)
					{
						UnityEngine.Object.Instantiate(Core.HypnoBombPrefab, ((Component)(object)instance).transform).transform.position = new Vector3(vector.x, vector.y, 0f);
					}
				}
				catch
				{
				}
				try
				{
					GameAPP.PlaySound(40, 0.3f, 1f);
				}
				catch
				{
				}
				bool flag2 = false;
				try
				{
					Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(vector.x, vector.y), 2.5f, LayerMask.GetMask("Zombie"));
					if (il2CppReferenceArray != null && il2CppReferenceArray.Length > 0)
					{
						for (int num2 = il2CppReferenceArray.Length - 1; num2 >= 0; num2--)
						{
							Collider2D collider2D = il2CppReferenceArray[num2];
							if (!(collider2D == null) && collider2D.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled)
							{
								flag2 |= ApplyHypnoBombEffectToZombie(component);
							}
						}
					}
				}
				catch
				{
				}
				if (flag2)
				{
					continue;
				}
				try
				{
					Il2CppSystem.Collections.Generic.List<Zombie> zombieArray2 = instance.zombieArray;
					if (zombieArray2 == null || zombieArray2.Count <= 0)
					{
						continue;
					}
					for (int num3 = zombieArray2.Count - 1; num3 >= 0; num3--)
					{
						Zombie val3 = zombieArray2[num3];
						if (!((UnityEngine.Object)(object)val3 == null) && !val3.beforeDying && !val3.isMindControlled && !(((Entity)val3).axis == null) && Vector2.Distance(new Vector2(((Entity)val3).axis.transform.position.x, ((Entity)val3).axis.transform.position.y), new Vector2(vector.x, vector.y)) <= 2.5f)
						{
							ApplyHypnoBombEffectToZombie(val3);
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
	}

	private static bool ApplyHypnoBombEffectToZombie(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null || z.beforeDying || z.isMindControlled)
		{
			return false;
		}
		try
		{
			if (z.theHealth <= 0 || z.theMaxHealth <= 0)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		bool flag = false;
		try
		{
			flag = z.theHealth * 2 <= z.theMaxHealth;
		}
		catch
		{
			flag = false;
		}
		float num = UnityEngine.Random.Range(0f, 1f);
		if (flag && num <= 0.3f)
		{
			try
			{
				z.SetMindControl(0);
				SuccubusStarHypnoHelper.StartBarrage(z, 6f, 1f, permanent: false);
				return true;
			}
			catch
			{
				return true;
			}
		}
		try
		{
			z.TakeDamage((DamageType)1, 1800, (PlantType)(-1));
		}
		catch
		{
		}
		return true;
	}

	private void TryAutoMixHypnoShroom()
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null || (UnityEngine.Object)(object)CreatePlant.Instance == null)
			{
				return;
			}
			int thePlantColumn = ((Plant)plant).thePlantColumn;
			int thePlantRow = ((Plant)plant).thePlantRow;
			for (int i = thePlantRow - 1; i <= thePlantRow + 1; i++)
			{
				for (int j = thePlantColumn - 1; j <= thePlantColumn + 1; j++)
				{
					if (i >= 0 && i < ((Entity)plant).board.rowNum && j >= 0 && j < ((Entity)plant).board.columnNum && !((UnityEngine.Object)(object)Lawnf.GetPlant(j, i, ((Entity)plant).board) != null))
					{
						CreatePlant.Instance.SetPlant(j, i, (PlantType)8, (Plant)null, default(Vector2), true, true, (Plant)null);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
