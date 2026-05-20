// DecompilerFi decompiler from Assembly-CSharp.dll class: HideIfOwnerFirstPerson
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class HideIfOwnerFirstPerson : EntityComponent<BaseEntity>
{
	public GameObject[] disableGameObjects;

	protected bool lastHidden;

	private Dictionary<Renderer, ShadowCastingMode> previousValues = new Dictionary<Renderer, ShadowCastingMode>();

	public void LateUpdate()
	{
		if (base.baseEntity == null)
		{
			return;
		}
		bool flag = ShouldHide();
		if (lastHidden == flag)
		{
			return;
		}
		lastHidden = flag;
		if (flag)
		{
			SetShadowsOnly(base.gameObject);
		}
		else
		{
			RevertShadowsOnly(base.gameObject);
		}
		if (disableGameObjects != null)
		{
			GameObject[] array = disableGameObjects;
			foreach (GameObject gameObject in array)
			{
				gameObject.SetActive(!flag);
			}
		}
	}

	public bool ShouldHide()
	{
		BasePlayer basePlayer = base.baseEntity.GetParentEntity() as BasePlayer;
		if (basePlayer == null)
		{
			return false;
		}
		if (!basePlayer.IsLocalPlayer())
		{
			return false;
		}
		return basePlayer.currentViewMode == BasePlayer.CameraMode.FirstPerson;
	}

	private void SetShadowsOnly(GameObject root)
	{
		RevertShadowsOnly(root);
		Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>(includeInactive: true);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer is ParticleSystemRenderer || renderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
			{
				continue;
			}
			if (renderer.shadowCastingMode == ShadowCastingMode.Off)
			{
				if (renderer.enabled)
				{
					if (!previousValues.ContainsKey(renderer))
					{
						previousValues.Add(renderer, renderer.shadowCastingMode);
					}
					renderer.enabled = false;
				}
			}
			else
			{
				if (!previousValues.ContainsKey(renderer))
				{
					previousValues.Add(renderer, renderer.shadowCastingMode);
				}
				renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
			}
		}
	}

	private void RevertShadowsOnly(GameObject root)
	{
		foreach (KeyValuePair<Renderer, ShadowCastingMode> previousValue in previousValues)
		{
			if (!(previousValue.Key == null))
			{
				if (previousValue.Value == ShadowCastingMode.Off)
				{
					previousValue.Key.enabled = true;
					return;
				}
				previousValue.Key.shadowCastingMode = previousValue.Value;
			}
		}
		previousValues.Clear();
	}
}
