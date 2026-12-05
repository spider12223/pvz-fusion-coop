using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MengxiLib.MelonLoader;

public static class SystemTools
{
	public struct FlagConfig
	{
		public bool Public { get; set; } = true;

		public bool NonPublic { get; set; } = true;

		public bool AllAccess
		{
			readonly get
			{
				if (Public)
				{
					return NonPublic;
				}
				return false;
			}
			set
			{
				bool flag = (NonPublic = value);
				Public = flag;
			}
		}

		public bool Instance { get; set; } = true;

		public bool Static { get; set; } = false;

		public bool DeclaredOnly { get; set; } = true;

		public FlagConfig()
		{
		}
	}

	public static Type[] GetAllTypes()
	{
		return GetAllTypes(AppDomain.CurrentDomain.GetAssemblies());
	}

	public static Type[] GetAllTypes(Assembly[] asms)
	{
		List<Type> list = new List<Type>();
		foreach (Assembly asm in asms)
		{
			list.AddRange(GetAllTypes(asm));
		}
		return list.ToArray();
	}

	public static Type[] GetAllTypes(Assembly asm)
	{
		try
		{
			return asm.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			if (ex.Types != null)
			{
				return (from t in ex.Types
					where t != null
					select (t)).ToArray();
			}
			return Array.Empty<Type>();
		}
	}

	public static bool IsSubTypeOf(Type type, Type baseType, bool containBase = true)
	{
		if (type == null || baseType == null)
		{
			return false;
		}
		if (baseType.IsGenericTypeDefinition)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == baseType)
			{
				return true;
			}
			if (baseType.IsInterface)
			{
				return type.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == baseType);
			}
			Type baseType2 = type.BaseType;
			while (baseType2 != null && baseType2 != typeof(object))
			{
				if (baseType2.IsGenericType && baseType2.GetGenericTypeDefinition() == baseType)
				{
					return true;
				}
				baseType2 = baseType2.BaseType;
			}
			return false;
		}
		if (containBase)
		{
			return baseType.IsAssignableFrom(type);
		}
		if (baseType.IsAssignableFrom(type))
		{
			return type != baseType;
		}
		return false;
	}

	public static Type[] GetAllDerivedTypes(Assembly[] asms, Type baseType, bool containBase = true)
	{
		return (from t in GetAllTypes(asms)
			where IsSubTypeOf(t, baseType, containBase)
			select t).ToArray();
	}

	public static Type[] GetAllDerivedTypes(Assembly asm, Type baseType, bool containBase = true)
	{
		return GetAllDerivedTypes(new Assembly[1] { asm }, baseType, containBase);
	}

	public static Type[] GetAllDerivedTypes(Type type, bool containBase = true)
	{
		return GetAllDerivedTypes(type.Assembly, type, containBase);
	}

	public static Type[] GetAllDerivedTypes<TBase>(Assembly[] asms, bool containBase = true)
	{
		return GetAllDerivedTypes(asms, typeof(TBase), containBase);
	}

	public static Type[] GetAllDerivedTypes<TBase>(Assembly asm, bool containBase = true)
	{
		return GetAllDerivedTypes(new Assembly[1] { asm }, typeof(TBase), containBase);
	}

	public static Type[] GetAllDerivedTypes<TBase>(bool containBase = true)
	{
		return GetAllDerivedTypes(typeof(TBase).Assembly, typeof(TBase), containBase);
	}

	public static IEnumerable<MethodInfo> GetAllMethods(Type[] types, string name, BindingFlags flags)
	{
		return from t in types
			where TryGetMethod(t, name, flags) != null
			select TryGetMethod(t, name, flags) into info
			select (info);
	}

	public static MethodInfo? TryGetMethod(Type type, string name, BindingFlags flags)
	{
		return type.GetMethod(name, flags);
	}

	public static BindingFlags AddPublic(this BindingFlags flag)
	{
		return flag | BindingFlags.Public;
	}

	public static BindingFlags AddNonPublic(this BindingFlags flags)
	{
		return flags | BindingFlags.NonPublic;
	}

	public static BindingFlags AddAllAccess(this BindingFlags flags)
	{
		return flags | BindingFlags.Public | BindingFlags.NonPublic;
	}

	public static BindingFlags AddInstance(this BindingFlags flags)
	{
		return flags | BindingFlags.Instance;
	}

	public static BindingFlags AddStatic(this BindingFlags flags)
	{
		return flags | BindingFlags.Static;
	}

	public static BindingFlags AddDeclaredOnly(this BindingFlags flags)
	{
		return flags | BindingFlags.DeclaredOnly;
	}

	public static BindingFlags AddFlag(this BindingFlags flag, FlagConfig config)
	{
		BindingFlags bindingFlags = flag;
		if (config.Public)
		{
			bindingFlags |= BindingFlags.Public;
		}
		if (config.NonPublic)
		{
			bindingFlags |= BindingFlags.NonPublic;
		}
		if (config.AllAccess)
		{
			bindingFlags |= BindingFlags.Public | BindingFlags.NonPublic;
		}
		if (config.Instance)
		{
			bindingFlags |= BindingFlags.Instance;
		}
		if (config.Static)
		{
			bindingFlags |= BindingFlags.Static;
		}
		if (config.DeclaredOnly)
		{
			bindingFlags |= BindingFlags.DeclaredOnly;
		}
		return bindingFlags;
	}
}
