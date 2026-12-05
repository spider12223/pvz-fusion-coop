using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace Shrine_BepInEx;

internal class Shrine : MonoBehaviour
{
	public float healCD = 5f;

	public float sliceCD = 5f;

	public float executeCD = 5f;

	public float illuminateCD = 5f;

	public float auraDamageCD = 0.5f;

	public ShrineType theShrineType = ShrineType.Heal;

	public float domainDamageCD = 0.1f;

	public int domainAmplifier;

	public float domainLength;

	public float screamLength;

	public float screamCountdown = 0.1f;

	public float emberEffectCD = 1f;

	public float waterGrassCD = 2f;

	public int waterGrassAmount = 1;

	public float attackSpeedCD = 3f;

	public float attackSpeedDuration = 5f;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public Animator animator => gameObject.GetComponent<Animator>();

	public ParticleSystem AcceptParticle => transform.Find("Accept").GetComponent<ParticleSystem>();

	public ParticleSystem DeclineParticle => transform.Find("Decline").GetComponent<ParticleSystem>();

	public ParticleSystem domainFloor => transform.Find("DomainFloor").GetComponent<ParticleSystem>();

	public ParticleSystem slashes => transform.Find("Slashes").GetComponent<ParticleSystem>();

	public ParticleSystem scream => transform.Find("Scream").GetComponent<ParticleSystem>();

	public SpriteRenderer HealSprite => transform.Find("Options").Find("Heal").GetComponent<SpriteRenderer>();

	public SpriteRenderer SliceSprite => transform.Find("Options").Find("Slice").GetComponent<SpriteRenderer>();

	public SpriteRenderer ExecuteSprite => transform.Find("Options").Find("Execute").GetComponent<SpriteRenderer>();

	public SpriteRenderer IlluminateSprite => transform.Find("Options").Find("Illuminate").GetComponent<SpriteRenderer>();

