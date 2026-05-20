// DecompilerFi decompiler from Assembly-CSharp.dll class: Sound
using System.Collections;
using UnityEngine;

public class Sound : MonoBehaviour
{
	public enum Fade
	{
		In,
		Out
	}

	public SoundDefinition definition;

	public AudioSource audioSource;

	public AudioReverbFilter reverb;

	public SoundModifier[] modifiers;

	[HideInInspector]
	public float volume;

	public SoundVoiceLimiter voiceLimiter;

	private float initialMaxDistance;

	public void Init(SoundVoiceLimiter source = null)
	{
		volume = definition.volume;
		voiceLimiter = source;
		audioSource.clip = definition.weightedAudioClips[0].audioClip;
		audioSource.volume = volume;
		audioSource.pitch = definition.pitch;
		audioSource.loop = definition.loop;
		audioSource.timeSamples = 0;
		if (initialMaxDistance == 0f)
		{
			initialMaxDistance = audioSource.maxDistance;
		}
		else
		{
			audioSource.maxDistance = initialMaxDistance;
		}
		SoundModifier[] array = modifiers;
		foreach (SoundModifier soundModifier in array)
		{
			soundModifier.Init(this);
		}
	}

	public void ApplyModifications()
	{
		SoundModifier[] array = modifiers;
		foreach (SoundModifier soundModifier in array)
		{
			soundModifier.ApplyModification();
		}
	}

	public void MakeThirdPerson()
	{
		audioSource.spatialBlend = 1f;
		if (definition.output != null)
		{
			audioSource.outputAudioMixerGroup = definition.output;
		}
	}

	public void MakeFirstPerson()
	{
		audioSource.spatialBlend = 0f;
		audioSource.dopplerLevel = 0f;
		if (definition.firstPersonOutput != null)
		{
			audioSource.outputAudioMixerGroup = definition.firstPersonOutput;
		}
	}

	public void RecycleAfterPlaying()
	{
		Invoke("Stop", GetLength() + 0.5f);
		Invoke("Recycle", GetLength() + 1f);
	}

	public void StopAndRecycle()
	{
		Stop();
		Invoke("Recycle", 0.5f);
	}

	private void Recycle()
	{
		base.transform.parent = null;
		Stop();
		SoundManager.RecycleSound(this);
	}

	public float GetLength()
	{
		float num = 0f;
		foreach (WeightedAudioClip weightedAudioClip in definition.weightedAudioClips)
		{
			if ((bool)weightedAudioClip.audioClip)
			{
				num = Mathf.Max(num, weightedAudioClip.audioClip.length);
			}
		}
		if ((bool)reverb)
		{
			num += reverb.decayTime;
		}
		return num;
	}

	public void Play()
	{
		ApplyModifications();
		audioSource.Play();
		if (voiceLimiter != null)
		{
			voiceLimiter.AddSound(this);
		}
		if (definition.loop)
		{
			audioSource.playOnAwake = true;
		}
	}

	public void Stop()
	{
		audioSource.Stop();
	}

	public void FadeIn(float time)
	{
		StartCoroutine(DoFade(time, Fade.In));
	}

	public void FadeOut(float time)
	{
		StartCoroutine(DoFade(time, Fade.Out));
	}

	public void FadeOutAndRecycle(float time)
	{
		StartCoroutine(DoFade(time, Fade.Out));
		Invoke("Stop", time + 0.5f);
		Invoke("Recycle", time + 1f);
	}

	public bool IsPlaying()
	{
		return audioSource.isPlaying;
	}

	private IEnumerator DoFade(float time, Fade direction)
	{
		float start = (direction != 0) ? volume : 0f;
		float end = (direction != 0) ? 0f : volume;
		float lerp = 0f;
		float step = 1f / time;
		audioSource.volume = start;
		while (lerp <= 1f)
		{
			audioSource.volume = Mathf.Lerp(start, end, lerp);
			lerp += step * Time.deltaTime;
			yield return null;
		}
	}

	private void OnParentDestroying()
	{
		base.transform.parent = null;
		if (definition.loop)
		{
			FadeOutAndRecycle(0.1f);
		}
		else
		{
			RecycleAfterPlaying();
		}
	}
}
