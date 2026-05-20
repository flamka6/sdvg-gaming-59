// DecompilerFi decompiler from Assembly-CSharp.dll class: InstrumentTool
using UnityEngine;

public class InstrumentTool : HeldEntity
{
	public GameObjectRef[] soundEffect = new GameObjectRef[2];

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			Vector3 vector = base.ownerPlayer.eyes.Forward();
			float y = vector.y;
			PlayNote(0, y);
		}
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY))
		{
			Vector3 vector2 = base.ownerPlayer.eyes.Forward();
			float y2 = vector2.y;
			PlayNote(1, y2);
		}
	}

	private void PlayNote(byte i, float y)
	{
		ServerRPC("SVPlayNote", i, y);
		Effect effect = new Effect(soundEffect[i].resourcePath, this, 0u, Vector3.zero, Vector3.forward);
		effect.scale = y;
		EffectLibrary.Run(effect);
	}
}
