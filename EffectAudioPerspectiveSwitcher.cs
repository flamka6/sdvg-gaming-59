// DecompilerFi decompiler from Assembly-CSharp.dll class: EffectAudioPerspectiveSwitcher
using UnityEngine;
using UnityEngine.Audio;

public class EffectAudioPerspectiveSwitcher : MonoBehaviour, IEffect
{
	public AudioSource target;

	public AudioMixerGroup firstPersonOutput;

	public AudioMixerGroup thirdPersonOutput;

	public virtual void SetupEffect(Effect effect)
	{
		BaseViewModel componentInParent = base.gameObject.GetComponentInParent<BaseViewModel>();
		if ((bool)componentInParent && !BaseViewModel.HideViewmodel)
		{
			MakeFirstPerson();
			return;
		}
		if (effect.gameObject == null)
		{
			MakeThirdPerson();
			return;
		}
		componentInParent = effect.gameObject.GetComponentInParent<BaseViewModel>();
		if ((bool)componentInParent && !BaseViewModel.HideViewmodel)
		{
			MakeFirstPerson();
		}
		else
		{
			MakeThirdPerson();
		}
	}

	private void MakeThirdPerson()
	{
		if ((bool)target)
		{
			target.spatialBlend = 1f;
			if (thirdPersonOutput != null)
			{
				target.outputAudioMixerGroup = thirdPersonOutput;
			}
		}
		SoundPlayer component = base.gameObject.GetComponent<SoundPlayer>();
		if ((bool)component)
		{
			component.MakeThirdPerson();
		}
	}

	private void MakeFirstPerson()
	{
		if ((bool)target)
		{
			target.spatialBlend = 0f;
			if (firstPersonOutput != null)
			{
				target.outputAudioMixerGroup = firstPersonOutput;
			}
		}
		SoundPlayer component = base.gameObject.GetComponent<SoundPlayer>();
		if ((bool)component)
		{
			component.MakeFirstPerson();
		}
	}
}
