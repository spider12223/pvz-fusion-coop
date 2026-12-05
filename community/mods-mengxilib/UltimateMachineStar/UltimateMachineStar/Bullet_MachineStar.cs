using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateMachineStar;

public class Bullet_MachineStar : Bullet_ultimateStar
{
	private bool hasExploded;

	public override void HitZombie(Zombie zombie)
	{
		GameAPP.PlaySound(40, 0.5f, 1f);
		try
		{
			Il2CppArrayBase<Zombie> il2CppArrayBase = Resources.FindObjectsOfTypeAll<Zombie>();
			for (int i = 0; i < il2CppArrayBase.Length; i++)
			{
				Zombie val = il2CppArrayBase[i];
				if ((Object)(object)val == null)
				{
					continue;
				}
				GameObject gameObject = ((Component)(object)val).gameObject;
				if (!(gameObject == null) && gameObject.activeInHierarchy && !val.isMindControlled && Vector2.Distance(((Component)this).transform.position, ((Component)(object)val).transform.position) < 3f)
				{
					try
					{
						val.BodyTakeDamage(((Bullet)this).Damage);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		((Bullet)this).Die();
	}

	public void ExplodeImmediately()
	{
		if (hasExploded)
		{
			return;
		}
		hasExploded = true;
		try
		{
			GameAPP.PlaySound(40, 0.5f, 1f);
			Il2CppArrayBase<Zombie> il2CppArrayBase = Resources.FindObjectsOfTypeAll<Zombie>();
			for (int i = 0; i < il2CppArrayBase.Length; i++)
			{
				Zombie val = il2CppArrayBase[i];
				if ((Object)(object)val == null)
				{
					continue;
				}
				GameObject gameObject = ((Component)(object)val).gameObject;
				if (gameObject == null || !gameObject.activeInHierarchy || val.isMindControlled)
				{
					continue;
				}
				try
				{
					if (Vector2.Distance(((Component)this).transform.position, ((Component)(object)val).transform.position) < 3f)
					{
						val.BodyTakeDamage(((Bullet)this).Damage);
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
		finally
		{
			try
			{
				((Bullet)this).Die();
			}
			catch
			{
			}
		}
	}
}
