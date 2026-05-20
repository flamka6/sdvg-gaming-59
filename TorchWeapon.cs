// DecompilerFi decompiler from Assembly-CSharp.dll class: TorchWeapon
using System;

public class TorchWeapon : BaseMelee
{
	[NonSerialized]
	public float fuelTickAmount = 355f / (678f * (float)Math.PI);

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY))
		{
			ToggleOn();
		}
		if ((bool)viewModel)
		{
			viewModel.SetBool("is_on", IsOn());
			viewModel.SetLayerWeight("lit", (!IsOn()) ? 0f : 1f);
		}
	}

	private void ToggleOn()
	{
		if ((bool)viewModel)
		{
			viewModel.SetBool("wants_on", !IsOn());
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
		if (name == "ignite")
		{
			ServerRPC("Ignite");
		}
		if (name == "extinguish")
		{
			ServerRPC("Extinguish");
		}
		if (name == "TorchAttackEffect")
		{
			if (IsOn())
			{
				Effect.client.Run("fx/weapons/vm_torch/attack_lit", viewModel.instance.gameObject);
			}
			else
			{
				Effect.client.Run("fx/weapons/vm_torch/attack", viewModel.instance.gameObject);
			}
		}
	}

	public override HoldType GetHoldType()
	{
		if (IsOn())
		{
			return HoldType.torch;
		}
		return HoldType.melee;
	}
}
