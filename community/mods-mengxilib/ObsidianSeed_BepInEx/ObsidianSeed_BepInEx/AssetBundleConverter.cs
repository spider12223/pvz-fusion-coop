using Il2Cpp;
using MelonLoader;
using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace ObsidianSeed_BepInEx;

public class AssetBundleConverter
{
	public static string ConvertToByteArray(string filePath, string variableName)
	{
		try
		{
			byte[] array = File.ReadAllBytes(filePath);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
			handler.AppendLiteral("        private static readonly byte[] ");
			handler.AppendFormatted(variableName);
			handler.AppendLiteral(" = new byte[]");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder.AppendLine("        {");
			for (int i = 0; i < array.Length; i++)
			{
				if (i % 16 == 0)
				{
					if (i > 0)
					{
						stringBuilder.AppendLine();
					}
					stringBuilder.Append("            ");
				}
				else
				{
					stringBuilder.Append(" ");
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral("0x");
				handler.AppendFormatted(string.Format("{0:X2}", array[i]));
				stringBuilder4.Append(ref handler);
				if (i < array.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("        };");
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			throw new Exception("转换AssetBundle文件失败: " + ex.Message);
		}
	}

	public static AssetBundle CreateAssetBundleFromByteArray(byte[] byteArray)
	{
		return AssetBundle.LoadFromMemory(byteArray);
	}
}
