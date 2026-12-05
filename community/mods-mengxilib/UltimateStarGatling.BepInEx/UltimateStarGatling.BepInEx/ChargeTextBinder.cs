using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateStarGatling.BepInEx;

internal static class ChargeTextBinder
{
	private static bool _logged;

	private static float _bodyAnchorAt = -99f;

	private static bool _bodyAnchorValid;

	private static float _bodyAnchorX;

	private static float _bodyAnchorTopY;

	private const float BodyAnchorCacheSeconds = 0.5f;

	private static readonly List<Bounds> BodyBounds = new List<Bounds>(32);

	internal static void ResetLog()
	{
		_logged = false;
	}

	internal static TextMeshPro Create(Plant plant, Color color)
	{
		if ((UnityEngine.Object)(object)plant == null || !HolyStarGatling.ShowChargeTextEnabled)
		{
			return null;
		}
		try
		{
			Transform transform = ((Component)(object)plant).transform;
			if (transform == null)
			{
				return null;
			}
			float num = ResolveParentScale(transform);
			float num2 = 1f / num;
			float chargeTextWorldFontSize = HolyStarGatling.ChargeTextWorldFontSize;
			GameObject gameObject = new GameObject("HolyStarChargeText");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localScale = new Vector3(num2, num2, num2);
			gameObject.transform.localPosition = Vector3.zero;
			TextMeshPro val = gameObject.AddComponent<TextMeshPro>();
			((TMP_Text)val).font = GameAPP.font;
			((TMP_Text)val).fontSize = chargeTextWorldFontSize;
			((TMP_Text)val).alignment = (TextAlignmentOptions)514;
			((Graphic)(object)val).color = color;
			((TMP_Text)val).outlineWidth = 0.2f;
			((TMP_Text)val).outlineColor = Color.black;
			((Graphic)(object)val).raycastTarget = false;
			((TMP_Text)val).enableWordWrapping = false;
			try
			{
				((TMP_Text)val).overflowMode = (TextOverflowModes)0;
			}
			catch
			{
			}
			MeshRenderer component = ((Component)(object)val).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = 10000;
			}
			ChargeTextFollower chargeTextFollower = gameObject.AddComponent<ChargeTextFollower>();
			chargeTextFollower.Bind(val, plant, component);
			chargeTextFollower.Tick();
			if (!_logged)
			{
				_logged = true;
				HealthSlider cachedSlider = null;
				bool flag = TryGetNumberAnchor(plant, ref cachedSlider, out var target);
				Vector3 vector = transform.InverseTransformPoint(target);
				float num3 = ResolveTemplateWorldEm(plant);
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 充能文本绑定：字号（世界单位）=" + chargeTextWorldFontSize.ToString("0.###") + "，模板反推世界字高=" + num3.ToString("0.####") + "（仅诊断，不再用于字号），植物根缩放=" + num.ToString("0.####") + "，锚点来源=" + (flag ? "血量数字" : "本体聚类兜底") + "，锚点顶部世界=(" + target.x.ToString("0.###") + "," + target.y.ToString("0.###") + ")，本地落点=(" + vector.x.ToString("0.###") + "," + vector.y.ToString("0.###") + ")");
			}
			return val;
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 自建充能文本失败：" + ex.Message);
			return null;
		}
	}

	private static float ResolveParentScale(Transform parent)
	{
		try
		{
			float num = Mathf.Abs(parent.lossyScale.y);
			if (num > 0.0001f)
			{
				return num;
			}
		}
		catch
		{
		}
		return 1f;
	}

	internal static bool TryGetNumberAnchor(Plant plant, ref HealthSlider cachedSlider, out Vector3 target)
	{
		target = Vector3.zero;
		try
		{
			if ((UnityEngine.Object)(object)cachedSlider == null)
			{
				cachedSlider = plant.healthSlider;
			}
			if ((UnityEngine.Object)(object)cachedSlider != null && (UnityEngine.Object)(object)cachedSlider.healthText != null)
			{
				Vector3 position = ((TMP_Text)cachedSlider.healthText).transform.position;
				target = new Vector3(position.x + HolyStarGatling.ChargeTextWorldShiftX, position.y - 0.35f + HolyStarGatling.ChargeTextWorldLift, position.z);
				return true;
			}
		}
		catch
		{
		}
		try
		{
			Vector3 position2 = ((Component)(object)plant).transform.position;
			if (ResolveBodyAnchorCached(plant, out var centerX, out var topY))
			{
				target = new Vector3(centerX + HolyStarGatling.ChargeTextWorldShiftX, topY - 0.45f + HolyStarGatling.ChargeTextWorldLift, position2.z);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static float ResolveTemplateWorldEm(Plant plant)
	{
		try
		{
			HealthSlider healthSlider = plant.healthSlider;
			if ((UnityEngine.Object)(object)healthSlider != null && (UnityEngine.Object)(object)healthSlider.healthText != null)
			{
				TextMeshProUGUI healthText = healthSlider.healthText;
				return Mathf.Abs(((TMP_Text)healthText).fontSize * ((TMP_Text)healthText).transform.lossyScale.y);
			}
		}
		catch
		{
		}
		return 0f;
	}

	private static bool ResolveBodyAnchorCached(Plant plant, out float centerX, out float topY)
	{
		centerX = 0f;
		topY = 0f;
		float num;
		try
		{
			num = Time.time;
		}
		catch
		{
			num = _bodyAnchorAt;
		}
		if (_bodyAnchorValid && num - _bodyAnchorAt < 0.5f)
		{
			centerX = _bodyAnchorX;
			topY = _bodyAnchorTopY;
			return true;
		}
		bool flag = ResolveBodyAnchor(plant, out centerX, out topY, out var _);
		_bodyAnchorAt = num;
		_bodyAnchorValid = flag;
		_bodyAnchorX = centerX;
		_bodyAnchorTopY = topY;
		return flag;
	}

	private static bool ResolveBodyAnchor(Plant plant, out float centerX, out float topY, out int kept)
	{
		centerX = 0f;
		topY = 0f;
		kept = 0;
		try
		{
			List<Bounds> bodyBounds = BodyBounds;
			bodyBounds.Clear();
			foreach (SpriteRenderer componentsInChild in ((Component)(object)plant).GetComponentsInChildren<SpriteRenderer>(true))
			{
				if (!(componentsInChild == null) && componentsInChild.enabled && !(componentsInChild.sprite == null) && !(componentsInChild.color.a < 0.5f) && !componentsInChild.gameObject.name.StartsWith("HolyStar"))
				{
					bodyBounds.Add(componentsInChild.bounds);
				}
			}
			if (bodyBounds.Count == 0)
			{
				return false;
			}
			int index = 0;
			float num = -1f;
			for (int i = 0; i < bodyBounds.Count; i++)
			{
				float num2 = bodyBounds[i].size.x * bodyBounds[i].size.y;
				if (num2 > num)
				{
					num = num2;
					index = i;
				}
			}
			Vector3 center = bodyBounds[index].center;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = float.MinValue;
			for (int j = 0; j < bodyBounds.Count; j++)
			{
				Vector3 center2 = bodyBounds[j].center;
				if (!(Mathf.Abs(center2.x - center.x) > 2f) && !(Mathf.Abs(center2.y - center.y) > 3f))
				{
					float num6 = Mathf.Max(0.0001f, bodyBounds[j].size.x * bodyBounds[j].size.y);
					num3 += num6;
					num4 += center2.x * num6;
					num5 = Mathf.Max(num5, bodyBounds[j].max.y);
					kept++;
				}
			}
			if (kept == 0 || num3 <= 0f)
			{
				return false;
			}
			centerX = num4 / num3;
			topY = num5;
			return true;
		}
		catch
		{
			return false;
		}
	}
}
