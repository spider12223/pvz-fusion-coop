using Il2Cpp;
using MelonLoader;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class LaserBulletKillerTrigger : MonoBehaviour
{
	public LaserBulletKiller owner;

	private void OnTriggerEnter2D(Collider2D other)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (owner == null || !owner.IsActive || other == null)
		{
			return;
		}
		if (other.TryGetComponent<Bullet>(out var component))
		{
			if ((Object)(object)component == null)
			{
				return;
			}
			component.Die();
		}
		if (other.TryGetComponent<Plant>(out var component2) && TypeMgr.IsPickaxeStar(component2.thePlantType))
		{
			component2.Die((Plant.DieReason)0);
		}
		if (other.TryGetComponent<Zombie>(out var component3) && (Object)(object)component3 != null && !component3.beforeDying && component3.isMindControlled)
		{
			component3.Die(0);
			Plugin.Log?.LogInfo("对被魅惑的僵尸造成激光伤害 2");
		}
		if (!other.TryGetComponent<LineRenderer>(out var component4) || !(component4 != null))
		{
			return;
		}
		Object.Destroy(component4);
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(44, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("LaserBulletKillerTrigger: 销毁 LineRenderer 对象");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}
}
