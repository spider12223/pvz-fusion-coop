using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using UnityEngine;

namespace MengxiLib.MelonLoader.ExtensionData.Basic;

public class ExtensionDataComponent : MonoBehaviour
{
	private DataComponent Store => gameObject.GetOrAddComponent<DataComponent>();

	public Dictionary<string, object> data => Store.datas;

	public object GetData(string name)
	{
		return Store.GetData(name);
	}

	public void SetData(string name, object data)
	{
		Store.SetData(name, data);
	}
}
