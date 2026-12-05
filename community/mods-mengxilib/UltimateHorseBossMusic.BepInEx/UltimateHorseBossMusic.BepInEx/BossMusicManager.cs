using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateHorseBossMusic.BepInEx;

public static class BossMusicManager
{
	private enum State
	{
		Idle,
		FadingIn,
		Playing,
		Fading
	}

	private const float FadeDuration = 2f;

	private const float FadeInDuration = 1f;

	private const float BgmVolumeBase = 0.8f;

	private const float StopDelaySeconds = 5f;

	private static State _state = State.Idle;

	private static AudioSource _bgm;

	private static float _fadeTimer;

	private static float _noBossTimer;

	private static bool _pausedByMenu;

	private static bool _mutedMusic;

	private static bool _mutedDrum;

	private static bool _mutedPrelude;

	private static float _savedMusicVol = -1f;

	private static float _savedDrumVol = -1f;

	private static float _savedPreludeVol = -1f;

	private static float _savedCurrentMusicVol = -1f;

	private static float _savedCurrentDrumVol = -1f;

	public static AudioClip Clip { get; set; }

	private static float CurrentBgmVolume
	{
		get
		{
			float value = 1f;
			try
			{
				GameConfig config = GameAPP.config;
				if (config != null)
				{
					value = config.gameMusicVolume;
				}
			}
			catch
			{
				value = 1f;
			}
			return 0.8f * Mathf.Clamp01(value);
		}
	}

