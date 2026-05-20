// DecompilerFi decompiler from Assembly-CSharp.dll class: HighPassFalloff
using UnityEngine;

[RequireComponent(typeof(AudioHighPassFilter))]
public class HighPassFalloff : SoundModifier
{
	public AnimationCurve cutoff;

	public AudioHighPassFilter highPass;

	private float distance;

	public override void ApplyModification()
	{
		distance = MainCamera.Distance(base.transform.position) / sound.audioSource.maxDistance;
		highPass.cutoffFrequency = Mathf.Lerp(90f, 22000f, cutoff.Evaluate(distance));
	}
}
