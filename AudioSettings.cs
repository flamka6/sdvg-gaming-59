// DecompilerFi decompiler from Assembly-CSharp.dll class: AudioSettings
using UnityEngine;
using UnityEngine.Audio;

public class AudioSettings : MonoBehaviour
{
	public AudioMixer mixer;

	private void Update()
	{
		if (!(mixer == null))
		{
			mixer.SetFloat("MasterVol", LinearToDecibel(audioCon.master));
			mixer.SetFloat("MusicVol", LinearToDecibel(audioCon.music));
			mixer.SetFloat("WorldVol", LinearToDecibel(audioCon.game));
			mixer.SetFloat("VoiceVol", LinearToDecibel(audioCon.voice));
		}
	}

	private float LinearToDecibel(float linear)
	{
		if (linear > 0f)
		{
			return 20f * Mathf.Log10(linear);
		}
		return -144f;
	}
}
