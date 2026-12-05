using Il2Cpp;
using MelonLoader;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;

namespace UltimateIronGargantuarMod;

public static class Il2CppExtensions
{
	private static readonly MethodInfo TryCastMethod = typeof(Il2CppObjectBase).GetMethod("TryCast", BindingFlags.Instance | BindingFlags.Public);

	public static T ReflectionTryCast<T>(this object obj) where T : class
	{
		try
		{
			Il2CppObjectBase obj2 = (Il2CppObjectBase)obj;
			return (T)TryCastMethod.MakeGenericMethod(typeof(T)).Invoke(obj2, null);
		}
		catch
		{
			return null;
		}
	}
}
