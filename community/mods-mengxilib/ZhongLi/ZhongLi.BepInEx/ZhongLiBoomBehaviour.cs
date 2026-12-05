using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ZhongLi.BepInEx;

public class ZhongLiBoomBehaviour : MonoBehaviour
{
	public Vector2 start;

	public Vector2 target;

	public float maxTime = 0.8f;

	public float timer;

	public bool crashed;

	public bool isUltimate;

	public ZhongLiComponent? owner;

	private Transform? bigUltimateStarTransform;

	public ZhongLiBoomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ZhongLiBoomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public ZhongLiBoomBehaviour(IntPtr i)
		: base(i)
	{
	}

	public void Init(ZhongLiComponent ownerComponent, Vector2 startPos, Vector2 targetPos, float flyTime, bool ultimate = false)
	{
		owner = ownerComponent;
		start = startPos;
		target = targetPos;
		maxTime = Mathf.Max(0.1f, flyTime);
		timer = 0f;
		crashed = false;
		isUltimate = ultimate;
		transform.position = new Vector3(start.x, start.y, 0f);
		bigUltimateStarTransform = transform.Find("ZhongLiBoom/BigUltimateStar");
		if (bigUltimateStarTransform == null)
		{
			bigUltimateStarTransform = transform.Find("BigUltimateStar");
		}
	}

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0 && !crashed)
		{
			timer += Time.deltaTime;
			float num = timer / maxTime;
			float num2 = Mathf.Clamp01(num);
			Vector3 position = Vector3.Lerp(t: 1f - Mathf.Pow(1f - num2, 3f), a: new Vector3(start.x, start.y, 0f), b: new Vector3(target.x, target.y, 0f));
			transform.position = position;
			if (bigUltimateStarTransform != null)
			{
				bigUltimateStarTransform.Rotate(0f, 0f, 180f * Time.deltaTime);
			}
			if (num >= 1f || Vector2.Distance(new Vector2(transform.position.x, transform.position.y), target) < 0.05f)
			{
				crashed = true;
				Crash();
			}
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
			if (Core.DoomFireBigPrefab != null)
			{
				UnityEngine.Object.Instantiate(Core.DoomFireBigPrefab, transform.position, Quaternion.identity, ((Component)(object)Board.Instance).transform).transform.localScale = new Vector3(0.1f, 0.1f, 1f);
			}
			if (Core.DoomNuclear2Prefab != null)
			{
				UnityEngine.Object.Instantiate(Core.DoomNuclear2Prefab, transform.position, Quaternion.identity, ((Component)(object)Board.Instance).transform).transform.localScale = new Vector3(0.1f, 0.1f, 1f);
			}
			if (owner != null && (UnityEngine.Object)(object)owner.Plant != null)
			{
				Vector3 position = transform.position;
				Extensions.StartCoroutine((MonoBehaviour)(object)owner.Plant, owner.UltimateMeteorGlobalDamage(position));
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 陨星落地处理失败: " + ex.Message);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
