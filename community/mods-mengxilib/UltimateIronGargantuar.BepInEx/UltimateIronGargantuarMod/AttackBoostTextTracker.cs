using Il2Cpp;
using MelonLoader;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class AttackBoostTextTracker : MonoBehaviour
{
	public Zombie trackedZombie;

	public int originalDamage;

	private TextMeshPro tmp;

	private GameObject textObj;

	public void Initialize(Zombie z, int origDmg, GameObject obj, TextMeshPro text)
	{
		trackedZombie = z;
		originalDamage = origDmg;
		textObj = obj;
		tmp = text;
	}

	private void Update()
	{
		if ((Object)(object)trackedZombie == null || trackedZombie.beforeDying || textObj == null)
		{
			if (textObj != null)
			{
				textObj.SetActive(value: false);
			}
			return;
		}
		Vector3 vector = ((((Entity)trackedZombie).axis != null) ? ((Entity)trackedZombie).axis.position : ((Component)(object)trackedZombie).transform.position);
		textObj.transform.position = new Vector3(vector.x, vector.y + 2f, -10f);
		if (originalDamage <= 0)
		{
			textObj.SetActive(value: false);
			return;
		}
		int num = Mathf.Min(Mathf.RoundToInt((float)(trackedZombie.theAttackDamage - originalDamage) * 100f / (float)originalDamage), 100);
		if (num <= 0)
		{
			textObj.SetActive(value: false);
			return;
		}
		if ((Object)(object)tmp != null)
		{
			((TMP_Text)tmp).text = $"{num}%";
		}
		textObj.SetActive((Object)(object)Board.Instance != null && Board.Instance.showZombieHealth);
	}

	private void OnDestroy()
	{
		if (textObj != null)
		{
			Object.Destroy(textObj);
		}
	}
}
