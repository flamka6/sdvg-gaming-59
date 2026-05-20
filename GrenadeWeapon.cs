// DecompilerFi decompiler from Assembly-CSharp.dll class: GrenadeWeapon
using System;
using UnityEngine;

public class GrenadeWeapon : ThrownWeapon
{
	[NonSerialized]
	private bool armed;

	[NonSerialized]
	private float armStartTime;

	public override void OnTick(float delta)
	{
		if (base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY))
		{
			if (!armed)
			{
				viewModel.SetBool("attack_hold", bState: true);
			}
		}
		else if (armed)
		{
			viewModel.SetBool("attack_hold", bState: false);
			base.ownerPlayer.SendSignalBroadcast(Signal.Attack);
			armed = false;
		}
	}

	public void Reset()
	{
		armed = false;
		armStartTime = 0f;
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

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
		if (name == "release")
		{
			float num = Mathf.Clamp01(0.5f + (Time.time - armStartTime) / 1.25f * 0.5f);
			ServerRPC("DoThrow", base.ownerPlayer.eyes.position, base.ownerPlayer.eyes.Forward(), num);
		}
		else if (name == "armed")
		{
			armStartTime = Time.time;
			armed = true;
		}
	}

	public override HoldType GetHoldType()
	{
		return HoldType.grenade;
	}
}
