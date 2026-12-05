using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

public class HolyStarSatelliteBehaviour : MonoBehaviour
{
	private Plant _owner;

	private Transform _anchor;

	private Transform _ring;

	private Vector3 _visualOffset;

	private int _damage = 1;

	private float _angle;

	private float _contactTimer;

	private float _life;

	private int _accumulated;

	private bool _inContact;

	private bool _exploded;

	private SpriteRenderer[] _renderers;

	private IDamageMaker _maker;

	public HolyStarSatelliteBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<HolyStarSatelliteBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public HolyStarSatelliteBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Init(Plant owner, int damage, Transform visualAnchor, Vector3 visualScale)
	{
		_owner = owner;
		_damage = Mathf.Max(1, damage);
		_angle = 0f;
		_contactTimer = 0f;
		_life = 0f;
		_accumulated = 0;
		_inContact = false;
		_exploded = false;
		try
		{
			if (visualScale.x > 0.0001f && visualScale.y > 0.0001f)
			{
				transform.localScale = visualScale;
			}
		}
		catch
		{
		}
		try
		{
			_renderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			for (int i = 0; i < _renderers.Length; i++)
			{
				if (_renderers[i] != null)
				{
					_renderers[i].enabled = true;
				}
			}
		}
		catch
		{
			_renderers = null;
		}
		try
		{
			_maker = (((UnityEngine.Object)(object)owner != null) ? ((Il2CppObjectBase)(object)owner).TryCast<IDamageMaker>() : null);
		}
		catch
		{
			_maker = null;
		}
		ApplyAlpha(0f);
		_anchor = visualAnchor;
		_visualOffset = Vector3.zero;
		if (!(_anchor != null))
		{
			return;
		}
		try
		{
			_visualOffset = _anchor.position - transform.position;
		}
		catch
		{
			_visualOffset = Vector3.zero;
		}
		try
		{
			GameObject gameObject = HolyStarCombat.FindDeep(_anchor, "Center");
			if (gameObject != null)
			{
				_ring = gameObject.transform;
			}
			else
			{
				_ring = ResolveRingByChildren(_anchor);
			}
		}
		catch
		{
		}
	}

