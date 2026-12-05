using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperGoldNut.BepInEx;

public class MyUpdate : MonoBehaviour
{
	private float nextPollTime;

	private const float PollInterval = 0.25f;

	public MyUpdate()
		: base(ClassInjector.DerivedConstructorPointer<MyUpdate>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public MyUpdate(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (SuperGoldNut.SummonZombieList.Count == 0 || (int)GameAPP.theGameStatus != 0 || Time.time < nextPollTime)
		{
			return;
		}
		nextPollTime = Time.time + 0.25f;
		for (int num = SuperGoldNut.SummonZombieList.Count - 1; num >= 0; num--)
		{
			(Zombie, int) tuple = SuperGoldNut.SummonZombieList[num];
			var (val, _) = tuple;
			if ((UnityEngine.Object)(object)val == null)
			{
				SuperGoldNut.Gold += tuple.Item2;
				SuperGoldNut.NotifyGoldChanged();
				SuperGoldNut.SummonZombieList.RemoveAt(num);
			}
			else if (!((Component)(object)val).gameObject.activeInHierarchy || val.beforeDying || val.theHealth <= 0)
			{
				SuperGoldNut.Gold += tuple.Item2;
				SuperGoldNut.NotifyGoldChanged();
				SuperGoldNut.SummonZombieList.RemoveAt(num);
			}
			else if (val.isMindControlled)
			{
				SummonedZombieTracker.ApplyAntiCharm(val);
			}
		}
	}
}
