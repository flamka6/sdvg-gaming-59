// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerBrowser
using System;
using UnityEngine;
using UnityEngine.Events;

public class ServerBrowser : MonoBehaviour
{
	public struct Server
	{
		public string name;

		public int players;

		public int maxplayers;

		public string map;

		public int ping;

		public string address;

		public uint ip;

		public int port;

		public int queryPort;

		public int id;

		public string gamedir;

		public string description;

		public ulong steamid;
	}

	[Serializable]
	public class OnServerSelected : UnityEvent<Server>
	{
	}

	public string orderBy = "pingDesc";

	public OnServerSelected onServerSelected = new OnServerSelected();

	internal Server selectedServer;

	public void RefreshAll()
	{
		ServerBrowserList[] componentsInChildren = GetComponentsInChildren<ServerBrowserList>(includeInactive: true);
		foreach (ServerBrowserList serverBrowserList in componentsInChildren)
		{
			serverBrowserList.Refresh();
		}
	}

	public void SearchChanged(string serchText)
	{
		ServerBrowserList[] componentsInChildren = GetComponentsInChildren<ServerBrowserList>(includeInactive: true);
		foreach (ServerBrowserList serverBrowserList in componentsInChildren)
		{
			serverBrowserList.SearchChanged(serchText);
		}
	}

	public void SetOrder(string strBy)
	{
		if (orderBy == strBy)
		{
			strBy += "Desc";
		}
		orderBy = strBy;
		ServerBrowserList[] componentsInChildren = GetComponentsInChildren<ServerBrowserList>(includeInactive: true);
		foreach (ServerBrowserList serverBrowserList in componentsInChildren)
		{
			serverBrowserList.OrderBy(orderBy);
		}
	}

	public void SelectServer(Server server)
	{
		selectedServer = server;
		onServerSelected.Invoke(server);
	}

	public void JoinSelectedServer()
	{
	}
}
