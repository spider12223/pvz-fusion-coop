using Il2Cpp;
using MelonLoader;
using System;
using System.IO;
using System.Text;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace StarSwordKnight;

public class MarshalDumpBehaviour : MonoBehaviour
{
	private float _t;

	private static bool _done;

	public MarshalDumpBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<MarshalDumpBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MarshalDumpBehaviour(IntPtr i)
		: base(i)
	{
	}

	private void Update()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected I4, but got Unknown
		if (_done)
		{
			return;
		}
		_t += Time.deltaTime;
		if (_t < 4f)
		{
			return;
		}
		_t = 0f;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return;
			}
			for (int i = 0; i < zombieArray.Count; i++)
			{
				Zombie val = zombieArray[i];
				if (!((UnityEngine.Object)(object)val == null) && !(((Component)(object)val).gameObject == null) && ((Component)(object)val).gameObject.activeInHierarchy && IsTarget((int)val.theZombieType))
				{
					DumpZombie(val);
					_done = true;
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static bool IsTarget(int zt)
	{
		switch (zt)
		{
		case 229:
		case 231:
		case 232:
		case 251:
		case 252:
		case 257:
		case 260:
			return true;
		default:
			if (zt >= 303)
			{
				return zt <= 305;
			}
			return false;
		}
	}

	private void DumpZombie(Zombie z)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		try
		{
			string text = Path.Combine(Application.dataPath, "..", "marshal_dump");
			if (Directory.Exists(text))
			{
				string[] files = Directory.GetFiles(text);
				foreach (string path in files)
				{
					try
					{
						File.Delete(path);
					}
					catch
					{
					}
				}
			}
			Directory.CreateDirectory(text);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== 黑橄榄大帅节点导出 ZombieType=" + (int)z.theZombieType + " ===");
			Walk(((Component)(object)z).transform, 0, stringBuilder, text, "");
			File.WriteAllText(Path.Combine(text, "nodes.txt"), stringBuilder.ToString(), Encoding.UTF8);
			MarshalDump.Info("导出完成 -> " + text);
		}
		catch (Exception ex)
		{
			MarshalDump.Err("导出失败: " + ex);
		}
	}

	private void Walk(Transform t, int depth, StringBuilder sb, string dir, string path)
	{
		if (t == null)
		{
			return;
		}
		string text = "";
		string text2 = ((path.Length > 0) ? (path + "_" + BuildSafe(t.name)) : BuildSafe(t.name));
		try
		{
			SpriteRenderer component = t.GetComponent<SpriteRenderer>();
			if (component != null && component.sprite != null)
			{
				text = component.sprite.name;
				ExportSprite(component.sprite, dir, text2 + "__" + BuildSafe(text));
			}
		}
		catch
		{
		}
		sb.AppendLine("  ".Repeat(depth) + t.name + "  pos=" + t.localPosition.x.ToString("F3") + "," + t.localPosition.y.ToString("F3") + "," + t.localPosition.z.ToString("F3") + "  scale=" + t.localScale.x.ToString("F3") + "," + t.localScale.y.ToString("F3") + "," + t.localScale.z.ToString("F3") + "  rot=" + t.localEulerAngles.z.ToString("F1") + ((text.Length > 0) ? ("  sr=" + text) : ""));
		for (int i = 0; i < t.childCount; i++)
		{
			Walk(t.GetChild(i), depth + 1, sb, dir, text2);
		}
	}

	private void ExportSprite(Sprite s, string dir, string name)
	{
		try
		{
			Texture2D texture = s.texture;
			if (!(texture == null))
			{
				int num = (int)s.rect.width;
				int num2 = (int)s.rect.height;
				if (num > 0 && num2 > 0)
				{
					RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
					Graphics.Blit(texture, temporary);
					RenderTexture active = RenderTexture.active;
					RenderTexture.active = temporary;
					Texture2D texture2D = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, mipChain: false);
					texture2D.ReadPixels(new Rect(0f, 0f, texture.width, texture.height), 0, 0);
					texture2D.Apply();
					RenderTexture.active = active;
					temporary.Release();
					Texture2D texture2D2 = new Texture2D(num, num2, TextureFormat.RGBA32, mipChain: false);
					texture2D2.SetPixels(texture2D.GetPixels((int)s.rect.x, (int)s.rect.y, num, num2));
					texture2D2.Apply();
					Il2CppStructArray<byte> il2CppStructArray = texture2D2.EncodeToPNG();
					string path = Path.Combine(dir, name + ".png");
					File.WriteAllBytes(path, il2CppStructArray);
					MarshalDump.Info("贴图导出 " + name + " " + num + "x" + num2 + " png=" + ((il2CppStructArray == null) ? "null" : il2CppStructArray.Length.ToString()) + " 存在=" + File.Exists(path));
				}
			}
		}
		catch (Exception ex)
		{
			MarshalDump.Err("贴图导出 " + name + ": " + ex.Message);
		}
	}

	private static string BuildSafe(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "node";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in s)
		{
			stringBuilder.Append(char.IsLetterOrDigit(c) ? c : '_');
		}
		if (stringBuilder.Length <= 0)
		{
			return "node";
		}
		return stringBuilder.ToString();
	}
}
