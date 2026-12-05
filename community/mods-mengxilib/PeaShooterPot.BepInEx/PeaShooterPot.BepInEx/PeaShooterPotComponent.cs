using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Rendering;

namespace PeaShooterPot.BepInEx;

public class PeaShooterPotComponent : MonoBehaviour
{
	public Plant Plant => gameObject.GetComponent<Plant>();

	public PeaShooterPotComponent()
		: base(ClassInjector.DerivedConstructorPointer<PeaShooterPotComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public PeaShooterPotComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		TryMarkAsShort();
	}

	private void Start()
	{
		TryMarkAsShort();
	}

	private void TryMarkAsShort()
	{
		try
		{
			Plant plant = Plant;
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			plant.isShort = true;
			try
			{
				SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
				if (component != null)
				{
					component.sortingOrder += 10;
				}
				else
				{
					SpriteRenderer componentInChildren = ((Component)(object)plant).GetComponentInChildren<SpriteRenderer>();
					if (componentInChildren != null)
					{
						componentInChildren.sortingOrder += 10;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[PeaShooterPot] 设置图层失败: " + ex.Message);
			}
			try
			{
				if (plant.shoot == null)
				{
					Transform transform = ((Component)(object)plant).transform.Find("Shoot");
					if (transform == null && ((Component)(object)plant).transform.childCount > 0)
					{
						transform = ((Component)(object)plant).transform.GetChild(0);
					}
					if (transform != null)
					{
						plant.shoot = transform;
					}
				}
			}
			catch (Exception ex2)
			{
				Debug.LogWarning("[PeaShooterPot] 设置 Shoot 子节点失败: " + ex2.Message);
			}
		}
		catch (Exception ex3)
		{
			Debug.LogWarning("[PeaShooterPot] 标记低矮植物失败: " + ex3.Message);
		}
	}
}
