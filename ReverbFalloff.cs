// DecompilerFi decompiler from Assembly-CSharp.dll class: ReverbFalloff
using UnityEngine;

[RequireComponent(typeof(AudioReverbFilter))]
public class ReverbFalloff : SoundModifier
{
	public AnimationCurve room;

	public AnimationCurve dryLevel;

	public AudioReverbFilter reverb;

	private float distance;

	public override void ApplyModification()
	{
		distance = MainCamera.Distance(base.transform.position) / sound.audioSource.maxDistance;
		reverb.room = Mathf.Lerp(-10000f, 0f, room.Evaluate(distance));
		reverb.dryLevel = Mathf.Lerp(-10000f, 0f, dryLevel.Evaluate(distance));
	}
}
