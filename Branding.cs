// DecompilerFi decompiler from Assembly-CSharp.dll class: Branding
using System;
using UnityEngine;
using UnityEngine.UI;

public class Branding : MonoBehaviour
{
	public Text versionText;

	public CanvasGroup canvasGroup;

	private void Start()
	{
		InvokeRepeating("UpdateText", 0f, 10f);
	}

	private void Update()
	{
		canvasGroup.alpha = ((!graphics.branding) ? 0f : 1f);
	}

	private void UpdateText()
	{
		string text = MiniRaven.GetOS();
		if (text == "windows")
		{
			text = "win";
		}
		if (text == "linux")
		{
			text = "lin";
		}
		if (IntPtr.Size == 4)
		{
			text += "32";
		}
		versionText.text = text + " / " + SteamSystem.currentVersion;
	}
}
