using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace WildUltimateMelon.BepInEx;

public class BulletScaleDelayer : MonoBehaviour
{
	private Bullet bullet;

	private float targetScale;

	private int plantId;

	private float timer;

	private const float DELAY_INTERVAL = 0.1f;

	private const int MAX_CHECKS = 5;

	private int checkCount;

	private const int ORIGINAL_ULTIMATE_MELON_ID = 914;

	public BulletScaleDelayer()
		: base(ClassInjector.DerivedConstructorPointer<BulletScaleDelayer>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BulletScaleDelayer(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Setup(Bullet bullet, float scale, int plantId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		this.bullet = bullet;
		targetScale = scale;
		this.plantId = plantId;
		timer = 0f;
		checkCount = 0;
		if ((UnityEngine.Object)(object)bullet != null && (UnityEngine.Object)(object)bullet.from != null && (int)bullet.from.thePlantType == 914)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Update()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null || ((Component)(object)bullet).transform == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if ((UnityEngine.Object)(object)bullet.from == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		PlantType thePlantType = bullet.from.thePlantType;
		if ((int)thePlantType == 914)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if ((int)thePlantType != plantId)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		timer += Time.deltaTime;
		if (timer >= 0.1f)
		{
			timer = 0f;
			checkCount++;
			Vector3 localScale = ((Component)(object)bullet).transform.localScale;
			if (Mathf.Abs(localScale.x - targetScale) > 0.01f || Mathf.Abs(localScale.y - targetScale) > 0.01f || Mathf.Abs(localScale.z - targetScale) > 0.01f)
			{
				((Component)(object)bullet).transform.localScale = new Vector3(targetScale, targetScale, targetScale);
			}
			if (checkCount >= 5)
			{
				UnityEngine.Object.Destroy(this);
			}
		}
	}
}
