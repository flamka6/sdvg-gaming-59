// DecompilerFi decompiler from Assembly-CSharp.dll class: CursorManager
using UnityEngine;

public class CursorManager : MonoBehaviour
{
	private static int iHoldOpen;

	private void Start()
	{
	}

	private void Update()
	{
		if (iHoldOpen == 0)
		{
			SwitchToGame();
		}
		else
		{
			SwitchToUI();
		}
		iHoldOpen = 0;
	}

	private void SwitchToGame()
	{
		if (Cursor.lockState != CursorLockMode.Locked)
		{
			Cursor.lockState = CursorLockMode.Locked;
		}
		if (Cursor.visible)
		{
			Cursor.visible = false;
		}
	}

	private void SwitchToUI()
	{
		if (Cursor.lockState != 0)
		{
			Cursor.lockState = CursorLockMode.None;
		}
		if (!Cursor.visible)
		{
			Cursor.visible = true;
		}
	}

	public static void HoldOpen(bool cursorVisible = false)
	{
		iHoldOpen++;
	}
}
