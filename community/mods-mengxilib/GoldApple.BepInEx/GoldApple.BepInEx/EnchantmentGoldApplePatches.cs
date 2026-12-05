using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldApple.BepInEx;

public static class EnchantmentGoldApplePatches
{
	private static Dictionary<IntPtr, (int, float)> _attackDamageBuffs = new Dictionary<IntPtr, (int, float)>();

	public static void ApplySkillBuff(Plant enchantmentGoldApple)
	{
		if ((UnityEngine.Object)(object)enchantmentGoldApple == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			int thePlantColumn = enchantmentGoldApple.thePlantColumn;
			int thePlantRow = enchantmentGoldApple.thePlantRow;
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			float item = Time.time + 30f;
			Plant[] array = allPlantsSafe;
			foreach (Plant val in array)
			{
				if ((UnityEngine.Object)(object)val == null || val.isCrashed || val.thePlantHealth <= 0)
				{
					continue;
				}
				int num = Math.Abs(val.thePlantColumn - thePlantColumn);
				int num2 = Math.Abs(val.thePlantRow - thePlantRow);
				if (num <= 1 && num2 <= 1)
				{
					IntPtr pointer = ((Il2CppObjectBase)(object)val).Pointer;
					int num3 = val.attackDamage;
					if (!_attackDamageBuffs.ContainsKey(pointer))
					{
						_attackDamageBuffs[pointer] = (num3, item);
					}
					else
					{
						num3 = _attackDamageBuffs[pointer].Item1;
						_attackDamageBuffs[pointer] = (num3, item);
					}
					val.attackDamage = (int)((float)num3 * 1.4f);
					val.UpdateText();
					PlantTakeDamagePatch.AddEnchantmentShieldEffect(val);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("EnchantmentGoldApplePatches.ApplySkillBuff: 错误: " + ex.Message);
		}
	}

	public static void UpdateAttackDamageBuffs()
	{
		try
		{
			float time = Time.time;
			List<IntPtr> list = new List<IntPtr>();
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			foreach (KeyValuePair<IntPtr, (int, float)> attackDamageBuff in _attackDamageBuffs)
			{
				if (time >= attackDamageBuff.Value.Item2)
				{
					Plant[] array = allPlantsSafe;
					foreach (Plant val in array)
					{
						if ((UnityEngine.Object)(object)val != null && ((Il2CppObjectBase)(object)val).Pointer == attackDamageBuff.Key)
						{
							val.attackDamage = attackDamageBuff.Value.Item1;
							val.UpdateText();
							break;
						}
					}
					list.Add(attackDamageBuff.Key);
					continue;
				}
				Plant[] array2 = allPlantsSafe;
				foreach (Plant val2 in array2)
				{
					if ((UnityEngine.Object)(object)val2 != null && ((Il2CppObjectBase)(object)val2).Pointer == attackDamageBuff.Key)
					{
						int num = (int)((float)attackDamageBuff.Value.Item1 * 1.4f);
						if (val2.attackDamage != num)
						{
							val2.attackDamage = num;
						}
						break;
					}
				}
			}
			foreach (IntPtr item in list)
			{
				_attackDamageBuffs.Remove(item);
			}
		}
		catch
		{
		}
	}

	public static int GetOriginalAttackDamage(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return 0;
		}
		IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
		if (_attackDamageBuffs.TryGetValue(pointer, out var value))
		{
			return value.Item1;
		}
		return plant.attackDamage;
	}
}
