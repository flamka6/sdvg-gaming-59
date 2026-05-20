// DecompilerFi decompiler from Assembly-CSharp.dll class: UIIngame
using UnityEngine;

public class UIIngame : MonoBehaviour
{
	public UIPrefab uiSleeping;

	public UIPrefab uiDeath;

	public UIPrefab uiHUD;

	public UIPrefab uiTweaks;

	private void Update()
	{
		UIPrefab uIPrefab = DetermineActiveUI();
		if (uIPrefab != uiSleeping)
		{
			uiSleeping.SetVisible(visible: false);
		}
		if (uIPrefab != uiDeath)
		{
			uiDeath.SetVisible(visible: false);
		}
		if (uIPrefab != uiHUD)
		{
			uiHUD.SetVisible(visible: false);
		}
		if (uIPrefab != uiTweaks)
		{
			uiTweaks.SetVisible(visible: false);
		}
		if (uIPrefab != null)
		{
			uIPrefab.SetVisible(visible: true);
		}
	}

	private UIPrefab DetermineActiveUI()
	{
		if (LoadingScreen.isOpen)
		{
			return null;
		}
		if (MainMenuSystem.isOpen)
		{
			return null;
		}
		if (!LevelManager.isLoaded)
		{
			return null;
		}
		if (UIDialog.isOpen)
		{
			return null;
		}
		if (TweakUI.isOpen)
		{
			return uiTweaks;
		}
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.IsSpectating())
		{
			return uiHUD;
		}
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.IsDead())
		{
			return uiDeath;
		}
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.IsSleeping())
		{
			return uiSleeping;
		}
		return uiHUD;
	}
}
