// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundPlayer
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
	public SoundDefinition soundDefinition;

	[Range(1f, 100f)]
	public int chanceToPlay = 100;

	public bool playImmediately = true;

	private bool firstPerson;

	protected Sound sound;

	private void Awake()
	{
		if (soundDefinition == null)
		{
			UnityEngine.Debug.LogError("SoundDefinition missing from SoundPlayer on " + base.gameObject);
		}
		if (UnityEngine.Random.Range(0, 100) <= chanceToPlay)
		{
			CreateSound();
		}
	}

	private void Start()
	{
		if (playImmediately)
		{
			Play();
		}
	}

	public void Play()
	{
		if ((bool)sound)
		{
			sound.Play();
		}
	}

	public virtual void CreateSound()
	{
		if (!(sound != null))
		{
			sound = SoundManager.CreateSound(soundDefinition, base.gameObject, firstPerson);
		}
	}

	public bool IsPlaying()
	{
		return sound.audioSource.isPlaying;
	}

	public bool HasSound()
	{
		return sound != null;
	}

	public void DestroySound()
	{
		if ((bool)sound)
		{
			sound.StopAndRecycle();
		}
	}

	public void Stop()
	{
		if ((bool)sound)
		{
			sound.Stop();
		}
	}

	public void MakeThirdPerson()
	{
		if ((bool)sound)
		{
			sound.MakeThirdPerson();
		}
	}

	public void MakeFirstPerson()
	{
		if ((bool)sound)
		{
			sound.MakeFirstPerson();
		}
	}

	public float GetLength()
	{
		if ((bool)sound)
		{
			return sound.GetLength();
		}
		return 0f;
	}

	private void OnValidate()
	{
		if (soundDefinition == null)
		{
			UnityEngine.Debug.Log("SoundPlayer is missing a SoundDefinition", base.gameObject);
		}
	}
}
