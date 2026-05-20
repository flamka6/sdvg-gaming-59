// DecompilerFi decompiler from Assembly-CSharp.dll class: BowWeapon
using System;

public class BowWeapon : BaseProjectile
{
	[NonSerialized]
	private bool attackReady;

	public override void OnTick(float delta)
	{
		timeSinceLastAttack += delta;
		timeSinceLastReload += delta;
		bool flag = base.ownerPlayer.CanAttack();
		bool flag2 = IsAiming();
		if ((bool)viewModel)
		{
			viewModel.ironSights = (flag && flag2);
			viewModel.SetBool("aiming", IsAiming() && flag);
		}
		if (flag2 && attackReady)
		{
			DoAttack();
		}
	}

	private new void DoAttack()
	{
		if (!base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			return;
		}
		attackReady = false;
		if (primaryMagazine.contents <= 0)
		{
			ServerRPC("Reload", timeSinceLastReload);
			return;
		}
		ItemDefinition ammoType = primaryMagazine.ammoType;
		primaryMagazine.contents--;
		timeSinceLastAttack = 0f;
		SendSignalBroadcast(Signal.Attack);
		if ((bool)viewModel)
		{
			viewModel.Play("attack");
		}
		LaunchProjectileClientside(ammoType, projectileAmount, aimCone);
		ServerRPC("Reload", timeSinceLastReload);
		UpdateAmmoDisplay();
	}

	public bool IsAiming()
	{
		if (!base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_SECONDARY))
		{
			return false;
		}
		if (timeSinceLastAttack < repeatDelay)
		{
			return false;
		}
		if (primaryMagazine.contents <= 0)
		{
			ServerRPC("Reload", timeSinceLastReload);
			timeSinceLastAttack = 0f;
			return false;
		}
		return true;
	}

	public override void OnViewmodelEvent(string name)
	{
		if (name == "attack_ready")
		{
			attackReady = true;
		}
		if (name == "attack_cancel")
		{
			attackReady = false;
		}
	}
}
