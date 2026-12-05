using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace Computer.BepInEx;

public class ComputerBehaviour : MonoBehaviour
{
	private float _elapsed;

	private float _produceTimer;

	private bool _expired;

	private AudioSource _musicSource;

	private SunFlower SelfPlant => gameObject.GetComponent<SunFlower>();

	public ComputerBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ComputerBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ComputerBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			SunFlower selfPlant = SelfPlant;
			if (!((UnityEngine.Object)(object)selfPlant == null) && (int)((Plant)selfPlant).thePlantType == 5161)
			{
				StartPlantMusic();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Computer] Start：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void OnDestroy()
	{
		StopPlantMusic();
	}

	private void Update()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (_expired)
		{
			return;
		}
		SunFlower selfPlant = SelfPlant;
		if ((UnityEngine.Object)(object)selfPlant == null || (int)((Plant)selfPlant).thePlantType != 5161)
		{
			_expired = true;
			StopPlantMusic();
			return;
		}
		if (((Plant)selfPlant).dying)
		{
			_expired = true;
			StopPlantMusic();
			return;
		}
		_elapsed += Time.deltaTime;
		if (_elapsed >= 115f)
		{
			_expired = true;
			StopPlantMusic();
			TryDie(selfPlant);
			return;
		}
		_produceTimer += Time.deltaTime;
		if (_produceTimer >= 1f)
		{
			_produceTimer--;
			TryProduceMediumSun(selfPlant);
		}
	}

	private void StartPlantMusic()
	{
		try
		{
			AudioClip plantMusicClip = Core.PlantMusicClip;
			if (!(plantMusicClip == null))
			{
				StopPlantMusic();
				float num = 1f;
				try
				{
					num = Mathf.Clamp01(GameAPP.config.gameSoundVolume);
				}
				catch
				{
					num = 1f;
				}
				_musicSource = gameObject.AddComponent<AudioSource>();
				_musicSource.playOnAwake = false;
				_musicSource.spatialBlend = 0f;
				_musicSource.loop = false;
				_musicSource.clip = plantMusicClip;
				_musicSource.volume = num;
				_musicSource.Play();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Computer] 种植音乐：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void StopPlantMusic()
	{
		if (!(_musicSource == null))
		{
			try
			{
				_musicSource.Stop();
			}
			catch
			{
			}
			try
			{
				UnityEngine.Object.Destroy(_musicSource);
			}
			catch
			{
			}
			_musicSource = null;
		}
	}

	private static void TryProduceMediumSun(SunFlower plant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && !((UnityEngine.Object)(object)CreateItem.Instance == null))
			{
				int thePlantColumn = ((Plant)plant).thePlantColumn;
				int thePlantRow = ((Plant)plant).thePlantRow;
				Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
				vector.z = 0f;
				Vector3 vector2 = UnityEngine.Random.insideUnitCircle * 0.2f;
				vector += vector2;
				CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 1, 0, vector, false);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(15, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Computer] 产阳光：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void TryDie(SunFlower p)
	{
		try
		{
			((Plant)p).Die((Plant.DieReason)0);
		}
		catch
		{
		}
	}
}
