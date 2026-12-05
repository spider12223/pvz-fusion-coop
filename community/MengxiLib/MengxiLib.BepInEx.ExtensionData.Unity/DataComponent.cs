using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace MengxiLib.MelonLoader.ExtensionData.Unity;

public class DataComponent : MonoBehaviour
{
	public Dictionary<string, object> datas = new Dictionary<string, object>();

	[HideFromIl2Cpp]
	public object? GetData(string name)
	{
		if (!datas.TryGetValue(name, out object value))
		{
			return null;
		}
		return value;
	}

	[HideFromIl2Cpp]
	public void SetData(string name, object value)
	{
		datas[name] = value;
	}
}
