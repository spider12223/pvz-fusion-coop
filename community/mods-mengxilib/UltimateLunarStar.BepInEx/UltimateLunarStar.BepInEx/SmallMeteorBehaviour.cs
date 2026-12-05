using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class SmallMeteorBehaviour : MonoBehaviour
{
	private Vector2 _targetPos;

	private float _maxTime = 1.5f;

	private float _timer;

	private bool _crashed;

	private int _damage = 1000;

	public SmallMeteorBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SmallMeteorBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SmallMeteorBehaviour(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Init(Vector2 targetPos, int damage)
	{
		_targetPos = targetPos;
		_damage = damage;
		_maxTime = 1.5f;
		_timer = 0f;
		_crashed = false;
		transform.position = new Vector3(targetPos.x - 3f, targetPos.y + 8f, 0f);
	}

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0 && !_crashed)
		{
			_timer += Time.deltaTime;
			float t = Mathf.Clamp01(_timer / _maxTime);
			Vector3 position = Vector3.Lerp(new Vector3(_targetPos.x - 3f, _targetPos.y + 8f, 0f), new Vector3(_targetPos.x, _targetPos.y, 0f), t);
			transform.position = position;
			transform.Rotate(0f, 0f, -180f * Time.deltaTime);
			if (Vector2.Distance(new Vector2(transform.position.x, transform.position.y), _targetPos) < 0.1f)
			{
				_crashed = true;
				Crash();
			}
		}
	}

	private void Crash()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			Vector2 targetPos = _targetPos;
			int rowFromY = Mouse.Instance.GetRowFromY(targetPos.x, targetPos.y);
			int num = Mouse.Instance.GetColumnFromX(targetPos.x);
			int num2 = Mouse.Instance.GetRowFromY(targetPos.x, targetPos.y);
			if (num < 0)
			{
				num = 0;
			}
			if (num >= Board.Instance.columnNum)
			{
				num = Board.Instance.columnNum - 1;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= Board.Instance.rowNum)
			{
				num2 = Board.Instance.rowNum - 1;
			}
			HashSet<Zombie> hashSet = new HashSet<Zombie>();
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					int num3 = num + i;
					int num4 = num2 + j;
					if (num3 < 0 || num3 >= Board.Instance.columnNum || num4 < 0 || num4 >= Board.Instance.rowNum)
					{
						continue;
					}
					float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(num3);
					float boxYFromRow = Mouse.Instance.GetBoxYFromRow(num4);
					float radius = 0.8f;
					foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(boxXFromColumn, boxYFromRow), radius))
					{
						if (!(item == null))
						{
							Zombie component = item.GetComponent<Zombie>();
							if ((UnityEngine.Object)(object)component != null && ((Component)(object)component).gameObject.activeInHierarchy && !component.isMindControlled && !component.beforeDying)
							{
								hashSet.Add(component);
							}
						}
					}
				}
			}
			foreach (Zombie item2 in hashSet)
			{
				if ((UnityEngine.Object)(object)item2 != null && ((Component)(object)item2).gameObject.activeInHierarchy)
				{
					item2.BodyTakeDamage(_damage);
				}
			}
			GameAPP.PlaySound(41, 0.3f, 1f);
			if (Core.BombCloudPrefab != null)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Core.BombCloudPrefab, new Vector3(targetPos.x, targetPos.y, 0f), Quaternion.identity, ((Component)(object)Board.Instance).transform), 2f);
			}
			else
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(targetPos.x, targetPos.y, 0f), rowFromY, true);
			}
			UnityEngine.Object.Destroy(gameObject);
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 小流星落地失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
