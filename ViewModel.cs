// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewModel
using System;
using UnityEngine;

public class ViewModel : MonoBehaviour
{
	public BaseViewModel viewModelPrefab;

	[NonSerialized]
	public HeldEntity targetEntity;

	[NonSerialized]
	public BaseViewModel instance;

	public bool ironSights
	{
		set
		{
			if (!(instance == null) && !(instance.ironSights == null))
			{
				instance.ironSights.Enabled = value;
			}
		}
	}

	public void Deploy(BaseEntity parent)
	{
		if (instance != null)
		{
			UnityEngine.Debug.LogWarning("Double Deploy for " + instance);
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(viewModelPrefab.gameObject);
		instance = gameObject.GetComponent<BaseViewModel>();
		AnimationEvents componentInChildren = gameObject.GetComponentInChildren<AnimationEvents>();
		if ((bool)componentInChildren)
		{
			componentInChildren.targetEntity = targetEntity;
		}
		BaseEntityChild baseEntityChild = gameObject.AddComponent<BaseEntityChild>();
		if ((bool)baseEntityChild)
		{
			baseEntityChild.parentEntity = parent;
		}
		gameObject.BroadcastMessage("OnPostNetworkUpdate", parent, SendMessageOptions.DontRequireReceiver);
	}

	public void OnDisable()
	{
		Clear();
	}

	public void Holster()
	{
		Clear();
	}

	public void Clear()
	{
		if (instance != null)
		{
			UnityEngine.Object.Destroy(instance.gameObject);
			instance = null;
		}
	}

	public void OnFrame()
	{
		if (!(instance == null) && MainCamera.isValid)
		{
			instance.OnCameraPositionChanged(MainCamera.mainCamera);
		}
	}

	public void Play(string name)
	{
		if (!(instance == null))
		{
			instance.Play(name);
		}
	}

	public void CrossFade(string name, float duration = 0.2f)
	{
		if (!(instance == null))
		{
			instance.CrossFade(name, duration);
		}
	}

	public void SetBool(string name, bool bState)
	{
		if (!(instance == null))
		{
			instance.SetBool(name, bState);
		}
	}

	public void SetLayerWeight(string name, float bState)
	{
		if (!(instance == null))
		{
			instance.SetLayerWeight(name, bState);
		}
	}
}
