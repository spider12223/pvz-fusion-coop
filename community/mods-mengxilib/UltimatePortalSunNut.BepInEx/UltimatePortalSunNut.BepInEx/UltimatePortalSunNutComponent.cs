using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

public class UltimatePortalSunNutComponent : MonoBehaviour
{
	private Mouse _cachedMouse;

	private const float MouseRefreshInterval = 2f;

	private float _mouseRefreshTimer;

	public float recoverTimer;

	public float restoreTimer;

	public int restoreCount;

	private static readonly Dictionary<int, float> LastClickTime = new Dictionary<int, float>();

	public static int PlantID => 5087;

	public UltimatePortalNut plant => gameObject.GetComponent<UltimatePortalNut>();

	public UltimatePortalSunNutComponent(nint ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
	}

	public void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UltimatePortalNut val = plant;
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5087 || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			recoverTimer += Time.deltaTime;
			if (recoverTimer >= 30f)
			{
				recoverTimer = 0f;
				((Plant)val).Recover(16000f, (DamageType)0, true, false);
			}
			if (restoreTimer > 0f)
			{
				restoreTimer -= Time.deltaTime;
				if (restoreTimer <= 0f)
				{
					restoreTimer = 0f;
				}
			}
		}
		catch (Exception ex)
		{
			if (Core.Instance != null)
			{
				Core.Instance.Log.LogError("[UltimatePortalSunNut] UltimatePortalSunNutComponent.Update 失败: " + ex.Message);
			}
		}
	}

	private Mouse GetMouseCached()
	{
		_mouseRefreshTimer -= Time.deltaTime;
		if (((UnityEngine.Object)(object)_cachedMouse == null || !(UnityEngine.Object)(object)_cachedMouse) && _mouseRefreshTimer <= 0f)
		{
			_cachedMouse = UnityEngine.Object.FindObjectOfType<Mouse>();
			_mouseRefreshTimer = 2f;
		}
		return _cachedMouse;
	}

	public static bool TryClickSummon(UltimatePortalNut plant, Mouse mouse)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).isCrashed || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return true;
		}
		if ((int)((Plant)plant).thePlantType != 5087)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)mouse != null && ((UnityEngine.Object)(object)mouse.theCardOnMouse != null || mouse.theItemOnMouse != null || (int)mouse.thePlantTypeOnMouse >= 0 || (UnityEngine.Object)(object)mouse.thePlantOnGlove != null || (UnityEngine.Object)(object)mouse.theGardenPlantOnGlove != null || (UnityEngine.Object)(object)mouse.cannonPlant != null))
		{
			return true;
		}
		float unscaledTime = Time.unscaledTime;
		int instanceID = ((UnityEngine.Object)(object)plant).GetInstanceID();
		if (LastClickTime.TryGetValue(instanceID, out var value) && unscaledTime - value < 0.15f)
		{
			return true;
		}
		Board board = ((Entity)plant).board;
		if ((UnityEngine.Object)(object)board == null || board.theSun < 500)
		{
			return true;
		}
		LastClickTime[instanceID] = unscaledTime;
		board.UseSun(500f);
		SummonAndRecover((Plant)(object)plant);
		return true;
	}

	private void OnMouseDown()
	{
		try
		{
			TryClickSummon(plant, GetMouseCached());
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] OnMouseDown 处理失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public static void SummonAndRecover(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.isCrashed || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		try
		{
			if (Core.BigPortalSunNutPrefab == null)
			{
				Core.Instance?.Log.LogWarning("[UltimatePortalSunNut] BigPortalSunNutPrefab 未加载，无法生成保龄球");
				return;
			}
			Board board = ((Entity)plant).board;
			Mouse val = UnityEngine.Object.FindObjectOfType<Mouse>();
			int num = plant.thePlantColumn + 1;
			int thePlantRow = plant.thePlantRow;
			float x = ((Component)(object)plant).transform.position.x + 1f;
			float y = ((Component)(object)plant).transform.position.y + 0.4f;
			if ((UnityEngine.Object)(object)val != null)
			{
				x = val.GetBoxXFromColumn(num);
				y = ((Component)(object)plant).transform.position.y + 0.4f;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(Core.BigPortalSunNutPrefab, new Vector3(x, y, 0f), Quaternion.identity, ((Component)(object)board).transform);
			if (!(gameObject != null))
			{
				return;
			}
			Plant component = gameObject.GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component != null)
			{
				component.thePlantColumn = num;
				component.thePlantRow = thePlantRow;
				((Entity)component).board = board;
				component.attackDamage = 1800;
			}
			if ((UnityEngine.Object)(object)component != null && ((Entity)component).axis != null)
			{
				Vector3 position = ((Entity)component).axis.position;
				ParticleManager instance = ParticleManager.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					instance.SetParticle((ParticleType)11, new Vector2(position.x, position.y + 0.5f), component.thePlantRow, true, 0f);
				}
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log = instance2.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] SummonAndRecover错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public static UltimatePortalSunNutComponent GetState(UltimatePortalNut plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		UltimatePortalSunNutComponent ultimatePortalSunNutComponent = ((Component)(object)plant).GetComponent<UltimatePortalSunNutComponent>();
		if (ultimatePortalSunNutComponent == null)
		{
			ultimatePortalSunNutComponent = ((Component)(object)plant).GetOrAddComponent<UltimatePortalSunNutComponent>();
		}
		return ultimatePortalSunNutComponent;
	}

	public void Revive(UltimatePortalNut plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		((Plant)plant).Recover((float)((Plant)plant).thePlantMaxHealth, (DamageType)0, true, false);
		((Plant)plant).UpdateText();
		((Plant)plant).ReplaceSprite();
		((Plant)plant).flashCountDown = 2f;
		if (((Entity)plant).axis != null)
		{
			ParticleManager instance = ParticleManager.Instance;
			if (instance != null)
			{
				instance.SetParticle((ParticleType)11, new Vector2(((Entity)plant).axis.position.x, ((Entity)plant).axis.position.y + 0.5f), ((Plant)plant).thePlantRow, true, 0f);
			}
		}
	}
}