	public static void Tick()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (Clip == null)
			{
				return;
			}
			if (_state != State.Idle && _bgm == null)
			{
				ResetState();
				return;
			}
			GameStatus theGameStatus = GameAPP.theGameStatus;
			if ((int)theGameStatus - 1 <= 3)
			{
				if (_state != State.Idle && _bgm != null && _bgm.isPlaying)
				{
					_bgm.Pause();
					_pausedByMenu = true;
				}
				return;
			}
			if ((int)GameAPP.theGameStatus != 0)
			{
				if (_state != State.Idle)
				{
					RestoreNow();
				}
				return;
			}
			if (_pausedByMenu)
			{
				_pausedByMenu = false;
				try
				{
					if (_bgm != null && !_bgm.isPlaying)
					{
						_bgm.UnPause();
					}
				}
				catch
				{
				}
			}
			bool flag = AnyBossAlive();
			switch (_state)
			{
			case State.Idle:
				if (flag)
				{
					StartBossBgm();
				}
				break;
			case State.FadingIn:
				SuppressGameMusic();
				if (_bgm != null && !_bgm.isPlaying)
				{
					_bgm.Play();
				}
				if (flag)
				{
					_noBossTimer = 0f;
				}
				else
				{
					_noBossTimer += Time.deltaTime;
					if (_noBossTimer >= 5f)
					{
						_state = State.Fading;
						_fadeTimer = 0f;
						break;
					}
				}
				_fadeTimer += Time.deltaTime;
				if (_bgm != null)
				{
					_bgm.volume = Mathf.Lerp(0f, CurrentBgmVolume, Mathf.Clamp01(_fadeTimer / 1f));
				}
				if (_fadeTimer >= 1f)
				{
					if (_bgm != null)
					{
						_bgm.volume = CurrentBgmVolume;
					}
					_state = State.Playing;
				}
				break;
			case State.Playing:
				if (flag)
				{
					_noBossTimer = 0f;
					SuppressGameMusic();
					if (_bgm != null && !_bgm.isPlaying)
					{
						_bgm.Play();
					}
					if (_bgm != null)
					{
						_bgm.volume = CurrentBgmVolume;
					}
					break;
				}
				_noBossTimer += Time.deltaTime;
				SuppressGameMusic();
				if (_bgm != null && !_bgm.isPlaying)
				{
					_bgm.Play();
				}
				if (_bgm != null)
				{
					_bgm.volume = CurrentBgmVolume;
				}
				if (_noBossTimer >= 5f)
				{
					_state = State.Fading;
					_fadeTimer = 0f;
				}
				break;
			case State.Fading:
				if (flag)
				{
					if (_bgm != null)
					{
						_bgm.volume = CurrentBgmVolume;
					}
					_noBossTimer = 0f;
					_state = State.Playing;
					break;
				}
				_fadeTimer += Time.deltaTime;
				if (_bgm != null)
				{
					_bgm.volume = Mathf.Lerp(CurrentBgmVolume, 0f, Mathf.Clamp01(_fadeTimer / 2f));
				}
				if (_fadeTimer >= 2f)
				{
					RestoreNow();
				}
				break;
			}
		}
		catch
		{
			try
			{
				if (_state != State.Idle && _bgm == null)
				{
					ResetState();
				}
			}
			catch
			{
			}
		}
	}

	private static bool AnyBossAlive()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		try
		{
			Board instance = Board.Instance;
			if ((Object)(object)instance == null || instance.zombieArray == null)
			{
				return false;
			}
			List<Zombie> zombieArray = instance.zombieArray;
			for (int i = 0; i < zombieArray.Count; i++)
			{
				Zombie val = zombieArray[i];
				if ((Object)(object)val == null)
				{
					continue;
				}
				try
				{
					int num = (int)val.theZombieType;
					if ((num != 229 && num != 230 && num != 231) || val.beforeDying || !val.Alive || val.theHealth <= 0)
					{
						continue;
					}
					return true;
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static void StartBossBgm()
	{
		SaveGameMusicVolumes();
		SuppressGameMusic();
		if (_bgm == null)
		{
			GameObject gameObject = new GameObject("UltimateHorseBossBGM");
			gameObject.transform.SetParent(((Component)(object)Board.Instance).gameObject.transform, worldPositionStays: false);
			_bgm = gameObject.AddComponent<AudioSource>();
			_bgm.clip = Clip;
			_bgm.loop = true;
		}
		_bgm.volume = 0f;
		_bgm.Play();
		_state = State.FadingIn;
		_fadeTimer = 0f;
		_noBossTimer = 0f;
		Core.Log?.LogInfo("[UltimateHorseBossMusic] 黑橄榄大帅登场，播放专属BGM");
	}

	private static void SaveGameMusicVolumes()
	{
		try
		{
			if (_savedMusicVol < 0f && GameAPP.music != null)
			{
				_savedMusicVol = GameAPP.music.volume;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedDrumVol < 0f && GameAPP.musicDrum != null)
			{
				_savedDrumVol = GameAPP.musicDrum.volume;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedPreludeVol < 0f && (Object)(object)GameAPP.prelude != null && GameAPP.prelude.audioSource != null)
			{
				_savedPreludeVol = GameAPP.prelude.audioSource.volume;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedCurrentMusicVol < 0f)
			{
				_savedCurrentMusicVol = GameAPP.currentMusicVolume;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedCurrentDrumVol < 0f)
			{
				_savedCurrentDrumVol = GameAPP.currentDrumVolume;
			}
		}
		catch
		{
		}
	}

	private static void SuppressGameMusic()
	{
		try
		{
			if (GameAPP.music != null && !GameAPP.music.mute)
			{
				GameAPP.music.mute = true;
				_mutedMusic = true;
			}
		}
		catch
		{
		}
		try
		{
			if (GameAPP.musicDrum != null && !GameAPP.musicDrum.mute)
			{
				GameAPP.musicDrum.mute = true;
				_mutedDrum = true;
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)GameAPP.prelude != null && GameAPP.prelude.audioSource != null && !GameAPP.prelude.audioSource.mute)
			{
				GameAPP.prelude.audioSource.mute = true;
				_mutedPrelude = true;
			}
		}
		catch
		{
		}
	}

	private static void RestoreNow()
	{
		ReleaseGameMusicMute();
		try
		{
			if (_bgm != null)
			{
				_bgm.Stop();
				Object.Destroy(_bgm.gameObject);
				_bgm = null;
			}
		}
		catch
		{
		}
		try
		{
			if (GameAPP.music != null && _savedMusicVol >= 0f)
			{
				GameAPP.music.volume = _savedMusicVol;
			}
		}
		catch
		{
		}
		try
		{
			if (GameAPP.musicDrum != null && _savedDrumVol >= 0f)
			{
				GameAPP.musicDrum.volume = _savedDrumVol;
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)GameAPP.prelude != null && GameAPP.prelude.audioSource != null && _savedPreludeVol >= 0f)
			{
				GameAPP.prelude.audioSource.volume = _savedPreludeVol;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedCurrentMusicVol >= 0f)
			{
				GameAPP.currentMusicVolume = _savedCurrentMusicVol;
			}
		}
		catch
		{
		}
		try
		{
			if (_savedCurrentDrumVol >= 0f)
			{
				GameAPP.currentDrumVolume = _savedCurrentDrumVol;
			}
		}
		catch
		{
		}
		ResetState();
		Core.Log?.LogInfo("[UltimateHorseBossMusic] 专属BGM结束，恢复原背景音乐");
	}

	private static void ResetState()
	{
		ReleaseGameMusicMute();
		_state = State.Idle;
		_fadeTimer = 0f;
		_noBossTimer = 0f;
		_bgm = null;
		_pausedByMenu = false;
		_savedMusicVol = -1f;
		_savedDrumVol = -1f;
		_savedPreludeVol = -1f;
		_savedCurrentMusicVol = -1f;
		_savedCurrentDrumVol = -1f;
	}

	internal static void ReleaseGameMusicMute()
	{
		try
		{
			if (_mutedMusic && GameAPP.music != null)
			{
				GameAPP.music.mute = false;
			}
		}
		catch
		{
		}
		try
		{
			if (_mutedDrum && GameAPP.musicDrum != null)
			{
				GameAPP.musicDrum.mute = false;
			}
		}
		catch
		{
		}
		try
		{
			if (_mutedPrelude && (Object)(object)GameAPP.prelude != null && GameAPP.prelude.audioSource != null)
			{
				GameAPP.prelude.audioSource.mute = false;
			}
		}
		catch
		{
		}
		_mutedMusic = false;
		_mutedDrum = false;
		_mutedPrelude = false;
	}

	internal static void OnHostDestroyed()
	{
		ResetState();
	}
}
