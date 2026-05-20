// DecompilerFi decompiler from Assembly-CSharp.dll class: SteamFriendsList
using Steamworks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SteamFriendsList : MonoBehaviour
{
	[Serializable]
	public class onFriendSelectedEvent : UnityEvent<ulong>
	{
	}

	public struct Friend
	{
		public CSteamID steamid;

		public EPersonaState state;

		public string name;

		public bool playingGame;

		public FriendGameInfo_t friendGameInfo;

		public bool IsInThisGame()
		{
			if (!playingGame)
			{
				return false;
			}
			return friendGameInfo.m_gameID.AppID() == SteamSystem.STEAM_APPID;
		}

		public bool IsOnline()
		{
			return state == EPersonaState.k_EPersonaStateOnline;
		}
	}

	[InspectorFlags]
	public EFriendFlags friendTypes;

	public RectTransform targetPanel;

	public SteamUserButton userButton;

	public onFriendSelectedEvent onFriendSelected;

	private List<Friend> friends;

	private void OnEnable()
	{
		Refresh();
	}

	public void Refresh()
	{
		int friendCount = SteamFriends.GetFriendCount(friendTypes);
		friends = new List<Friend>();
		for (int i = 0; i < friendCount; i++)
		{
			CSteamID friendByIndex = SteamFriends.GetFriendByIndex(i, friendTypes);
			Friend friend = default(Friend);
			Friend friend2 = friend;
			friend2.steamid = friendByIndex;
			friend2.name = SteamFriends.GetFriendPersonaName(friendByIndex);
			friend2.state = SteamFriends.GetFriendPersonaState(friendByIndex);
			friend = friend2;
			friend.playingGame = SteamFriends.GetFriendGamePlayed(friendByIndex, out friend.friendGameInfo);
			friends.Add(friend);
		}
		FilterSearch(string.Empty);
	}

	public void FilterSearch(string name)
	{
		IEnumerable<Friend> source = from x in friends
			where x.name.Contains(name, CompareOptions.IgnoreCase)
			select x;
		targetPanel.DestroyChildren();
		int num = 0;
		foreach (Friend item in from x in source
			orderby x.IsOnline() descending, x.IsInThisGame() descending, x.name
			select x)
		{
			Friend current = item;
			GameObject gameObject = UnityEngine.Object.Instantiate(userButton.gameObject);
			gameObject.transform.SetParent(targetPanel, worldPositionStays: false);
			gameObject.GetComponent<SteamUserButton>().UpdateFromUser(current.steamid.m_SteamID, current.IsInThisGame(), current.IsOnline());
			ulong steamid = current.steamid.m_SteamID;
			gameObject.GetComponent<Button>().onClick.AddListener(delegate
			{
				FriendSelected(steamid);
			});
			num++;
			if (num > 20)
			{
				break;
			}
		}
	}

	private void FriendSelected(ulong steamid)
	{
		onFriendSelected.Invoke(steamid);
	}
}
