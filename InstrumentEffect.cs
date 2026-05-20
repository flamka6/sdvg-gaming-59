// DecompilerFi decompiler from Assembly-CSharp.dll class: InstrumentEffect
public class InstrumentEffect : SoundPlayer, IEffect
{
	public float pitch;

	public override void CreateSound()
	{
		base.CreateSound();
		if (sound != null)
		{
			pitch = pitch / 2f + 0.25f;
			sound.audioSource.pitch += pitch;
		}
	}

	public virtual void SetupEffect(Effect e)
	{
		pitch = e.scale;
	}
}
