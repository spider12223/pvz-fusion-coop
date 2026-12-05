using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

public class StarBoomBehaviour : MonoBehaviour
{
	public Vector2 start;

	public Vector2 target;

	public float maxTime = 0.8f;

	public float timer;

	public bool crashed;

	public int damage = 300;

	public float radius = 2.5f;

	public bool isHeavenfallMeteor;

	private bool _scaleApplied;

	public float visualScale = 0.33f;

	public SuccubusStarHypnoComponent owner;

	public static StarBoomBehaviour ActiveMeteor;

	public StarBoomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<StarBoomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public StarBoomBehaviour(IntPtr i)
		: base(i)
	{
	}

	public void Init(SuccubusStarHypnoComponent ownerComponent, Vector2 startPos, Vector2 targetPos, float flyTime)
	{
		owner = ownerComponent;
		start = startPos;
		target = targetPos;
		maxTime = Mathf.Max(0.1f, flyTime);
		timer = 0f;
		crashed = false;
		ActiveMeteor = this;
		transform.position = new Vector3(start.x, start.y, 0f);
		if (!_scaleApplied)
		{
			try
			{
				transform.localScale *= visualScale;
				_scaleApplied = true;
			}
			catch
			{
			}
		}
	}

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	private void Crash()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(target, radius, LayerMask.GetMask("Zombie"));
			int succubusPlantCount = SuccubusStarHypnoHelper.GetSuccubusPlantCount();
			int theDamage = Mathf.Max(1, damage * succubusPlantCount);
			int num = 0;
			for (int num2 = il2CppReferenceArray.Count - 1; num2 >= 0; num2--)
			{
				Collider2D collider2D = il2CppReferenceArray[num2];
				if (!(collider2D == null) && collider2D.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.beforeDying)
				{
					num++;
					ProcessHitZombie(component);
				}
			}
			SuccubusStarHypnoComponent succubusStarHypnoComponent = owner;
			if (succubusStarHypnoComponent != null)
			{
				succubusStarHypnoComponent.OnStarBoomHit(num);
			}
			try
			{
				Board instance = Board.Instance;
				if ((UnityEngine.Object)(object)instance != null && instance.zombieArray != null)
				{
					foreach (Zombie item in instance.zombieArray)
					{
						if (!((UnityEngine.Object)(object)item == null) && !item.beforeDying && !item.isMindControlled)
						{
							item.TakeDamage((DamageType)1, theDamage, (PlantType)(-1));
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			catch
			{
			}
			try
			{
				ScreenShake.TriggerShake(0.1f);
			}
			catch
			{
			}
			CreateStarsRing();
			try
			{
				if (isHeavenfallMeteor && Core.BuffHeavenfallId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffHeavenfallId))
				{
					SuccubusStarHypnoHelper.SummonUltimateMindZombiesGlobal();
				}
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			try
			{
				if (ActiveMeteor == this)
				{
					ActiveMeteor = null;
				}
			}
			catch
			{
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void ProcessHitZombie(Zombie z)
	{
		bool flag = owner != null && owner.IsDemonKingActive();
		int succubusPlantCount = SuccubusStarHypnoHelper.GetSuccubusPlantCount();
		int theDamage = Mathf.Max(1, damage * succubusPlantCount);
		int zombieTotalHealth = SuccubusStarHypnoHelper.GetZombieTotalHealth(z);
		z.TakeDamage((DamageType)1, theDamage, (PlantType)(-1));
		int zombieTotalHealth2 = SuccubusStarHypnoHelper.GetZombieTotalHealth(z);
		if (flag && zombieTotalHealth2 <= 0 && zombieTotalHealth > 0)
		{
			SuccubusStarHypnoComponent succubusStarHypnoComponent = owner;
			if (succubusStarHypnoComponent != null)
			{
				succubusStarHypnoComponent.ExtendDemonKing(5f);
			}
		}
		if (z.isMindControlled)
		{
			SuccubusStarHypnoHelper.StartBarrage(z, flag ? 6.6f : 6f, flag ? 2f : 1f, permanent: false);
		}
		if (z.isMindControlled)
		{
			return;
		}
		float num = (flag ? 0.9f : 0.3f);
		if (!(UnityEngine.Random.value <= num) || !SuccubusStarHypnoHelper.IsZombieBelowHalfHP(z))
		{
			return;
		}
		if (flag)
		{
			SuccubusStarHypnoHelper.ConvertToMinion(z);
			SuccubusStarHypnoComponent succubusStarHypnoComponent2 = owner;
			if (!(succubusStarHypnoComponent2 == null))
			{
				succubusStarHypnoComponent2.ExtendDemonKing(3f);
			}
		}
		else
		{
			z.SetMindControl(0);
			SuccubusStarHypnoHelper.StartBarrage(z, 6f, 1f, permanent: false);
		}
	}

	private void CreateStarsRing()
	{
		try
		{
			if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return;
			}
			int num = 41;
			Vector3 position = transform.position;
			int succubusPlantCount = SuccubusStarHypnoHelper.GetSuccubusPlantCount();
			int num2 = Mathf.Max(1, damage * succubusPlantCount);
			int num3 = 5;
			float num4 = 0.8f;
			for (int i = 0; i < num3; i++)
			{
				float num5 = num4 + (float)i * 0.6f;
				int num6 = 10;
				for (int j = 0; j < 360; j += num6)
				{
					float f = (float)j * ((float)Math.PI / 180f);
					Vector3 vector = position;
					vector.x += Mathf.Cos(f) * num5;
					vector.y += Mathf.Sin(f) * num5;
					Bullet val = CreateBullet.Instance.SetBullet(vector.x, vector.y, 2, (BulletType)num, (BulletMoveWay)5, false);
					if ((UnityEngine.Object)(object)val != null)
					{
						val.fromType = (PlantType)4058;
						((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, j);
						val.Damage = num2;
						SuccubusStarHypnoHelper.SafeInitBullet(val);
					}
				}
			}
		}
		catch
		{
		}
	}
}
