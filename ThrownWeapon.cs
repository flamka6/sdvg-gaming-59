// DecompilerFi decompiler from Assembly-CSharp.dll class: ThrownWeapon
public class ThrownWeapon : AttackEntity
{
	public GameObjectRef prefabToThrow;

	public float maxThrowVelocity = 10f;

	public float tumbleVelocity;

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			ServerRPC("DoThrow", base.ownerPlayer.eyes.position, base.ownerPlayer.eyes.Forward(), 1f);
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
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
