using Il2Cpp;
using MelonLoader;
using System;
using System.IO;
using System.Text;

namespace AssetBundleConverter;

internal class Program
{
	private static void Main(string[] args)
	{
		string text = "shrine";
		string text2 = "ShrineAssetBundle.cs";
		if (!File.Exists(text))
		{
			Console.WriteLine("错误：找不到文件 " + text);
			return;
		}
		byte[] array = File.ReadAllBytes(text);
		Console.WriteLine("读取AssetBundle文件：" + text);
		Console.WriteLine($"文件大小：{array.Length} 字节");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("using System;");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("namespace Shrine_BepInEx");
		stringBuilder.AppendLine("{");
		stringBuilder.AppendLine("    public static class ShrineAssetBundle");
		stringBuilder.AppendLine("    {");
		stringBuilder.AppendLine("        public static byte[] GetAssetBundleData()");
		stringBuilder.AppendLine("        {");
		stringBuilder.AppendLine("            return new byte[]");
		stringBuilder.AppendLine("            {");
		for (int i = 0; i < array.Length; i += 16)
		{
			stringBuilder.Append("                ");
			for (int j = 0; j < 16 && i + j < array.Length; j++)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral("0x");
				handler.AppendFormatted(string.Format("{0:X2}", array[i + j]));
				stringBuilder2.Append(ref handler);
				if (i + j < array.Length - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("            };");
		stringBuilder.AppendLine("        }");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("}");
		File.WriteAllText(text2, stringBuilder.ToString());
		Console.WriteLine("生成C#文件：" + text2);
		Console.WriteLine("转换完成！");
	}
}
