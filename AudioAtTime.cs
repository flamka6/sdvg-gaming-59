// DecompilerFi decompiler from Assembly-CSharp.dll class: AudioAtTime
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioAtTime : MonoBehaviour
{
	public AnimationCurve Volume = new AnimationCurve
	{
		keys = new Keyframe[3]
		{
			new Keyframe(0f, 0f),
			new Keyframe(12f, 1f),
			new Keyframe(24f, 0f)
		}
	};

	private AudioSource audioComponent;

	protected void Start()
	{
		audioComponent = GetComponent<AudioSource>();
	}

	protected void Update()
	{
		audioComponent.volume = Volume.Evaluate(TOD_Sky.Instance.Cycle.Hour);
		audioComponent.enabled = (audioComponent.volume > 0f);
	}
}
