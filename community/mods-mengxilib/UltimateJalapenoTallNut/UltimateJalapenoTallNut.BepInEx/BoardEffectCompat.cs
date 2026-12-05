using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppSystem;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

internal static class BoardEffectCompat
{
	private static MethodInfo _createFreezeMethod;

	private static MethodInfo _createFreezeSimpleMethod;

	private static MethodInfo _createFireLineSimpleMethod;

	private static MethodInfo _createFireLineFullMethod;

	public static void TryCreateFreeze(Board board, Vector2 pos, float timer)
	{
		if ((UnityEngine.Object)(object)board == null || board.boardAction == null)
		{
			return;
		}
		try
		{
			if (_createFreezeMethod == null)
			{
				_createFreezeMethod = typeof(BoardAction).GetMethod("CreateFreeze", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new System.Type[2]
				{
					typeof(Vector2),
					typeof(float)
				}, null);
			}
			if (_createFreezeSimpleMethod == null)
			{
				_createFreezeSimpleMethod = typeof(BoardAction).GetMethod("CreateFreeze", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new System.Type[1] { typeof(Vector2) }, null);
			}
			if (_createFreezeMethod != null)
			{
				_createFreezeMethod.Invoke(board.boardAction, new object[2] { pos, timer });
				return;
			}
			MethodInfo createFreezeSimpleMethod = _createFreezeSimpleMethod;
			if (createFreezeSimpleMethod != null)
			{
				createFreezeSimpleMethod.Invoke(board.boardAction, new object[1] { pos });
			}
		}
		catch
		{
		}
	}

	public static void TryCreateFireLine(Board board, int row, int damage)
	{
		if ((UnityEngine.Object)(object)board == null || board.boardAction == null)
		{
			return;
		}
		try
		{
			if (_createFireLineSimpleMethod == null)
			{
				_createFireLineSimpleMethod = typeof(BoardAction).GetMethod("CreateFireLine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new System.Type[2]
				{
					typeof(int),
					typeof(int)
				}, null);
			}
			MethodInfo createFireLineSimpleMethod = _createFireLineSimpleMethod;
			if (createFireLineSimpleMethod != null)
			{
				createFireLineSimpleMethod.Invoke(board.boardAction, new object[2] { row, damage });
			}
		}
		catch
		{
		}
	}

	public static void TryCreateFireLine(Board board, int row, int damage, bool fromZombie, bool fix, bool shake, Il2CppSystem.Action<Zombie> action, PlantType fromType)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)board == null || board.boardAction == null)
		{
			return;
		}
		try
		{
			if (_createFireLineFullMethod == null)
			{
				_createFireLineFullMethod = typeof(BoardAction).GetMethod("CreateFireLine", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new System.Type[7]
				{
					typeof(int),
					typeof(int),
					typeof(bool),
					typeof(bool),
					typeof(bool),
					typeof(Il2CppSystem.Action<Zombie>),
					typeof(PlantType)
				}, null);
			}
			MethodInfo createFireLineFullMethod = _createFireLineFullMethod;
			if (createFireLineFullMethod != null)
			{
				createFireLineFullMethod.Invoke(board.boardAction, new object[7] { row, damage, fromZombie, fix, shake, action, fromType });
			}
		}
		catch
		{
		}
	}
}
