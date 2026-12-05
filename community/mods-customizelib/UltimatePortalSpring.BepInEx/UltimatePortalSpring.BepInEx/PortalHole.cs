using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using Il2CppGameLevel.RogueShooting;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

public class PortalHole : MonoBehaviour
{
	public class AttractedBullet
	{
		public Bullet bullet;

		public float angle;

		public float radius;

		public float angularMomentum;

		public float radialVelocity;

		public float startAngle;
	}

	public static Dictionary<Zombie, float> affectedZombies = new Dictionary<Zombie, float>();

	public static Dictionary<Zombie, PortalHole> zombieControllerMap = new Dictionary<Zombie, PortalHole>();

	public List<AttractedBullet> attractedBullets = new List<AttractedBullet>();

	public float timer = 2.5f;

	public float live = 0f;

	public float attackCountDown = 1f;

	public Board board;

	public Dictionary<Zombie, float> myAffectedZombies = new Dictionary<Zombie, float>();

	public bool isDying = false;

	public bool enterDieAnim = false;

	public float shrinkDuration = 1f;

	public float shrinkElapsed = 0f;

	public Vector3 originalScale;

	public int absorbedBulletCount = 0;

	public Vector3 baseScale;

	public float maxGrowScale = 4f;

	public float autoGrowTargetScale = 1f;

	public float UpdateCountDown = 0.5f;