	private static Transform ResolveRingByChildren(Transform anchor)
	{
		try
		{
			int childCount = anchor.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = anchor.GetChild(i);
				if (child == null)
				{
					continue;
				}
				int num = 0;
				int childCount2 = child.childCount;
				for (int j = 0; j < childCount2; j++)
				{
					Transform child2 = child.GetChild(j);
					if (child2 != null && child2.GetComponent<SpriteRenderer>() != null)
					{
						num++;
					}
				}
				if (num >= 2)
				{
					return child;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void ApplyAlpha(float alpha)
	{
		SpriteRenderer[] renderers = _renderers;
		if (renderers == null)
		{
			return;
		}
		try
		{
			foreach (SpriteRenderer spriteRenderer in renderers)
			{
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					if (Mathf.Abs(color.a - alpha) > 0.001f)
					{
						spriteRenderer.color = new Color(color.r, color.g, color.b, alpha);
					}
				}
			}
		}
		catch
		{
		}
	}

	private Vector2 VisualCenter()
	{
		if (_anchor != null)
		{
			try
			{
				Vector3 position = _anchor.position;
				return new Vector2(position.x, position.y);
			}
			catch
			{
			}
		}
		Vector3 position2 = transform.position;
		return new Vector2(position2.x, position2.y);
	}

	private Vector2 OwnerCenter()
	{
		try
		{
			if ((UnityEngine.Object)(object)_owner != null && ((Entity)_owner).axis != null)
			{
				Vector3 position = ((Entity)_owner).axis.position;
				return new Vector2(position.x, position.y);
			}
		}
		catch
		{
		}
		return VisualCenter();
	}

	private void Update()
	{
		try
		{
			if ((UnityEngine.Object)(object)_owner == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			float deltaTime = Time.deltaTime;
			_life += deltaTime;
			if (_life < 0.4f)
			{
				ApplyAlpha(Mathf.Clamp01(_life / 0.4f));
			}
			try
			{
				if (_anchor != null)
				{
					_anchor.Rotate(0f, 0f, 60f * deltaTime);
				}
				if (_ring != null)
				{
					_ring.Rotate(0f, 0f, -200f * deltaTime);
				}
			}
			catch
			{
			}
			_angle += deltaTime * 180f;
			if (_angle > 360f)
			{
				_angle -= 360f;
			}
			float f = _angle * ((float)Math.PI / 180f);
			Vector2 vector = OwnerCenter();
			Vector2 vector2 = new Vector2(vector.x + Mathf.Cos(f) * 4.05f, vector.y + Mathf.Sin(f) * 4.05f * 1f);
			transform.position = new Vector3(vector2.x - _visualOffset.x, vector2.y - _visualOffset.y, transform.position.z);
			_contactTimer -= deltaTime;
			if (_contactTimer <= 0f)
			{
				_contactTimer = 0.02f;
				ContactTick(VisualCenter());
			}
			if (_life >= 4f)
			{
				Explode();
			}
		}
		catch
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void ContactTick(Vector2 pos)
	{
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null || instance.zombieArray == null)
		{
			return;
		}
		bool flag = false;
		int num = Mathf.Max(1, Mathf.RoundToInt((float)_damage * 0.3f));
		float num2 = 1f;
		List<Zombie> zombieArray = instance.zombieArray;
		int count = zombieArray.Count;
		for (int i = 0; i < count; i++)
		{
			Zombie val = zombieArray[i];
			if ((UnityEngine.Object)(object)val == null || val.beforeDying || val.isMindControlled)
			{
				continue;
			}
			Vector3 vector;
			try
			{
				vector = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
			}
			catch
			{
				continue;
			}
			float num3 = vector.x - pos.x;
			float num4 = vector.y - pos.y;
			if (!(num3 * num3 + num4 * num4 > num2))
			{
				flag = true;
				try
				{
					((Entity)val).TakeDamage(num, _maker, (DamageType)1, (PlantType)8003, false);
					_accumulated += num;
				}
				catch
				{
				}
				try
				{
					((Component)(object)val).transform.Translate(0.12f, 0f, 0f);
				}
				catch
				{
				}
			}
		}
		if (flag && !_inContact)
		{
			HolyStarCombat.SpawnSplitBullets(_owner, pos, _damage);
		}
		_inContact = flag;
	}

	private void Explode()
	{
		if (_exploded)
		{
			return;
		}
		_exploded = true;
		try
		{
			Vector2 vector = VisualCenter();
			Vector2 vector2 = new Vector2(OwnerCenter().x + 4.05f, vector.y);
			int num = Mathf.Max(1, _accumulated);
			int num2 = (((UnityEngine.Object)(object)_owner != null) ? _owner.thePlantRow : 0);
			try
			{
				if ((UnityEngine.Object)(object)ParticleManager.Instance != null)
				{
					ParticleManager.Instance.SetParticle((ParticleType)131, vector2, num2, true, 0f);
				}
			}
			catch
			{
			}
			try
			{
				GameAPP.PlaySound(40, 0.5f, 1f);
			}
			catch
			{
			}
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance != null && instance.zombieArray != null)
			{
				float num3 = 4f;
				List<Zombie> zombieArray = instance.zombieArray;
				int count = zombieArray.Count;
				for (int i = 0; i < count; i++)
				{
					Zombie val = zombieArray[i];
					if ((UnityEngine.Object)(object)val == null || val.beforeDying || val.isMindControlled)
					{
						continue;
					}
					Vector3 vector3;
					try
					{
						vector3 = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
					}
					catch
					{
						continue;
					}
					float num4 = vector3.x - vector2.x;
					float num5 = vector3.y - vector2.y;
					if (!(num4 * num4 + num5 * num5 > num3))
					{
						try
						{
							((Entity)val).TakeDamage(num, _maker, (DamageType)1, (PlantType)8003, false);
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
			if (HolyStarGatling.VerboseSatellite)
			{
				HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 卫星爆炸：偏移 " + 3f + " 格（本地 x=+" + 4.05f.ToString("F2") + "），伤害 " + _accumulated);
			}
		}
		catch
		{
		}
		UnityEngine.Object.Destroy(gameObject);
	}
}
