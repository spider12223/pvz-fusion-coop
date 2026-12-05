using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace MengxiLib.MelonLoader;

public class StringFormatter
{
	public static readonly HashSet<char> NumberCharset = new HashSet<char> { '①', '②', '③', '④', '⑤', '⑥', '⑦', '⑧', '⑨', '⑩' };

	public static string Format(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		string[] array = input.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			bool flag = i == array.Length - 1;
			if (i == 0)
			{
				stringBuilder.Append(text);
			}
			else if (flag)
			{
				stringBuilder.Append(ProcessLastLine(text));
			}
			else
			{
				stringBuilder.Append(ProcessNormalLine(text));
			}
			if (i != array.Length - 1)
			{
				stringBuilder.Append(Environment.NewLine);
			}
		}
		return stringBuilder.ToString();
	}

	private static string ProcessNormalLine(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return line;
		}
		int num = FindFirstSerialNumber(line);
		if (num != -1)
		{
			return $"<color=#3D1400>{line.Substring(0, num + 1)}</color><color=red>{line.Substring(num + 1)}</color>";
		}
		int num2 = FindFirstColon(line);
		if (num2 != -1)
		{
			return $"<color=#3D1400>{line.Substring(0, num2 + 1)}</color><color=red>{line.Substring(num2 + 1)}</color>";
		}
		return line;
	}

	private static string ProcessLastLine(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return line;
		}
		return "<color=#3D1400>" + line + "</color>";
	}

	private static int FindFirstSerialNumber(string line)
	{
		for (int i = 0; i < line.Length; i++)
		{
			if (NumberCharset.Contains(line[i]))
			{
				return i;
			}
		}
		return -1;
	}

	private static int FindFirstColon(string line)
	{
		for (int i = 0; i < line.Length; i++)
		{
			switch (line[i])
			{
			case '：':
				return i;
			case ':':
				if (Regex.IsMatch(line.Substring(0, i), "词条\\d+$"))
				{
					return i;
				}
				break;
			}
		}
		return -1;
	}

	private static bool IsSpecialEnglishColon(string line, int colonIndex)
	{
		if (colonIndex <= 0)
		{
			return false;
		}
		return Regex.IsMatch(line.Substring(0, colonIndex), "词条\\d+$");
	}
}
