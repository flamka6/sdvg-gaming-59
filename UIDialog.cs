// DecompilerFi decompiler from Assembly-CSharp.dll class: UIDialog
using System;
using UnityEngine;

public class UIDialog : ListComponent<UIDialog>
{
	[NonSerialized]
	public bool isClosing;

	public static bool isOpen => ListComponent<UIDialog>.InstanceList.Count > 0;

	public virtual void OpenDialog()
	{
	}

	public virtual void CloseDialog()
	{
		PlayerInput.IgnoreCurrentKeys();
		isClosing = true;
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
