// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Client
using Network.Visibility;
using System;

namespace Network
{
	public abstract class Client : NetworkPeer
	{
		public static string disconnectReason;

		public string connectedAddress = "unset";

		public int connectedPort;

		public Action<string> onDisconnected;

		public abstract float pingTime
		{
			get;
		}

		public virtual bool Connect(string strURL, int port)
		{
			disconnectReason = "Disconnected";
			return true;
		}

		public abstract void Cycle();

		public abstract void Disconnect(string reason, bool sendReasonToServer = true);

		public abstract float ToLocalTime(float time);

		public abstract bool IsConnected();

		protected void OnDisconnected(string str)
		{
			if (onDisconnected != null)
			{
				onDisconnected(str);
			}
		}

		public Networkable CreateNetworkable(uint networkID, uint networkGroup)
		{
			Networkable networkable = new Networkable();
			networkable.ID = networkID;
			networkable.group = new Group();
			networkable.group.ID = networkGroup;
			return networkable;
		}

		public void SetupNetworkable(Networkable net)
		{
			net.cl = this;
		}
	}
}
