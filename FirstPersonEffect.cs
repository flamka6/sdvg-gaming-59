// DecompilerFi decompiler from Assembly-CSharp.dll class: FirstPersonEffect
using UnityEngine;

public class FirstPersonEffect : MonoBehaviour, IEffect
{
	public bool isGunShot;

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
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren)
		{
			audioSource.spatialBlend = 1f;
			if (isGunShot && MainCamera.isValid)
			{
				float num = MainCamera.Distance(base.transform.position);
				float num2 = Mathf.InverseLerp(0f, audioSource.maxDistance, num * 4f);
				audioSource.pitch = 1f - num2 * 0.5f;
			}
		}
	}

	private void MakeFirstPerson()
	{
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren)
		{
			audioSource.spatialBlend = 0f;
		}
	}
}
