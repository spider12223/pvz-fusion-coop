using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourLaserVisuals
{
	internal static readonly Color BeamCoreColor = new Color(0.62f, 0.97f, 1f, 1f);

	internal static readonly Color BeamEdgeColor = new Color(0.05f, 0.2f, 0.9f, 1f);

	internal static readonly Color RingColor = new Color(0.07f, 0.2f, 0.72f, 1f);

	internal static readonly Color RingCoreColor = new Color(0.38f, 0.9f, 1f, 1f);

	internal const float BeamWidth = 2f;

	internal const float RingBaseSize = 3.2f;

	internal const int RingCount = 5;

	internal const float FadeInRatio = 0.12f;

	internal const float FadeOutRatio = 0.45f;

	internal const float WidthPulse = 0.12f;

	internal const float ShimmerPulse = 0.1f;

	internal const float OriginFadeRatio = 0.04f;

	private static Material _beamMaterial;

	private static Material _ringMaterial;

	private static Sprite _ringSprite;

	private static Texture2D _ringTexture;

	private static bool _done;

	private static bool _failed;

	internal static Material BeamMaterial
	{
		get
		{
			Ensure();
			return _beamMaterial;
		}
	}

	internal static Material RingMaterial
	{
		get
		{
			Ensure();
			return _ringMaterial;
		}
	}

	internal static Sprite RingSprite
	{
		get
		{
			Ensure();
			return _ringSprite;
		}
	}

	internal static float Envelope(float life, float maxLife)
	{
		if (maxLife <= 0f)
		{
			return 0f;
		}
		float num = Mathf.Clamp01(1f - life / maxLife);
		float a = Mathf.Clamp01(num / 0.12f);
		float b = Mathf.Clamp01((1f - num) / 0.45f);
		return Mathf.Min(a, b);
	}

	private static void Ensure()
	{
		if (_done || _failed)
		{
			return;
		}
		_done = true;
		try
		{
			Material laserMaterial = DevourChomperAssets.LaserMaterial;
			Shader shader = null;
			if (laserMaterial == null)
			{
				shader = Shader.Find("Sprites/Default");
				if (shader == null)
				{
					_failed = true;
					Core.Log?.LogWarning("[究极幽噬战神] 找不到 Sprites/Default，音波光束退化为无贴图");
					return;
				}
			}
			Texture2D texture2D = BuildBeamTexture();
			_ringTexture = BuildRingTexture();
			_beamMaterial = ((laserMaterial != null) ? new Material(laserMaterial) : new Material(shader));
			_beamMaterial.mainTexture = texture2D;
			_beamMaterial.color = Color.white;
			_ringMaterial = ((laserMaterial != null) ? new Material(laserMaterial) : new Material(shader));
			_ringMaterial.mainTexture = _ringTexture;
			_ringMaterial.color = Color.white;
			_ringSprite = Sprite.Create(_ringTexture, new Rect(0f, 0f, _ringTexture.width, _ringTexture.height), new Vector2(0.5f, 0.5f), _ringTexture.width);
			Core.Verbose($"[究极幽噬战神] 音波贴图已生成（光束 {texture2D.width}×{texture2D.height}、圆环 {_ringTexture.width}×{_ringTexture.height}）");
		}
		catch (Exception ex)
		{
			_failed = true;
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 生成音波贴图失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Texture2D BuildBeamTexture()
	{
		Texture2D texture2D = new Texture2D(128, 32, TextureFormat.RGBA32, mipChain: false)
		{
			name = "DevourLaserBeam",
			wrapMode = TextureWrapMode.Repeat,
			filterMode = FilterMode.Bilinear
		};
		Color[] array = new Color[4096];
		for (int i = 0; i < 32; i++)
		{
			float num = Mathf.Abs(((float)i + 0.5f) / 32f - 0.5f) * 2f;
			float num2 = Mathf.Pow(Mathf.Clamp01(1f - num), 1.6f);
			float num3 = Mathf.Exp((0f - num / 0.18f) * (num / 0.18f)) * 0.45f;
			Color color = Color.Lerp(BeamEdgeColor, BeamCoreColor, Mathf.Pow(Mathf.Clamp01(1f - num), 2.2f));
			for (int j = 0; j < 128; j++)
			{
				float num4 = ((float)j + 0.5f) / 128f;
				float f = 0.5f + 0.5f * Mathf.Cos(num4 * (float)Math.PI * 2f * 4f);
				float num5 = 0.45f + 0.55f * Mathf.Pow(f, 1.8f);
				float a = Mathf.Clamp01((num2 * 0.85f + num3) * num5);
				array[i * 128 + j] = new Color(color.r, color.g, color.b, a);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		return texture2D;
	}

	private static Texture2D BuildRingTexture()
	{
		Texture2D texture2D = new Texture2D(64, 64, TextureFormat.RGBA32, mipChain: false)
		{
			name = "DevourLaserRing",
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear
		};
		Color[] array = new Color[4096];
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = ((float)j + 0.5f) / 64f - 0.5f;
				float num2 = ((float)i + 0.5f) / 64f - 0.5f;
				float num3 = Mathf.Sqrt(num * num + num2 * num2) * 2f;
				float num4 = (num3 - 0.72f) / 0.15f;
				float num5 = Mathf.Exp((0f - num4) * num4);
				float num6 = (num3 - 0.42f) / 0.26f;
				float num7 = Mathf.Exp((0f - num6) * num6) * 0.3f;
				float a = Mathf.Clamp01(num5 + num7);
				array[i * 64 + j] = new Color(1f, 1f, 1f, a);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		return texture2D;
	}
}
