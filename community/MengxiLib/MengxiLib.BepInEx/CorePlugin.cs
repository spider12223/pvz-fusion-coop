using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace MengxiLib.MelonLoader;

public class CorePlugin : BasePlugin
{
	public static List<Action> OnGameInitAction = new List<Action>();

	public ManualLogSource Logger;

	public override void Load()
	{
		Logger = Log;
		Tools.InitMod(GetType().Assembly);
		OnStart();
		OnGameInitAction.Add(OnGameInit);
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnGameInit()
	{
	}
}
