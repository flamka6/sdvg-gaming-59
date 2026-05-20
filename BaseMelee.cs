// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseMelee
using ProtoBuf;
using Rust;
using System.Collections.Generic;

public class BaseMelee : AttackEntity
{
	public List<DamageTypeEntry> damageTypes;

	public float repeatDelay = 1f;

	public float maxDistance = 1.5f;

	public float attackRadius = 0.3f;

	public bool isAutomatic = true;

	public string strikeEffect = "fx/weapons/rock/strike";

	private float timeSinceLastAttack;

	public ResourceDispenser.GatherProperties gathering;

	public override void GetAttackStats(HitInfo info)
	{
		info.damageTypes.Add(damageTypes);
		info.CanGather = gathering.Any();
	}

	public virtual void DoAttackShared(HitInfo info)
	{
		if (info.Weapon != null)
		{
			info.Weapon.GetAttackStats(info);
		}
		if (info.HitEntity != null)
		{
			info.HitEntity.OnAttacked(info);
		}
		if (base.isServer)
		{
			Effect.server.ImpactEffect(info);
		}
		else
		{
			Effect.client.ImpactEffect(info);
		}
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		timeSinceLastAttack += delta;
		if (!base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY))
		{
			return;
		}
		base.ownerPlayer.BlockSprint(repeatDelay * 0.75f);
		if ((isAutomatic || base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY)) && timeSinceLastAttack > repeatDelay && base.ownerPlayer.CanAttack())
		{
			timeSinceLastAttack = 0f;
			base.ownerPlayer.SendSignalBroadcast(Signal.Attack);
			if ((bool)viewModel)
			{
				viewModel.Play("attack");
			}
		}
	}

	protected virtual void ProcessAttack(HitTest hit)
	{
		PlayerAttack playerAttack = new PlayerAttack();
		playerAttack.attack = hit.BuildAttackMessage();
		playerAttack.sourceWeapon = net.ID;
		playerAttack.projectileID = 0;
		ServerRPC("PlayerAttack", playerAttack.ToProtoBytes());
		HitInfo hitInfo = new HitInfo();
		hitInfo.LoadFromAttack(playerAttack.attack, base.isServer);
		hitInfo.Initiator = base.ownerPlayer;
		hitInfo.Weapon = this;
		hitInfo.ProjectileID = 0;
		hitInfo.IsPredicting = true;
		DoAttackShared(hitInfo);
	}

	protected virtual void DoAttack()
	{
		HitTest hitTest = new HitTest();
		hitTest.AttackRay = base.ownerPlayer.eyes.Ray();
		hitTest.AttackRay.origin += hitTest.AttackRay.direction * -0.1f;
		hitTest.MaxDistance = maxDistance + 0.1f;
		hitTest.ignoreEntity = base.ownerPlayer;
		hitTest.Radius = attackRadius;
		if (GameTrace.Trace(hitTest, CollisionSettings.MeleeAttack()) && CanHit(hitTest))
		{
			if ((bool)viewModel)
			{
				viewModel.Play("attack2");
			}
			ProcessAttack(hitTest);
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		if (name == "Strike")
		{
			DoAttack();
		}
	}

	public ResourceDispenser.GatherPropertyEntry GetGatherInfoFromIndex(ResourceDispenser.GatherType index)
	{
		return gathering.GetFromIndex(index);
	}

	public virtual bool CanHit(HitTest info)
	{
		return true;
	}
}
