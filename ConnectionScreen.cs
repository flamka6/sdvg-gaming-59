// DecompilerFi decompiler from Assembly-CSharp.dll class: ConnectionScreen
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConnectionScreen : SingletonComponent<ConnectionScreen>
{
	public Text statusText;

	public Text serverName;

	public GameObject disconnectButton;

	public GameObject retryButton;

	public UnityEvent onShowConnectionScreen = new UnityEvent();

	internal ServerBrowser.Server currentServer;

	public static void Show()
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance)
		{
			SingletonComponent<ConnectionScreen>.Instance.onShowConnectionScreen.Invoke();
		}
	}

	public static void UpdateServer(ServerBrowser.Server server)
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance)
		{
			SingletonComponent<ConnectionScreen>.Instance.currentServer = server;
			SingletonComponent<ConnectionScreen>.Instance.serverName.text = server.name;
			SingletonComponent<ConnectionScreen>.Instance.disconnectButton.SetActive(value: true);
			SingletonComponent<ConnectionScreen>.Instance.retryButton.SetActive(value: false);
		}
	}

	public static void FailedWith(string str)
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance)
		{
			SingletonComponent<ConnectionScreen>.Instance.statusText.text = "Connection Failed: " + str;
			SingletonComponent<ConnectionScreen>.Instance.disconnectButton.SetActive(value: false);
			SingletonComponent<ConnectionScreen>.Instance.retryButton.SetActive(value: true);
		}
	}

	public static void FailedWithException(Exception e)
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance)
		{
			SingletonComponent<ConnectionScreen>.Instance.statusText.text = "Exception: " + e.Message;
			SingletonComponent<ConnectionScreen>.Instance.disconnectButton.SetActive(value: false);
			SingletonComponent<ConnectionScreen>.Instance.retryButton.SetActive(value: true);
		}
	}

	public static void SetStatus(string status)
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance)
		{
			SingletonComponent<ConnectionScreen>.Instance.statusText.text = status;
		}
	}

	public static void DisconnectReason(string str)
	{
		if ((bool)SingletonComponent<ConnectionScreen>.Instance && (bool)SingletonComponent<ConnectionScreen>.Instance.statusText && (bool)SingletonComponent<ConnectionScreen>.Instance.disconnectButton && (bool)SingletonComponent<ConnectionScreen>.Instance.retryButton)
		{
			SingletonComponent<ConnectionScreen>.Instance.statusText.text = "Disconnected: " + str;
			SingletonComponent<ConnectionScreen>.Instance.disconnectButton.SetActive(value: false);
			SingletonComponent<ConnectionScreen>.Instance.retryButton.SetActive(value: true);
		}
	}

	public void RetryConnection()
	{
		if (!string.IsNullOrEmpty(currentServer.address))
		{
			SetStatus("reconnecting");
			ConsoleSystem.Run.Client.Normal("client.connect", currentServer.address);
		}
		else
		{
			SetStatus("reconnect_error_no_address");
		}
	}
}
