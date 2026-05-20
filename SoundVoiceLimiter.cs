// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundVoiceLimiter
using System.Collections.Generic;
using UnityEngine;

public class SoundVoiceLimiter : MonoBehaviour
{
	public int maxSimultaneousSounds = 5;

	private Queue<Sound> sounds = new Queue<Sound>();

	public void EnforceSoundLimit()
	{
		while (sounds.Count > maxSimultaneousSounds)
		{
			Sound sound = sounds.Dequeue();
			if (sound != null)
			{
				sound.StopAndRecycle();
			}
		}
	}

	public void AddSound(Sound sound)
	{
		sounds.Enqueue(sound);
		EnforceSoundLimit();
	}
}
