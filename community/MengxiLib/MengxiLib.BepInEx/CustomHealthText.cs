using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public class CustomHealthText : MonoBehaviour
{
	public Dictionary<TextMeshProUGUI, Func<string>> registedTexts = new Dictionary<TextMeshProUGUI, Func<string>>();

	public void Update()
	{
		foreach (var (val2, func2) in registedTexts)
		{
			((TMP_Text)val2).text = func2();
		}
	}
}
