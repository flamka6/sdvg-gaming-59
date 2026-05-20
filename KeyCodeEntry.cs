// DecompilerFi decompiler from Assembly-CSharp.dll class: KeyCodeEntry
using System;
using UnityEngine.UI;

public class KeyCodeEntry : UIDialog
{
	public Text textDisplay;

	public Action<string> onCodeEntered;

	private string textEntered;

	protected override void OnEnable()
	{
		base.OnEnable();
		textEntered = string.Empty;
		textDisplay.text = textEntered;
	}

	public void Cancel()
	{
		CloseDialog();
	}

	public void ClearCode()
	{
		textEntered = string.Empty;
		textDisplay.text = string.Empty;
	}

	public void EnterNumber(int i)
	{
		if (textEntered.Length != 4)
		{
			textEntered += i.ToString();
			Text text = textDisplay;
			text.text = text.text + i.ToString() + " ";
			if (textEntered.Length == 4)
			{
				Invoke("Finished", 0.3f);
			}
		}
	}

	public void Finished()
	{
		if (onCodeEntered != null)
		{
			onCodeEntered(textEntered);
		}
		CloseDialog();
	}
}
