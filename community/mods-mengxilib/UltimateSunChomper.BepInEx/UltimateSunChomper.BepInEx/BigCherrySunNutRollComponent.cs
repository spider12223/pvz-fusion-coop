using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace UltimateSunChomper.BepInEx;

public class BigCherrySunNutRollComponent : MonoBehaviour
{
	public int CreatorAttackDamage = 16000;

	public int InitialRow;

	public int LastColumn = int.MinValue;

	private float _rollSpeed = 8f;

	private const int ExtraColumnsAfterLawn = 4;

	private bool _rolling;

	private float _lastDamageTime;

	private float _lastGridTime;

	private Board _board;

	private Mouse _mouse;

	private Collider2D[] _hitBuffer;

	public BigCherrySunNutRollComponent()
		: base(ClassInjector.DerivedConstructorPointer<BigCherrySunNutRollComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BigCherrySunNutRollComponent(System.IntPtr ptr)
		: base(ptr)
	{
	}

	public void StartRolling()
	{
		_rolling = true;
		_board = Board.Instance;
		_mouse = UnityEngine.Object.FindObjectOfType<Mouse>();
		_hitBuffer = new Collider2D[16];
		PlayRound();
	}

	private void PlayRound()
	{
		try
		{
			Animator component = GetComponent<Animator>();
			if (component != null)
			{
				component.SetFloat("Speed", 1f);
				component.Play("Round");
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		if (!_rolling || (UnityEngine.Object)(object)_board == null)
		{
			return;
		}
		try
		{
			Vector3 position = transform.position + new Vector3(_rollSpeed, 0f, 0f) * Time.deltaTime;
			if ((UnityEngine.Object)(object)_mouse != null)
			{
				position.y = _mouse.GetLandY(position.x, InitialRow);
			}
			transform.position = position;
			int num = (((UnityEngine.Object)(object)_mouse != null) ? _mouse.GetColumnFromX(position.x) : 0);
			if (num < -2 || num > _board.columnNum + 4)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			if (num != LastColumn)
			{
				LastColumn = num;
				OnEnterNewColumn(num);
			}
			if (Time.time - _lastDamageTime >= 0.02f)
			{
				_lastDamageTime = Time.time;
				DamageRowZombies();
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 坚果滚动失败: " + ex.Message);
		}
	}

	private void DamageRowZombies()
	{
		try
		{
			Vector3 position = transform.position;
			int num = Physics2D.OverlapCircleNonAlloc(new Vector2(position.x, position.y), 0.6f, _hitBuffer, -1);
			for (int i = 0; i < num; i++)
			{
				Collider2D collider2D = _hitBuffer[i];
				if (!(collider2D == null))
				{
					Zombie componentInParent = collider2D.GetComponentInParent<Zombie>();
					if (!((UnityEngine.Object)(object)componentInParent == null) && componentInParent.theZombieRow == InitialRow)
					{
						componentInParent.BodyTakeDamage(CreatorAttackDamage);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void OnEnterNewColumn(int col)
	{
		try
		{
			if (!(Time.time - _lastGridTime < 0.05f))
			{
				_lastGridTime = Time.time;
				if (!((UnityEngine.Object)(object)Board.Instance == null))
				{
					Board.Instance.boardAction.CreateCherryExplode((Vector2)transform.position, InitialRow, (CherryBombType)1, CreatorAttackDamage * 5, (PlantType)5247, (Il2CppSystem.Action<Zombie>)null, true);
				}
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[圣樱战神] 每格樱桃爆炸失败: " + ex.Message);
		}
	}
}
