using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace NahidaBepInEx;

public class NahidaSniper : MonoBehaviour
{
	public static int PlantID = 1714;

	public static AudioClip AttackSoundClip = null;

	private Transform _heart;

	private Zombie _lockedZombie;

	private int _currentDamage = 500;

	public SniperPea plant => gameObject.GetComponent<SniperPea>();

	public NahidaSniper()
		: base(ClassInjector.DerivedConstructorPointer<NahidaSniper>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public NahidaSniper(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		try
		{
			Transform transform = base.transform;
			if (transform != null)
			{
				transform.localScale *= 0.25f;
			}
			_heart = base.transform.Find("Accurate_Heart");
			if (_heart != null)
			{
				_heart.localScale *= 0.25f;
				_heart.localPosition = Vector3.zero;
			}
		}
		catch
		{
		}
	}

	public void LateUpdate()
	{
		try
		{
			SniperPea val = plant;
			if ((UnityEngine.Object)(object)val == null || _heart == null)
			{
				return;
			}
			Zombie targetZombie = ((Plant)val).targetZombie;
			if ((UnityEngine.Object)(object)targetZombie == null)
			{
				if (_heart.gameObject.activeSelf)
				{
					_heart.gameObject.SetActive(value: false);
				}
				return;
			}
			Transform transform = ((Component)(object)val).transform.Find("Accurate_Heart");
			if (transform == null)
			{
				transform = _heart;
			}
			if (!(transform == null))
			{
				Vector3 position;
				if (targetZombie.col != null)
				{
					position = targetZombie.col.bounds.center;
				}
				else
				{
					position = ((!(((Component)(object)targetZombie).transform != null)) ? base.transform.position : ((Component)(object)targetZombie).transform.position);
				}
				transform.gameObject.SetActive(value: true);
				transform.position = position;
				transform.Rotate(0f, 0f, Time.deltaTime * ((float)System.Math.PI * 30f));
			}
		}
		catch
		{
		}
	}

	public void AnimShoot_Nahida()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		PlayAttackSound();
		Zombie targetZombie = ((Plant)plant).targetZombie;
		if ((UnityEngine.Object)(object)targetZombie == null || !SearchUniqueZombie(targetZombie))
		{
			return;
		}
		((Plant)plant).attackDamage = 0;
		SniperPea val = plant;
		int attackCount = val.attackCount;
		val.attackCount = attackCount + 1;
		if ((UnityEngine.Object)(object)_lockedZombie == null || (UnityEngine.Object)(object)_lockedZombie != (UnityEngine.Object)(object)targetZombie || _lockedZombie.beforeDying || (int)_lockedZombie.theStatus == 1)
		{
			_lockedZombie = targetZombie;
			_currentDamage = 500;
		}
		if ((UnityEngine.Object)(object)_lockedZombie != null)
		{
			int num = Mathf.Max(1, _currentDamage);
			AttackZombie(_lockedZombie, num);
			_currentDamage = num * 2;
		}
		Vector3 position = plant.ac.transform.position;
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(28, position, targetZombie.theZombieRow, true);
		if ((int)targetZombie.theStatus == 1 || targetZombie.beforeDying)
		{
			((Plant)plant).targetZombie = null;
			_lockedZombie = null;
			_currentDamage = 500;
		}
		if (!(((Entity)plant).anim != null))
		{
			return;
		}
		try
		{
			((Entity)plant).anim.ResetTrigger("shoot");
			((Entity)plant).anim.Play("idle", 0);
		}
		catch
		{
		}
	}

	public void AttackZombie(Zombie zombie, int damage)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			int num = Mathf.Max(1, damage);
			Vector3 vector = ((plant.ac != null) ? plant.ac.transform.position : transform.position);
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				Board.Instance.boardAction.CreateCherryExplode((Vector2)vector, zombie.theZombieRow, (CherryBombType)0, num, ((Plant)plant).thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
			}
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(28, vector, zombie.theZombieRow, true);
		}
	}

	private void PlayAttackSound()
	{
		try
		{
			float value = UnityEngine.Random.value;
			if (AttackSoundClip != null && value <= 0.3f)
			{
				Invoke("PlayCustomSoundNow", 0.15f);
			}
			else
			{
				GameAPP.PlaySound(40, 0.2f, 1f);
			}
		}
		catch
		{
			try
			{
				GameAPP.PlaySound(40, 0.2f, 1f);
			}
			catch
			{
			}
		}
	}

	private void PlayCustomSoundNow()
	{
		try
		{
			if (!(AttackSoundClip == null))
			{
				AudioSource audioSource = gameObject.GetComponent<AudioSource>();
				if (audioSource == null)
				{
					audioSource = gameObject.AddComponent<AudioSource>();
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 0f;
					audioSource.volume = 1f;
				}
				audioSource.PlayOneShot(AttackSoundClip, 1f);
			}
		}
		catch
		{
			try
			{
				Vector3 position = ((plant.ac != null) ? plant.ac.transform.position : transform.position);
				AudioSource.PlayClipAtPoint(AttackSoundClip, position, 1f);
			}
			catch
			{
			}
		}
	}

	public bool SearchUniqueZombie(Zombie zombie)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (zombie.isMindControlled || zombie.beforeDying)
		{
			return false;
		}
		switch ((int)zombie.theStatus)
		{
		case 1:
		case 7:
			return false;
		case 12:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
			return false;
		default:
			return true;
		}
	}

	public GameObject SearchZombie()
	{
		((Plant)plant).zombieList.Clear();
		float num = float.MaxValue;
		GameObject gameObject = null;
		if ((UnityEngine.Object)(object)((Entity)plant).board != null)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((UnityEngine.Object)(object)allZombie == null)
				{
					continue;
				}
				Transform transform = ((Component)(object)allZombie).transform;
				if (transform == null || !(((Plant)plant).vision >= transform.position.x))
				{
					continue;
				}
				Transform axis = ((Entity)plant).axis;
				if (!(axis == null) && transform.position.x > axis.position.x && SearchUniqueZombie(allZombie))
				{
					float num2 = Vector3.Distance(transform.position, axis.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = ((Component)(object)allZombie).gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			((Plant)plant).targetZombie = gameObject.GetComponent<Zombie>();
			return gameObject;
		}
		return null;
	}
}