	public void Execute(int amplifier)
	{
		for (int i = 0; i < amplifier; i++)
		{
			float num = 0f;
			Zombie val = null;
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((UnityEngine.Object)(object)allZombie != null)
				{
					FieldInfo field = typeof(Zombie).GetField("theZombieHP", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					float num2 = 0f;
					if (field != null)
					{
						num2 = (float)field.GetValue(allZombie);
					}
					if (num2 > num)
					{
						num = num2;
						val = allZombie;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				val.TakeDamage((DamageType)0, int.MaxValue, (PlantType)(-1));
			}
		}
	}

	public void Slice(int amplifier)
	{
		if (amplifier >= 48)
		{
			if (domainLength > 0f)
			{
				if (domainAmplifier < amplifier)
				{
					domainAmplifier = amplifier;
				}
				domainLength += amplifier;
			}
			else
			{
				domainLength = amplifier;
				domainAmplifier = amplifier;
			}
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null)
			{
				allZombie.TakeDamage((DamageType)0, 540 * amplifier, (PlantType)(-1));
			}
		}
	}

	public void Illuminate(int amplifier)
	{
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null)
			{
				for (int i = 0; i < amplifier; i++)
				{
					CreateItem.Instance.SetCoin(Mouse.Instance.GetColumnFromX(((Component)(object)allZombie).transform.position.x), allZombie.theZombieRow, 0, 0, default(Vector3), false);
				}
			}
		}
	}

	public void Heal(int amplifier)
	{
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if ((UnityEngine.Object)(object)allPlant != null)
			{
				allPlant.Recover((float)(300 * amplifier + (int)((float)allPlant.thePlantMaxHealth * (0.05f * (float)amplifier))), (DamageType)0, true, false);
			}
		}
	}

	public void Start()
	{
		domainFloor.gameObject.SetActive(value: true);
		slashes.gameObject.SetActive(value: true);
		scream.gameObject.SetActive(value: true);
		domainFloor.emission.enabled = false;
		slashes.emission.enabled = false;
		scream.emission.enabled = false;
	}

	public int Sacrifice()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (Plant item in Lawnf.Get3x3Plants(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow))
		{
			if ((UnityEngine.Object)(object)item != null && (Lawnf.IsSuperPlant(item.thePlantType) || Lawnf.IsUltiPlant(item.thePlantType) || (int)item.thePlantType == 1171))
			{
				MethodInfo method = typeof(Plant).GetMethod("Die", new Type[1] { typeof(int) });
				if (method != null)
				{
					method.Invoke(item, new object[1] { 7 });
				}
				if (Lawnf.IsUltiPlant(item.thePlantType))
				{
					num += 2;
				}
				if ((int)item.thePlantType == 1171 && domainLength > 0f)
				{
					domainLength = 100000f;
				}
				num++;
			}
		}
		return num;
	}

	public void ApplyEmberEffect()
	{
		emberEffectCD -= Time.deltaTime;
		if (!(emberEffectCD <= 0f))
		{
			return;
		}
		emberEffectCD = 1f;
		List<Zombie> list = new List<Zombie>();
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null)
			{
				list.Add(allZombie);
			}
		}
		foreach (Zombie item in list)
		{
			if ((UnityEngine.Object)(object)item != null)
			{
				ApplyEmberEffectToZombie(item);
			}
		}
		Debug.Log($"Shrine植物BepInEx版本: Doom伤害触发，影响了 {list.Count} 个僵尸");
	}

	public void ApplyWaterGrassValue()
	{
		waterGrassCD -= Time.deltaTime;
		if (!(waterGrassCD <= 0f))
		{
			return;
		}
		waterGrassCD = 2f;
		List<Zombie> list = new List<Zombie>();
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null)
			{
				list.Add(allZombie);
			}
		}
		foreach (Zombie item in list)
		{
			if ((UnityEngine.Object)(object)item != null)
			{
				ApplyWaterGrassValueToZombie(item);
			}
		}
		Debug.Log($"Shrine植物BepInEx版本: 水草值赋予触发，影响了 {list.Count} 个僵尸");
	}

	private void ApplyWaterGrassValueToZombie(Zombie zombie)
	{
		try
		{
			FieldInfo field = ((object)zombie).GetType().GetField("waterLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				int num = (int)field.GetValue(zombie);
				int num2 = num + waterGrassAmount;
				field.SetValue(zombie, num2);
				Debug.Log($"Shrine植物BepInEx版本: 为僵尸赋予水草值，waterLevel从{num}增加到{num2}");
			}
			FieldInfo field2 = ((object)zombie).GetType().GetField("statusLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				int num3 = (int)field2.GetValue(zombie);
				int num4 = num3 + waterGrassAmount;
				field2.SetValue(zombie, num4);
				Debug.Log($"Shrine植物BepInEx版本: 为僵尸赋予水草值，statusLevel从{num3}增加到{num4}");
			}
			MethodInfo method = ((object)zombie).GetType().GetMethod("AddWaterGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(zombie, new object[1] { waterGrassAmount });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加水草值");
			}
			MethodInfo method2 = ((object)zombie).GetType().GetMethod("SetWaterGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				method2.Invoke(zombie, new object[1] { waterGrassAmount });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸设置水草值");
			}
			MethodInfo method3 = ((object)zombie).GetType().GetMethod("AddGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method3 != null)
			{
				method3.Invoke(zombie, new object[1] { waterGrassAmount });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加草值");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Shrine植物BepInEx版本: ApplyWaterGrassValueToZombie 执行失败: " + ex.Message);
		}
	}

	private void ApplyEmberEffectToZombie(Zombie zombie)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		try
		{
			bool flag = false;
			FieldInfo field = ((object)zombie).GetType().GetField("theZombieType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && (int)field.GetValue(zombie) == 999)
			{
				flag = true;
			}
			int num = 0;
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
				{
					num++;
				}
			}
			int num2 = Mathf.Max(1, num);
			int num3 = 200 * num2;
			Debug.Log($"Shrine植物BepInEx版本: 场上Shrine植物数量: {num}, 伤害倍数: {num2}x, 最终伤害: {num3}");
			MethodInfo method = ((object)zombie).GetType().GetMethod("FireZombie", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(zombie, new object[1] { true });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加DoomFire效果");
			}
			MethodInfo method2 = ((object)zombie).GetType().GetMethod("FireFlyed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				method2.Invoke(zombie, new object[1] { 3 });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加DoomFlyed效果");
			}
			MethodInfo method3 = ((object)zombie).GetType().GetMethod("Charred", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method3 != null)
			{
				method3.Invoke(zombie, new object[3] { num3, false, 12 });
				Debug.Log($"Shrine植物BepInEx版本: 为僵尸添加DoomCharred效果，伤害: {num3}");
			}
			if (!flag)
			{
				zombie.BodyTakeDamage(num3);
				Debug.Log($"Shrine植物BepInEx版本: 为僵尸造成{num3}点Doom伤害");
			}
			else
			{
				Debug.Log("Shrine植物BepInEx版本: 跳过魅惑僵尸的伤害");
			}
			MethodInfo method4 = ((object)zombie).GetType().GetMethod("AddEmber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method4 != null)
			{
				method4.Invoke(zombie, new object[1] { 5f });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加DoomEmber效果");
			}
			MethodInfo method5 = ((object)zombie).GetType().GetMethod("AddFire", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method5 != null)
			{
				method5.Invoke(zombie, new object[1] { 3f });
				Debug.Log("Shrine植物BepInEx版本: 为僵尸添加DoomFire效果");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Shrine植物BepInEx版本: ApplyEmberEffectToZombie 执行失败: " + ex.Message);
		}
	}

	public void Update()
	{
		ApplyEmberEffect();
		ApplyWaterGrassValue();
		healCD -= Time.deltaTime;
		HealSprite.color = Color.white * ((healCD <= 0f) ? 1f : 0.5f);
		HealSprite.gameObject.SetActive(theShrineType == ShrineType.Heal);
		executeCD -= Time.deltaTime;
		ExecuteSprite.color = Color.white * ((executeCD <= 0f) ? 1f : 0.5f);
		ExecuteSprite.gameObject.SetActive(theShrineType == ShrineType.Execute);
		illuminateCD -= Time.deltaTime;
		IlluminateSprite.color = Color.white * ((illuminateCD <= 0f) ? 1f : 0.5f);
		IlluminateSprite.gameObject.SetActive(theShrineType == ShrineType.Illuminate);
		sliceCD -= Time.deltaTime;
		SliceSprite.color = Color.white * ((sliceCD <= 0f) ? 1f : 0.5f);
		SliceSprite.gameObject.SetActive(theShrineType == ShrineType.Slice);
		if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) && gameObject != null)
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
			if (raycastHit2D.collider != null && raycastHit2D.collider.gameObject != null)
			{
				if (Input.GetMouseButtonDown(0) && raycastHit2D.collider.gameObject == gameObject)
				{
					theShrineType++;
					if (theShrineType == (ShrineType)4)
					{
						theShrineType = ShrineType.Slice;
					}
					return;
				}
				if (Input.GetMouseButtonDown(1))
				{
					if (raycastHit2D.collider.transform.gameObject != gameObject)
					{
						return;
					}
					if (executeCD <= 0f && theShrineType == ShrineType.Execute)
					{
						int num = Sacrifice();
						if (num > 0)
						{
							AcceptParticle.Emit(100);
						}
						else
						{
							DeclineParticle.Emit(100);
						}
						if (num <= 0)
						{
							return;
						}
						executeCD = 5f;
						Execute(num);
					}
					if (illuminateCD <= 0f && theShrineType == ShrineType.Illuminate)
					{
						int num2 = Sacrifice();
						if (num2 > 0)
						{
							AcceptParticle.Emit(100);
						}
						else
						{
							DeclineParticle.Emit(100);
						}
						if (num2 <= 0)
						{
							return;
						}
						illuminateCD = 5f;
						Illuminate(num2);
					}
					if (healCD <= 0f && theShrineType == ShrineType.Heal)
					{
						int num3 = Sacrifice();
						if (num3 > 0)
						{
							AcceptParticle.Emit(100);
						}
						else
						{
							DeclineParticle.Emit(100);
						}
						if (num3 <= 0)
						{
							return;
						}
						healCD = 5f;
						Heal(num3);
					}
					if (sliceCD <= 0f && theShrineType == ShrineType.Slice)
					{
						int num4 = Sacrifice();
						if (num4 > 0)
						{
							AcceptParticle.Emit(100);
						}
						else
						{
							DeclineParticle.Emit(100);
						}
						if (num4 <= 0)
						{
							return;
						}
						sliceCD = 5f;
						Slice(num4);
					}
				}
			}
		}
		auraDamageCD -= Time.deltaTime;
		if (auraDamageCD <= 0f)
		{
			auraDamageCD = 0.5f;
			Vector3 position = ((Component)(object)plant).transform.position;
			Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y + 0.8f), 1.3f);
			foreach (Collider2D collider2D in array)
			{
				Zombie val = ((collider2D != null) ? collider2D.gameObject.GetComponent<Zombie>() : null);
				if ((UnityEngine.Object)(object)val != null && (val.theZombieRow == ((Plant)plant).thePlantRow || val.theZombieRow == ((Plant)plant).thePlantRow + 1 || val.theZombieRow == ((Plant)plant).thePlantRow - 1))
				{
					val.TakeDamage((DamageType)0, 200, (PlantType)(-1));
				}
			}
		}
		scream.emission.enabled = screamLength > 0f;
		screamLength -= Time.deltaTime;
		if (screamLength > 0f)
		{
			screamCountdown -= Time.deltaTime;
			if (screamCountdown < 0f)
			{
				screamCountdown = 0.1f;
				foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
				{
					MethodInfo method = typeof(Zombie).GetMethod("KnockBack", new Type[2]
					{
						typeof(float),
						typeof(int)
					});
					if (method != null)
					{
						method.Invoke(allZombie, new object[2] { 0.4f, 1 });
					}
					allZombie.SetCold(4f, 1, false);
					allZombie.TakeDamage((DamageType)0, 20, (PlantType)(-1));
				}
			}
		}
		domainLength -= Time.deltaTime;
		slashes.emission.enabled = domainLength > 0f;
		domainDamageCD -= Time.deltaTime;
		if (!(domainDamageCD <= 0f) || !(domainLength > 0f))
		{
			return;
		}
		domainDamageCD = 0.1f;
		foreach (Zombie allZombie2 in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie2 != null)
			{
				allZombie2.TakeDamage((DamageType)0, 10 * domainAmplifier, (PlantType)(-1));
			}
		}
	}
}
