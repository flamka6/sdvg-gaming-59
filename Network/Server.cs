// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Server
using Network.Visibility;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Network
{
	public abstract class Server : NetworkPeer
	{
		public int maxConnections = 512;

		public string ip = string.Empty;

		public int port = 5678;

		public bool compressionEnabled;

		public bool logging;

		public Manager visibility = new Manager();

		public Action<string, Connection> onDisconnected;

		public bool debug;

		internal uint lastValueGiven = 1024u;

		public List<Connection> connections = new List<Connection>();

		private Dictionary<ulong, Connection> connectionByGUID = new Dictionary<ulong, Connection>();

		public abstract bool IsConnected();

		public void Reset()
		{
			ResetUIDs();
		}

		public virtual bool Start()
		{
			return true;
		}

		public virtual void Stop(string shutdownMsg)
		{
		}

		public virtual void Cycle()
		{
		}

		public abstract void Kick(Connection cn, string message);

		public uint TakeUID()
		{
			if (lastValueGiven > 4294967263u)
			{
				UnityEngine.Debug.LogError("TakeUID - hitting ceiling limit!" + lastValueGiven);
			}
			lastValueGiven++;
			return lastValueGiven;
		}

		public void ReturnUID(uint uid)
		{
		}

		internal void ResetUIDs()
		{
			lastValueGiven = 1024u;
		}

		public Networkable CreateNetworkable()
		{
			Networkable networkable = new Networkable();
			networkable.ID = TakeUID();
			networkable.sv = this;
			return networkable;
		}

		public Networkable CreateNetworkable(uint uid)
		{
			Networkable networkable = new Networkable();
			networkable.ID = uid;
			networkable.sv = this;
			if (uid > lastValueGiven)
			{
				lastValueGiven = uid;
			}
			return networkable;
		}

		protected void OnDisconnected(string strReason, Connection cn)
		{
			if (cn != null)
			{
				cn.connected = false;
				if (onDisconnected != null)
				{
					onDisconnected(strReason, cn);
				}
				RemoveConnection(cn);
			}
		}

		protected Connection FindConnection(ulong guid)
		{
			if (connectionByGUID.TryGetValue(guid, out Connection value))
			{
				return value;
			}
			return null;
		}

		protected abstract void OnNewConnection();

		protected void OnNewConnection(Connection connection)
		{
			connection.connectionTime = Time.realtimeSinceStartup;
			connections.Add(connection);
			connectionByGUID.Add(connection.guid, connection);
			write.Start();
			write.PacketID(Message.Type.Welcome);
			write.Send(new SendInfo(connection));
		}

		protected void RemoveConnection(Connection connection)
		{
			connectionByGUID.Remove(connection.guid);
			connections.Remove(connection);
			connection.OnDisconnected();
		}

		public abstract int GetAveragePing(Connection connection);
	}
}
