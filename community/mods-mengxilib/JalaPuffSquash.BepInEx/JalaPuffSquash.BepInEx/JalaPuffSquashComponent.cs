using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace JalaPuffSquash.BepInEx;

public class JalaPuffSquashComponent(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	private const int CrushDamage = 500;

	private const int FireLineDamage = 1000;

	private const int HealthCostPerCrash = 30;

	private PuffSquash _cachedPuffSquash;

	private bool _initialized;

	private bool _isCrashing;

	private float _lastCrashDamageTime;

	private const float CrashDamageCooldown = 0.5f;

	private int _initialHealth;

	private string _lastAnimStateName = "";

	private bool _hasHandledCurrentCrash;

	private PuffSquash PuffSquash
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPuffSquash == null)
			{
				_cachedPuffSquash = gameObject.GetComponent<PuffSquash>();
			}
			return _cachedPuffSquash;
		}
	}

	private void InitializeIfNeeded()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (_initialized || (UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private void Awake()
	{
		InitializeIfNeeded();
	}

	private void Start()
	{
		InitializeIfNeeded();
	}

	private void Update()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!(gameObject == null) && !((UnityEngine.Object)(object)PuffSquash == null))
		{
			if (!_initialized)
			{
				InitializeIfNeeded();
			}
			else
			{
				_ = GameAPP.theGameStatus;
			}
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedHandleCrash()
	{
		yield break;
	}

	public void HandleCrashDamage()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		float time = Time.time;
		if (time - _lastCrashDamageTime < 0.5f || _isCrashing)
		{
			return;
		}
		_isCrashing = true;
		_lastCrashDamageTime = time;
		try
		{
			Plant component = ((Component)(object)PuffSquash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				_isCrashing = false;
				return;
			}
			ExecuteCrushDamage();
			ExecuteFireLineDamage();
			try
			{
				component.thePlantHealth -= 30;
				if (component.thePlantHealth < 0)
				{
					component.thePlantHealth = 0;
				}
				component.UpdateText();
			}
			catch (System.Exception)
			{
				try
				{
					component.thePlantHealth -= 30;
					if (component.thePlantHealth < 0)
					{
						component.thePlantHealth = 0;
					}
				}
				catch (System.Exception)
				{
				}
			}
			if (component.thePlantHealth <= 0)
			{
				((MonoBehaviour)(object)component).StartCoroutine(DelayedDie());
			}
		}
		catch (System.Exception)
		{
		}
		finally
		{
			_isCrashing = false;
		}
	}

	private void ExecuteCrushDamage()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)PuffSquash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null || ((Component)(object)component).transform == null)
			{
				return;
			}
			Vector3 position = ((Component)(object)component).transform.position;
			Vector2 point = new Vector3(position.x, position.y);
			float radius = 0.5f;
			int mask = LayerMask.GetMask("Zombie");
			Collider2D[] array = Physics2D.OverlapCircleAll(point, radius, mask);
			if (array == null || array.Length == 0)
			{
				return;
			}
			Collider2D[] array2 = array;
			foreach (Collider2D collider2D in array2)
			{
				if (collider2D == null)
				{
					continue;
				}
				Zombie component2 = collider2D.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component2 != null) || !(((Component)(object)component2).gameObject != null) || !((Component)(object)component2).gameObject.activeInHierarchy)
				{
					continue;
				}
				try
				{
					if (component2.beforeDying || component2.isMindControlled || component2.theZombieRow != component.thePlantRow)
					{
						continue;
					}
					try
					{
						component2.BodyTakeDamage(500);
					}
					catch
					{
						try
						{
							component2.BodyTakeDamage(500);
						}
						catch
						{
						}
					}
				}
				catch (System.Exception)
				{
				}
			}
		}
		catch (System.Exception)
		{
		}
	}

	private void ExecuteFireLineDamage()
	{
		if ((UnityEngine.Object)(object)PuffSquash == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)PuffSquash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			int thePlantRow = component.thePlantRow;
			try
			{
				if (!((UnityEngine.Object)(object)Board.Instance != null))
				{
					throw new System.NullReferenceException("Board.Instance is null");
				}
				Board.Instance.boardAction.CreateFireLine(thePlantRow, 1000, false, false, true, (Il2CppSystem.Action<Zombie>)null, (PlantType)(-1));
			}
			catch (System.Exception)
			{
				try
				{
					List<Zombie> allZombies = Lawnf.GetAllZombies(false);
					if (allZombies != null)
					{
						foreach (Zombie item in allZombies)
						{
							if ((UnityEngine.Object)(object)item == null)
							{
								continue;
							}
							try
							{
								if (!(((Component)(object)item).transform != null) || !(((Component)(object)item).gameObject != null) || !((Component)(object)item).gameObject.activeInHierarchy || item.theZombieRow != thePlantRow || item.beforeDying || item.isMindControlled)
								{
									continue;
								}
								try
								{
									item.SetJalaed();
								}
								catch
								{
								}
								try
								{
									item.BodyTakeDamage(1000);
								}
								catch
								{
									try
									{
										item.BodyTakeDamage(1000);
									}
									catch
									{
									}
								}
							}
							catch (System.Exception)
							{
							}
						}
					}
				}
				catch (System.Exception)
				{
				}
			}
			try
			{
				GameAPP.PlaySound(95, 0.8f, 1f);
			}
			catch
			{
			}
		}
		catch (System.Exception)
		{
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedDie()
	{
		yield break;
	}
}
