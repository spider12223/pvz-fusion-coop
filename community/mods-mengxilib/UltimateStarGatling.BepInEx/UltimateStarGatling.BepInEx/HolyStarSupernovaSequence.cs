using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal sealed class HolyStarSupernovaSequence : MonoBehaviour
{
	private sealed class Suction
	{
		internal Zombie zombie;

		internal float elapsed;
	}

	internal static HolyStarSupernovaSequence Instance;

	private static GameObject _host;

	private bool _active;

	private float _elapsed;

	private float _absorbAcc;

	private float _waveTimer;

	private int _wavesDone;

	private int _absorbed;

	private Vector2 _center;

	private int _row;

	private GameObject _star;

	private Vector3 _starBaseScale = Vector3.one;

	private SpriteRenderer[] _starRenderers;

	private float _flashTimer;

	private readonly System.Collections.Generic.List<Suction> _suctions = new System.Collections.Generic.List<Suction>();

	internal static HolyStarSupernovaSequence Ensure()
	{
		if (Instance != null)
		{
			return Instance;
		}
		try
		{
			if (_host == null)
			{
				_host = new GameObject("HolyStarSupernova");
				UnityEngine.Object.DontDestroyOnLoad(_host);
			}
			Instance = _host.AddComponent<HolyStarSupernovaSequence>();
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 超新星宿主异常：" + ex.Message);
		}
		return Instance;
	}

	internal void Play(Plant plant, Vector2 center, int row)
	{
		if (_active)
		{
			return;
		}
		_active = true;
		_elapsed = 0f;
		_absorbAcc = 0f;
		_waveTimer = 0f;
		_wavesDone = 0;
		_absorbed = 0;
		_suctions.Clear();
		_flashTimer = 0f;
		_center = center;
		_row = row;
		DestroyStar();
		_star = HolyStarCombat.SpawnRedDwarf(center);
		if (_star != null)
		{
			_starBaseScale = _star.transform.localScale;
			_starRenderers = _star.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		}
		try
		{
			ScreenShake.TriggerShake(0.25f);
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(74, 0.9f, 1f);
		}
		catch
		{
		}
		try
		{
			ParticleManager instance = ParticleManager.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.SetParticle((ParticleType)2, center, _row, true, 0f);
			}
		}
		catch
		{
		}
		HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 超新星爆炸：红矮星湮灭启动（吸走 " + 3f + " 秒 → " + 100 + " 波 × " + 1000000 + " 毁灭打击）");
	}

	private void Update()
	{
		if (!_active)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				Finish(completed: false);
				return;
			}
			_elapsed += deltaTime;
			if (_elapsed < 3f)
			{
				_absorbAcc += deltaTime;
				while (_absorbAcc >= 1f / 60f)
				{
					_absorbAcc -= 1f / 60f;
					AbsorbOne();
				}
				UpdateSuctions(deltaTime);
				GrowStar(Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, 3f)));
			}
			else
			{
				if (_wavesDone < 100)
				{
					_waveTimer -= deltaTime;
					if (!(_waveTimer <= 0f))
					{
						return;
					}
					_waveTimer = 0.02f;
					AnnihilateWave();
					_wavesDone++;
					if (_wavesDone % 10 != 0)
					{
						return;
					}
					try
					{
						ScreenShake.TriggerShake(0.08f);
					}
					catch
					{
					}
					try
					{
						ParticleManager instance = ParticleManager.Instance;
						if ((UnityEngine.Object)(object)instance != null)
						{
							instance.SetParticle((ParticleType)2, _center, _row, true, 0f);
						}
						return;
					}
					catch
					{
						return;
					}
				}
				Finish(completed: true);
			}
		}
		catch
		{
			Finish(completed: false);
		}
	}

	private static Il2CppSystem.Collections.Generic.List<Zombie> EnemyZombies()
	{
		try
		{
			Board instance = Board.Instance;
			return ((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null;
		}
		catch
		{
			return null;
		}
	}

	private void AbsorbOne()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> list = EnemyZombies();
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			if (count <= 0)
			{
				return;
			}
			for (int i = 0; i < 8; i++)
			{
				Zombie val = list[UnityEngine.Random.Range(0, count)];
				if (!((UnityEngine.Object)(object)val == null) && !val.isMindControlled && !val.beforeDying && !TypeMgr.IsBossZombie(val.theZombieType) && !TypeMgr.IsLeaderZombie(val.theZombieType))
				{
					if (_suctions.Count < 24)
					{
						Suction suction = new Suction();
						suction.zombie = val;
						_suctions.Add(suction);
					}
					else
					{
						val.Die(1);
						_absorbed++;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void AnnihilateWave()
	{
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> list = EnemyZombies();
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = list[i];
				if ((UnityEngine.Object)(object)val == null)
				{
					continue;
				}
				try
				{
					if (!val.isMindControlled && !val.beforeDying)
					{
						val.Charred(1000000, (PlantType)8003, false, (DamageType)14);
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

	private void UpdateSuctions(float dt)
	{
		for (int num = _suctions.Count - 1; num >= 0; num--)
		{
			Suction suction = _suctions[num];
			Zombie zombie = suction.zombie;
			bool flag = (UnityEngine.Object)(object)zombie == null;
			if (!flag)
			{
				try
				{
					flag = zombie.beforeDying;
				}
				catch
				{
					flag = true;
				}
			}
			if (flag)
			{
				_suctions.RemoveAt(num);
			}
			else
			{
				suction.elapsed += dt;
				float num2 = Mathf.Clamp01(suction.elapsed / Mathf.Max(0.01f, 0.35f));
				try
				{
					Vector3 position = ((Component)(object)zombie).transform.position;
					((Component)(object)zombie).transform.position = Vector3.Lerp(position, new Vector3(_center.x, _center.y, position.z), num2 * 0.35f);
					float num3 = Mathf.Lerp(1f, 0.15f, num2);
					((Component)(object)zombie).transform.localScale = new Vector3(num3, num3, 1f);
				}
				catch
				{
				}
				if (suction.elapsed >= 0.35f)
				{
					try
					{
						zombie.Die(1);
					}
					catch
					{
					}
					_absorbed++;
					_suctions.RemoveAt(num);
				}
			}
		}
	}

	private void GrowStar(float progress)
	{
		try
		{
			if (_star == null)
			{
				return;
			}
			float num = progress * progress * (3f - 2f * progress);
			float num2 = 1f + 0.05f * Mathf.Sin(Time.time * 14f);
			float num3 = (1f + 1.2f * num) * num2;
			_star.transform.localScale = _starBaseScale * num3;
			_star.transform.Rotate(0f, 0f, -260f * Time.deltaTime);
			_flashTimer += Time.deltaTime;
			if (_starRenderers == null || !(_flashTimer <= 0.45f))
			{
				return;
			}
			float t = 1f - Mathf.Clamp01(_flashTimer / 0.45f);
			for (int i = 0; i < _starRenderers.Length; i++)
			{
				SpriteRenderer spriteRenderer = _starRenderers[i];
				if (!(spriteRenderer == null))
				{
					spriteRenderer.color = new Color(1f, Mathf.Lerp(0.3f, 1f, t), Mathf.Lerp(0.2f, 0.9f, t), 1f);
				}
			}
		}
		catch
		{
		}
	}

	private void Finish(bool completed)
	{
		if (!_active)
		{
			return;
		}
		_active = false;
		try
		{
			if (completed)
			{
				try
				{
					ScreenShake.TriggerShake(0.2f);
				}
				catch
				{
				}
				try
				{
					GameAPP.PlaySound(43, 0.8f, 1f);
				}
				catch
				{
				}
				try
				{
					ParticleManager instance = ParticleManager.Instance;
					if ((UnityEngine.Object)(object)instance != null)
					{
						instance.SetParticle((ParticleType)2, _center, _row, true, 0f);
					}
				}
				catch
				{
				}
			}
			DestroyStar();
			HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 超新星收尾：" + (completed ? "完成" : "中断") + "，吸走 " + _absorbed + " 只非 BOSS 僵尸，毁灭打击 " + _wavesDone + " 波");
		}
		catch
		{
		}
	}

	private void DestroyStar()
	{
		try
		{
			if (_star != null)
			{
				UnityEngine.Object.Destroy(_star);
			}
		}
		catch
		{
		}
		_star = null;
		_starRenderers = null;
		_suctions.Clear();
	}
}
