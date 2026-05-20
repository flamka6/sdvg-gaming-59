// DecompilerFi decompiler from Assembly-CSharp.dll class: SyringeWeapon
public class SyringeWeapon : BaseMelee
{
	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY) && (bool)viewModel)
		{
			viewModel.Play("use_self");
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
		if (name == "injected_self")
		{
			ServerRPC("InjectedSelf");
		}
		if (!(name == "injected_other"))
		{
		}
	}
}
