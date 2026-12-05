using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

public class UltimateWinterMelon : MonoBehaviour
{
	public static int PlantID = 1934;

	public static BuffID Buff1 = ((BuffID)(-1));

	public static BuffID Buff2 = ((BuffID)(-1));

	public int superShoot = 10;

	public TextMeshPro superShootText = null;

	public TextMeshPro superShootTextShadow = null;

	public GameObject Tground = null;

	public WinterMelon plant => ((Component)this).gameObject.GetComponent<WinterMelon>();

	public void Update()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)plant != (Object)null)
			{
				((Plant)plant).thePlantAttackInterval = 2f;
			}
			if ((Object)(object)Tground != (Object)null)
			{
				Tground.transform.Rotate(0f, 0f, -90f * Time.deltaTime);
			}
			if ((int)GameAPP.theGameStatus == 4 && (Object)(object)Tground != (Object)null && Time.timeScale == 0f)
			{
				Tground.transform.Rotate(0f, 0f, -90f * Time.unscaledDeltaTime);
			}
			if ((Object)(object)plant != (Object)null && (Object)(object)((Plant)plant).healthSlider != (Object)null && (Object)(object)((Plant)plant).healthSlider.healthText != (Object)null)
			{
				((Component)superShootText).gameObject.SetActive(((Component)((Plant)plant).healthSlider).gameObject.active);
				((Component)superShootTextShadow).gameObject.SetActive(((Component)((Plant)plant).healthSlider).gameObject.active);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Start()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0);
		Tground = ((Component)((Component)plant).gameObject.transform.FindChild("body").FindChild("Tground")).gameObject;
		if (!((Object)(object)((Plant)plant).healthSlider == (Object)null))
		{
			Func<string> func = () => $"大招概率:{superShoot}";
			PlantExtensions.RegisterText((Plant)(object)plant, Color.cyan, func, new System.Nullable<Vector2>(new Vector2(2f, 2f)));
		}
	}

	public void InitText()
	{
	}

	public void SuperShoot()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GameAPP.PlaySound(4, 1f, 1f);
			int num = 10;
			bool flag = false;
			int num2 = Random.Range(0, 10);
			var enumerator = GameAPP.board.GetComponent<Board>().zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if (num2 == 0 && Lawnf.TravelAdvanced(((BuffID)(Buff2))) && (int)current.theZombieType != 228 && (Object)(object)current != (Object)null && (int)current.theZombieType != 221 && (int)current.theStatus != 1 && !current.beforeDying && current.theZombieRow == ((Plant)plant).thePlantRow && ((Component)((Entity)current).axis).transform.position.x > ((Component)((Entity)plant).axis).transform.position.x - 0.5f && !current.isMindControlled)
				{
					ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)current).axis).transform.position)), current.theZombieRow, true, 0f);
					Vector3 position = ((Component)((Entity)current).axis).transform.position;
					position.x = Mouse.Instance.GetBoxXFromColumn(GameAPP.board.GetComponent<Board>().columnNum);
					Vector3 position2 = ((Component)current).transform.position;
					position2.x = Mouse.Instance.GetBoxXFromColumn(GameAPP.board.GetComponent<Board>().columnNum);
					((Component)current).transform.position = position2;
					((Component)((Entity)current).axis).transform.position = position;
				}
				if ((Random.Range(0, 2) == 0 || num > 0) && (Object)(object)current != (Object)null && (int)current.theStatus != 1 && !current.beforeDying && current.theZombieRow == ((Plant)plant).thePlantRow && ((Component)((Entity)current).axis).transform.position.x > ((Component)((Entity)plant).axis).transform.position.x - 0.5f && !current.isMindControlled)
				{
					int num3 = Random.Range(1, 4);
					for (int i = 0; i < num3; i++)
					{
						Bullet val = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot).transform.position.x, ((Component)((Plant)plant).shoot).transform.position.y, ((Plant)plant).thePlantRow, (BulletType)Bullet_ultimateWinterMelon.Bullet_ID, (BulletMoveWay)9, false);
						Vector2 cannonPos = val.cannonPos;
						cannonPos.x = ((Component)((Entity)current).axis).transform.position.x - 0.15f;
						cannonPos.y = ((Component)((Entity)current).axis).transform.position.y;
						val.cannonPos = cannonPos;
						val.Damage = (Lawnf.TravelAdvanced(((BuffID)(Buff2))) ? (((Plant)plant).attackDamage * 2) : ((Plant)plant).attackDamage);
						val.from = (Plant)(object)plant;
						val.fromType = ((Plant)plant).thePlantType;
					}
					num--;
					flag = true;
				}
			}
			if (flag)
			{
				superShoot = 10;
			}
		}
		catch (Exception)
		{
		}
	}

	static UltimateWinterMelon()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
