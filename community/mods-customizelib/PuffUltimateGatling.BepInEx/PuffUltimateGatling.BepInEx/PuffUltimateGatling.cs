using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace PuffUltimateGatling.BepInEx;

public class PuffUltimateGatling : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1929;

	public UltimateGatling plant => ((Component)this).gameObject.GetComponent<UltimateGatling>();

	public void Start()
	{
		((Plant)plant).shoot = ((Component)this).gameObject.transform.FindChild("Shoot");
		((Plant)plant).isShort = true;
	}

	public void AnimShoot_PuffUltimateGatling()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)plant).starUp && !((Shooter)plant).fastShoot)
		{
			((MonoBehaviour)plant).StartCoroutine(plant.Shooting());
		}
		else
		{
			Bullet val = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot).transform.position.x, ((Component)((Plant)plant).shoot).transform.position.y, ((Plant)plant).thePlantRow, (BulletType)PlantID, (BulletMoveWay)0, false);
			val.Damage = ((Plant)plant).attackDamage;
			ExtensionData.SetData((Component)(object)val, "PuffUltimateGatling_byPuff", (object)true);
			GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
			if (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("火力全开")))
			{
				Bullet val2 = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)PlantID, (BulletMoveWay)13, false);
				val2.Damage = ((Plant)plant).attackDamage;
				ExtensionData.SetData((Component)(object)val2, "PuffUltimateGatling_byPuff", (object)true);
				Bullet val3 = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)PlantID, (BulletMoveWay)13, false);
				val3.Damage = ((Plant)plant).attackDamage;
				ExtensionData.SetData((Component)(object)val3, "PuffUltimateGatling_byPuff", (object)true);
				val3.theExistTime = 0.5f;
			}
			if (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("Rogue_究极樱桃射手专精I")))
			{
				val.rogueStatus = 1;
			}
			else if (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("Rogue_究极樱桃射手专精II")))
			{
				val.rogueStatus = 2;
			}
			if (((Plant)plant).attributeCount > 0)
			{
				if ((((Plant)plant).attributeCount & 1) != 0)
				{
					Transform transform = ((Component)val).transform;
					Vector3 position = transform.position;
					position.x -= 0f;
					position.y -= 0.25f;
					position.z -= 0f;
					transform.position = position;
				}
				for (int i = 1; i <= ((Plant)plant).attributeCount; i++)
				{
					float num = ((i % 2 == 1) ? ((float)((i + 1) / 2) * 0.5f) : ((float)(i / 2) * -0.5f));
					Bullet val4 = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot).transform.position.x, ((Component)((Plant)plant).shoot).transform.position.y, ((Plant)plant).thePlantRow, (BulletType)PlantID, (BulletMoveWay)0, false);
					val.Damage = ((Plant)plant).attackDamage;
					ExtensionData.SetData((Component)(object)val, "PuffUltimateGatling_byPuff", (object)true);
					GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
					Transform transform2 = ((Component)val4).transform;
					Vector3 position2 = transform2.position;
					position2.x += 0f;
					position2.y += num;
					position2.z += 0f;
					transform2.position = position2;
					val4.rogueStatus = 2;
					if ((((Plant)plant).attributeCount & 1) != 0)
					{
						Transform transform3 = ((Component)val4).transform;
						Vector3 position3 = transform3.position;
						position3.x -= 0f;
						position3.y -= 0.25f;
						position3.z -= 0f;
						transform3.position = position3;
					}
				}
			}
		}
		int num2 = Random.Range(3, 5);
		GameAPP.PlaySound(num2, 0.5f, 1f);
	}

	static PuffUltimateGatling()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
