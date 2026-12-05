using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Plant), "PlantUpdate")]
public static class FireflyUmbrellaUpdatePatch
{
	private static bool IsFireflyPlant(Plant p)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p == null)
		{
			return false;
		}
		try
		{
			return (int)p.thePlantType == 573;
		}
		catch
		{
			return false;
		}
	}

	public static bool Prefix(Plant __instance)
	{
		if (!IsFireflyPlant(__instance))
		{
			return true;
		}
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			if (((Component)(object)__instance).gameObject == null || !((Component)(object)__instance).gameObject.activeInHierarchy)
			{
				return false;
			}
			if (__instance.thePlantHealth <= 0)
			{
				return false;
			}
			if (((Component)(object)__instance).transform == null)
			{
				return false;
			}
			if (((Entity)__instance).axis == null)
			{
				try
				{
					Transform transform = ((Component)(object)__instance).transform.Find("axis");
					if (transform == null)
					{
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
					else
					{
						((Entity)__instance).axis = transform;
					}
				}
				catch
				{
					((Entity)__instance).axis = ((Component)(object)__instance).transform;
				}
			}
			if (((Entity)__instance).axis == null)
			{
				return false;
			}
			Umbrellaleaf val = (Umbrellaleaf)(object)((__instance is Umbrellaleaf) ? __instance : null);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				try
				{
					float time = Time.time;
					if (!FireflyUmbrellaData.LastAutoBlockTime.ContainsKey(val) || time - FireflyUmbrellaData.LastAutoBlockTime[val] >= FireflyUmbrellaData.AutoBlockCooldown)
					{
						bool flag = false;
						Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
						if (componentsInChildren != null)
						{
							foreach (Zombie item in componentsInChildren)
							{
								if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject != null && ((Component)(object)item).gameObject.activeInHierarchy && item.theZombieRow == __instance.thePlantRow && !item.isMindControlled)
								{
									float num = ((Component)(object)item).transform.position.x - ((Entity)__instance).axis.position.x;
									if (num > 0f && num < 0.3f)
									{
										flag = true;
										break;
									}
								}
							}
						}
						if (flag)
						{
							try
							{
								if (__instance.thePlantHealth > 10)
								{
									__instance.thePlantHealth -= 10;
									__instance.UpdateText();
								}
								try
								{
									System.Type type = System.Type.GetType("UnityEngine.Animator, UnityEngine.AnimationModule");
									if (type != null)
									{
										MethodInfo method = typeof(GameObject).GetMethod("GetComponent", new System.Type[0]);
										if (method != null)
										{
											object obj2 = method.MakeGenericMethod(type).Invoke(((Component)(object)val).gameObject, null);
											if (obj2 != null)
											{
												MethodInfo method2 = type.GetMethod("SetTrigger", new System.Type[1] { typeof(string) });
												if (method2 != null)
												{
													method2.Invoke(obj2, new object[1] { "block" });
												}
											}
										}
									}
								}
								catch
								{
								}
								try
								{
									FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
									if (field != null && !(field.GetValue(val) is SortingGroup))
									{
										SortingGroup sortingGroup = ((Component)(object)val).gameObject.GetComponent<SortingGroup>();
										if (sortingGroup == null)
										{
											try
											{
												sortingGroup = ((Component)(object)val).gameObject.AddComponent<SortingGroup>();
											}
											catch
											{
												sortingGroup = ((Component)(object)val).gameObject.GetComponent<SortingGroup>();
											}
										}
										if (sortingGroup != null)
										{
											try
											{
												field.SetValue(val, sortingGroup);
											}
											catch
											{
											}
										}
									}
									MethodInfo method3 = typeof(Umbrellaleaf).GetMethod("Block", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
									if (method3 != null)
									{
										try
										{
											object obj6 = null;
											method3.Invoke(val, new object[1] { obj6 });
										}
										catch
										{
											MethodInfo method4 = typeof(Umbrellaleaf).GetMethod("BlockStart", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
											if (method4 != null)
											{
												try
												{
													method4.Invoke(val, null);
												}
												catch
												{
												}
											}
										}
									}
									else
									{
										MethodInfo method5 = typeof(Umbrellaleaf).GetMethod("BlockStart", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
										if (method5 != null)
										{
											try
											{
												method5.Invoke(val, null);
											}
											catch
											{
											}
										}
									}
								}
								catch
								{
								}
								FireflyUmbrellaData.LastAutoBlockTime[val] = time;
							}
							catch
							{
							}
						}
					}
				}
				catch
				{
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void Postfix(Plant __instance)
	{
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Invalid comparison between Unknown and I4
		if (!IsFireflyPlant(__instance) || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Core.UpdateTrackedRedLines(__instance);
		}
		catch
		{
		}
		try
		{
			if (__instance.invincible)
			{
				__instance.invincible = false;
			}
		}
		catch
		{
		}
		try
		{
			if (__instance.thePlantHealth <= 0)
			{
				try
				{
					__instance.Die((Plant.DieReason)0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (__instance.thePlantMaxHealth != 4000)
			{
				__instance.thePlantMaxHealth = 4000;
			}
			if (__instance.thePlantHealth > __instance.thePlantMaxHealth)
			{
				__instance.thePlantHealth = __instance.thePlantMaxHealth;
			}
		}
		catch
		{
		}
		Umbrellaleaf val = (Umbrellaleaf)(object)((__instance is Umbrellaleaf) ? __instance : null);
		if ((UnityEngine.Object)(object)val != null)
		{
			try
			{
				FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null && !(field.GetValue(val) is SortingGroup))
				{
					SortingGroup sortingGroup = ((Component)(object)__instance).gameObject.GetComponent<SortingGroup>();
					if (sortingGroup == null)
					{
						sortingGroup = ((Component)(object)__instance).gameObject.AddComponent<SortingGroup>();
					}
					if (sortingGroup != null)
					{
						try
						{
							field.SetValue(val, sortingGroup);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
		}
		if ((UnityEngine.Object)(object)Board.Instance == null || __instance.thePlantHealth <= 0 || ((Component)(object)__instance).gameObject == null || !((Component)(object)__instance).gameObject.activeInHierarchy)
		{
			return;
		}
		try
		{
			float time = Time.time;
			float num = FireflyUmbrellaData.RandomRedHeatCooldown;
			try
			{
				if (Core.Buff2 >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
				{
					num = 0.5f;
				}
			}
			catch
			{
			}
			if (!FireflyUmbrellaData.LastRandomRedHeatTime.ContainsKey(__instance) || time - FireflyUmbrellaData.LastRandomRedHeatTime[__instance] >= num)
			{
				List<Zombie> list = new List<Zombie>();
				Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
				if (componentsInChildren != null)
				{
					foreach (Zombie item in componentsInChildren)
					{
						if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject != null && ((Component)(object)item).gameObject.activeInHierarchy && item.theHealth > 0 && !item.isMindControlled)
						{
							list.Add(item);
						}
					}
				}
				if (list.Count > 0)
				{
					int num2 = Mathf.Min(4, list.Count);
					List<Zombie> list2 = new List<Zombie>();
					List<Zombie> list3 = new List<Zombie>(list);
					for (int i = 0; i < num2; i++)
					{
						if (list3.Count <= 0)
						{
							break;
						}
						int index = UnityEngine.Random.Range(0, list3.Count);
						list2.Add(list3[index]);
						list3.RemoveAt(index);
					}
					int num3 = 0;
					foreach (Zombie item2 in list2)
					{
						if ((UnityEngine.Object)(object)item2 != null)
						{
							try
							{
								try
								{
									Core.BindRedLineToTarget(__instance, item2, num3);
								}
								catch
								{
								}
								try
								{
									item2.SetJalaed();
								}
								catch
								{
								}
								try
								{
									DealTrueDamageToZombie(__instance, item2, 1800);
								}
								catch
								{
								}
								try
								{
									Vector3 position = ((Component)(object)item2).transform.position;
									int theZombieRow = item2.theZombieRow;
									if ((UnityEngine.Object)(object)Board.Instance != null)
									{
										try
										{
											Board.Instance.boardAction.CreateCherryExplode((Vector2)position, theZombieRow, (CherryBombType)2, 0, __instance.thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
										}
										catch
										{
											try
											{
												global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(2, position, theZombieRow, true);
											}
											catch
											{
											}
										}
									}
									try
									{
										GameAPP.PlaySound(40, 0.2f, 1f);
									}
									catch
									{
									}
								}
								catch
								{
								}
							}
							catch
							{
							}
						}
						num3++;
					}
					try
					{
						if (__instance.thePlantHealth > 10)
						{
							__instance.thePlantHealth -= 10;
							__instance.UpdateText();
						}
						else if (__instance.thePlantHealth > 0)
						{
							__instance.thePlantHealth = 0;
							__instance.UpdateText();
							try
							{
								__instance.Die((Plant.DieReason)0);
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					try
					{
						bool flag = false;
						try
						{
							if (Core.Buff1 >= 0)
							{
								flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff1);
							}
						}
						catch
						{
							flag = false;
						}
						if (!flag)
						{
							flag = UnityEngine.Random.Range(0f, 100f) < 10f;
						}
						if (flag)
						{
							try
							{
								if ((UnityEngine.Object)(object)Board.Instance != null)
								{
									try
									{
										Board instance = Board.Instance;
										if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) != null)
										{
											foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
											{
												if ((UnityEngine.Object)(object)allZombie != null && ((Component)(object)allZombie).gameObject != null && ((Component)(object)allZombie).gameObject.activeInHierarchy && allZombie.theHealth > 0 && !allZombie.isMindControlled && !allZombie.beforeDying)
												{
													try
													{
														DealTrueDamageToZombie(__instance, allZombie, 1800);
													}
													catch
													{
													}
												}
											}
										}
									}
									catch
									{
									}
									Board instance2 = Board.Instance;
									int num4 = (((UnityEngine.Object)(object)instance2 != null) ? instance2.rowNum : 0);
									int num5 = 0;
									bool flag2 = false;
									try
									{
										for (int j = 0; j < num4; j++)
										{
											Board.Instance.boardAction.CreateFireLine(j, num5, false, false, true, (Il2CppSystem.Action<Zombie>)null, __instance.thePlantType);
										}
										flag2 = true;
									}
									catch
									{
										flag2 = false;
									}
									if (!flag2)
									{
										for (int k = 0; k < num4; k++)
										{
											try
											{
												if ((UnityEngine.Object)(object)Board.Instance != null)
												{
													Vector2 vector = new Vector2(Lawnf.GetBoxXFromColumn(4), Lawnf.GetBoxYFromRow(k, 5));
													global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(11, (Vector3)vector, k, true);
												}
											}
											catch
											{
											}
										}
									}
									try
									{
										Board instance3 = Board.Instance;
										if ((((UnityEngine.Object)(object)instance3 != null) ? instance3.zombieArray : null) != null)
										{
											foreach (Zombie allZombie2 in Lawnf.GetAllZombies(false))
											{
												if ((UnityEngine.Object)(object)allZombie2 != null)
												{
													allZombie2.SetJalaed();
												}
											}
										}
									}
									catch
									{
									}
									try
									{
										GameAPP.PlaySound(95, 0.8f, 1f);
									}
									catch
									{
									}
								}
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					FireflyUmbrellaData.LastRandomRedHeatTime[__instance] = time;
				}
			}
			try
			{
				if (FireflyUmbrellaData.LastHealTime.ContainsKey(__instance) && !(time - FireflyUmbrellaData.LastHealTime[__instance] >= FireflyUmbrellaData.HealCooldown))
				{
					return;
				}
				List<Plant> list4 = new List<Plant>();
				Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
				if ((UnityEngine.Object)(object)Board.Instance != null && allPlantsSafe != null && allPlantsSafe.Length != 0)
				{
					Plant[] array = allPlantsSafe;
					foreach (Plant val2 in array)
					{
						if ((UnityEngine.Object)(object)val2 != null && ((Component)(object)val2).gameObject != null && ((Component)(object)val2).gameObject.activeInHierarchy && (UnityEngine.Object)(object)val2 != (UnityEngine.Object)(object)__instance && (int)val2.thePlantType != 573 && val2.thePlantHealth > 0 && val2.thePlantHealth < val2.thePlantMaxHealth)
						{
							list4.Add(val2);
						}
					}
				}
				if (list4.Count <= 0)
				{
					return;
				}
				int num6 = Mathf.Min(4, list4.Count);
				List<Plant> list5 = new List<Plant>();
				List<Plant> list6 = new List<Plant>(list4);
				for (int m = 0; m < num6; m++)
				{
					if (list6.Count <= 0)
					{
						break;
					}
					int index2 = UnityEngine.Random.Range(0, list6.Count);
					list5.Add(list6[index2]);
					list6.RemoveAt(index2);
				}
				foreach (Plant item3 in list5)
				{
					if (!((UnityEngine.Object)(object)item3 != null))
					{
						continue;
					}
					try
					{
						try
						{
							Vector3 position2 = ((Component)(object)__instance).transform.position;
							Vector3 position3 = ((Component)(object)item3).transform.position;
							GameObject gameObject = new GameObject("BlueLineEffect");
							LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
							lineRenderer.startWidth = 0.05f;
							lineRenderer.endWidth = 0.05f;
							try
							{
								Color color = new Color(0.678f, 0.847f, 0.902f, 1f);
								Shader shader = Shader.Find("Unlit/Color");
								if (shader != null)
								{
									lineRenderer.material = new Material(shader);
									lineRenderer.material.color = color;
								}
								else
								{
									Shader shader2 = Shader.Find("Sprites/Default");
									if (shader2 != null)
									{
										lineRenderer.material = new Material(shader2);
										lineRenderer.material.color = color;
									}
									else
									{
										lineRenderer.material = new Material(Shader.Find("Standard"));
										lineRenderer.material.color = color;
									}
								}
							}
							catch
							{
								lineRenderer.material = new Material(Shader.Find("Standard"));
								lineRenderer.material.color = new Color(0.678f, 0.847f, 0.902f, 1f);
							}
							lineRenderer.positionCount = 2;
							lineRenderer.useWorldSpace = true;
							lineRenderer.SetPosition(0, new Vector3(position2.x, position2.y + 0.9f, -1f));
							lineRenderer.SetPosition(1, new Vector3(position3.x, position3.y + 0.9f, -1f));
							lineRenderer.sortingOrder = 1000;
							lineRenderer.sortingLayerName = "Default";
							UnityEngine.Object.Destroy(gameObject, 0.3f);
						}
						catch
						{
						}
						try
						{
							if (item3.thePlantHealth <= 0 || item3.thePlantMaxHealth <= 0)
							{
								continue;
							}
							int num7 = 2000;
							try
							{
								if (Core.Buff2 >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2))
								{
									num7 = 6000;
								}
							}
							catch
							{
							}
							int thePlantHealth = Mathf.Min(item3.thePlantHealth + num7, item3.thePlantMaxHealth);
							item3.thePlantHealth = thePlantHealth;
							item3.UpdateText();
						}
						catch
						{
						}
					}
					catch
					{
					}
				}
				FireflyUmbrellaData.LastHealTime[__instance] = time;
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private static void DealTrueDamageToZombie(Plant attacker, Zombie zombie, int damage)
	{
		if ((UnityEngine.Object)(object)zombie == null || damage <= 0 || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)((Entity)zombie).board == null || ((Component)(object)zombie).gameObject == null || !((Component)(object)zombie).gameObject.activeInHierarchy || zombie.beforeDying || zombie.theHealth <= 0)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		try
		{
			int num = (int)(zombie.theHealth - damage);
			zombie.theHealth = num;
			try
			{
				zombie.UpdateHealthText();
			}
			catch
			{
			}
			if (num <= 0)
			{
				try
				{
					zombie.theFirstArmorHealth = 0;
				}
				catch
				{
				}
				try
				{
					zombie.Die(0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
