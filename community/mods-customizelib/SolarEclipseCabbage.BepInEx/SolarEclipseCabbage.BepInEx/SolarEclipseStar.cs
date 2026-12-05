using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

public class SolarEclipseStar : MonoBehaviour
{
	public float g = -9.8f;

	public bool isLand = false;

	public float minY = 0.6f;

	public Board board = null;

	public float speedX = 7f;

	public float speedY = 0f;

	public Transform axis = null;

	public void Awake()
	{
		if (GameAPP.config.disableSolarStarEffect)
		{
			((Component)((Component)this).transform.GetChild(0)).gameObject.SetActive(false);
		}
		else
		{
			((Component)((Component)this).transform.GetChild(0)).gameObject.GetComponent<ParticleSystem>().Simulate(10f);
		}
	}

	public void Start()
	{
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		GameAPP.PlaySound(95, 1f, 1f);
		if (board.rowNum % 2 == 0)
		{
			minY = Mouse.Instance.GetBoxYFromRow(board.rowNum / 2 - 1) + 1f;
		}
		else
		{
			minY = Mouse.Instance.GetBoxYFromRow(board.rowNum / 2) + 1f;
		}
		axis = ((Component)this).gameObject.transform.FindChild("SolarStar/axis");
	}

	public void Update()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (!isLand)
		{
			speedY += g * Time.deltaTime;
			Vector3 position = ((Component)this).transform.position;
			position.x += speedX * Time.deltaTime;
			position.y += speedY * Time.deltaTime;
			((Component)this).transform.position = position;
			float num = ((speedX < 0f) ? (-1f) : 1f);
			((Component)this).transform.Rotate(0f, 0f, num * -180f * Time.deltaTime);
			if (axis.position.y < minY)
			{
				isLand = true;
				Crash();
			}
		}
	}

	public static void SetStar()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Board.Instance == (Object)null))
		{
			GameObject val = Object.Instantiate<GameObject>(Core.SolarEclipseStar, ((Component)Board.Instance).transform);
			val.transform.position = new Vector3(-9f, 13f, 0f);
		}
	}

	public void Crash()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected I4, but got Unknown
		int num = 0;
		int num2 = Lawnf.GetPlantCount((PlantType)934, board) + Lawnf.GetPlantCount((PlantType)955, board);
		int num3 = Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, board) + Lawnf.GetPlantCount((PlantType)302, board);
		num = 1800 * ((int)(1.0 + 0.5 * (double)num2) + 1) * (100 * num3);
		for (int num4 = board.zombieArray.Count - 1; num4 >= 0; num4--)
		{
			if (!((Object)(object)board.zombieArray[num4] == (Object)null) && !board.zombieArray[num4].isMindControlled && !board.zombieArray[num4].beforeDying)
			{
				PlantExtensions.TakeDamage(board.zombieArray[num4], (DmgType)1, num, (PlantType)(-1), false);
			}
		}
		GameAPP.PlaySound(41, 1f, 1f);
		ParticleManager.Instance.SetParticle(SolarEclipseCabbage.ParticleType, (Vector2)((Component)this).gameObject.transform.FindChild("SolarStar/axis").position, 11, true);
		ScreenShake.TriggerShake(0.15f);
		CreateStars();
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	public void CreateStars()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 5; i++)
		{
			float num = (float)(i + 1) * 0.5f;
			for (int j = 0; j < 360; j += 10)
			{
				Vector3 position = axis.position;
				float num2 = (float)j * ((float)Math.PI / 180f);
				position.x += Mathf.Cos(num2) * num;
				position.y += Mathf.Sin(num2) * num;
				Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, 2, (BulletType)41, (BulletMoveWay)2, false);
				if ((Object)(object)val != (Object)null)
				{
					((Component)val).transform.rotation = Quaternion.Euler(0f, 0f, (float)j);
					val.Damage = 400;
				}
			}
		}
	}
}
