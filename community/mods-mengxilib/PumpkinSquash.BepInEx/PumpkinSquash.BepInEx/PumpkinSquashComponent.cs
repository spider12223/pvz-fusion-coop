using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace PumpkinSquash.BepInEx;

public class PumpkinSquashComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private const int ExplodeDamage = 3600;

	private const int RollDamage = 600;

	private const float KnockbackDistance = 2f;

	private const int SearchRange = 3;

	private const float RollSpeed = 1f;

	private const float RollDamageInterval = 0.1f;

	private Squash _cachedSquash;

	private bool _isRolling;

	private float _lastRollDamageTime;

	private bool _hasAttacked;

	private Zombie _targetZombie;

	private Vector2 _targetPosition = Vector2.zero;

	private float _originalY;

	private const float JumpRiseHeight = 2f;

	private const float RightOffset = 0.2f;

	private bool _initialized;

	private Squash Squash
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedSquash == null)
			{
				_cachedSquash = gameObject.GetComponent<Squash>();
			}
			return _cachedSquash;
		}
	}

	private void InitializeIfNeeded()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (_initialized || (UnityEngine.Object)(object)Squash == null)
		{
			return;
		}
		try
		{
			_ = GameAPP.theGameStatus;
		}
		catch
		{
		}
	}

	private void Update()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!(gameObject == null) && !((UnityEngine.Object)(object)Squash == null))
		{
			if (!_initialized)
			{
				InitializeIfNeeded();
			}
			else
			{
				_ = GameAPP.theGameStatus;
			}
		}
	}

	private void SearchTarget()
	{
		if ((UnityEngine.Object)(object)Squash == null || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		try
		{
			int thePlantColumn = ((Plant)Squash).thePlantColumn;
			int thePlantRow = ((Plant)Squash).thePlantRow;
			Zombie val = null;
			float num = float.MaxValue;
			foreach (Zombie componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>())
			{
				if ((UnityEngine.Object)(object)componentsInChild == null || componentsInChild.beforeDying || componentsInChild.isMindControlled || !((Component)(object)componentsInChild).gameObject.activeInHierarchy || componentsInChild.theZombieRow != thePlantRow)
				{
					continue;
				}
				int columnFromX = Mouse.Instance.GetColumnFromX(((Component)(object)componentsInChild).transform.position.x);
				if (columnFromX > thePlantColumn && columnFromX <= thePlantColumn + 3)
				{
					float num2 = Vector3.Distance(((Component)(object)Squash).transform.position, ((Component)(object)componentsInChild).transform.position);
					if (num2 < num)
					{
						num = num2;
						val = componentsInChild;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				_targetZombie = val;
				_targetPosition = ((Component)(object)val).transform.position;
				StartJumpAttack();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[南瓜] 搜索目标失败：" + ex.Message);
		}
	}

	private void StartJumpAttack()
	{
		if ((UnityEngine.Object)(object)Squash == null || (UnityEngine.Object)(object)_targetZombie == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)Squash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			Squash.isJump = true;
			if (((Entity)component).anim != null)
			{
				((Entity)component).anim.SetTrigger("lookright");
			}
			try
			{
				((Plant)Squash).freeMoving = true;
				((Plant)Squash).RemoveFromList();
			}
			catch
			{
			}
			try
			{
				component.Crashed(0, 0, (Zombie)null);
			}
			catch
			{
			}
			((Component)(object)Squash).transform.SetParent(((Component)(object)((Entity)Squash).board).transform);
			Squash.startTime = Time.time;
			_originalY = ((Component)(object)Squash).transform.position.y;
			_targetPosition = new Vector2(((Component)(object)_targetZombie).transform.position.x, _originalY);
			component.targetZombie = _targetZombie;
			((Plant)Squash).invincible = true;
			if (Squash.boxCols != null)
			{
				foreach (BoxCollider2D boxCol in Squash.boxCols)
				{
					if (boxCol != null)
					{
						boxCol.enabled = false;
					}
				}
			}
			Vector2 endPos = new Vector3(_targetPosition.x + 0.2f, _originalY + 2f);
			Squash.endPos = endPos;
			Vector3 vector = new Vector3(endPos.x, endPos.y, 0f);
			((MonoBehaviour)(object)Squash).StartCoroutine(Squash.MoveToZombie(vector, 5f));
			((MonoBehaviour)(object)component).StartCoroutine(DelayedJumppopFall());
		}
		catch (Exception ex)
		{
			Debug.LogError("[南瓜] 开始跳跃攻击失败：" + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedJumppopFall()
	{
		yield break;
	}

	private void ExecuteExplodeDamage()
	{
		if ((UnityEngine.Object)(object)Squash == null || _targetPosition == Vector2.zero)
		{
			return;
		}
		try
		{
			Vector2 targetPosition = _targetPosition;
			float radius = 1.5f;
			int mask = LayerMask.GetMask("Zombie");
			Collider2D[] array = Physics2D.OverlapCircleAll(targetPosition, radius, mask);
			if (array != null)
			{
				Collider2D[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					Zombie component = array2[i].GetComponent<Zombie>();
					if (!((UnityEngine.Object)(object)component != null) || component.beforeDying || component.isMindControlled)
					{
						continue;
					}
					if (component.theHealth + ((component.theFirstArmorHealth > 0) ? component.theFirstArmorHealth : 0) < 3600)
					{
						try
						{
							component.Die(0);
						}
						catch (Exception ex)
						{
							Debug.LogError("[南瓜] 秒杀僵尸失败：" + ex.Message);
							component.BodyTakeDamage(3600);
						}
					}
					else
					{
						component.BodyTakeDamage(3600);
					}
				}
			}
			GameAPP.PlaySound(74, 0.5f, 1f);
			ScreenShake.shakeDuration = 0.1f;
		}
		catch (Exception ex2)
		{
			Debug.LogError("[南瓜] 执行爆炸伤害失败：" + ex2.Message);
		}
	}

	private void StartRolling()
	{
		if ((UnityEngine.Object)(object)Squash == null)
		{
			return;
		}
		try
		{
			Plant component = ((Component)(object)Squash).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			_isRolling = true;
			_lastRollDamageTime = Time.time;
			if (((Entity)component).anim != null)
			{
				((Entity)component).anim.ResetTrigger("jumppop");
				((Entity)component).anim.ResetTrigger("jump");
				((Entity)component).anim.ResetTrigger("lookright");
				((Entity)component).anim.ResetTrigger("idle");
				try
				{
					((Entity)component).anim.Play("roll", 0, 0f);
				}
				catch
				{
					((Entity)component).anim.SetTrigger("roll");
				}
				((Entity)component).anim.Update(0.01f);
				((MonoBehaviour)(object)component).StartCoroutine(CheckRollAnimationState());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[南瓜] 开始滚动失败：" + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator CheckRollAnimationState()
	{
		yield break;
	}

	private void HandleRolling()
	{
		if ((UnityEngine.Object)(object)Squash == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)Squash).transform.position;
			position.x += 1f * Time.deltaTime;
			((Component)(object)Squash).transform.position = position;
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				int columnFromX = Mouse.Instance.GetColumnFromX(position.x);
				int num = Board.Instance.columnNum - 1;
				if (columnFromX > num + 2)
				{
					if ((UnityEngine.Object)(object)Squash != null)
					{
						((Plant)Squash).Die((Plant.DieReason)0);
					}
					return;
				}
			}
			if (Time.time - _lastRollDamageTime >= 0.1f)
			{
				_lastRollDamageTime = Time.time;
				DamageZombiesWhileRolling();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[南瓜] 处理滚动失败：" + ex.Message);
		}
	}

	private void DamageZombiesWhileRolling()
	{
		if ((UnityEngine.Object)(object)Squash == null)
		{
			return;
		}
		try
		{
			Vector2 point = new Vector3(((Component)(object)Squash).transform.position.x, ((Component)(object)Squash).transform.position.y);
			float radius = 0.5f;
			int mask = LayerMask.GetMask("Zombie");
			Collider2D[] array = Physics2D.OverlapCircleAll(point, radius, mask);
			if (array == null)
			{
				return;
			}
			Collider2D[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Zombie component = array2[i].GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)component != null && !component.beforeDying && !component.isMindControlled && ((Component)(object)component).gameObject.activeInHierarchy && component.theZombieRow == ((Plant)Squash).thePlantRow)
				{
					component.BodyTakeDamage(600);
					try
					{
						component.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch (Exception ex)
					{
						Debug.LogError("[南瓜] 击退僵尸失败：" + ex.Message);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError("[南瓜] 滚动伤害失败：" + ex2.Message);
		}
	}
}
