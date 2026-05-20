// DecompilerFi decompiler from Assembly-CSharp.dll class: RenameSleepingBag
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RenameSleepingBag : UIDialog
{
	public InputField input;

	public SleepingBag bag;

	public override void OpenDialog()
	{
		input.text = bag.niceName;
	}

	public void SelectTextField()
	{
		EventSystem.current.SetSelectedGameObject(input.gameObject, null);
		input.ActivateInputField();
	}

	public void DoRename()
	{
		if (!isClosing)
		{
			if ((bool)bag)
			{
				bag.ClientRename(input.text);
			}
			CloseDialog();
		}
	}

	public void Cancel()
	{
		CloseDialog();
	}
}
