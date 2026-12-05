using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Coexist;

public static class CoexistMode
{
	public const string ForeignAssemblyName = "CustomizeLib.MelonLoader";

	private static readonly Lazy<bool> _foreignPresent = new Lazy<bool>(Detect, LazyThreadSafetyMode.ExecutionAndPublication);

	private static readonly string[] _guardedEntries = new string[2] { "Plant.Update", "Plant.FixedUpdate" };

	private static readonly Lazy<Dictionary<string, List<string>>> _foreignPatchers = new Lazy<Dictionary<string, List<string>>>(DetectForeignPatchers, LazyThreadSafetyMode.ExecutionAndPublication);

	public static bool ForeignLibPresent => _foreignPresent.Value;

	public static IReadOnlyDictionary<string, List<string>> ForeignPatchers => _foreignPatchers.Value;

	public static bool NeedsBoardDriver
	{
		get
		{
			if (!ForeignLibPresent)
			{
				return _foreignPatchers.Value.Count > 0;
			}
			return true;
		}
	}

	private static bool Detect()
	{
		bool flag = false;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			if (assemblies[i].GetName().Name == "CustomizeLib.MelonLoader")
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return true;
		}
		try
		{
			string pluginPath = global::MelonLoader.Utils.MelonEnvironment.ModsDirectory;
			if (!string.IsNullOrEmpty(pluginPath) && Directory.Exists(pluginPath))
			{
				return Directory.EnumerateFiles(pluginPath, "CustomizeLib.MelonLoader.dll", SearchOption.TopDirectoryOnly).Any();
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static Dictionary<string, List<string>> DetectForeignPatchers()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		string value;
		try
		{
			value = global::MelonLoader.Utils.MelonEnvironment.ModsDirectory ?? "";
		}
		catch
		{
			return dictionary;
		}
		if (string.IsNullOrEmpty(value))
		{
			return dictionary;
		}
		string text;
		try
		{
			text = typeof(CoexistMode).Assembly.GetName().Name ?? "";
		}
		catch
		{
			return dictionary;
		}
		Assembly[] assemblies;
		try
		{
			assemblies = AppDomain.CurrentDomain.GetAssemblies();
		}
		catch
		{
			return dictionary;
		}
		Assembly[] array = assemblies;
		foreach (Assembly assembly in array)
		{
			string text2;
			string text3;
			try
			{
				text2 = assembly.Location ?? "";
				text3 = assembly.GetName().Name ?? "";
			}
			catch
			{
				continue;
			}
			if (text2.Length == 0 || text3 == text || !text2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Type[] array2;
			try
			{
				array2 = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array2 = ex.Types?.Where((Type t) => t != null).Select((Type t) => t).ToArray() ?? Array.Empty<Type>();
			}
			catch
			{
				continue;
			}
			Type[] array3 = array2;
			foreach (Type type in array3)
			{
				if (!(type == null))
				{
					try
					{
						CollectPatchers(type, text3, dictionary);
					}
					catch
					{
					}
				}
			}
		}
		return dictionary;
	}

	private static void CollectPatchers(Type type, string asmName, Dictionary<string, List<string>> found)
	{
		object[] customAttributes;
		try
		{
			customAttributes = type.GetCustomAttributes(typeof(HarmonyPatch), inherit: true);
		}
		catch
		{
			return;
		}
		if (customAttributes.Length == 0)
		{
			return;
		}
		object[] array = customAttributes;
		foreach (object attr in array)
		{
			Note(DeclaringTypeOf(attr), MethodNameOf(attr), asmName, type, found);
		}
		MethodInfo[] methods;
		try
		{
			methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		catch
		{
			return;
		}
		MethodInfo[] array2 = methods;
		foreach (MethodInfo methodInfo in array2)
		{
			object[] customAttributes2;
			try
			{
				customAttributes2 = methodInfo.GetCustomAttributes(typeof(HarmonyPatch), inherit: true);
			}
			catch
			{
				continue;
			}
			array = customAttributes2;
			for (int j = 0; j < array.Length; j++)
			{
				string text = MethodNameOf(array[j]);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				foreach (Type item in DeclaringTypesOf(customAttributes))
				{
					Note(item, text, asmName, type, found);
				}
			}
		}
	}

	private static IEnumerable<Type> DeclaringTypesOf(object[] classAttrs)
	{
		for (int i = 0; i < classAttrs.Length; i++)
		{
			Type type = DeclaringTypeOf(classAttrs[i]);
			if (type != null)
			{
				yield return type;
			}
		}
	}

	private static Type? DeclaringTypeOf(object attr)
	{
		return FieldOf(attr, "declaringType") as Type;
	}

	private static string? MethodNameOf(object attr)
	{
		return FieldOf(attr, "methodName") as string;
	}

	private static object? FieldOf(object attr, string name)
	{
		try
		{
			object obj = attr.GetType().GetField("info")?.GetValue(attr);
			return obj?.GetType().GetField(name)?.GetValue(obj);
		}
		catch
		{
			return null;
		}
	}

	private static void Note(Type? declaringType, string? methodName, string asmName, Type patchType, Dictionary<string, List<string>> found)
	{
		if (declaringType == null || string.IsNullOrEmpty(methodName))
		{
			return;
		}
		bool flag;
		try
		{
			flag = typeof(Plant).IsAssignableFrom(declaringType);
		}
		catch
		{
			return;
		}
		if (!flag)
		{
			return;
		}
		string[] guardedEntries = _guardedEntries;
		foreach (string text in guardedEntries)
		{
			if (text.EndsWith("." + methodName, StringComparison.Ordinal))
			{
				if (!found.TryGetValue(text, out List<string> value))
				{
					value = (found[text] = new List<string>());
				}
				string item = asmName + " / " + patchType.FullName;
				if (!value.Contains(item))
				{
					value.Add(item);
				}
			}
		}
	}

	internal static bool AllowNativeHook(string owner, string? targetMethod = null)
	{
		bool isEnabled = true;
		if (ForeignLibPresent)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(60, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[共存模式] 已检测到 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("CustomizeLib.MelonLoader");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("，跳过 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(owner);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 的原生钩子，");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("改由 Board.Update 驱动器调度。存档序列化在共存模式下不可用。");
			}
			cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			return false;
		}
		Dictionary<string, List<string>> value = _foreignPatchers.Value;
		if (targetMethod != null && value.TryGetValue(targetMethod, out var value2))
		{
			string t = targetMethod.Substring(targetMethod.LastIndexOf('.') + 1);
			ManualLogSource cLogger2 = CustomCore.CLogger;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(267, 4, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冲突保护] 其它模组已用 Harmony 补丁占用 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(targetMethod);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(string.Join("；", value2));
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("。");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("本库对它用的是 Dobby 原生钩子 —— 两层都是「改写同一个 IL2CPP 入口」，");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("后者的 trampoline 会指回前者，前者跳回 original 又拿到被改写的地址，");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("于是每帧无限递归，表现为进关卡第一帧 Stack overflow 闪退。");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("因此跳过 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(owner);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 的原生钩子，改由 Board.Update 驱动器调度");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("（每帧回调仍会执行；代价是自家植物的存档序列化不可用）。");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("如需恢复存档，请让上面这些模组摘掉 [HarmonyPatch(typeof(Plant),\"");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(t);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("\")]。");
			}
			cLogger2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			return false;
		}
		return true;
	}
}
