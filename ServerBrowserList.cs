// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerBrowserList
using EasyAntiCheat.Client;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ServerBrowserList : MonoBehaviour
{
	public enum QueryType
	{
		RegularInternet,
		Friends,
		History,
		LAN,
		Favourites
	}

	[Serializable]
	public struct ServerKeyvalues
	{
		public string key;

		public string value;
	}

	internal HServerListRequest request = HServerListRequest.Invalid;

	internal ISteamMatchmakingServerListResponse serverReponder;

	public QueryType queryType;

	public ServerKeyvalues[] keyValues = new ServerKeyvalues[0];

	internal int servers;

	internal int players;

	public bool shouldShowSecureServers;

	public ServerBrowserCategory categoryButton;

	public bool startActive;

	public ServerBrowserItem itemTemplate;

	internal bool isDirty;

	internal List<ServerBrowser.Server> serverList = new List<ServerBrowser.Server>();

	internal string sortOrder = "pingDesc";

	private float nextRebuild;

	public int serverCount => itemTemplate.transform.parent.childCount - 1;

	public bool IsCheater()
	{
		if (SteamApps.BIsVACBanned())
		{
			return true;
		}
		if (!Runtime.Initialized || !Runtime.IsActive())
		{
			return true;
		}
		return false;
	}

	public void Refresh()
	{
		if (request != HServerListRequest.Invalid)
		{
			return;
		}
		Clear();
		if ((bool)categoryButton)
		{
			categoryButton.ServerStats(0, 0);
		}
		shouldShowSecureServers = !IsCheater();
		if (!shouldShowSecureServers)
		{
			UnityEngine.Debug.Log("Showing only insecure servers because you are VAC banned or don't have EAC enabled");
		}
		List<MatchMakingKeyValuePair_t> list = new List<MatchMakingKeyValuePair_t>();
		list.Add(new MatchMakingKeyValuePair_t
		{
			m_szKey = "gamedir",
			m_szValue = "rust"
		});
		if (queryType == QueryType.RegularInternet)
		{
			if (shouldShowSecureServers)
			{
				list.Add(new MatchMakingKeyValuePair_t
				{
					m_szKey = "secure",
					m_szValue = "1"
				});
			}
			list.Add(new MatchMakingKeyValuePair_t
			{
				m_szKey = "and",
				m_szValue = (1 + keyValues.Length).ToString()
			});
			list.Add(new MatchMakingKeyValuePair_t
			{
				m_szKey = "gametype",
				m_szValue = "v" + 1252
			});
			ServerKeyvalues[] array = keyValues;
			for (int i = 0; i < array.Length; i++)
			{
				ServerKeyvalues serverKeyvalues = array[i];
				list.Add(new MatchMakingKeyValuePair_t
				{
					m_szKey = serverKeyvalues.key,
					m_szValue = serverKeyvalues.value
				});
			}
		}
		MatchMakingKeyValuePair_t[] array2 = list.ToArray();
		if (queryType == QueryType.RegularInternet)
		{
			request = SteamMatchmakingServers.RequestInternetServerList(SteamSystem.STEAM_APPID, array2, (uint)array2.Length, serverReponder);
		}
		else if (queryType == QueryType.Friends)
		{
			list = new List<MatchMakingKeyValuePair_t>();
			array2 = list.ToArray();
			request = SteamMatchmakingServers.RequestFriendsServerList(SteamSystem.STEAM_APPID, array2, (uint)array2.Length, serverReponder);
		}
		else if (queryType == QueryType.Favourites)
		{
			list = new List<MatchMakingKeyValuePair_t>();
			array2 = list.ToArray();
			request = SteamMatchmakingServers.RequestFavoritesServerList(SteamSystem.STEAM_APPID, array2, (uint)array2.Length, serverReponder);
		}
		else if (queryType == QueryType.LAN)
		{
			request = SteamMatchmakingServers.RequestLANServerList(SteamSystem.STEAM_APPID, serverReponder);
		}
		else if (queryType == QueryType.History)
		{
			request = SteamMatchmakingServers.RequestHistoryServerList(SteamSystem.STEAM_APPID, array2, (uint)array2.Length, serverReponder);
		}
	}

	public void SteamInit()
	{
		if (serverReponder == null)
		{
			serverReponder = new ISteamMatchmakingServerListResponse(ServerResponded, ServerFailedToRespond, RefreshComplete);
			Invoke("Refresh", 2f);
		}
	}

	public void OnDestroy()
	{
		if (request != HServerListRequest.Invalid && NativeMethods.SteamMatchmaking() != IntPtr.Zero)
		{
			SteamMatchmakingServers.ReleaseRequest(request);
			request = HServerListRequest.Invalid;
		}
		serverReponder = null;
	}

	private void ServerResponded(HServerListRequest hRequest, int iServer)
	{
		gameserveritem_t serverDetails = SteamMatchmakingServers.GetServerDetails(hRequest, iServer);
		if (serverDetails.m_bSecure && !shouldShowSecureServers)
		{
			return;
		}
		ServerBrowser.Server server = default(ServerBrowser.Server);
		server.id = iServer;
		server.name = serverDetails.GetServerName();
		server.players = 0;
		server.maxplayers = 0;
		server.map = serverDetails.GetMap();
		server.ping = serverDetails.m_nPing;
		server.ip = serverDetails.m_NetAdr.GetIP();
		server.address = serverDetails.m_NetAdr.GetConnectionAddressString();
		server.port = serverDetails.m_NetAdr.GetConnectionPort();
		server.queryPort = serverDetails.m_NetAdr.GetQueryPort();
		server.gamedir = serverDetails.GetGameDir();
		server.description = serverDetails.GetGameDescription();
		server.steamid = serverDetails.m_steamID.m_SteamID;
		string gameTags = serverDetails.GetGameTags();
		Client.ServerStatus serverStatus = Client.ServerStatus.Normal;
		if (SingletonComponent<Client>.Instance != null)
		{
			serverStatus = SingletonComponent<Client>.Instance.GetServerStatus(server.address);
			if (serverStatus == Client.ServerStatus.Blacklisted)
			{
				return;
			}
		}
		if (!string.IsNullOrEmpty(gameTags))
		{
			string[] array = gameTags.Split(',');
			foreach (string text in array)
			{
				if (text.StartsWith("cp"))
				{
					server.players = text.Substring(2).ToInt();
				}
				if (text.StartsWith("mp"))
				{
					server.maxplayers = text.Substring(2).ToInt();
				}
				if (text.ToLower() == "official" && serverStatus != Client.ServerStatus.Official)
				{
					UnityEngine.Debug.Log("Server Not Official: " + server.address + " / " + server.name);
					return;
				}
			}
		}
		if (server.players < 120)
		{
			server.players = serverDetails.m_nPlayers;
		}
		AddServer(server);
		servers++;
		players += server.players;
		if ((bool)categoryButton)
		{
			categoryButton.ServerStats(players, servers);
		}
	}

	private void ServerFailedToRespond(HServerListRequest hRequest, int iServer)
	{
	}

	private void RefreshComplete(HServerListRequest hRequest, EMatchMakingServerResponse response)
	{
		if (request != HServerListRequest.Invalid)
		{
			SteamMatchmakingServers.ReleaseRequest(request);
			request = HServerListRequest.Invalid;
		}
	}

	public void Awake()
	{
		itemTemplate.gameObject.SetActive(value: false);
		SteamInit();
		if ((bool)categoryButton)
		{
			categoryButton.GetComponent<Button>().onClick.AddListener(delegate
			{
				SetActiveList();
			});
		}
		base.gameObject.SetActive(value: false);
		if (startActive)
		{
			Invoke("SetActiveList", 0.2f);
		}
	}

	public void Clear()
	{
		RemoveServers();
		serverList.Clear();
		servers = 0;
		players = 0;
		isDirty = true;
	}

	public void AddServer(ServerBrowser.Server server)
	{
		isDirty = true;
		serverList.Add(server);
	}

	public void RemoveServers()
	{
		itemTemplate.gameObject.SetActive(value: true);
		for (int i = 0; i < itemTemplate.transform.parent.childCount; i++)
		{
			Transform child = itemTemplate.transform.parent.GetChild(i);
			if (!(child.gameObject == itemTemplate.gameObject))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		itemTemplate.gameObject.SetActive(value: false);
	}

	public void Rebuild()
	{
		isDirty = false;
		RemoveServers();
		int num = 0;
		foreach (ServerBrowser.Server sortedServer in GetSortedServers())
		{
			ServerBrowserItem component = UnityEngine.Object.Instantiate(itemTemplate.gameObject).GetComponent<ServerBrowserItem>();
			component.transform.SetParent(itemTemplate.transform.parent, worldPositionStays: false);
			component.Init(sortedServer);
			component.gameObject.SetActive(value: true);
			num++;
			if (num > 100)
			{
				break;
			}
		}
	}

	private IOrderedEnumerable<ServerBrowser.Server> GetSortedServers()
	{
		if (sortOrder == "ping")
		{
			return from x in serverList
				orderby x.ping descending
				select x;
		}
		if (sortOrder == "servername")
		{
			return from x in serverList
				orderby x.name
				select x;
		}
		if (sortOrder == "servernameDesc")
		{
			return from x in serverList
				orderby x.name descending
				select x;
		}
		if (sortOrder == "players")
		{
			return from x in serverList
				orderby x.players descending
				select x;
		}
		if (sortOrder == "playersDesc")
		{
			return from x in serverList
				orderby x.players
				select x;
		}
		return from x in serverList
			orderby x.ping
			select x;
	}

	public void Update()
	{
		if (isDirty && nextRebuild < Time.realtimeSinceStartup)
		{
			Rebuild();
			nextRebuild = Time.realtimeSinceStartup + 1f;
		}
	}

	public void SetActiveList()
	{
		foreach (ServerBrowserList sibling in base.transform.GetSiblings<ServerBrowserList>())
		{
			sibling.gameObject.SetActive(value: false);
		}
		foreach (Button sibling2 in categoryButton.transform.GetSiblings<Button>())
		{
			sibling2.interactable = true;
		}
		categoryButton.GetComponent<Button>().interactable = false;
		base.gameObject.SetActive(value: true);
	}

	public void SearchChanged(string searchtext)
	{
		isDirty = true;
	}

	public void OrderBy(string strBy)
	{
		isDirty = true;
		sortOrder = strBy;
		nextRebuild = 0f;
	}
}
