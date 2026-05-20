// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundRepeater
using UnityEngine;

[RequireComponent(typeof(SoundPlayer))]
public class SoundRepeater : MonoBehaviour
{
	public float interval = 5f;

	public SoundPlayer player;

	private void Start()
	{
		InvokeRepeating("Play", interval, interval);
	}

	private void Play()
	{
		player.Play();
	}
}
