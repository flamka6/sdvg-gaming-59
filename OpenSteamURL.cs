// DecompilerFi decompiler from Assembly-CSharp.dll class: OpenSteamURL
using Steamworks;
using UnityEngine;

public class OpenSteamURL : MonoBehaviour
{
	public void OpenURL(string url)
	{
		UnityEngine.Debug.Log("Opening " + url);
		SteamFriends.ActivateGameOverlayToWebPage(url);
	}
}
