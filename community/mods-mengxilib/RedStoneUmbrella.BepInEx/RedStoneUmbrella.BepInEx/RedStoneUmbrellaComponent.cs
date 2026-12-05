using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

public class RedStoneUmbrellaComponent : MonoBehaviour
{
	private float _starCheckTimer;

	private bool _starVisionApplied;

	private int _lastBulletId;

	private int _lastBulletFrame = -1;

	internal static RedEmeraldUmbrella PendingWatermelonPlant;

	private static readonly MethodInfo AdjustBulletSpeedMethod = AccessTools.Method(typeof(EmeraldUmbrella), "AdjustBulletSpeed", new Type[1] { typeof(Bullet) });

	public float StoredEnergy { get; set; }

	public float WindowStart { get; set; }

	public int DamageInWindow { get; set; }

	public RedStoneUmbrellaComponent()
		: base(ClassInjector.DerivedConstructorPointer<RedStoneUmbrellaComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RedStoneUmbrellaComponent(nint ptr)
		: base(ptr)
	{
	}

	private void ApplyStarVisionBoost(RedEmeraldUmbrella p)
	{
		if (_starVisionApplied)
		{
			return;
		}
		_starVisionApplied = true;
		try
		{
			float vision = ((Plant)p).vision;
			if (!(vision <= 0f))
			{
				((Plant)p).vision = vision * 2f;
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[红石伞] 星辉范围翻倍失败: " + ex.Message);
		}
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			RedEmeraldUmbrella component = GetComponent<RedEmeraldUmbrella>();
			if ((UnityEngine.Object)(object)component == null || (int)((Plant)component).thePlantType != 5123 || !((Plant)component).starUp || ((Plant)component).thePlantHealth <= 0 || ((Plant)component).isCrashed)
			{
				return;
			}
			ApplyStarVisionBoost(component);
			_starCheckTimer -= Time.deltaTime;
			if (_starCheckTimer > 0f)
			{
				return;
			}
			_starCheckTimer = 0.1f;
			if (((Plant)component).flashCountDown != 0f)
			{
				return;
			}
			try
			{
				Animator component2 = ((Component)(object)component).GetComponent<Animator>();
				if (component2 != null && component2.speed == 0f)
				{
					return;
				}
			}
			catch
			{
			}
			if (!AnyZombieApproaching(component))
			{
				return;
			}
			try
			{
				CastSuperLikeButton(component);
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[红石伞] 星辉自动大招失败: " + ex.Message);
			}
		}
		catch
		{
		}
	}

	private static void CastSuperLikeButton(RedEmeraldUmbrella p)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		try
		{
			flag = ((Plant)p).SuperSkill();
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[红石伞] 星辉 SuperSkill 异常: " + ex.Message);
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = false;
		try
		{
			RedStoneMechanics.CastSuper((Plant)(object)p);
			flag2 = true;
		}
		catch (Exception ex2)
		{
			Core.Log?.LogWarning("[红石伞] 星辉 CastSuper 异常: " + ex2.Message);
		}
		try
		{
			if (CustomCore.SuperSkills != null && CustomCore.SuperSkills.ContainsKey(((Plant)p).thePlantType) && !flag2)
			{
				CustomCore.SuperSkills[((Plant)p).thePlantType].Item2((Plant)(object)p);
				flag2 = true;
			}
		}
		catch
		{
		}
		try
		{
			((Plant)p).AnimSuperShoot();
		}
		catch
		{
		}
		try
		{
			Money instance = Money.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.UsedEvent(((Plant)p).thePlantColumn, ((Plant)p).thePlantRow, 0);
				instance.OtherSuperSkill((Plant)(object)p);
			}
		}
		catch
		{
		}
		try
		{
			((Plant)p).flashCountDown = 0f;
		}
		catch
		{
		}
	}

	private static bool AnyZombieApproaching(RedEmeraldUmbrella p)
	{
		try
		{
			if (((Entity)p).axis == null)
			{
				return false;
			}
			Vector3 position = ((Entity)p).axis.position;
			Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y + 0.5f), 2f, ((Entity)p).zombieLayer);
			if (array == null)
			{
				return false;
			}
			int thePlantRow = ((Plant)p).thePlantRow;
			foreach (Collider2D collider2D in array)
			{
				if (collider2D == null)
				{
					continue;
				}
				Zombie val = collider2D.GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)val == null)
				{
					val = collider2D.GetComponentInParent<Zombie>();
				}
				if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying && !val.isMindControlled)
				{
					int num = val.theZombieRow - thePlantRow;
					if (num < 0)
					{
						num = -num;
					}
					if (num <= 1)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		try
		{
			if (collision == null)
			{
				return;
			}
			RedEmeraldUmbrella component = GetComponent<RedEmeraldUmbrella>();
			if ((UnityEngine.Object)(object)component == null || (int)((Plant)component).thePlantType != 5123)
			{
				return;
			}
			Bullet val = collision.gameObject.GetComponent<Bullet>();
			if ((UnityEngine.Object)(object)val == null)
			{
				val = collision.gameObject.GetComponentInParent<Bullet>();
			}
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			int num = 0;
			try
			{
				num = ((UnityEngine.Object)(object)val).GetInstanceID();
			}
			catch
			{
			}
			if (num != 0 && num == _lastBulletId && Time.frameCount == _lastBulletFrame)
			{
				return;
			}
			_lastBulletId = num;
			_lastBulletFrame = Time.frameCount;
			if (val.umbrellaed || val.theBulletRow != ((Plant)component).thePlantRow)
			{
				return;
			}
			bool flag = false;
			try
			{
				flag = (UnityEngine.Object)(object)val.from == null;
			}
			catch
			{
			}
			if (!flag)
			{
				try
				{
					flag = val.shootByZombie;
				}
				catch
				{
				}
			}
			if (!flag)
			{
				try
				{
					flag = (UnityEngine.Object)(object)val.from_zombie != null;
				}
				catch
				{
				}
			}
			if (flag)
			{
				try
				{
					PendingWatermelonPlant = component;
					((Umbrellaleaf)component).Block(val);
				}
				catch (Exception ex)
				{
					Core.Log?.LogWarning("[红石伞] 僵尸弹反弹失败: " + ex.Message);
				}
				finally
				{
					PendingWatermelonPlant = null;
				}
			}
			else
			{
				if (AdjustBulletSpeedMethod != null)
				{
					AdjustBulletSpeedMethod.Invoke(component, new object[1] { val });
				}
				if (UnityEngine.Random.value <= 0.01f && ((Entity)component).axis != null)
				{
					Lawnf.SetDroppedCard((Vector2)((Entity)component).axis.position, (PlantType)5121, 0);
				}
			}
			try
			{
				FieldInfo field = ((object)component).GetType().GetField("anim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				object obj5 = ((field != null) ? field.GetValue(component) : null);
				if (obj5 != null)
				{
					MethodInfo method = obj5.GetType().GetMethod("SetTrigger", new Type[1] { typeof(string) });
					if (method != null)
					{
						method.Invoke(obj5, new object[1] { "blockbullet" });
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}
}
