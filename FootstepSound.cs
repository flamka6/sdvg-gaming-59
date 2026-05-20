// DecompilerFi decompiler from Assembly-CSharp.dll class: FootstepSound
using UnityEngine;

public class FootstepSound : MonoBehaviour
{
	public enum Hardness
	{
		Light = 1,
		Medium,
		Hard
	}

	public SoundDefinition lightSound;

	public SoundDefinition medSound;

	public SoundDefinition hardSound;

	public void PlayFootstep(Hardness hardness, bool isLocalPlayer = false, GameObject sourceObject = null)
	{
		Sound sound = SoundManager.CreateSound(GetSound(hardness), base.gameObject);
		if (isLocalPlayer)
		{
			sound.MakeFirstPerson();
		}
		if ((bool)sourceObject)
		{
			sound.voiceLimiter = sourceObject.GetComponentInParent<SoundVoiceLimiter>();
		}
		switch (hardness)
		{
		case Hardness.Hard:
			sound.audioSource.maxDistance *= 1.75f;
			break;
		case Hardness.Light:
			sound.audioSource.maxDistance *= 0.5f;
			break;
		}
		sound.Play();
	}

	private SoundDefinition GetSound(Hardness hardness)
	{
		switch (hardness)
		{
		case Hardness.Hard:
			return hardSound;
		case Hardness.Light:
			return lightSound;
		default:
			return medSound;
		}
	}
}
