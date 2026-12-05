using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Unity.VisualScripting;
using UnityEngine;

namespace MilkyBlover.BepInEx;

public class MilkyBlover : MonoBehaviour
{
	public Blover? plant
	{
		get
		{
			if (!gameObject.TryGetComponent<Blover>(out var component))
			{
				return null;
			}
			return component;
		}
	}

	public MilkyBlover()
		: base(ClassInjector.DerivedConstructorPointer<MilkyBlover>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public MilkyBlover(IntPtr i)
		: base(i)
	{
	}

	[HideFromIl2Cpp]
	public IEnumerator CreateStar()
	{
		for (int i = 0; i < 10; i++)
		{
			try
			{
				if (plant == null || ((UnityEngine.Object)(object)plant).IsDestroyed() || Board.Instance == null || ((UnityEngine.Object)(object)Board.Instance).IsDestroyed() || !Lawnf.TravelAdvanced((AdvBuff)45))
				{
					break;
				}
				Board.Instance.CreateUltimateMateorite();
			}
			catch
			{
				break;
			}
			yield return new WaitForSeconds(0.3f);
		}
	}
}
