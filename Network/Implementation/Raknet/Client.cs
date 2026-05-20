// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Implementation.Raknet.Client
using System;
using UnityEngine;

namespace Network.Implementation.Raknet
{
	public class Client : Network.Client
	{
		private Peer peer;

		private RaknetConnection clientConnection;

		internal bool isLogging;

		public override float pingTime
		{
			get
			{
				if (peer == null || clientConnection == null)
				{
					return 0f;
				}
				return (float)peer.GetPingAverage(clientConnection.guid) / 1000f;
			}
		}

		public override float ToLocalTime(float time)
		{
			return Time.realtimeSinceStartup;
		}

		public override bool IsConnected()
		{
			return peer != null;
		}

		public override bool Connect(string strURL, int port)
		{
			base.Connect(strURL, port);
			peer = Peer.CreateConnection(strURL, port, 12, 400, 0);
			if (peer == null)
			{
				return false;
			}
			write = new Write(peer);
			read = new Read(peer);
			connectedAddress = strURL;
			connectedPort = port;
			clientConnection = new RaknetConnection();
			return true;
		}

		internal bool HandleRaknetPacket(byte type)
		{
			if (type >= 140)
			{
				return false;
			}
			switch (type)
			{
			case 16:
				UnityEngine.Debug.Log("Connection request accepted");
				if (clientConnection.guid != 0L)
				{
					UnityEngine.Debug.LogError("Multiple PacketType.CONNECTION_REQUEST_ACCEPTED");
				}
				clientConnection.guid = peer.incomingGUID;
				return true;
			case 17:
				Disconnect("Connection Attempt Failed", sendReasonToServer: false);
				return true;
			case 21:
				if (clientConnection != null && clientConnection.guid != peer.incomingGUID)
				{
					return true;
				}
				Disconnect(Network.Client.disconnectReason, sendReasonToServer: false);
				return true;
			case 22:
				if (clientConnection == null && clientConnection.guid != peer.incomingGUID)
				{
					return true;
				}
				Disconnect("Timed Out", sendReasonToServer: false);
				return true;
			case 23:
				if (clientConnection == null && clientConnection.guid != peer.incomingGUID)
				{
					return true;
				}
				Disconnect("Connection Banned", sendReasonToServer: false);
				return true;
			default:
				if (clientConnection != null && peer.incomingGUID != clientConnection.guid)
				{
					UnityEngine.Debug.LogWarning("[CLIENT] Unhandled Raknet packet " + type + " from unknown source " + peer.incomingAddress);
					return true;
				}
				UnityEngine.Debug.LogWarning("Unhandled Raknet packet " + type);
				Disconnect("Invalid Raknet Packet " + type, sendReasonToServer: true);
				return true;
			}
		}

		protected void HandleMessage()
		{
			byte b = peer.ReadUInt8();
			ulong incomingGUID = peer.incomingGUID;
			if (HandleRaknetPacket(b))
			{
				return;
			}
			b = (byte)(b - 140);
			if (clientConnection == null)
			{
				UnityEngine.Debug.LogWarning("[CLIENT] Ignoring message " + (Message.Type)b + " " + b + " clientConnection is null");
			}
			else
			{
				if (incomingGUID != clientConnection.guid)
				{
					return;
				}
				if (b > 15)
				{
					UnityEngine.Debug.LogWarning("Invalid Packet (higher than " + Message.Type.Tick + ")");
					Disconnect("Invalid Packet (" + b + ") " + peer.incomingBytes + "b", sendReasonToServer: true);
					return;
				}
				float incomingAge = peer.incomingAge;
				if (incomingAge > 10f)
				{
					incomingAge = 10f;
				}
				Message packet = StartMessage((Message.Type)b, clientConnection, Time.realtimeSinceStartup - peer.incomingAge);
				if (onMessage != null)
				{
					try
					{
						onMessage(packet);
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogException(ex);
						Disconnect(ex.Message + "\n" + ex.StackTrace, sendReasonToServer: true);
					}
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
			if (!IsConnected())
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			while (peer.Receive())
			{
				HandleMessage();
				float num = Time.realtimeSinceStartup - realtimeSinceStartup;
				if (num > 0.1f || !IsConnected())
				{
					break;
				}
			}
		}

		public override void Disconnect(string reason, bool sendReasonToServer)
		{
			if (sendReasonToServer && write != null)
			{
				peer.ErrorLog("Disconnected - " + reason);
				if (write.Start())
				{
					write.PacketID(Message.Type.DisconnectReason);
					write.String(reason);
					write.Send(new SendInfo(broadcast: true)
					{
						method = SendMethod.ReliableUnordered
					});
				}
			}
			if (peer != null)
			{
				peer.Close();
				peer = null;
			}
			write = null;
			read = null;
			connectedAddress = string.Empty;
			connectedPort = 0;
			clientConnection = null;
			OnDisconnected(reason);
		}

		public override string GetDebug(Connection connection)
		{
			if (peer == null)
			{
				return string.Empty;
			}
			if (connection == null)
			{
				return peer.GetStatisticsString(0uL);
			}
			return peer.GetStatisticsString(connection.guid);
		}

		public override ulong GetStat(Connection connection, StatTypeLong type)
		{
			if (peer == null)
			{
				return 0uL;
			}
			return peer.GetStat(connection, type);
		}
	}
}
