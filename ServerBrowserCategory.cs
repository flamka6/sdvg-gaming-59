// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerBrowserCategory
using UnityEngine;
using UnityEngine.UI;

public class ServerBrowserCategory : MonoBehaviour
{
	public Text serverCountText;

	public void ServerStats(int players, int servers)
	{
		serverCountText.text = $"{players:N0} players\n{servers:N0} servers";
	}
}
