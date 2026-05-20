// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewmodelItem
using UnityEngine;

public class ViewmodelItem : MonoBehaviour
{
	private bool vOneRun;

	private bool bWasOn;

	private Animator viewmodelAnimator;

	private void OnEnable()
	{
		viewmodelAnimator = GetComponentInChildren<Animator>();
	}

	private void Update()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return;
		}
		Item item = FindItem();
		if (item != null)
		{
			if (item.IsOn() != bWasOn || !vOneRun)
			{
				bWasOn = item.IsOn();
				OnOffStateChanged();
			}
			vOneRun = true;
		}
	}

	private void OnOffStateChanged()
	{
		if (bWasOn)
		{
			SendMessage("OnItemOn", SendMessageOptions.DontRequireReceiver);
			viewmodelAnimator.SetBool("on", value: true);
		}
		else
		{
			SendMessage("OnItemOff", SendMessageOptions.DontRequireReceiver);
			viewmodelAnimator.SetBool("on", value: false);
		}
	}

	private Item FindItem()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return null;
		}
		return null;
	}
}
