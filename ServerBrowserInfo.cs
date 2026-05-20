// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerBrowserInfo
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class ServerBrowserInfo : MonoBehaviour
{
	public GameObject serverInfo;

	public Text serverName;

	public Text serverIP;

	public Text serverPing;

	public Text serverMapName;

	public Text serverPlayerCount;

	public ServerBrowser.Server currentServer;

	public void OnServerUpdated(ServerBrowser.Server server)
	{
		if (string.IsNullOrEmpty(server.address))
		{
			serverInfo.SetActive(value: false);
			return;
		}
		serverName.text = server.name;
		serverIP.text = server.address;
		serverPing.text = server.ping.ToString("N0");
		serverMapName.text = server.map;
		serverPlayerCount.text = $"{server.players:N0} / {server.maxplayers:N0}";
		serverInfo.SetActive(value: true);
		currentServer = server;
	}

	public void JoinServer()
	{
		SteamMatchmaking.AddFavoriteGame(SteamSystem.STEAM_APPID, currentServer.ip, (ushort)currentServer.port, (ushort)currentServer.queryPort, 2u, 0u);
		ConnectionScreen.UpdateServer(currentServer);
		ConnectionScreen.SetStatus("connecting");
		ConnectionScreen.Show();
		Invoke("JoinDelayed", 1f);
	}

	public void JoinDelayed()
	{
		ConsoleSystem.Run.Client.Normal("client.connect", currentServer.address);
	}
}
