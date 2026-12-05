using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace CherryPepperSuperHypnoDoom.BepInEx;

public class CherryPepperSuperHypnoDoomMono : MonoBehaviour
{
	public bool hasExploded;

	private SpriteRenderer spriteRenderer;

	private Sprite sprite1;

	private Sprite sprite2;

	private Sprite sprite3;

	private float timer;

	private int currentSpriteIndex;

	private bool spritesLoaded;

	private bool animationCompleted;

	public Plant plant => gameObject.GetComponent<Plant>();

	public CherryPepperSuperHypnoDoomMono()
		: base(ClassInjector.DerivedConstructorPointer<CherryPepperSuperHypnoDoomMono>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CherryPepperSuperHypnoDoomMono(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		Plant val = plant;
		spriteRenderer = (((UnityEngine.Object)(object)val != null) ? ((Component)(object)val).GetComponent<SpriteRenderer>() : null);
		if (spriteRenderer == null)
		{
			Plant val2 = plant;
			spriteRenderer = (((UnityEngine.Object)(object)val2 != null) ? ((Component)(object)val2).GetComponentInChildren<SpriteRenderer>() : null);
		}
		if (spriteRenderer != null)
		{
			spriteRenderer.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
		}
		LoadSprites();
	}

	public void Update()
	{
		if ((UnityEngine.Object)(object)plant == null || ((UnityEngine.Object)(object)plant).IsDestroyed() || animationCompleted)
		{
			return;
		}
		if (!spritesLoaded)
		{
			LoadSprites();
			return;
		}
		if (sprite1 == null || sprite2 == null || sprite3 == null)
		{
			animationCompleted = true;
			return;
		}
		timer += Time.deltaTime;
		float num = 2f / 15f;
		if (timer >= 0f && currentSpriteIndex == 0 && spriteRenderer != null)
		{
			spriteRenderer.sprite = sprite1;
			currentSpriteIndex = 1;
		}
		else if (timer >= num && currentSpriteIndex == 1 && spriteRenderer != null)
		{
			spriteRenderer.sprite = sprite2;
			currentSpriteIndex = 2;
		}
		else if (timer >= num * 2f && currentSpriteIndex == 2 && spriteRenderer != null)
		{
			spriteRenderer.sprite = sprite3;
			currentSpriteIndex = 3;
		}
		else if (timer >= 0.4f && currentSpriteIndex == 3)
		{
			animationCompleted = true;
		}
	}

	[HideFromIl2Cpp]
	private void LoadSprites()
	{
		if (spritesLoaded || Core.assetBundle == null)
		{
			return;
		}
		try
		{
			sprite1 = Core.assetBundle.GetAsset<Sprite>("SuperHypnoDoom/1");
			sprite2 = Core.assetBundle.GetAsset<Sprite>("SuperHypnoDoom/3");
			sprite3 = Core.assetBundle.GetAsset<Sprite>("SuperHypnoDoom/2");
			spritesLoaded = true;
		}
		catch
		{
			spritesLoaded = true;
		}
	}

	public void AnimExplode()
	{
		if (hasExploded)
		{
			return;
		}
		hasExploded = true;
		if ((UnityEngine.Object)(object)plant == null || ((UnityEngine.Object)(object)plant).IsDestroyed())
		{
			return;
		}
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null || ((Component)(object)instance).gameObject == null || !((Component)(object)instance).gameObject.activeInHierarchy)
		{
			return;
		}
		int thePlantColumn = plant.thePlantColumn;
		int thePlantRow = plant.thePlantRow;
		Vector2 vector = new Vector2(Lawnf.GetBoxXFromColumn(thePlantColumn), Lawnf.GetBoxYFromRow(thePlantRow, 5));
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(11, (Vector3)vector, thePlantRow, true);
		GameAPP.PlaySound(40, 0.2f, 1f);
		for (int num = instance.zombieArray.Count - 1; num >= 0; num--)
		{
			Zombie val = instance.zombieArray[num];
			if ((UnityEngine.Object)(object)val != null && !((UnityEngine.Object)(object)val).IsDestroyed() && !val.isMindControlled)
			{
				int columnFromX = Mouse.Instance.GetColumnFromX(((Component)(object)val).transform.position.x);
				int theZombieRow = val.theZombieRow;
				Zombie val2 = CreateZombie.Instance.SetZombieWithMindControl(theZombieRow, (ZombieType)302, ((Component)(object)val).transform.position.x, false);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					Zombie component = ((Component)(object)val2).GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component != null)
					{
						component.isDoom = true;
						component.doomWithPit = false;
					}
				}
				val.Die(2);
				CreatePlant.Instance.SetPlant(columnFromX, theZombieRow, (PlantType)1179, (Plant)null, default(Vector2), false, true, (Plant)null);
			}
		}
		if (((Entity)plant).axis != null)
		{
			CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)1179, (Plant)null, default(Vector2), false, true, (Plant)null);
		}
	}
}
