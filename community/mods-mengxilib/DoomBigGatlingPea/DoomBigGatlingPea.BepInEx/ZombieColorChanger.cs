using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace DoomBigGatlingPea.BepInEx;

public static class ZombieColorChanger
{
	public static void ChangeZombieColor(Zombie zombie, Color color)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		foreach (Renderer componentsInChild in ((Component)(object)zombie).GetComponentsInChildren<Renderer>(true))
		{
			try
			{
				foreach (Material material in componentsInChild.materials)
				{
					if (material.HasProperty("_Color"))
					{
						material.color = color;
					}
					material.HasProperty("_BaseColor");
				}
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				componentsInChild.GetPropertyBlock(materialPropertyBlock);
				componentsInChild.material.HasProperty("_Color");
				componentsInChild.material.HasProperty("_BaseColor");
				componentsInChild.SetPropertyBlock(materialPropertyBlock);
			}
			catch (Exception ex)
			{
				Debug.LogError("Error changing color: " + ex.Message);
			}
		}
	}
}
