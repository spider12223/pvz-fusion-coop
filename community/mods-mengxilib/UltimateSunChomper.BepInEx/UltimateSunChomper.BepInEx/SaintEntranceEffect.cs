using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateSunChomper.BepInEx;

public class SaintEntranceEffect : MonoBehaviour
{
	private const int P_Star = 23;

	private const int P_LanternShine = 40;

	private const int P_MagnetLight = 48;

	private const int P_AttackEnergy = 91;

	private const int P_PointsSplat = 106;

	private const int P_BombCloud_purple = 150;

	private const float TotalDuration = 1.6f;

	private Plant _plant;

	private Vector3 _originScale;

	private SpriteRenderer[] _renderers;

	private static readonly List<GameObject> FxObjects = new List<GameObject>();

	private static readonly List<Plant> FxOwners = new List<Plant>();

	private static readonly List<float> FxDeadlines = new List<float>();

	private static readonly List<Vector3> FxOffsets = new List<Vector3>();

	private const float FxMaxLife = 3.5f;

	public SaintEntranceEffect()
		: base(ClassInjector.DerivedConstructorPointer<SaintEntranceEffect>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SaintEntranceEffect(IntPtr ptr)
		: base(ptr)
	{
	}

	internal static void RegisterFx(GameObject go, Plant owner)
	{
		try
		{
			if (go == null)
			{
				return;
			}
			Vector3 item = Vector3.zero;
			try
			{
				if ((UnityEngine.Object)(object)owner != null && !((Il2CppObjectBase)(object)owner).WasCollected && ((Il2CppObjectBase)(object)owner).Pointer != IntPtr.Zero)
				{
					item = go.transform.position - ((Component)(object)owner).transform.position;
				}
			}
			catch
			{
			}
			FxObjects.Add(go);
			FxOwners.Add(owner);
			FxDeadlines.Add(Time.time + 3.5f);
			FxOffsets.Add(item);
		}
		catch
		{
		}
	}

	internal static void TickFx()
	{
		try
		{
			if (FxObjects.Count == 0)
			{
				return;
			}
			for (int num = FxObjects.Count - 1; num >= 0; num--)
			{
				GameObject gameObject = FxObjects[num];
				bool flag = false;
				if (gameObject == null)
				{
					flag = true;
				}
				else
				{
					Plant val = FxOwners[num];
					bool num2 = (UnityEngine.Object)(object)val == null || ((Il2CppObjectBase)(object)val).WasCollected || ((Il2CppObjectBase)(object)val).Pointer == IntPtr.Zero;
					bool flag2 = Time.time >= FxDeadlines[num];
					if (num2 | flag2)
					{
						try
						{
							UnityEngine.Object.Destroy(gameObject);
						}
						catch
						{
						}
						flag = true;
					}
					else
					{
						try
						{
							gameObject.transform.position = ((Component)(object)val).transform.position + FxOffsets[num];
						}
						catch
						{
						}
					}
				}
				if (flag)
				{
					FxObjects.RemoveAt(num);
					FxOwners.RemoveAt(num);
					FxDeadlines.RemoveAt(num);
					FxOffsets.RemoveAt(num);
				}
			}
		}
		catch
		{
		}
	}

	public static void Play(UltimateSunChomperComponent owner)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (owner == null)
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus == 0 && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				GameObject gameObject = owner.gameObject;
				SaintEntranceEffect saintEntranceEffect = gameObject.GetComponent<SaintEntranceEffect>();
				if (saintEntranceEffect == null)
				{
					saintEntranceEffect = gameObject.AddComponent<SaintEntranceEffect>();
				}
				saintEntranceEffect.Begin();
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 出场特效启动失败: " + ex.Message);
		}
	}

	private void Begin()
	{
		try
		{
			_plant = GetComponent<Plant>();
			_originScale = transform.localScale;
			try
			{
				_renderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			}
			catch
			{
			}
			try
			{
				transform.localScale = _originScale * 0.01f;
			}
			catch
			{
			}
			Spawn(40, Offset(0f, 0.7f), 1f, "圣樱·辉光");
			Spawn(150, Offset(0f, 0.2f), 1.1f, "圣樱·紫云");
			MelonCoroutines.Start(DelayedRoutine());
			MelonCoroutines.Start(ScaleInRoutine());
			try
			{
				GameAPP.PlaySound((SoundType)22, 0.7f, 0.9f);
			}
			catch
			{
			}
			Core.LogV("[圣樱战神] ★ 出场特效已播放（圣樱降临）");
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] Begin 失败: " + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedRoutine()
	{
		yield return new WaitForSeconds(0.12f);
		try
		{
			for (int i = 0; i < 8; i++)
			{
				float f = (float)i * 45f * ((float)Math.PI / 180f);
				Vector3 pos = Offset(Mathf.Cos(f) * 0.85f, 0.45f + Mathf.Sin(f) * 0.55f);
				Spawn((i % 2 == 0) ? 23 : 91, pos, 1f, "圣樱·星辉" + i);
			}
		}
		catch
		{
		}
		yield return new WaitForSeconds(0.18f);
		try
		{
			Spawn(106, Offset(0f, 0.5f), 1.3f, "圣樱·光点");
			Spawn(48, Offset(0f, 1.1f), 1f, "圣樱·磁光");
		}
		catch
		{
		}
		yield return new WaitForSeconds(0.1f);
	}

	[HideFromIl2Cpp]
	private IEnumerator ScaleInRoutine()
	{
		float t = 0f;
		while (t < 0.28f)
		{
			t += Time.deltaTime;
			float num = Mathf.Clamp01(t / 0.28f);
			float num2 = 1f + 0.06f * Mathf.Sin(num * (float)Math.PI);
			try
			{
				transform.localScale = _originScale * (0.01f + num * num2);
			}
			catch
			{
			}
			SetAlpha(Mathf.Clamp01(num * 1.4f));
			yield return null;
		}
		t = 0f;
		while (t < 0.22f)
		{
			t += Time.deltaTime;
			float t2 = Mathf.Clamp01(t / 0.22f);
			float num3 = Mathf.Lerp(1.06f, 1f, t2);
			try
			{
				transform.localScale = _originScale * num3;
			}
			catch
			{
			}
			SetAlpha(1f);
			yield return null;
		}
		try
		{
			transform.localScale = _originScale;
		}
		catch
		{
		}
		SetAlpha(1f);
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}

	private Vector3 Offset(float dx, float dy)
	{
		try
		{
			Vector3 position = transform.position;
			return new Vector3(position.x + dx, position.y + dy, position.z);
		}
		catch
		{
			return Vector3.zero;
		}
	}

	private void Spawn(int particleType, Vector3 pos, float scale, string tag)
	{
		try
		{
			if (GameAPP.resourcesManager?.particlePrefabs == null || !GameAPP.resourcesManager.particlePrefabs.TryGetValue((ParticleType)particleType, out var prefab) || prefab == null)
			{
				return;
			}
			int num = 0;
			try
			{
				if ((UnityEngine.Object)(object)_plant != null)
				{
					num = _plant.thePlantRow;
				}
			}
			catch
			{
			}
			GameObject gameObject = global::MengxiLib.MelonLoader.ParticleBridge.Spawn((ParticleType)(int)(particleType), pos, num, true);
			if (gameObject == null)
			{
				return;
			}
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance != null && gameObject.transform.parent == null)
				{
					gameObject.transform.SetParent(((Component)(object)Board.Instance).transform, worldPositionStays: true);
				}
			}
			catch
			{
			}
			try
			{
				if (Mathf.Abs(scale - 1f) > 0.001f)
				{
					gameObject.transform.localScale = new Vector3(scale, scale, scale);
				}
			}
			catch
			{
			}
			RegisterFx(gameObject, _plant);
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 粒子 " + tag + "(" + particleType + ") 失败: " + ex.Message);
		}
	}

	private void SetAlpha(float a)
	{
		try
		{
			if (_renderers == null)
			{
				return;
			}
			for (int i = 0; i < _renderers.Length; i++)
			{
				SpriteRenderer spriteRenderer = _renderers[i];
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					color.a = a;
					spriteRenderer.color = color;
				}
			}
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		try
		{
			StopAllCoroutines();
		}
		catch
		{
		}
		try
		{
			if (_originScale != Vector3.zero)
			{
				transform.localScale = _originScale;
			}
		}
		catch
		{
		}
	}
}
