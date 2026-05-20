// DecompilerFi decompiler from Assembly-CSharp.dll class: UISoundPlayer
using UnityEngine;

public class UISoundPlayer : MonoBehaviour
{
	public void PlaySound(AudioClip clip)
	{
		UISound.Play(clip);
	}
}
