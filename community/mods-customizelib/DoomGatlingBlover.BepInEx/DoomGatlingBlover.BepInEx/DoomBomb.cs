using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.VisualScripting;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

public class DoomBomb : MonoBehaviour
{
	public static GameObject bomb;

	public static ID doomID = ((ID)(1963));

	public static ID doomSplatID = ((ID)(1964));

	public int damage = 0;

	public float deathTime = 5f;

	public Board? board;

	public float columnX = 3.5f;

	public void AddDamage(int damage)
	{
		this.damage += damage;
	}

	public void Start()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		board = Board.Instance;
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		columnX = (Mouse.Instance.GetBoxXFromColumn(board.columnNum - 1) - Mouse.Instance.GetBoxXFromColumn(0)) / (float)board.columnNum;
		Vector3 localScale = ((Component)this).transform.parent.localScale;
		Vector3 localScale2 = ((Component)this).transform.localScale;
		((Component)this).transform.localScale = new Vector3(localScale2.x * 0.3f / localScale.x, localScale2.y * 0.3f / localScale.y, localScale2.z * 0.3f / localScale.z);
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GameAPP.theGameStatus == 0)
		{
			deathTime -= Time.deltaTime;
			if (deathTime <= 0f)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
	}

	public void SmallBomb()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Il2CppReferenceArray<Collider2D> val = Physics2D.OverlapCircleAll(((Vector2)(((Component)this).transform.position)), columnX * 0.5f, LayerMask.GetMask(new string[1] { "Zombie" }));
		Zombie val2 = default;
		foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)val)
		{
			if (!((Object)(object)item == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)item) && !((Object)(object)((Component)item).gameObject == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)((Component)item).gameObject) && ((Component)item).gameObject.TryGetComponent<Zombie>(out val2) && !((Object)(object)val2 == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)val2))
			{
				PlantExtensions.TakeDamage(val2, (DmgType)12, (int)((float)damage * 0.1f) + 1, UltimateDoomGatlingBlover.PlantID, false);
			}
		}
		ParticleManager.Instance.SetParticle((ParticleType)(int)doomSplatID, (Vector2)((Component)this).transform.position, 11, true, 0f);
		GameAPP.PlaySound(70, 0.5f, 1f);
	}

	public void Bomb()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Il2CppReferenceArray<Collider2D> val = Physics2D.OverlapCircleAll(((Vector2)(((Component)this).transform.position)), columnX * 3.5f, LayerMask.GetMask(new string[1] { "Zombie" }));
		Zombie val2 = default;
		foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)val)
		{
			if (!((Object)(object)item == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)item) && !((Object)(object)((Component)item).gameObject == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)((Component)item).gameObject) && ((Component)item).gameObject.TryGetComponent<Zombie>(out val2) && !((Object)(object)val2 == (Object)null) && !UnityObjectUtility.IsDestroyed((Object)(object)val2))
			{
				PlantExtensions.TakeDamage(val2, (DmgType)12, damage, UltimateDoomGatlingBlover.PlantID, false);
			}
		}
		if (!GameAPP.config.distablexplodeFlash)
		{
			ParticleManager.Instance.SetParticle((ParticleType)(int)doomID, (Vector2)((Component)this).transform.position, 11, true, 0f);
		}
		else
		{
			ParticleManager.Instance.SetParticle((ParticleType)(int)doomSplatID, (Vector2)((Component)this).transform.position, 11, true, 0f);
		}
		GameAPP.PlaySound(41, 0.5f, 1f);
	}

	public void OnDestroy()
	{
		Bomb();
	}

	public static bool HasBomb(Zombie zombie)
	{
		return ((Component)zombie).GetComponentsInChildren<DoomBomb>().Count > 0;
	}

	public static DoomBomb? TryAddBomb(Zombie zombie)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)zombie).gameObject == (Object)null || (Object)(object)zombie == (Object)null || UnityObjectUtility.IsDestroyed((Object)(object)zombie))
		{
			return null;
		}
		DoomBomb componentInChildren = ((Component)zombie).GetComponentInChildren<DoomBomb>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			return componentInChildren;
		}
		GameObject val = Object.Instantiate<GameObject>(bomb, ((Component)((Entity)zombie).axis).transform.position + new Vector3(0f, 0.95f, 0f), Quaternion.identity, ((Component)zombie).transform);
		return val.GetComponent<DoomBomb>();
	}

	static DoomBomb()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
