// DecompilerFi decompiler from Assembly-CSharp.dll class: MedicalTool
using System;

public class MedicalTool : HeldEntity
{
	public float maxDistanceOther = 2f;

	public bool canUseOnOther = true;

	public bool canRevive = true;

	[NonSerialized]
	private bool busy;

	[NonSerialized]
	private BasePlayer useTarget;

	public BasePlayer GetTarget()
	{
		HitTest hitTest = new HitTest();
		hitTest.AttackRay = base.ownerPlayer.eyes.Ray();
		hitTest.AttackRay.origin += hitTest.AttackRay.direction * -0.1f;
		hitTest.MaxDistance = maxDistanceOther + 0.1f;
		hitTest.ignoreEntity = base.ownerPlayer;
		hitTest.Radius = 0.4f;
		if (!GameTrace.Trace(hitTest, CollisionSettings.MeleeAttack()))
		{
			return null;
		}
		BasePlayer basePlayer = hitTest.HitEntity as BasePlayer;
		if ((bool)basePlayer && basePlayer.IsAlive())
		{
			return hitTest.HitEntity as BasePlayer;
		}
		return null;
	}

	public bool AnyPressed()
	{
		return base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY) || base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY);
	}

	public override void OnTick(float delta)
	{
		BasePlayer target = GetTarget();
		base.OnTick(delta);
		if (viewModel == null)
		{
			return;
		}
		if (busy)
		{
			if (useTarget != null && useTarget != target)
			{
				viewModel.CrossFade("idle", 0.1f);
				Reset();
			}
			return;
		}
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			viewModel.Play("use_self");
			base.ownerPlayer.SendSignalBroadcast(Signal.Attack);
			busy = true;
		}
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY) && canUseOnOther && (bool)target)
		{
			useTarget = target;
			viewModel.Play("use_other");
			base.ownerPlayer.SendSignalBroadcast(Signal.Reload);
			busy = true;
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
		if (name == "used_self")
		{
			ServerRPC("UseSelf");
		}
		if (name == "used_other")
		{
			BasePlayer target = GetTarget();
			if ((bool)target && target == useTarget)
			{
				ServerRPC("UseOther", target.net.ID);
			}
			useTarget = null;
		}
	}

	public void Reset()
	{
		busy = false;
		useTarget = null;
	}

	public override void OnDeploy()
	{
		base.OnDeploy();
		Reset();
	}

	public override void OnHolstered()
	{
		base.OnHolstered();
		Reset();
	}
}
