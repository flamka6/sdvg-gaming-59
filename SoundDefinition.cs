// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundDefinition
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundDefinition : ScriptableObject
{
	public GameObject soundTemplate;

	public List<WeightedAudioClip> weightedAudioClips = new List<WeightedAudioClip>
	{
		new WeightedAudioClip()
	};

	public AudioMixerGroup output;

	public AudioMixerGroup firstPersonOutput;

	public bool loop;

	public bool randomizeStartPosition;

	[Range(0f, 1f)]
	public float volume = 1f;

	[Range(0f, 1f)]
	public float volumeVariation;

	[Range(-3f, 3f)]
	public float pitch = 1f;

	[Range(0f, 1f)]
	public float pitchVariation;
}
