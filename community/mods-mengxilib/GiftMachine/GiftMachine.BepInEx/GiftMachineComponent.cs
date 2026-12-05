using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GiftMachine.BepInEx;

public class GiftMachineComponent : MonoBehaviour
{
	private static readonly int GiftTriggerId = Animator.StringToHash("gift");

	private SunFlower _plant;

	private Animator _anim;

	private float _cycleTimer;

	private bool _waitingLottery;

	private float _lotteryDelayLeft;

	public GiftMachineComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnEnable()
	{
		try
		{
			ApplyInstanceVisualScale();
		}
		catch
		{
		}
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<SunFlower>();
			ApplyInstanceVisualScale();
			Core.ApplyInstanceRootTilt(transform, GetComponent<Rigidbody2D>());
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] Awake: " + ex.Message);
		}
	}

	internal void ApplyInstanceVisualScale()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		Vector3 vector = (((int)GameAPP.theGameStatus == 4) ? Core.BundlePreviewRootLocalScale : Core.BundlePrefabRootLocalScale);
		if (vector.sqrMagnitude < 1E-10f)
		{
			vector = Vector3.one;
		}
		float num = 0.5f;
		if (num > 0f && Mathf.Abs(num - 1f) > 0.001f)
		{
			transform.localScale = vector * num;
		}
		else
		{
			transform.localScale = vector;
		}
	}

	private void Start()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null))
			{
				ApplyInstanceVisualScale();
				EnsureAxis();
				ResolveAnimator();
				Core.ApplyInstanceRootTilt(transform, ((Component)(object)_plant).GetComponent<Rigidbody2D>());
				GameStatus theGameStatus = GameAPP.theGameStatus;
				if ((int)theGameStatus == 0 && (UnityEngine.Object)(object)Board.Instance != null)
				{
					GiftMachineGridSnap.TrySnapPositionOnly((Plant)(object)_plant);
				}
				else if ((int)theGameStatus == 4)
				{
					GiftMachineGridSnap.TrySnapAlmanacPreviewOnly((Plant)(object)_plant);
				}
				_cycleTimer = 0f;
				_waitingLottery = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] Start: " + ex.Message);
		}
	}

	private void Update()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = GetComponent<SunFlower>();
			}
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			if (_anim == null || !_anim.enabled)
			{
				ResolveAnimator();
			}
			float deltaTime = Time.deltaTime;
			if (_waitingLottery)
			{
				_lotteryDelayLeft -= deltaTime;
				if (_lotteryDelayLeft <= 0f)
				{
					RunLottery();
					_waitingLottery = false;
					_cycleTimer = 0f;
				}
				return;
			}
			_cycleTimer += deltaTime;
			if (!(_cycleTimer < 25f))
			{
				TryPlayGiftTrigger();
				TryPeriodicFullHeal((Plant)(object)_plant);
				_waitingLottery = true;
				_lotteryDelayLeft = 7f;
				_cycleTimer = 0f;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] Update: " + ex.Message);
		}
	}

	private void LateUpdate()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				ApplyInstanceVisualScale();
				GameStatus theGameStatus = GameAPP.theGameStatus;
				if ((int)theGameStatus == 0 && (UnityEngine.Object)(object)Board.Instance != null)
				{
					GiftMachineGridSnap.TrySnapPositionOnly((Plant)(object)_plant);
				}
				else if ((int)theGameStatus == 4)
				{
					GiftMachineGridSnap.TrySnapAlmanacPreviewOnly((Plant)(object)_plant);
				}
				Core.ApplyInstanceRootTilt(transform, ((Component)(object)_plant).GetComponent<Rigidbody2D>());
			}
		}
		catch
		{
		}
	}

	private void EnsureAxis()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !(((Entity)_plant).axis != null))
		{
			Transform axis = ((Component)(object)_plant).transform.Find("axis") ?? ((Component)(object)_plant).transform.Find("Axis") ?? ((Component)(object)_plant).transform.Find("body") ?? ((Component)(object)_plant).transform;
			((Entity)_plant).axis = axis;
		}
	}

	private void ResolveAnimator()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<Animator> componentsInChildren = ((Component)(object)_plant).GetComponentsInChildren<Animator>(true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				_anim = null;
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Animator animator = componentsInChildren[i];
				if (animator != null && animator.enabled && animator.runtimeAnimatorController != null)
				{
					_anim = animator;
					return;
				}
			}
			_anim = componentsInChildren[0];
		}
		catch
		{
			_anim = null;
		}
	}

	private static void TryPeriodicFullHeal(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.isCrashed || ((Il2CppObjectBase)(object)plant).Pointer == IntPtr.Zero)
		{
			return;
		}
		try
		{
			int num = plant.thePlantMaxHealth - plant.thePlantHealth;
			if (num > 0)
			{
				plant.Recover((float)num, (DamageType)0, true, false);
			}
			plant.UpdateText();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] FullHeal: " + ex.Message);
		}
	}

	private void TryPlayGiftTrigger()
	{
		if (_anim == null || !_anim.enabled || _anim.runtimeAnimatorController == null)
		{
			return;
		}
		try
		{
			_anim.ResetTrigger(GiftTriggerId);
			_anim.SetTrigger(GiftTriggerId);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] Animator gift: " + ex.Message);
		}
	}

	private void RunLottery()
	{
		if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed)
		{
			return;
		}
		TryPeriodicFullHeal((Plant)(object)_plant);
		Vector3 vector = ((((Entity)_plant).axis != null) ? ((Entity)_plant).axis.position : ((Component)(object)_plant).transform.position);
		Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-0.35f, 0.35f), UnityEngine.Random.Range(-0.22f, 0.22f));
		Vector2 vector3 = (Vector2)vector + vector2;
		int num = UnityEngine.Random.Range(1, 101);
		try
		{
			if (num <= 50)
			{
				Lawnf.SetDroppedCard(vector3, (PlantType)256, 0);
			}
			else if (num <= 70)
			{
				Lawnf.SetDroppedCard(vector3, (PlantType)220, 0);
			}
			else if (num <= 90)
			{
				if ((UnityEngine.Object)(object)CreateItem.Instance != null)
				{
					int thePlantColumn = ((Plant)_plant).thePlantColumn;
					int thePlantRow = ((Plant)_plant).thePlantRow;
					for (int i = 0; i < 8; i++)
					{
						Vector3 vector4 = OffsetDrop(vector, i);
						CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 1, 0, vector4, true);
					}
					for (int j = 0; j < 8; j++)
					{
						Vector3 vector5 = OffsetDrop(vector, j + 8);
						CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 36, 0, vector5, true);
					}
				}
			}
			else
			{
				Lawnf.SetDroppedCard(vector3, (PlantType)245, 0);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] RunLottery: " + ex.Message);
		}
	}

	private static Vector3 OffsetDrop(Vector3 basePos, int index)
	{
		float f = (float)index * 0.37f + UnityEngine.Random.Range(-0.15f, 0.15f);
		float x = Mathf.Cos(f) * (0.22f + UnityEngine.Random.Range(0f, 0.18f)) + UnityEngine.Random.Range(-0.12f, 0.12f);
		float y = Mathf.Sin(f) * (0.12f + UnityEngine.Random.Range(0f, 0.1f)) + UnityEngine.Random.Range(-0.12f, 0.12f);
		return basePos + new Vector3(x, y, 0f);
	}
}
