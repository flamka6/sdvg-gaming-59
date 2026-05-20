// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Implementation.Raknet.Server
using UnityEngine;

namespace Network.Implementation.Raknet
{
	public class Server : Network.Server
	{
		private Peer peer;

		internal bool isLogging;

		public override bool IsConnected()
		{
			return peer != null;
		}

		public override bool Start()
		{
			peer = Peer.CreateServer(ip, port, maxConnections);
			if (peer == null)
			{
				return false;
			}
			write = new Write(peer);
			read = new Read(peer);
			return true;
		}

		public override void Stop(string shutdownMsg)
		{
			if (peer != null)
			{
				UnityEngine.Debug.Log("[SERVER] Shutting Down (" + shutdownMsg + ")");
				(write as Write).Shutdown();
				(read as Read).Shutdown();
				using (new TimeWarning("ServerStop"))
				{
					peer.Close();
					peer = null;
					base.Stop(shutdownMsg);
				}
			}
		}

		public override void Kick(Connection cn, string message)
		{
			if (peer != null)
			{
				if (write.Start())
				{
					write.PacketID(Message.Type.DisconnectReason);
					write.String(message);
					write.Send(new SendInfo(cn)
					{
						method = SendMethod.ReliableUnordered
					});
				}
				UnityEngine.Debug.Log(cn.ToString() + " kicked: " + message);
				peer.Kick(cn);
				OnDisconnected("Kicked: " + message, cn);
			}
		}

		internal bool HandleRaknetPacket(byte type, RaknetConnection connection)
		{
			if (type >= 140)
			{
				return false;
			}
			switch (type)
			{
			case 19:
				OnNewConnection();
				return true;
			case 21:
				if (connection != null)
				{
					OnDisconnected("Disconnected", connection);
				}
				return true;
			case 22:
				if (connection != null)
				{
					OnDisconnected("Timed Out", connection);
				}
				return true;
			default:
				UnityEngine.Debug.LogError("[SERVER] Unhandled Raknet packet " + type);
				return true;
			}
		}

		internal void UnconnectedPacket()
		{
			byte type = peer.ReadUInt8();
			if (!HandleRaknetPacket(type, null))
			{
			}
		}

		internal void ConnectedPacket(RaknetConnection connection)
		{
			byte b = peer.ReadUInt8();
			if (!HandleRaknetPacket(b, connection))
			{
				b = (byte)(b - 140);
				Message packet = StartMessage((Message.Type)b, connection, Time.realtimeSinceStartup - peer.incomingAge);
				if (onMessage != null)
				{
					onMessage(packet);
				}
			}
		}

		private void UpdateLogging()
		{
			bool flag = net.log && IsConnected();
			if (flag != isLogging && peer != null)
			{
				isLogging = flag;
				if (isLogging)
				{
					peer.StartLogging("client");
				}
				else
				{
					peer.StopLogging();
				}
			}
		}

		public override void Cycle()
		{
			UpdateLogging();
			base.Cycle();
			if (!IsConnected())
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			while (peer.Receive())
			{
				RaknetConnection raknetConnection = FindConnection(peer.incomingGUID) as RaknetConnection;
				if (raknetConnection == null)
				{
					UnconnectedPacket();
				}
				else
				{
					ConnectedPacket(raknetConnection);
				}
				float num = Time.realtimeSinceStartup - realtimeSinceStartup;
				if (num > 0.1f)
				{
					break;
				}
			}
		}

		protected override void OnNewConnection()
		{
			RaknetConnection raknetConnection = new RaknetConnection();
			raknetConnection.guid = peer.incomingGUID;
			raknetConnection.ipaddress = peer.incomingAddress;
			OnNewConnection(raknetConnection);
		}

		public override string GetDebug(Connection connection)
		{
			if (connection == null)
			{
				return peer.GetStatisticsString(0uL);
			}
			return peer.GetStatisticsString(connection.guid);
		}

		public override int GetAveragePing(Connection connection)
		{
			return peer.GetPingAverage(connection.guid);
		}

		public override ulong GetStat(Connection connection, StatTypeLong type)
		{
			return peer.GetStat(connection, type);
		}
	}
}
