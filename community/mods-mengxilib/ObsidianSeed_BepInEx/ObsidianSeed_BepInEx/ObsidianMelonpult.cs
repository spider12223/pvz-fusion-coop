using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ObsidianSeed_BepInEx;

public class ObsidianMelonpult : MonoBehaviour
{
	private float seedTimer;

	private const float SEED_INTERVAL = 30f;

	private const float SEED_INTERVAL_BUFFED = 10f;

	public static int Buff { get; set; } = -1;

	public WinterMelon plant => gameObject.GetComponent<WinterMelon>();

	public ObsidianMelonpult()
		: base(ClassInjector.DerivedConstructorPointer<ObsidianMelonpult>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ObsidianMelonpult(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		WinterMelon component = gameObject.GetComponent<WinterMelon>();
		if ((UnityEngine.Object)(object)component != null)
		{
			((Plant)component).shoot = ((Component)(object)component).gameObject.transform.FindChild("Shoot");
		}
		Debug.Log("黑曜石西瓜植物BepInEx版本: ObsidianMelonpult组件已启动");
	}

	public void Update()
	{
		float num = 30f;
		if (Buff != -1 && Lawnf.TravelAdvanced((AdvBuff)Buff))
		{
			num = 10f;
		}
		seedTimer += Time.deltaTime;
		if (seedTimer >= num)
		{
			seedTimer = 0f;
			GenerateSeedInFront();
		}
	}

	public Bullet AnimShooting()
	{
		Debug.Log("黑曜石西瓜植物BepInEx版本: AnimShooting方法被调用");
		WinterMelon component = gameObject.GetComponent<WinterMelon>();
		if ((UnityEngine.Object)(object)component == null)
		{
			Debug.Log("黑曜石西瓜植物BepInEx版本: 植物组件为空");
			return null;
		}
		Debug.Log("黑曜石西瓜植物BepInEx版本: 开始创建子弹");
		Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)component).shoot.position.x + 0.1f, ((Plant)component).shoot.position.y, ((Plant)component).thePlantRow, (BulletType)225, (BulletMoveWay)0, false);
		if ((UnityEngine.Object)(object)val != null)
		{
			val.Damage = ((Plant)component).attackDamage;
			val.from = (Plant)(object)component;
			Debug.Log($"黑曜石西瓜植物BepInEx版本: 创建子弹成功，伤害: {val.Damage}, 来源: {val.from}");
		}
		else
		{
			Debug.Log("黑曜石西瓜植物BepInEx版本: 创建子弹失败");
		}
		return val;
	}

	private void GenerateSeedInFront()
	{
		try
		{
			WinterMelon component = gameObject.GetComponent<WinterMelon>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			int num;
			string text;
			if (Buff != -1)
			{
				num = (Lawnf.TravelAdvanced((AdvBuff)Buff) ? 1 : 0);
				if (num != 0)
				{
					text = "有buff状态";
					goto IL_003c;
				}
			}
			else
			{
				num = 0;
			}
			text = "无buff状态";
			goto IL_003c;
			IL_003c:
			string value = text;
			float value2 = ((num != 0) ? 10f : 30f);
			Debug.Log($"黑曜石西瓜植物BepInEx版本: {value2}秒时间到({value})，在植物前方生成种子");
			CreateSeedInFront(component);
		}
		catch (Exception ex)
		{
			Debug.LogError("黑曜石西瓜植物BepInEx版本: 生成种子失败: " + ex.Message);
		}
	}

	private void CreateSeedInFront(WinterMelon plant)
	{
		try
		{
			int value = ((Plant)plant).thePlantColumn + 1;
			int thePlantRow = ((Plant)plant).thePlantRow;
			value = Mathf.Clamp(value, 0, 8);
			thePlantRow = Mathf.Clamp(thePlantRow, 0, 4);
			Debug.Log($"黑曜石西瓜植物BepInEx版本: 在植物前方位置({value}, {thePlantRow})创建黑曜石种子");
			if (!PlantPlacementHelper.TrySetPlant(value, thePlantRow, (PlantType)266))
			{
				Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建种子失败: 未找到兼容的 SetPlant 方法");
				return;
			}
			Debug.Log($"黑曜石西瓜植物BepInEx版本: 在位置({value}, {thePlantRow})创建黑曜石种子成功");
		}
		catch (Exception ex)
		{
			Debug.LogError("黑曜石西瓜植物BepInEx版本: 创建种子失败: " + ex.Message);
		}
	}
}
