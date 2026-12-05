using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public class EmptyDie : MonoBehaviour
{
	public void Die()
	{
		Object.Destroy(gameObject);
	}
}
