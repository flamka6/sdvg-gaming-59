// DecompilerFi decompiler from Assembly-CSharp.dll class: EffectRecycle
using UnityEngine;

public class EffectRecycle : MonoBehaviour
{
	private void Start()
	{
		Invoke("Recycle", DetermineEffectLength());
	}

	private float DetermineEffectLength()
	{
		float particleSystemLength = GetParticleSystemLength();
		particleSystemLength = Mathf.Max(particleSystemLength, GetSoundLength());
		particleSystemLength = Mathf.Max(particleSystemLength, GetScreenShakeLength());
		return particleSystemLength + 0.5f;
	}

	private float GetParticleSystemLength()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
		float num = 0f;
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			num = Mathf.Max(particleSystem.duration + particleSystem.startLifetime, num);
		}
		return num;
	}

	private float GetSoundLength()
	{
		float num = 0f;
		AudioSource component = GetComponent<AudioSource>();
		if ((bool)component && (bool)component.clip)
		{
			num = component.clip.length;
		}
		SoundPlayer component2 = GetComponent<SoundPlayer>();
		if ((bool)component2)
		{
			num = Mathf.Max(num, component2.GetLength());
		}
		return num;
	}

	private float GetScreenShakeLength()
	{
		BaseScreenShake[] componentsInChildren = GetComponentsInChildren<BaseScreenShake>();
		float num = 0f;
		BaseScreenShake[] array = componentsInChildren;
		foreach (BaseScreenShake baseScreenShake in array)
		{
			num = Mathf.Max(baseScreenShake.length + 0.5f, num);
		}
		return num;
	}

	public void Recycle()
	{
		BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
