using Il2Cpp;
using MelonLoader;
using System;

namespace UltimateChomperSpike.BepInEx;

public static class SwallowUtil
{
	public static bool TrySwallow(Plant plant, UltimateChomperSpikeComponent comp, Zombie target)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (target == null)
			{
				return false;
			}
			ZombieType theZombieType = target.theZombieType;
			bool flag = comp != null && comp.CanSwallowLeader;
			if (TypeMgr.IsBossZombie(theZombieType))
			{
				return false;
			}
			if (TypeMgr.IsLeaderZombie(theZombieType) && !flag)
			{
				return false;
			}
			if (TypeMgr.IsGargantuar(theZombieType))
			{
				return false;
			}
			if (TypeMgr.IsDriverZombie(theZombieType))
			{
				return false;
			}
			if (target.isMindControlled)
			{
				return false;
			}
			if (comp != null)
			{
				comp.LastSwallowedHealth = (int)(target.theHealth + target.theFirstArmorHealth);
			}
			target.Die(2);
			try
			{
				GameAPP.PlaySound(49, 0.5f, 1f);
			}
			catch
			{
			}
			Core.Log?.LogInfo("[战神刺] 吞噬成功：目标类型=" + ((object)theZombieType/*cast due to constrained. prefix*/).ToString() + " 生命值=" + ((comp != null) ? comp.LastSwallowedHealth : 0));
			return true;
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[战神刺] 吞噬失败: " + ex.Message);
			return false;
		}
	}
}
