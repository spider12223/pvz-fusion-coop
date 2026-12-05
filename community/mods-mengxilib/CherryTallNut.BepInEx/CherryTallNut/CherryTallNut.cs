using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CherryTallNut;

public class CherryTallNut : MonoBehaviour
{
	private static bool _isExploding = false;

	private float _timer = 5f;

	public static int PlantID = 1850;

	public bool isExplode1;

	public bool isExplode2;

	public CherryNut plant => gameObject.GetComponent<CherryNut>();

	private void Update()
	{
		try
		{
			CherryNut val = plant;
			if (!((UnityEngine.Object)(object)val == null) && !((Plant)val).isCrashed && ((Plant)val).thePlantHealth > 0)
			{
				_timer -= Time.deltaTime;
				if (_timer <= 0f)
				{
					Explode();
					_timer = GetNextIntervalSeconds();
				}
			}
		}
		catch
		{
		}
	}

	private float GetNextIntervalSeconds()
	{
		int num = 0;
		try
		{
			List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies != null)
			{
				foreach (Zombie item in allZombies)
				{
					if (!((UnityEngine.Object)(object)item == null) && item.Alive && !item.beforeDying)
					{
						num++;
					}
				}
			}
		}
		catch
		{
		}
		float num2 = 5f - 0.05f * (float)num;
		if (num2 < 0.3f)
		{
			num2 = 0.3f;
		}
		return num2;
	}

	public void Explode()
	{
		if (_isExploding)
		{
			return;
		}
		_isExploding = true;
		try
		{
			Board.Instance.boardAction.CreateCherryExplode((Vector2)((Entity)plant).axis.transform.position, ((Plant)plant).thePlantRow, (CherryBombType)0, 1800, (PlantType)PlantID, (Il2CppSystem.Action<Zombie>)null, true);
			ScreenShake.shakeDuration = 0.15f;
			GameAPP.PlaySound(40, 0.5f, 1f);
		}
		catch
		{
		}
		finally
		{
			_isExploding = false;
		}
	}

	public CherryTallNut()
		: base(ClassInjector.DerivedConstructorPointer<CherryTallNut>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CherryTallNut(System.IntPtr i)
		: base(i)
	{
	}
}
