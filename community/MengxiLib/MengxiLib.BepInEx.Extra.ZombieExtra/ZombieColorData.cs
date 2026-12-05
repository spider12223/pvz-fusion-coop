using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using MengxiLib.MelonLoader.LibTools;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.ZombieExtra;

public struct ZombieColorData
{
	private bool init;

	public Dictionary<Zombie.ZombieColor, Color> ColorMaps { get; set; }

	public List<Color> CustomColors { get; set; }

	public Zombie zombie { get; set; }

	public ZombieColorData()
	{
		init = false;
		ColorMaps = new Dictionary<Zombie.ZombieColor, Color>();
		CustomColors = new List<Color>();
		zombie = null;
		init = true;
	}

	public void Construct()
	{
		if (!init)
		{
			if (ColorMaps == null)
			{
				Dictionary<Zombie.ZombieColor, Color> dictionary = (ColorMaps = new Dictionary<Zombie.ZombieColor, Color>());
			}
			if (CustomColors == null)
			{
				List<Color> list = (CustomColors = new List<Color>());
			}
			init = true;
		}
	}

	public ZombieColorData SetZombie(Zombie zombie)
	{
		this.zombie = zombie;
		return this;
	}

	public ZombieColorData AddColor(Color color, Zombie.ZombieColor id = (Zombie.ZombieColor)(-1))
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Construct();
		if ((int)id != -1)
		{
			if (ColorMaps.ContainsKey(id))
			{
				return this;
			}
			ColorMaps.Add(id, color);
		}
		CustomColors.Add(color);
		ApplyChange();
		return this;
	}

	public ZombieColorData RemoveColor(Color color)
	{
		Construct();
		CustomColors.Remove(color);
		ApplyChange();
		return this;
	}

	public ZombieColorData RemoveColor(Zombie.ZombieColor color)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Construct();
		CustomColors.Remove(ColorMaps[color]);
		ColorMaps.Remove(color);
		ApplyChange();
		return this;
	}

	public ZombieColorData ApplyChange()
	{
		Construct();
		((Component)(object)zombie).SetData(Strings.ZombieColorData, this);
		zombie.UpdateColor((Zombie.ZombieColor)0);
		return this;
	}

	public List<Color> GetCurrentColors()
	{
		return CustomColors ?? new List<Color>();
	}
}
