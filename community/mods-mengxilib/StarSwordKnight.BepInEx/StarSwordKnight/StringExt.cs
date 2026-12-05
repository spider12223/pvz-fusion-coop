using Il2Cpp;
using MelonLoader;
using System.Text;

namespace StarSwordKnight;

public static class StringExt
{
	public static string Repeat(this string s, int n)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < n; i++)
		{
			stringBuilder.Append(s);
		}
		return stringBuilder.ToString();
	}
}
