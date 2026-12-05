using Il2Cpp;
using MelonLoader;
using System;

namespace UltimateChomperSpike.BepInEx;

public static class HealUtil
{
	public static int HealthCap(Plant p)
	{
		return p.thePlantMaxHealth * 4;
	}

	public static void Heal(Plant p, int amount)
	{
		try
		{
			if (p == null || amount <= 0 || p.isCrashed || p.dying)
			{
				return;
			}
			int num = HealthCap(p);
			int thePlantHealth = p.thePlantHealth;
			int num2 = thePlantHealth + amount;
			if (num2 > num)
			{
				num2 = num;
			}
			if (num2 != thePlantHealth)
			{
				p.thePlantHealth = num2;
				try
				{
					p.FlashOnce();
				}
				catch
				{
				}
				UltimateChomperSpikeComponent.SyncHealthDisplay(p);
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] 回血失败: " + ex.Message);
		}
	}
}
