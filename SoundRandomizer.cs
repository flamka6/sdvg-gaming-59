// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundRandomizer
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SoundRandomizer
{
	private static Dictionary<SoundDefinition, AudioClip> lastClipBySoundDef = new Dictionary<SoundDefinition, AudioClip>();

	public static void Randomize(Sound sound)
	{
		RandomizeVolume(sound);
		RandomizePitch(sound);
		RandomizeClip(sound);
		if (sound.definition.randomizeStartPosition)
		{
			RandomizeStartPosition(sound);
		}
	}

	private static void RandomizeVolume(Sound sound)
	{
		if (sound.definition.volumeVariation != 0f)
		{
			sound.volume += Random.Range(0f - sound.definition.volumeVariation, sound.definition.volumeVariation);
		}
	}

	private static void RandomizePitch(Sound sound)
	{
		if (sound.definition.pitchVariation != 0f)
		{
			sound.audioSource.pitch = sound.audioSource.pitch + Random.Range(0f - sound.definition.pitchVariation, sound.definition.pitchVariation);
		}
	}

	private static void RandomizeClip(Sound sound)
	{
		if (sound.definition.weightedAudioClips.Count == 0)
		{
			return;
		}
		AudioClip audioClip = sound.audioSource.clip;
		if (audioClip == null || !lastClipBySoundDef.ContainsKey(sound.definition))
		{
			audioClip = GetRandomClip(sound).audioClip;
		}
		else if (sound.definition.weightedAudioClips.Count > 1)
		{
			while (audioClip == lastClipBySoundDef[sound.definition])
			{
				audioClip = GetRandomClip(sound).audioClip;
			}
		}
		sound.audioSource.clip = audioClip;
		lastClipBySoundDef[sound.definition] = audioClip;
	}

	private static void RandomizeStartPosition(Sound sound)
	{
		sound.audioSource.timeSamples = Random.Range(0, sound.audioSource.clip.samples);
	}

	private static WeightedAudioClip GetRandomClip(Sound sound)
	{
		float num = sound.definition.weightedAudioClips.Sum((WeightedAudioClip x) => x.weight);
		if (num == 0f)
		{
			return null;
		}
		float num2 = Random.Range(0f, num);
		foreach (WeightedAudioClip weightedAudioClip in sound.definition.weightedAudioClips)
		{
			if ((num2 -= (float)weightedAudioClip.weight) <= 0f)
			{
				return weightedAudioClip;
			}
		}
		return sound.definition.weightedAudioClips[sound.definition.weightedAudioClips.Count - 1];
	}
}
