using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace CherryFume.BepInEx;

public class CherryFumeSprayMover : MonoBehaviour
{
	private Vector3 _startWorld;

	private Vector3 _endWorld;

	private Vector3 _startScale;

	private Vector3 _endScale;

	private float _duration;

	private float _elapsed;

	public CherryFumeSprayMover(IntPtr ptr)
		: base(ptr)
	{
	}

	[HideFromIl2Cpp]
	public void Init(Vector3 startWorld, Vector3 endWorld, float duration, Vector3 startScale, Vector3 endScale)
	{
		_startWorld = startWorld;
		_endWorld = endWorld;
		_startScale = startScale;
		_endScale = endScale;
		_duration = Mathf.Max(0.15f, duration);
		_elapsed = 0f;
		transform.position = startWorld;
		transform.localScale = startScale;
	}

	private void Update()
	{
		_elapsed += Time.deltaTime;
		float t = Mathf.Clamp01(_elapsed / _duration);
		transform.position = Vector3.Lerp(_startWorld, _endWorld, t);
		transform.localScale = Vector3.Lerp(_startScale, _endScale, t);
	}
}
