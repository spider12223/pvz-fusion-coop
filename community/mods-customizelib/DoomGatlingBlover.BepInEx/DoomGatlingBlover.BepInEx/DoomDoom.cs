using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

public class DoomDoom : MonoBehaviour
{
	public void Update()
	{
		if ((Object)(object)((Component)this).transform.parent == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void Die()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
