// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseCombatEntity
using ProtoBuf;
using System;
using UnityEngine;

public class BaseCombatEntity : BaseEntity
{
	public enum LifeState
	{
		Alive,
		Dead,
		Incapacitated
	}

	public SkeletonProperties skeletonProperties;

	public ProtectionProperties baseProtection;

	public float startHealth;

	public GameObjectRef impactEffect;

	[NonSerialized]
	public LifeState lifestate;

	private float _health;

	private float _maxHealth = 100f;

	private float _lastAttackedTime = float.NegativeInfinity;

	public float healthFraction => Health() / MaxHealth();

	public float health
	{
		get
		{
			return _health;
		}
		set
		{
			_health = Mathf.Clamp(value, 0f, MaxHealth());
		}
	}

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
	}

	public virtual bool DisplayHealthInfo()
	{
		return false;
	}

	internal override Transform GetEyeTransform()
	{
		if ((bool)ragdoll && IsDead())
		{
			return ragdoll.eyeTransform;
		}
		return base.GetEyeTransform();
	}

	protected virtual void OnLifeStateChanged()
	{
	}

	public virtual bool IsDead()
	{
		return lifestate == LifeState.Dead;
	}

	public virtual bool IsAlive()
	{
		return lifestate == LifeState.Alive;
	}

	public override void Load(LoadInfo info)
	{
		LifeState lifeState = lifestate;
		if (info.msg.baseCombat != null)
		{
			lifestate = (LifeState)info.msg.baseCombat.state;
		}
		base.Load(info);
		if (base.isClient && lifeState != lifestate)
		{
			OnLifeStateChanged();
		}
	}

	public override float Health()
	{
		return _health;
	}

	public override float MaxHealth()
	{
		return _maxHealth;
	}

	public virtual float StartHealth()
	{
		return startHealth;
	}

	public virtual float StartMaxHealth()
	{
		return StartHealth();
	}

	public override void OnAttacked(HitInfo info)
	{
		base.OnAttacked(info);
	}
}
