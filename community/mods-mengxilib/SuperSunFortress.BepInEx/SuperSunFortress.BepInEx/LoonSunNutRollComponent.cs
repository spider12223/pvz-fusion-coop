using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace SuperSunFortress.BepInEx;

public class LoonSunNutRollComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private Vector3 velocity;

	private float rollSpeed = 5f;

	private bool isRolling;

	private Plant plant;

	private Board board;

	private Mouse mouse;

	private float damageInterval = 0.2f;

	private float lastDamageTime;

	private const float collisionRadius = 0.5f;

	private int initialRow;

	private int frameStride = 3;

	private int frameCounter;

	private Collider2D[] hitBuffer;

	private const int HitBufferSize = 16;

	private void Start()
	{
		plant = GetComponent<Plant>();
		board = Board.Instance;
		mouse = UnityEngine.Object.FindObjectOfType<Mouse>();
		frameCounter = UnityEngine.Random.Range(0, frameStride);
		hitBuffer = new Collider2D[16];
		if ((UnityEngine.Object)(object)plant != null)
		{
			plant.attackDamage = 600;
			initialRow = plant.thePlantRow;
		}
	}

	public void StartRolling()
	{
		isRolling = true;
		velocity = new Vector3(rollSpeed, 0f, 0f);
	}

	private void Update()
	{
		if (!isRolling || (UnityEngine.Object)(object)board == null)
		{
			return;
		}
		try
		{
			UpdatePositionAndBounce();
			if (frameCounter++ % frameStride == 0)
			{
				CheckAndDamageZombies();
				CheckOutOfBounds();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] LoonSunNut 滚动更新失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void UpdatePositionAndBounce()
	{
		Vector3 position = transform.position + velocity * Time.deltaTime;
		if ((UnityEngine.Object)(object)mouse != null && (UnityEngine.Object)(object)plant != null)
		{
			float landY = mouse.GetLandY(position.x, initialRow);
			position.y = landY;
		}
		transform.position = position;
		CheckBoundariesAndBounce();
	}

	private void CheckOutOfBounds()
	{
		if ((UnityEngine.Object)(object)mouse == null || (UnityEngine.Object)(object)board == null)
		{
			return;
		}
		int columnFromX = mouse.GetColumnFromX(transform.position.x);
		if (columnFromX < -2 || columnFromX > board.columnNum + 2)
		{
			if ((UnityEngine.Object)(object)plant != null)
			{
				plant.Die((Plant.DieReason)0);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	private void CheckAndDamageZombies()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)board == null || Time.time - lastDamageTime < damageInterval)
		{
			return;
		}
		try
		{
			Vector3 position = transform.position;
			int attackDamage = plant.attackDamage;
			int num = 0;
			int num2 = Physics2D.OverlapCircleNonAlloc(new Vector2(position.x, position.y), 0.5f, hitBuffer, -1);
			for (int i = 0; i < num2; i++)
			{
				Collider2D collider2D = hitBuffer[i];
				if (collider2D == null)
				{
					continue;
				}
				Zombie componentInParent = collider2D.GetComponentInParent<Zombie>();
				if (!((UnityEngine.Object)(object)componentInParent == null) && (int)componentInParent.theStatus != 1 && ((Component)(object)componentInParent).gameObject.activeInHierarchy && !((UnityEngine.Object)(object)((Entity)componentInParent).board != (UnityEngine.Object)(object)board) && componentInParent.theZombieRow == initialRow)
				{
					componentInParent.BodyTakeDamage(attackDamage);
					num++;
					if (num >= 3)
					{
						break;
					}
				}
			}
			lastDamageTime = Time.time;
		}
		catch (Exception ex)
		{
			Debug.LogError("[阳光帝垒] LoonSunNut 伤害检测失败：" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void CheckBoundariesAndBounce()
	{
		if ((UnityEngine.Object)(object)board == null || (UnityEngine.Object)(object)mouse == null)
		{
			return;
		}
		Vector3 position = transform.position;
		int columnFromX = mouse.GetColumnFromX(position.x);
		if (columnFromX < 0)
		{
			if (velocity.x < 0f)
			{
				velocity.x = Mathf.Abs(velocity.x);
			}
		}
		else if (columnFromX >= board.columnNum && velocity.x > 0f)
		{
			velocity.x = 0f - Mathf.Abs(velocity.x);
		}
		velocity.y = 0f;
	}
}
