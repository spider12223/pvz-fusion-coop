using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Networking;

namespace StarSwordKnight;

public class RegisterWaiter : MonoBehaviour
{
	private bool _done;

	private float _t;

	private bool _sfxTried;

	private bool _enumDumped;

	public RegisterWaiter()
		: base(ClassInjector.DerivedConstructorPointer<RegisterWaiter>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RegisterWaiter(IntPtr i)
		: base(i)
	{
	}

	private void Update()
	{
		_t += Time.deltaTime;
		if (_done)
		{
			return;
		}
		if (_t > 120f)
		{
			_done = true;
		}
		else
		{
			if (GameAPP.resourcesManager == null || GameAPP.resourcesManager.plantPrefabs == null || GameAPP.resourcesManager.plantPrefabs.Count <= 50)
			{
				return;
			}
			if (!Core.Registered)
			{
				Core.UpgradePrefab();
			}
			if (GameAPP.resourcesManager.plantPrefabs.ContainsKey((PlantType)2100) && GameAPP.resourcesManager.plantPrefabs[(PlantType)2100].name != "StarSwordKnightPrefab")
			{
				Core.Registered = false;
				Core.UpgradePrefab();
			}
			if (Core.Registered && Core.SlashClip == null && !_sfxTried)
			{
				_sfxTried = true;
				try
				{
					Core.WriteSlashClipFile();
					Core.LoadSlashClipSyncWait();
				}
				catch (Exception ex)
				{
					Core.Err("[邪剑仙] 延迟音效: " + ex.ToString());
				}
			}
		}
	}

	private IEnumerator LoadSfxRoutine()
	{
		string text = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "slash.wav");
		UnityWebRequest uwr = UnityWebRequestMultimedia.GetAudioClip("file://" + text.Replace('\\', '/'), AudioType.WAV);
		UnityWebRequestAsyncOperation op = uwr.SendWebRequest();
		while (!op.isDone)
		{
			yield return null;
		}
		if (!string.IsNullOrEmpty(uwr.error))
		{
			Core.Err("[邪剑仙] 音效WWW: " + uwr.error);
			yield break;
		}
		AudioClip content = DownloadHandlerAudioClip.GetContent(uwr);
		if (content == null)
		{
			Core.Err("[邪剑仙] 音效GetAudioClip空");
			yield break;
		}
		Core.SlashClip = content;
		Core.Info("[邪剑仙] 切割音效加载成功");
	}
}
