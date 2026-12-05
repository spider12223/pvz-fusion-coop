using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace PuffHypnoSuperGatling.BepInEx;

public class Bullet_puffHypnoPea_fire : MonoBehaviour
{
	public static int BulletID = 1923;

	public Bullet_firePea bullet => ((Component)this).gameObject.GetComponent<Bullet_firePea>();

	public void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Vector2 velocity = ((Bullet)bullet).rb.velocity;
		if ((Object)(object)bullet.tail != (Object)null)
		{
			float num = Mathf.Atan2(((Bullet)bullet).rb.velocity.y, ((Bullet)bullet).rb.velocity.x) * 57.29578f;
			bullet.tail.rotation = Quaternion.Euler(0f, 0f, num);
		}
	}
}