	public Vector3 center
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position - new Vector3(0f, 0.5f, 0f);
		}
	}

	public float scaleMulti
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Plant val = default;
			if (ShootingManager.Instance.TryGetPlant(((ID)(UltimatePortalSpring.PlantID)), out val) && (Object)(object)val != (Object)null)
			{
				return 1f + val.attributeFloat * 0.2f;
			}
			return 1f;
		}
	}

	public static bool IsPortalHoleInRange(Vector3 center, float radius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Collider2D[] array = ((Il2CppArrayBase<Collider2D>)((Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll((Vector2)(center), radius)));
		Collider2D[] array2 = array;
		PortalHole portalHole = default;
		foreach (Collider2D val in array2)
		{
			if (((Component)val).TryGetComponent<PortalHole>(out portalHole))
			{
				return true;
			}
		}
		return false;
	}

	public void Start()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		if (board.boardTag.rogueShooting)
		{
			Transform transform = ((Component)this).transform;
			transform.localScale *= scaleMulti;
		}
		baseScale = ((Component)this).transform.localScale;
		originalScale = baseScale;
		autoGrowTargetScale = baseScale.x * maxGrowScale;
	}

	public void FixedUpdate()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Invalid comparison between Unknown and I4
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Invalid comparison between Unknown and I4
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		if (isDying || enterDieAnim || Time.timeScale == 0f)
		{
			return;
		}
		CheckAndRestoreZombies();
		attackCountDown -= Time.deltaTime;
		bool flag = false;
		if (attackCountDown <= 0f)
		{
			attackCountDown = 1f;
			flag = true;
		}
		if (((Component)this).transform.localScale.x < autoGrowTargetScale)
		{
			float num = timer / 2.5f;
			float num2 = Mathf.Min(baseScale.x * num, autoGrowTargetScale);
			if (num2 > ((Component)this).transform.localScale.x)
			{
				((Component)this).transform.localScale = new Vector3(num2, num2, ((Component)this).transform.localScale.z);
			}
		}
		UpdateBullets();
		AttractBullets();
		float num3 = CoreTools.ColumnX * 1.5f * ((Component)this).transform.localScale.x * (CoreTools.TravelUltimate("僵尸试图在火海中游泳") ? 1.25f : 1f);
		Vector3 val = center;
		myAffectedZombies = myAffectedZombies.Where((KeyValuePair<Zombie, float> kvp) => (Object)(object)kvp.Key != (Object)null).ToDictionary((KeyValuePair<Zombie, float> kvp) => kvp.Key, (KeyValuePair<Zombie, float> kvp) => kvp.Value);
		Zombie val2 = default;
		foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(val)), num3, LayerMask.GetMask(new string[1] { "Zombie" })))
		{
			if (!CoreTools.IsObjExist((Component)(object)item) || !((Component)item).TryGetComponent<Zombie>(out val2) || !CoreTools.IsObjExist((Component)(object)val2))
			{
				continue;
			}
			ZombieType theZombieType = val2.theZombieType;
			if (((int)theZombieType == 44 || (int)theZombieType == 46 || (int)theZombieType == 231) ? true : false)
			{
				continue;
			}
			zombieControllerMap.TryGetValue(val2, out PortalHole value);
			if ((Object)(object)value != (Object)null && (Object)(object)value != (Object)(object)this)
			{
				continue;
			}
			bool flag2 = myAffectedZombies.ContainsKey(val2);
			bool flag3 = affectedZombies.ContainsKey(val2);
			if (flag2 && !flag3)
			{
				continue;
			}
			Vector3 val3 = ((Component)((Entity)val2).axis).transform.position - val;
			float sqrMagnitude = val3.sqrMagnitude;
			float num4 = num3 * num3;
			if (sqrMagnitude > num4)
			{
				continue;
			}
			float num5 = Mathf.Sqrt(sqrMagnitude);
			float num6 = Mathf.Max(num5 / num3, 0.1f);
			float num7 = Mathf.Min(1f / num6, 5f);
			float num8 = Mathf.Lerp(0.3f, 1f, 1f - num7 / 5f);
			float num9 = Mathf.Lerp(0.5f, 5f, num7 / 5f);
			if (flag)
			{
				if (!TypeMgr.IsBossZombie(val2.theZombieType))
				{
					ZombieAttrTimers attrTimers = ZombieExtensions.GetAttrTimers(val2);
					if (attrTimers.portaledTimer > 0f)
					{
						attrTimers.portaledTimer += 0.5f;
					}
					else
					{
						val2.SetPortaled(0.5f);
					}
				}
				else
				{
					PlantExtensions.TakeDamage(val2, (DmgType)0, 300, ((ID)(UltimatePortalSpring.PlantID)), false);
				}
			}
			if (!flag2)
			{
				if (!flag3)
				{
					affectedZombies[val2] = val2.theOriginSpeed;
				}
				myAffectedZombies[val2] = val2.theOriginSpeed;
				zombieControllerMap[val2] = this;
			}
			float num10 = myAffectedZombies[val2];
			val2.theOriginSpeed = num10 * num8;
			float num11 = num9 * Time.deltaTime * (CoreTools.TravelUltimate("僵尸试图在火海中游泳") ? 2f : 1f);
			Vector3 val4 = Vector3.MoveTowards(((Entity)val2).axis.position, val, num11);
			((Entity)val2).SetPosition(val4);
			val2.theZombieRow = Mouse.Instance.GetRowFromY(val4.x, val4.y);
		}
		live += Time.deltaTime;
		if (live >= timer)
		{
			((Component)this).GetComponent<Animator>().SetTrigger("die");
			enterDieAnim = true;
		}
	}

	public void CheckAndRestoreZombies()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		float num = CoreTools.ColumnX * 1.5f * ((Component)this).transform.localScale.x;
		Vector3 val = center;
		List<Zombie> list = new List<Zombie>();
		foreach (KeyValuePair<Zombie, float> myAffectedZombie in myAffectedZombies)
		{
			Zombie key = myAffectedZombie.Key;
			if ((Object)(object)key == (Object)null || !CoreTools.IsObjExist((Component)(object)key))
			{
				list.Add(key);
				continue;
			}
			float num2 = Vector2.Distance(((Vector2)(val)), ((Vector2)(((Component)((Entity)key).axis).transform.position)));
			if (num2 > num)
			{
				list.Add(key);
			}
		}
		foreach (Zombie item in list)
		{
			if (!((Object)(object)item != (Object)null) || !CoreTools.IsObjExist((Component)(object)item) || !myAffectedZombies.ContainsKey(item))
			{
				continue;
			}
			float theOriginSpeed = myAffectedZombies[item];
			item.theOriginSpeed = theOriginSpeed;
			if (ZombieExtensions.GetAttrTimers(item).portaledTimer > 0f)
			{
				ZombieExtensions.GetAttrTimers(item).portaledTimer = 0f;
			}
			myAffectedZombies.Remove(item);
			if (zombieControllerMap.ContainsKey(item) && (Object)(object)zombieControllerMap[item] == (Object)(object)this)
			{
				bool flag = false;
				Il2CppArrayBase<PortalHole> val2 = Object.FindObjectsOfType<PortalHole>();
				foreach (PortalHole item2 in val2)
				{
					if ((Object)(object)item2 != (Object)(object)this && item2.myAffectedZombies.ContainsKey(item))
					{
						flag = true;
						zombieControllerMap[item] = item2;
						break;
					}
				}
				if (!flag)
				{
					zombieControllerMap.Remove(item);
				}
			}
			if (!affectedZombies.ContainsKey(item))
			{
				continue;
			}
			bool flag2 = false;
			Il2CppArrayBase<PortalHole> val3 = Object.FindObjectsOfType<PortalHole>();
			foreach (PortalHole item3 in val3)
			{
				if ((Object)(object)item3 != (Object)(object)this && item3.myAffectedZombies.ContainsKey(item))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				affectedZombies.Remove(item);
			}
		}
	}

	private void AttractBullets()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		float num = CoreTools.ColumnX * 3.5f * ((Component)this).transform.localScale.x;
		Bullet bullet = default;
		foreach (Collider2D item2 in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)this).transform.position)), num, LayerMask.GetMask(new string[1] { "Bullet" })))
		{
			if (!CoreTools.IsObjExist((Component)(object)item2) || !((Component)item2).TryGetComponent<Bullet>(out bullet) || attractedBullets.Any((AttractedBullet ab) => (Object)(object)ab.bullet == (Object)(object)bullet) || bullet.theBulletType != ((ID)(UltimatePortalSpring.BulletID)))
			{
				continue;
			}
			ExtensionData.SetData((Component)(object)bullet, "UltimatePortalSpring_BulletDieByHole", (object)true);
			foreach (BoxCollider2D component2 in ((Component)bullet).GetComponents<BoxCollider2D>())
			{
				((Behaviour)component2).enabled = false;
			}
			Vector2 val = ((Vector2)(((Component)bullet).transform.position - ((Component)this).transform.position));
			float magnitude = val.magnitude;
			float num2 = Mathf.Atan2(val.y, val.x);
			Rigidbody2D component = ((Component)bullet).GetComponent<Rigidbody2D>();
			Vector2 val2 = ((component != null) ? component.velocity : Vector2.zero);
			Vector2 val3 = new Vector2(0f - val.y, val.x);
			float num3 = Vector2.Dot(val2, val3.normalized);
			float angularMomentum = magnitude * num3;
			float radialVelocity = 0f - Vector2.Dot(val2, val.normalized);
			AttractedBullet item = new AttractedBullet
			{
				bullet = bullet,
				angle = num2,
				radius = magnitude,
				angularMomentum = angularMomentum,
				radialVelocity = radialVelocity,
				startAngle = num2
			};
			attractedBullets.Add(item);
		}
	}

	private void UpdateBullets()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		float x = ((Component)this).transform.localScale.x;
		float num = 0.35f;
		float num2 = Mathf.Pow(x / num, 2f);
		float num3 = 80f;
		float num4 = num3 * num2;
		float num5 = 1.2f;
		float num6 = num5 * (1f + num2 * 0.5f);
		float num7 = CoreTools.ColumnX * 1f * x;
		for (int num8 = attractedBullets.Count - 1; num8 >= 0; num8--)
		{
			AttractedBullet attractedBullet = attractedBullets[num8];
			if ((Object)(object)attractedBullet.bullet == (Object)null || !CoreTools.IsObjExist((Component)(object)attractedBullet.bullet))
			{
				attractedBullets.RemoveAt(num8);
			}
			else
			{
				float radius = attractedBullet.radius;
				float radialVelocity = attractedBullet.radialVelocity;
				float angularMomentum = attractedBullet.angularMomentum;
				float num9 = num4 / (radius * radius);
				float num10 = angularMomentum * angularMomentum / (radius * radius * radius);
				float num11 = num9 - num10;
				if (num10 > num9 * num6 && radius > num7)
				{
					foreach (BoxCollider2D component in ((Component)attractedBullet.bullet).GetComponents<BoxCollider2D>())
					{
						((Behaviour)component).enabled = true;
					}
					ExtensionData.SetData((Component)(object)attractedBullet.bullet, "UltimatePortalSpring_BulletDieByHole", (object)false);
					attractedBullets.RemoveAt(num8);
				}
				else
				{
					radialVelocity += num11 * Time.deltaTime;
					radius -= radialVelocity * Time.deltaTime;
					float num12 = angularMomentum / (radius * radius);
					attractedBullet.angle += num12 * Time.deltaTime;
					float num13 = 0.5f * CoreTools.ColumnX;
					if (radius < num13 || radialVelocity > 20f)
					{
						AbsorbBullet(attractedBullet.bullet);
						attractedBullets.RemoveAt(num8);
					}
					else
					{
						radius = (attractedBullet.radius = Mathf.Max(radius, num13 * 0.5f));
						attractedBullet.radialVelocity = radialVelocity;
						float num14 = ((Component)this).transform.position.x + Mathf.Cos(attractedBullet.angle) * radius;
						float num15 = ((Component)this).transform.position.y + Mathf.Sin(attractedBullet.angle) * radius;
						((Component)attractedBullet.bullet).transform.position = new Vector3(num14, num15, ((Component)attractedBullet.bullet).transform.position.z);
					}
				}
			}
		}
	}

	public void AbsorbBullet(Bullet bullet)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)bullet == (Object)null) && CoreTools.IsObjExist((Component)(object)bullet))
		{
			absorbedBulletCount++;
			float num = ((Component)this).transform.localScale.x + 0.1f;
			((Component)this).transform.localScale = new Vector3(num, num, ((Component)this).transform.localScale.z);
			bullet.Die();
		}
	}

	public void Die()
	{
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		if (isDying)
		{
			return;
		}
		isDying = true;
		foreach (AttractedBullet attractedBullet in attractedBullets)
		{
			if ((Object)(object)attractedBullet.bullet != (Object)null && CoreTools.IsObjExist((Component)(object)attractedBullet.bullet))
			{
				attractedBullet.bullet.Die();
			}
		}
		attractedBullets.Clear();
		myAffectedZombies = myAffectedZombies.Where((KeyValuePair<Zombie, float> kvp) => (Object)(object)kvp.Key != (Object)null).ToDictionary((KeyValuePair<Zombie, float> kvp) => kvp.Key, (KeyValuePair<Zombie, float> kvp) => kvp.Value);
		foreach (KeyValuePair<Zombie, float> myAffectedZombie in myAffectedZombies)
		{
			Zombie key = myAffectedZombie.Key;
			if ((Object)(object)key == (Object)null)
			{
				continue;
			}
			if ((Object)(object)key != (Object)null && CoreTools.IsObjExist((Component)(object)key))
			{
				key.theOriginSpeed = myAffectedZombie.Value;
				if (ZombieExtensions.GetAttrTimers(key).portaledTimer > 0f)
				{
					ZombieExtensions.GetAttrTimers(key).portaledTimer = 0f;
				}
			}
			if (zombieControllerMap.ContainsKey(key) && (Object)(object)zombieControllerMap[key] == (Object)(object)this)
			{
				bool flag = false;
				Il2CppArrayBase<PortalHole> val = Object.FindObjectsOfType<PortalHole>();
				foreach (PortalHole item in val)
				{
					if ((Object)(object)item != (Object)(object)this && item.myAffectedZombies.ContainsKey(key))
					{
						flag = true;
						zombieControllerMap[key] = item;
						break;
					}
				}
				if (!flag)
				{
					zombieControllerMap.Remove(key);
				}
			}
			if (!affectedZombies.ContainsKey(key))
			{
				continue;
			}
			bool flag2 = false;
			Il2CppArrayBase<PortalHole> val2 = Object.FindObjectsOfType<PortalHole>();
			foreach (PortalHole item2 in val2)
			{
				if ((Object)(object)item2 != (Object)(object)this && item2.myAffectedZombies.ContainsKey(key))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				affectedZombies.Remove(key);
			}
		}
		myAffectedZombies.Clear();
		int num = ((!(live >= 5f)) ? 1 : 5);
		int num2 = 7200 * num;
		float num3 = CoreTools.ColumnX * 1.5f * ((Component)this).transform.localScale.x * (float)num;
		Zombie val3 = default;
		foreach (Collider2D item3 in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)this).transform.position)), num3, LayerMask.GetMask(new string[1] { "Zombie" })))
		{
			if (CoreTools.IsObjExist((Component)(object)item3) && ((Component)item3).TryGetComponent<Zombie>(out val3) && CoreTools.IsObjExist((Component)(object)val3))
			{
				PlantExtensions.TakeDamage(val3, (DmgType)12, num2, ((ID)(UltimatePortalSpring.PlantID)), false);
			}
		}
		if (timer <= 5f)
		{
			ParticleManager.Instance.SetParticle((ParticleType)(int)(UltimatePortalSpring.BombID), (Vector2)(((Component)this).transform.position), 11, true, 0f);
			GameAPP.PlaySound(40, 0.5f, 1f);
		}
		else
		{
			ParticleManager.Instance.SetParticle((ParticleType)(int)(UltimatePortalSpring.DoomID), (Vector2)(((Component)this).transform.position), 11, true, 0f);
			GameAPP.PlaySound((SoundType)41, 0.5f, 1f);
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
