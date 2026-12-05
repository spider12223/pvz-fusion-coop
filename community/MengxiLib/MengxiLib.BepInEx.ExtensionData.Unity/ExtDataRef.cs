using Il2Cpp;
using MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace MengxiLib.MelonLoader.ExtensionData.Unity;

public class ExtDataRef<T>
{
	public string name = "";

	public Object? parent;

	public T? val
	{
		get
		{
			object data = parent.GetOrAddComponent<DataComponent>().GetData(name);
			if (data != null)
			{
				return (T)data;
			}
			return default;
		}
		set
		{
			parent.GetOrAddComponent<DataComponent>().SetData(name, value);
		}
	}

	public ExtDataRef(Object parent, string name)
	{
		this.parent = parent;
		this.name = name;
	}

	public static implicit operator T(ExtDataRef<T> extDataRef)
	{
		return extDataRef.val;
	}
}
