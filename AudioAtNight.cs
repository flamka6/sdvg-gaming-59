// DecompilerFi decompiler from Assembly-CSharp.dll class: AudioAtNight
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioAtNight : MonoBehaviour
{
	public float fadeTime = 1f;

	private float lerpTime;

	private AudioSource audioComponent;

	private float audioVolume;

	protected void Start()
	{
		audioComponent = GetComponent<AudioSource>();
		audioVolume = audioComponent.volume;
		audioComponent.enabled = TOD_Sky.Instance.IsNight;
	}

	protected void Update()
	{
		int num = TOD_Sky.Instance.IsNight ? 1 : (-1);
		lerpTime = Mathf.Clamp01(lerpTime + (float)num * Time.deltaTime / fadeTime);
		audioComponent.volume = Mathf.Lerp(0f, audioVolume, lerpTime);
		audioComponent.enabled = (audioComponent.volume > 0f);
	}
}
