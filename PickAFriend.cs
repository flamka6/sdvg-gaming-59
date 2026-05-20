// DecompilerFi decompiler from Assembly-CSharp.dll class: PickAFriend
using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PickAFriend : UIDialog
{
	public InputField input;

	public Action<ulong> onSelected;

	public override void OpenDialog()
	{
		input.text = string.Empty;
	}

	public void SelectTextField()
	{
		EventSystem.current.SetSelectedGameObject(input.gameObject, null);
		input.ActivateInputField();
	}

	public void DoAssign(ulong steamid)
	{
		if (onSelected != null)
		{
			onSelected(steamid);
		}
		CloseDialog();
	}

	public void Cancel()
	{
		CloseDialog();
	}
}
