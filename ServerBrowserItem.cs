// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerBrowserItem
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class ServerBrowserItem : MonoBehaviour
{
	public Text serverName;

	public Text mapName;

	public Text playerCount;

	public Text ping;

	public Toggle favourited;

	private ServerBrowser.Server server;

	public bool isFavourited
	{
		get
		{
			int favoriteGameCount = SteamMatchmaking.GetFavoriteGameCount();
			for (int i = 0; i < favoriteGameCount; i++)
			{
				ushort pnConnPort;
				uint pnIP;
				if (SteamMatchmaking.GetFavoriteGame(i, out AppId_t pnAppID, out pnIP, out pnConnPort, out ushort _, out uint punFlags, out uint _) && !(pnAppID != SteamSystem.STEAM_APPID) && (punFlags & 1) == 1 && pnIP == server.ip && pnConnPort == server.port)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void Init(ServerBrowser.Server s)
	{
		server = s;
		serverName.text = s.name;
		playerCount.text = $"{s.players}/{s.maxplayers}";
		mapName.text = s.map;
		ping.text = s.ping.ToString();
		CheckFavouriteStatus();
	}

	public void OnClicked()
	{
		GetComponentInParent<ServerBrowser>().SelectServer(server);
	}

	public void CheckFavouriteStatus()
	{
		favourited.isOn = isFavourited;
	}

	public void OnFavouriteToggle(bool favourite)
	{
		if (favourite)
		{
			SteamMatchmaking.AddFavoriteGame(SteamSystem.STEAM_APPID, server.ip, (ushort)server.port, (ushort)server.queryPort, 1u, 0u);
		}
		else
		{
			SteamMatchmaking.RemoveFavoriteGame(SteamSystem.STEAM_APPID, server.ip, (ushort)server.port, (ushort)server.queryPort, 1u);
		}
	}
}
