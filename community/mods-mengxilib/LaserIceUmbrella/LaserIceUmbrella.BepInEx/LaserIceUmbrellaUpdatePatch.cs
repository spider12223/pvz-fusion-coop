using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace LaserIceUmbrella.BepInEx;

public static class LaserIceUmbrellaUpdatePatch
{
	public static void Postfix(Plant __instance)
	{
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		List<Plant> list = new List<Plant>();
		try
		{
			Il2CppArrayBase<Plant> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
			if (componentsInChildren != null)
			{
				foreach (Plant item in componentsInChildren)
				{
					if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject != null && ((Component)(object)item).gameObject.activeInHierarchy && (int)item.thePlantType == 816 && item.thePlantHealth > 0)
					{
						list.Add(item);
					}
				}
			}
		}
		catch
		{
			return;
		}
		if (list.Count == 0)
		{
			return;
		}
		float time = Time.time;
		if (((UnityEngine.Object)(object)LaserIceUmbrellaData.MainOutputUmbrella == null || !((Component)(object)LaserIceUmbrellaData.MainOutputUmbrella).gameObject.activeInHierarchy || LaserIceUmbrellaData.MainOutputUmbrella.thePlantHealth <= 0 || time - LaserIceUmbrellaData.LastMainOutputSelectionTime >= 5f) && list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			LaserIceUmbrellaData.MainOutputUmbrella = list[index];
			LaserIceUmbrellaData.LastMainOutputSelectionTime = time;
		}
		if ((UnityEngine.Object)(object)LaserIceUmbrellaData.MainOutputUmbrella == null || LaserIceUmbrellaData.MainOutputUmbrella.thePlantHealth <= 0)
		{
			return;
		}
		Plant mainOutputUmbrella = LaserIceUmbrellaData.MainOutputUmbrella;
		int count = list.Count;
		try
		{
			if (time - LaserIceUmbrellaData.LastPlantHealTime >= 1f)
			{
				LaserIceUmbrellaData.LastPlantHealTime = time;
				List<Plant> list2 = new List<Plant>();
				Il2CppArrayBase<Plant> componentsInChildren2 = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
				if (componentsInChildren2 != null)
				{
					foreach (Plant item2 in componentsInChildren2)
					{
						if ((UnityEngine.Object)(object)item2 != null && ((Component)(object)item2).gameObject != null && ((Component)(object)item2).gameObject.activeInHierarchy && item2.thePlantHealth > 0 && !item2.isCrashed)
						{
							list2.Add(item2);
						}
					}
				}
				if (list2.Count > 0 && (UnityEngine.Object)(object)mainOutputUmbrella != null)
				{
					int num = Math.Min(5, list2.Count);
					for (int i = 0; i < num; i++)
					{
						int index2 = UnityEngine.Random.Range(0, list2.Count);
						Plant val = list2[index2];
						list2.RemoveAt(index2);
						if ((UnityEngine.Object)(object)val == null)
						{
							continue;
						}
						try
						{
							val.Recover(1200f, (DamageType)0, false, false);
							val.UpdateText();
						}
						catch
						{
						}
						try
						{
							Vector3 position = ((Component)(object)mainOutputUmbrella).transform.position;
							Vector3 position2 = ((Component)(object)val).transform.position;
							GameObject gameObject = new GameObject("LaserIceUmbrella_HealLine");
							LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
							lineRenderer.startWidth = 0.04f;
							lineRenderer.endWidth = 0.04f;
							Color color = new Color(0.678f, 0.847f, 0.902f, 1f);
							try
							{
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
								lineRenderer.material.color = color;
							}
							lineRenderer.positionCount = 2;
							lineRenderer.useWorldSpace = true;
							lineRenderer.SetPosition(0, new Vector3(position.x, position.y + 0.9f, -1f));
							lineRenderer.SetPosition(1, new Vector3(position2.x, position2.y + 0.9f, -1f));
							lineRenderer.sortingOrder = 1500;
							lineRenderer.sortingLayerName = "Default";
							UnityEngine.Object.Destroy(gameObject, 0.25f);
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
		try
		{
			if (time - LaserIceUmbrellaData.LastZombieEffectTime >= 1f)
			{
				LaserIceUmbrellaData.LastZombieEffectTime = time;
				List<Zombie> list3 = new List<Zombie>();
				Il2CppArrayBase<Zombie> componentsInChildren3 = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
				if (componentsInChildren3 != null)
				{
					foreach (Zombie item3 in componentsInChildren3)
					{
						if ((UnityEngine.Object)(object)item3 != null && ((Component)(object)item3).gameObject != null && ((Component)(object)item3).gameObject.activeInHierarchy && item3.theHealth > 0 && !item3.beforeDying && !item3.isMindControlled)
						{
							list3.Add(item3);
						}
					}
				}
				if (list3.Count > 0 && (UnityEngine.Object)(object)mainOutputUmbrella != null)
				{
					list3.Sort((Zombie a, Zombie b) => (!((UnityEngine.Object)(object)a == null) && !((UnityEngine.Object)(object)b == null) && !(((Component)(object)a).transform == null) && !(((Component)(object)b).transform == null)) ? ((Component)(object)a).transform.position.x.CompareTo(((Component)(object)b).transform.position.x) : 0);
					int num2 = Math.Min(10, list3.Count);
					for (int num3 = 0; num3 < num2; num3++)
					{
						Zombie val2 = list3[num3];
						if ((UnityEngine.Object)(object)val2 == null)
						{
							continue;
						}
						try
						{
							try
							{
								val2.SetPortaled(1.5f);
							}
							catch
							{
							}
							try
							{
								val2.AddfreezeLevel(100, 0);
							}
							catch
							{
							}
							try
							{
								int num4 = 300 * count;
								if (!Lawnf.InLandStatus(val2.theStatus))
								{
									num4 = 900 * count;
								}
								val2.BodyTakeDamage(num4);
							}
							catch
							{
							}
							try
							{
								Vector3 position3 = ((Component)(object)val2).transform.position;
								int theZombieRow = val2.theZombieRow;
								CreateBullet component = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
								if ((UnityEngine.Object)(object)component != null)
								{
									float x = position3.x;
									float num5 = position3.y + 8f;
									Bullet val3 = component.SetBullet(x, num5, theZombieRow, (BulletType)176, (BulletMoveWay)8, false);
									if ((UnityEngine.Object)(object)val3 != null)
									{
										val3.Damage = 300 * count;
										val3.velocity = new Vector2(0f, val3.velocity.y);
										val3.velocity = new Vector2(val3.velocity.x, -3f);
										val3.acceleration = new Vector2(val3.acceleration.x, -9.8f);
										if ((UnityEngine.Object)(object)mainOutputUmbrella != null)
										{
											val3.from = mainOutputUmbrella;
										}
									}
								}
							}
							catch
							{
							}
							try
							{
								Vector3 position4 = ((Component)(object)mainOutputUmbrella).transform.position;
								Vector3 position5 = ((Component)(object)val2).transform.position;
								GameObject gameObject2 = new GameObject("LaserIceUmbrella_ZombieLine");
								LineRenderer lineRenderer2 = gameObject2.AddComponent<LineRenderer>();
								lineRenderer2.startWidth = 0.04f;
								lineRenderer2.endWidth = 0.04f;
								Color color2 = new Color(0f, 0f, 0.545f, 1f);
								try
								{
									Shader shader3 = Shader.Find("Unlit/Color");
									if (shader3 != null)
									{
										lineRenderer2.material = new Material(shader3);
										lineRenderer2.material.color = color2;
									}
									else
									{
										Shader shader4 = Shader.Find("Sprites/Default");
										if (shader4 != null)
										{
											lineRenderer2.material = new Material(shader4);
											lineRenderer2.material.color = color2;
										}
										else
										{
											lineRenderer2.material = new Material(Shader.Find("Standard"));
											lineRenderer2.material.color = color2;
										}
									}
								}
								catch
								{
									lineRenderer2.material = new Material(Shader.Find("Standard"));
									lineRenderer2.material.color = color2;
								}
								lineRenderer2.positionCount = 2;
								lineRenderer2.useWorldSpace = true;
								lineRenderer2.SetPosition(0, new Vector3(position4.x, position4.y + 0.9f, -1f));
								lineRenderer2.SetPosition(1, new Vector3(position5.x, position5.y + 0.9f, -1f));
								lineRenderer2.sortingOrder = 1500;
								lineRenderer2.sortingLayerName = "Default";
								UnityEngine.Object.Destroy(gameObject2, 0.25f);
							}
							catch
							{
							}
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
		try
		{
			if (!(time - LaserIceUmbrellaData.LastNebulaSummonTime >= 15f))
			{
				return;
			}
			LaserIceUmbrellaData.LastNebulaSummonTime = time;
			try
			{
				Assembly assembly = typeof(Plant).Assembly;
				Type type = assembly.GetType("UltimateWinterMelon");
				Type type2 = assembly.GetType("UltimateWinterCloud");
				if (type2 == null)
				{
					Debug.LogWarning("[LaserIceUmbrella] 未找到 UltimateWinterCloud 类型");
					return;
				}
				PropertyInfo property = type2.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					object value = property.GetValue(null);
					bool flag = value == null;
					if (!flag)
					{
						UnityEngine.Object obj14 = value as UnityEngine.Object;
						if (obj14 != null)
						{
							flag = obj14 == null;
						}
					}
					if (!flag)
					{
						return;
					}
				}
				Plant val4 = null;
				if (type != null)
				{
					Il2CppArrayBase<Plant> componentsInChildren4 = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
					if (componentsInChildren4 != null)
					{
						foreach (Plant item4 in componentsInChildren4)
						{
							if ((UnityEngine.Object)(object)item4 != null && ((Component)(object)item4).gameObject != null && ((Component)(object)item4).gameObject.activeInHierarchy && item4.thePlantHealth > 0 && ((object)item4).GetType() == type)
							{
								val4 = item4;
								break;
							}
						}
					}
				}
				if ((UnityEngine.Object)(object)val4 != null && type != null)
				{
					MethodInfo method = type.GetMethod("AnimSummon", BindingFlags.Instance | BindingFlags.Public);
					if (method != null)
					{
						method.Invoke(val4, null);
						Debug.Log("[LaserIceUmbrella] 通过 UltimateWinterMelon 成功召唤星云");
						return;
					}
				}
				MethodInfo method2 = type2.GetMethod("SetCloud", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(bool) }, null);
				if (method2 != null)
				{
					try
					{
						method2.Invoke(null, new object[1] { false });
						Debug.Log("[LaserIceUmbrella] 尝试通过 SetCloud 召唤星云");
						return;
					}
					catch (Exception ex)
					{
						Debug.LogWarning("[LaserIceUmbrella] SetCloud 调用失败（可能是 prefab 不存在）: " + ex.Message);
						try
						{
							if (Resources.Load<GameObject>("Plants/Melonpult/UltimateWinterMelon/UltimateWinterCloud") != null)
							{
								method2.Invoke(null, new object[1] { false });
								Debug.Log("[LaserIceUmbrella] 找到 prefab 后成功召唤星云");
							}
							else
							{
								Debug.LogWarning("[LaserIceUmbrella] 未找到星云 prefab: Plants/Melonpult/UltimateWinterMelon/UltimateWinterCloud");
							}
							return;
						}
						catch (Exception ex2)
						{
							Debug.LogWarning("[LaserIceUmbrella] 加载 prefab 失败: " + ex2.Message);
							return;
						}
					}
				}
				Debug.LogWarning("[LaserIceUmbrella] 未找到 SetCloud 方法");
			}
			catch (Exception ex3)
			{
				Debug.LogWarning("[LaserIceUmbrella] 召唤星云失败: " + ex3.Message + "\n" + ex3.StackTrace);
			}
		}
		catch
		{
		}
	}
}
