using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CherryPeaChomper.BepInEx;

public class CherryPeaChomper : MonoBehaviour
{
	private float explosionTimer;

	private const float EXPLOSION_INTERVAL = 3f;

	public PeaChomper plant => gameObject.GetComponent<PeaChomper>();

	public void Awake()
	{
		((Plant)plant).shoot = transform.Find("Shoot");
	}

	public void Update()
	{
		if (!((Object)(object)plant == null) && !(((Plant)plant).shoot == null))
		{
			explosionTimer += Time.deltaTime;
			if (explosionTimer >= 3f)
			{
				explosionTimer = 0f;
				CreateCherryExplosion();
			}
		}
	}

	private void CreateCherryExplosion()
	{
		if (!((Object)(object)plant == null) && !(((Plant)plant).shoot == null))
		{
			Vector3 position = ((Plant)plant).shoot.transform.position;
			BombCherry component = Object.Instantiate(position: new Vector3(position.x + 0.3f, position.y, position.z), original: GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(2)], rotation: Quaternion.identity).GetComponent<BombCherry>();
			if (component != null)
			{
				component.bombRow = ((Plant)plant).thePlantRow;
				component.damageToZombie = 1800;
			}
			GameAPP.PlaySound(40, 0.3f, 1f);
		}
	}

	public void Bite()
	{
		Object.Instantiate(GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(2)], ((Plant)plant).shoot.transform.position, Quaternion.identity).GetComponent<BombCherry>().bombRow = ((Plant)plant).thePlantRow;
		ScreenShake.shakeDuration = 0.15f;
		GameAPP.PlaySound(40, 0.5f, 1f);
	}
}
