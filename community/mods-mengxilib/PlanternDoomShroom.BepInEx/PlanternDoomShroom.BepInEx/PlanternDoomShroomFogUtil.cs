using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternDoomShroomFogUtil
{
	private static FieldInfo _fogListField;

	private static FieldInfo _spriteRendererField;

	private static FieldInfo _currentAField;

	private static FieldInfo _lerpTField;

	internal static void EnablePermanentLanternFog(Board board)
	{
		if (!((Object)(object)board == null))
		{
			ForceLightAllFogBlocks();
		}
	}

	internal static void ForceLightAllFogBlocks()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private static Transform SafeGetTransform(Component component)
	{
		if (component == null)
		{
			return null;
		}
		try
		{
			return component.transform;
		}
		catch
		{
			return null;
		}
	}

	private static Transform SafeGetTransform(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return null;
		}
		try
		{
			return gameObject.transform;
		}
		catch
		{
			return null;
		}
	}

	private static bool IsLiveUnityObject(Object obj)
	{
		if (obj == null)
		{
			return false;
		}
		try
		{
			return obj.GetInstanceID() != 0;
		}
		catch
		{
			return false;
		}
	}

	private static void TryLightFromFogList()
	{
		try
		{
			FogMgr instance = FogMgr.Instance;
			if (!IsLiveUnityObject((Object)(object)instance))
			{
				return;
			}
			if (_fogListField == null)
			{
				_fogListField = typeof(FogMgr).GetField("fogList", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			FieldInfo fogListField = _fogListField;
			if (!(((fogListField != null) ? fogListField.GetValue(instance) : null) is List<FogBlock> list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				FogBlock val = list[i];
				if (IsLiveUnityObject((Object)(object)val))
				{
					SetFogBlockLanternLit(val);
				}
			}
		}
		catch
		{
		}
	}

	private static void TryLightFromHierarchy(Transform root)
	{
		if (root == null)
		{
			return;
		}
		try
		{
			Il2CppReferenceArray<Component> componentsInChildren = root.GetComponentsInChildren(Il2CppType.Of<FogBlock>(), includeInactive: true);
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Component component = componentsInChildren[i];
				FogBlock val = ((component != null) ? ((Il2CppObjectBase)component).TryCast<FogBlock>() : null);
				if ((Object)(object)val != null)
				{
					SetFogBlockLanternLit(val);
				}
			}
		}
		catch
		{
		}
	}

	internal static void SetFogBlockLanternLit(FogBlock block)
	{
		if (!IsLiveUnityObject((Object)(object)block))
		{
			return;
		}
		try
		{
			block.isOver = true;
			block.fading = true;
		}
		catch
		{
			return;
		}
		TrySetPrivateField(block, "currentA", 0f);
		TrySetPrivateField(block, "lerpT", 0f);
		try
		{
			SpriteRenderer spriteRenderer = GetSpriteRenderer(block);
			if (!(spriteRenderer == null))
			{
				Color color = spriteRenderer.color;
				color.a = 0f;
				spriteRenderer.color = color;
			}
		}
		catch
		{
		}
	}

	private static void TrySetPrivateField(FogBlock block, string name, float value)
	{
		try
		{
			FieldInfo fieldInfo;
			if (name == "currentA")
			{
				fieldInfo = _currentAField;
			}
			else
			{
				fieldInfo = ((name == "lerpT") ? _lerpTField : null);
			}
			FieldInfo fieldInfo2 = fieldInfo;
			if (fieldInfo2 == null)
			{
				fieldInfo2 = typeof(FogBlock).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			}
			if (!(fieldInfo2 == null))
			{
				if (name == "currentA")
				{
					_currentAField = fieldInfo2;
				}
				else if (name == "lerpT")
				{
					_lerpTField = fieldInfo2;
				}
				fieldInfo2.SetValue(block, value);
			}
		}
		catch
		{
		}
	}

	private static SpriteRenderer GetSpriteRenderer(FogBlock block)
	{
		try
		{
			if (_spriteRendererField == null)
			{
				_spriteRendererField = typeof(FogBlock).GetField("spriteRenderer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (_spriteRendererField != null)
			{
				object value = _spriteRendererField.GetValue(block);
				if (value != null)
				{
					return value as SpriteRenderer;
				}
			}
		}
		catch
		{
		}
		try
		{
			return ((Component)(object)block).GetComponent<SpriteRenderer>();
		}
		catch
		{
			return null;
		}
	}
}
