// DecompilerFi decompiler from Assembly-CSharp.dll class: SteamUserButton
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class SteamUserButton : MonoBehaviour
{
	public Text steamName;

	public RawImage avatar;

	public Color textColorInGame;

	public Color textColorOnline;

	public Color textColorNormal;

	public void UpdateFromUser(ulong steamid, bool isInThisGame, bool isOnline)
	{
		CSteamID steamIDFriend = new CSteamID(steamid);
		steamName.text = SteamFriends.GetFriendPersonaName(steamIDFriend);
		avatar.texture = SingletonComponent<SteamSystem>.Instance.GetAvatarTexture(steamid);
		if (isInThisGame)
		{
			steamName.color = textColorInGame;
		}
		else if (isOnline)
		{
			steamName.color = textColorOnline;
		}
		else
		{
			steamName.color = textColorNormal;
		}
	}
}
