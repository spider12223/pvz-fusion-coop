using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

internal static class ExternalNameTable
{
	internal static readonly Dictionary<int, string> Plants = new Dictionary<int, string>
	{
		{ 1931, "黄金模仿者" },
		{ 1960, "僵尸模仿者" },
		{ 1961, "僵尸模仿者(红眼)" },
		{ 1771, "纠缠之缘" }
	};

	internal static readonly Dictionary<int, string> Zombies = new Dictionary<int, string>();
}
