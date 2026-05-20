// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundModifier
using UnityEngine;

public class SoundModifier : MonoBehaviour
{
	[HideInInspector]
	public Sound sound;

	public void Init(Sound targetSound)
	{
		sound = targetSound;
	}

	public virtual void ApplyModification()
	{
	}
}
