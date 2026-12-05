using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateDevourChomper.BepInEx;

internal sealed class DevourLaserView : MonoBehaviour
{
	private LineRenderer _line;

	private SortingGroup _sorting;

	private float _life;

	private float _maxLife;

	private SpriteRenderer[] _rings;

	private Vector3 _from;

	private Vector3 _to;

	private Gradient _gradient;

	private static AnimationCurve _widthCurve;

	private static readonly GradientColorKey[] ColorKeys = new GradientColorKey[2]
	{
		new GradientColorKey(Color.white, 0f),
		new GradientColorKey(Color.white, 1f)
	};

	private static bool _diagLogged;

	public DevourLaserView()
		: base(ClassInjector.DerivedConstructorPointer<DevourLaserView>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DevourLaserView(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		_line = GetComponent<LineRenderer>();
		if (_line == null)
		{
			_line = GetComponentInChildren<LineRenderer>(includeInactive: true);
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		_life -= deltaTime;
		ApplyBeamPulse();
		DriveRings();
		if (_life <= 0f)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void ApplyBeamPulse()
	{
		if (_line == null || _maxLife <= 0f)
		{
			return;
		}
		try
		{
			float num = DevourLaserVisuals.Envelope(_life, _maxLife);
			float time = Time.time;
			float num2 = 1f + 0.1f * Mathf.Sin(time * 37f) + 0.05f * Mathf.Sin(time * 61f);
			float alpha = Mathf.Clamp01(num * num2);
			if (_gradient == null)
			{
				_gradient = new Gradient();
			}
			_gradient.SetKeys(ColorKeys, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(alpha, 0.04f),
				new GradientAlphaKey(alpha, 1f)
			});
			_line.colorGradient = _gradient;
			float num3 = 1f + 0.12f * Mathf.Sin(time * 23f);
			_line.widthMultiplier = 2f * num3 * (0.55f + 0.45f * num);
		}
		catch
		{
		}
	}

	private void DriveRings()
	{
		SpriteRenderer[] rings = _rings;
		if (rings == null || rings.Length == 0 || _maxLife <= 0f)
		{
			return;
		}
		float num = Mathf.Clamp01(1f - _life / _maxLife);
		float num2 = DevourLaserVisuals.Envelope(_life, _maxLife);
		float time = Time.time;
		for (int i = 0; i < rings.Length; i++)
		{
			SpriteRenderer spriteRenderer = rings[i];
			if (spriteRenderer == null)
			{
				continue;
			}
			float num3 = 0.85f + 0.35f * ((float)(i * 7 % rings.Length) / (float)Mathf.Max(1, rings.Length - 1));
			float num4 = Mathf.Repeat(num * num3 + (float)i / (float)rings.Length, 1f);
			try
			{
				spriteRenderer.transform.position = Vector3.Lerp(_from, _to, num4);
				float num5 = 1f + 0.08f * Mathf.Sin(time * 19f + (float)i * 1.7f);
				float num6 = 3.2f * (0.55f + 0.75f * num4) * num5;
				spriteRenderer.transform.localScale = new Vector3(num6, num6, 1f);
				float num7 = Mathf.Sin(num4 * (float)Math.PI) * num2;
				if (i % 2 == 0)
				{
					Color ringColor = DevourLaserVisuals.RingColor;
					ringColor.a = num7;
					spriteRenderer.color = ringColor;
				}
				else
				{
					Color ringCoreColor = DevourLaserVisuals.RingCoreColor;
					ringCoreColor.a = num7 * 0.85f;
					spriteRenderer.color = ringCoreColor;
				}
			}
			catch
			{
			}
		}
	}

	internal void Setup(Vector3 from, Vector3 to, Plant owner, float duration)
	{
		_life = duration;
		_maxLife = duration;
		_from = from;
		_to = to;
		try
		{
			if (_line == null)
			{
				_line = GetComponent<LineRenderer>();
				if (_line == null)
				{
					_line = GetComponentInChildren<LineRenderer>(includeInactive: true);
				}
			}
			if (_line != null)
			{
				Material material = DevourLaserVisuals.BeamMaterial ?? DevourChomperAssets.LaserMaterial;
				if (material != null && _line.sharedMaterial != material)
				{
					_line.sharedMaterial = material;
				}
				_line.useWorldSpace = true;
				_line.positionCount = 2;
				_line.SetPosition(0, from);
				_line.SetPosition(1, to);
				_line.enabled = true;
				try
				{
					if (_widthCurve == null)
					{
						_widthCurve = new AnimationCurve(new Keyframe(0f, 0.35f), new Keyframe(0.04f, 1f), new Keyframe(1f, 1f));
					}
					_line.widthCurve = _widthCurve;
				}
				catch
				{
				}
				_line.widthMultiplier = 2f;
				try
				{
					_line.textureMode = LineTextureMode.Tile;
					_line.textureScale = new Vector2(1.6f, 1f);
				}
				catch
				{
				}
				_sorting = _line.GetComponent<SortingGroup>();
				if (_sorting == null)
				{
					_sorting = _line.gameObject.AddComponent<SortingGroup>();
				}
				_sorting.sortAtRoot = true;
				SortingGroup sortingGroup = (((UnityEngine.Object)(object)owner != null) ? ((Component)(object)owner).GetComponent<SortingGroup>() : null);
				if (sortingGroup != null)
				{
					_sorting.sortingLayerID = sortingGroup.sortingLayerID;
					_sorting.sortingLayerName = sortingGroup.sortingLayerName;
					_sorting.sortingOrder = sortingGroup.sortingOrder + 250;
				}
				else
				{
					try
					{
						_sorting.sortingLayerName = $"bullet{((owner != null) ? owner.thePlantRow : 0)}";
					}
					catch
					{
					}
					_sorting.sortingOrder = 250;
				}
				BuildRings();
				if (!_diagLogged)
				{
					_diagLogged = true;
					try
					{
						Material sharedMaterial = _line.sharedMaterial;
						Core.Verbose("[究极幽噬战神] 音波光束诊断：材质=" + (sharedMaterial?.name ?? "null") + ((sharedMaterial?.shader != null) ? ("（shader=" + sharedMaterial.shader.name + "）") : "（shader=null）") + $"，enabled={_line.enabled}" + $"，positionCount={_line.positionCount}" + $"，起点=({from.x:F2},{from.y:F2},{from.z:F2})" + $" 终点=({to.x:F2},{to.y:F2},{to.z:F2})" + "，层=" + (string.IsNullOrEmpty(_sorting?.sortingLayerName) ? "<空>" : _sorting.sortingLayerName) + $"，order={_sorting?.sortingOrder}" + $"，宽度={_line.widthMultiplier:F2}" + $"，时长={duration:F2}s，脉冲环={_rings?.Length ?? 0}");
						return;
					}
					catch
					{
						return;
					}
				}
			}
			else
			{
				Core.Log?.LogWarning("[究极幽噬战神] DevourLaser 上没有 LineRenderer，音波无视觉");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 音波初始化异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void BuildRings()
	{
		if (_rings != null && _rings.Length != 0)
		{
			return;
		}
		Sprite ringSprite = DevourLaserVisuals.RingSprite;
		Material ringMaterial = DevourLaserVisuals.RingMaterial;
		if (ringSprite == null || ringMaterial == null)
		{
			return;
		}
		int num = Mathf.Max(1, 5);
		_rings = new SpriteRenderer[num];
		for (int i = 0; i < num; i++)
		{
			try
			{
				GameObject gameObject = new GameObject($"DevourRing{i}");
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = ringSprite;
				spriteRenderer.sharedMaterial = ringMaterial;
				spriteRenderer.color = DevourLaserVisuals.RingColor;
				spriteRenderer.sortingOrder = 1;
				gameObject.SetActive(value: true);
				_rings[i] = spriteRenderer;
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 生成脉冲圆环失败：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				break;
			}
		}
	}
}
