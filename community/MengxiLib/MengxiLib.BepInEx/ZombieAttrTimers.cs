using Il2Cpp;
using MelonLoader;
namespace MengxiLib.MelonLoader;

public class ZombieAttrTimers
{
	public Zombie zombie;

	public float butterTimer
	{
		get
		{
			ButterEffect val = default;
			if (!((Entity)zombie).TryGetEffect<ButterEffect>((EffectType)6, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			ButterEffect val = default;
			if (((Entity)zombie).TryGetEffect<ButterEffect>((EffectType)6, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isButter => butterTimer > 0f;

	public float coldTimer
	{
		get
		{
			ColdEffect val = default;
			if (!((Entity)zombie).TryGetEffect<ColdEffect>((EffectType)0, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			ColdEffect val = default;
			if (((Entity)zombie).TryGetEffect<ColdEffect>((EffectType)0, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isCold => coldTimer > 0f;

	public float freezeTimer
	{
		get
		{
			FreezeEffect val = default;
			if (!((Entity)zombie).TryGetEffect<FreezeEffect>((EffectType)2, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			FreezeEffect val = default;
			if (((Entity)zombie).TryGetEffect<FreezeEffect>((EffectType)2, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isFreeze => freezeTimer > 0f;

	public float immuneTimer
	{
		get
		{
			ImmuneEffect val = default;
			if (!((Entity)zombie).TryGetEffect<ImmuneEffect>((EffectType)8, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			ImmuneEffect val = default;
			if (((Entity)zombie).TryGetEffect<ImmuneEffect>((EffectType)8, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isImmune => immuneTimer > 0f;

	public float kelpTimer
	{
		get
		{
			KelpEffect val = default;
			if (!((Entity)zombie).TryGetEffect<KelpEffect>((EffectType)7, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			KelpEffect val = default;
			if (((Entity)zombie).TryGetEffect<KelpEffect>((EffectType)7, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isKelp => kelpTimer > 0f;

	public float poisonTimer
	{
		get
		{
			PoisonEffect val = default;
			if (!((Entity)zombie).TryGetEffect<PoisonEffect>((EffectType)4, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			PoisonEffect val = default;
			if (((Entity)zombie).TryGetEffect<PoisonEffect>((EffectType)4, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isPoison => poisonTimer > 0f;

	public float portaledTimer
	{
		get
		{
			PortalEffect val = default;
			if (!((Entity)zombie).TryGetEffect<PortalEffect>((EffectType)5, out val))
			{
				return -1f;
			}
			return val.duration;
		}
		set
		{
			PortalEffect val = default;
			if (((Entity)zombie).TryGetEffect<PortalEffect>((EffectType)5, out val))
			{
				val.duration = value;
			}
		}
	}

	public bool isPortaled => portaledTimer > 0f;

	public bool isJalaed
	{
		get
		{
			JalaEffect val = default;
			return ((Entity)zombie).TryGetEffect<JalaEffect>((EffectType)1, out val);
		}
	}

	public bool isEmbered
	{
		get
		{
			EmberEffect val = default;
			return ((Entity)zombie).TryGetEffect<EmberEffect>((EffectType)3, out val);
		}
	}
}
