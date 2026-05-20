// DecompilerFi decompiler from Assembly-CSharp.dll class: MixerSnapshotManager
using UnityEngine;
using UnityEngine.Audio;

public class MixerSnapshotManager : MonoBehaviour
{
	public AudioMixerSnapshot defaultSnapshot;

	public AudioMixerSnapshot underwaterSnapshot;

	public AudioMixerSnapshot loadingSnapshot;

	public AudioMixerSnapshot woundedSnapshot;

	public SoundDefinition underwaterInSound;

	public SoundDefinition underwaterOutSound;

	public SoundDefinition woundedLoop;

	private Sound woundedLoopSound;

	internal AudioMixerSnapshot currentState;

	private void Awake()
	{
		woundedLoopSound = SoundManager.CreateSound(woundedLoop, base.gameObject, firstPerson: true);
	}

	private void OnValidate()
	{
		if (woundedLoop == null)
		{
			UnityEngine.Debug.Log("MixerSnapshotManager woundedLoop should not be null!", this);
		}
	}

	private void Update()
	{
		AudioMixerSnapshot targetState = GetTargetState();
		DoWoundedLoop();
		if (targetState != currentState)
		{
			if (targetState != null)
			{
				targetState.TransitionTo(0.25f);
			}
			if (targetState == underwaterSnapshot)
			{
				SoundManager.PlayOneshot(underwaterInSound, base.gameObject, firstPerson: true);
			}
			if (currentState == underwaterSnapshot)
			{
				SoundManager.PlayOneshot(underwaterOutSound, base.gameObject, firstPerson: true);
			}
			currentState = targetState;
		}
	}

	private void DoWoundedLoop()
	{
		if (BasePlayer.LocalPlayer != null && BasePlayer.LocalPlayer.IsWounded())
		{
			if (!woundedLoopSound.IsPlaying())
			{
				woundedLoopSound.Play();
			}
		}
		else if (woundedLoopSound != null && woundedLoopSound.IsPlaying())
		{
			woundedLoopSound.Stop();
		}
	}

	private AudioMixerSnapshot GetTargetState()
	{
		if (LoadingScreen.isOpen)
		{
			return loadingSnapshot;
		}
		if (MainCamera.isValid && WaterLevel.Test(MainCamera.position))
		{
			return underwaterSnapshot;
		}
		if (BasePlayer.LocalPlayer != null && BasePlayer.LocalPlayer.IsWounded())
		{
			return woundedSnapshot;
		}
		return defaultSnapshot;
	}
}
