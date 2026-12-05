using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

internal static class SichuanCabbagePultVisual
{
	internal const string SpriteChildName = "Sprite";

	internal const string ShadowChildName = "Shadow";

	internal static void ApplyBulletSpriteScale(Bullet bullet)
	{
		if ((((Object)(object)bullet != null) ? ((Component)(object)bullet).transform : null) == null)
		{
			return;
		}
		try
		{
			Transform transform = ((Component)(object)bullet).transform;
			transform.localScale = Vector3.one;
			Transform transform2 = transform.Find("Sprite");
			if (transform2 != null)
			{
				transform2.localScale = Vector3.one * 1.75f;
				return;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (!(child.name == "Shadow"))
				{
					child.localScale = Vector3.one * 1.75f;
				}
			}
		}
		catch
		{
		}
	}
}
