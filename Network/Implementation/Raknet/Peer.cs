// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Implementation.Raknet.Peer
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Network.Implementation.Raknet
{
	internal class Peer
	{
		public enum PacketReliability
		{
			UNRELIABLE,
			UNRELIABLE_SEQUENCED,
			RELIABLE,
			RELIABLE_ORDERED,
			RELIABLE_SEQUENCED,
			UNRELIABLE_WITH_ACK_RECEIPT,
			RELIABLE_WITH_ACK_RECEIPT,
			RELIABLE_ORDERED_WITH_ACK_RECEIPT
		}

		private IntPtr ptr;

		public uint sentSplitPackets;

		public ulong incomingGUID
		{
			get
			{
				Check();
				return Native.NETRCV_GUID(ptr);
			}
		}

		public string incomingAddress
		{
			get
			{
				Check();
				return GetAddress(incomingGUID);
			}
		}

		public int incomingBits
		{
			get
			{
				Check();
				return Native.NETRCV_LengthBits(ptr);
			}
		}

		public int incomingBitsUnread
		{
			get
			{
				Check();
				return Native.NETRCV_UnreadBits(ptr);
			}
		}

		public int incomingBytes
		{
			get
			{
				Check();
				return incomingBits / 8;
			}
		}

		public int incomingBytesUnread
		{
			get
			{
				Check();
				return incomingBitsUnread / 8;
			}
		}

		public float incomingAge
		{
			get
			{
				Check();
				return Native.NETRCV_GetAge(ptr);
			}
		}

		public static Peer CreateServer(string ip, int port, int maxConnections)
		{
			Peer peer = new Peer();
			peer.ptr = Native.NET_Create();
			if (Native.NET_StartServer(peer.ptr, ip, port, maxConnections) == 0)
			{
				return peer;
			}
			peer.Close();
			string text = StringFromPointer(Native.NET_LastStartupError(peer.ptr));
			UnityEngine.Debug.LogWarning("Couldn't create server on port " + port + " (" + text + ")");
			return null;
		}

		public static Peer CreateConnection(string hostname, int port, int retries, int retryDelay, int timeout)
		{
			Peer peer = new Peer();
			peer.ptr = Native.NET_Create();
			if (Native.NET_StartClient(peer.ptr, hostname, port, retries, retryDelay, timeout) == 0)
			{
				return peer;
			}
			string text = StringFromPointer(Native.NET_LastStartupError(peer.ptr));
			UnityEngine.Debug.LogWarning("Couldn't connect to server " + hostname + ":" + port + " (" + text + ")");
			peer.Close();
			peer = null;
			return null;
		}

		public void Close()
		{
			if (ptr != IntPtr.Zero)
			{
				Native.NET_Close(ptr);
				ptr = IntPtr.Zero;
			}
		}

		public bool Receive()
		{
			if (ptr == IntPtr.Zero)
			{
				return false;
			}
			return Native.NET_Receive(ptr);
		}

		public bool ReadBit()
		{
			return ReadUInt8() != 0;
		}

		public long ReadInt64()
		{
			return BitConverter.ToInt64(ReadBytes(8), 0);
		}

		public int ReadInt32()
		{
			return BitConverter.ToInt32(ReadBytes(4), 0);
		}

		public short ReadInt16()
		{
			return BitConverter.ToInt16(ReadBytes(2), 0);
		}

		public sbyte ReadInt8()
		{
			return (sbyte)ReadUInt8();
		}

		public ulong ReadUInt64()
		{
			return BitConverter.ToUInt64(ReadBytes(8), 0);
		}

		public uint ReadUInt32()
		{
			return BitConverter.ToUInt32(ReadBytes(4), 0);
		}

		public ushort ReadUInt16()
		{
			return BitConverter.ToUInt16(ReadBytes(2), 0);
		}

		public byte ReadUInt8()
		{
			byte[] array = ReadBytes(1);
			return array[0];
		}

		public float ReadFloat()
		{
			return BitConverter.ToSingle(ReadBytes(4), 0);
		}

		public double ReadDouble()
		{
			return BitConverter.ToDouble(ReadBytes(8), 0);
		}

		public unsafe byte[] ReadBytes(int length)
		{
			//IL_0033: Incompatible stack types: I vs Ref
			Check();
			if (length == -1)
			{
				length = incomingBytesUnread;
			}
			byte[] array = new byte[length];
			fixed (byte* data = &((array != null && array.Length != 0) ? ref array[0] : ref *(byte*)null))
			{
				if (!Native.NETRCV_ReadBytes(ptr, data, length))
				{
					UnityEngine.Debug.LogError("NETRCV_ReadBytes returned false");
					return null;
				}
			}
			return array;
		}

		public void SendStart()
		{
			Check();
			Native.NETSND_Start(ptr);
		}

		public void WriteBool(bool val)
		{
			WriteUInt8((byte)(val ? 1 : 0));
		}

		public void WriteUInt8(byte val)
		{
			WriteBytes(new byte[1]
			{
				val
			});
		}

		public void WriteUInt16(ushort val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteUInt32(uint val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteUInt64(ulong val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteInt8(sbyte val)
		{
			WriteBytes(new byte[1]
			{
				(byte)val
			});
		}

		public void WriteInt16(short val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteInt32(int val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteInt64(long val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteFloat(float val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public void WriteDouble(double val)
		{
			WriteBytes(BitConverter.GetBytes(val));
		}

		public unsafe void WriteBytes(byte[] val)
		{
			//IL_001d: Incompatible stack types: I vs Ref
			Check();
			fixed (byte* data = &((val != null && val.Length != 0) ? ref val[0] : ref *(byte*)null))
			{
				Native.NETSND_WriteBytes(ptr, data, val.Length);
			}
		}

		public uint SendBroadcast(Priority priority, SendMethod reliability, sbyte channel)
		{
			Check();
			return Native.NETSND_Broadcast(ptr, ToRaknetPriority(priority), ToRaknetPacketReliability(reliability), channel);
		}

		public uint SendTo(ulong guid, Priority priority, SendMethod reliability, sbyte channel)
		{
			Check();
			return Native.NETSND_Send(ptr, guid, ToRaknetPriority(priority), ToRaknetPacketReliability(reliability), channel);
		}

		public string GetAddress(ulong guid)
		{
			Check();
			return StringFromPointer(Native.NET_GetAddress(ptr, guid));
		}

		private static string StringFromPointer(IntPtr p)
		{
			if (p == IntPtr.Zero)
			{
				return string.Empty;
			}
			return Marshal.PtrToStringAnsi(p);
		}

		public int ToRaknetPriority(Priority priority)
		{
			switch (priority)
			{
			case Priority.Immediate:
				return 0;
			case Priority.High:
				return 1;
			case Priority.Medium:
				return 2;
			default:
				return 3;
			}
		}

		public int ToRaknetPacketReliability(SendMethod priority)
		{
			switch (priority)
			{
			case SendMethod.ReliableUnordered:
				return 2;
			case SendMethod.Reliable:
				return 3;
			case SendMethod.ReliableSequenced:
				return 4;
			case SendMethod.Unreliable:
				return 0;
			case SendMethod.UnreliableSequenced:
				return 1;
			default:
				return 3;
			}
		}

		public void Kick(Connection connection)
		{
			Check();
			Native.NET_CloseConnection(ptr, connection.guid);
		}

		private void Check()
		{
			if (ptr == IntPtr.Zero)
			{
				throw new NullReferenceException("Peer has already shut down!");
			}
		}

		public string GetStatisticsString(ulong guid)
		{
			return $"Average Ping:\t\t{GetPingAverage(guid)}\nLast Ping:\t\t{GetPingLast(guid)}\nLowest Ping:\t\t{GetPingLowest(guid)}\n{StringFromPointer(Native.NET_GetStatisticsString(ptr, guid))}";
		}

		public int GetPingAverage(ulong guid)
		{
			return Native.NET_GetAveragePing(ptr, guid);
		}

		public int GetPingLast(ulong guid)
		{
			return Native.NET_GetLastPing(ptr, guid);
		}

		public int GetPingLowest(ulong guid)
		{
			return Native.NET_GetLowestPing(ptr, guid);
		}

		public void ErrorLog(string header)
		{
			Native.NET_ErrorDump(header);
		}

		public unsafe Native.RaknetStats GetStatistics(ulong guid)
		{
			Native.RaknetStats data = default(Native.RaknetStats);
			int num = sizeof(Native.RaknetStats);
			if (!Native.NET_GetStatistics(ptr, guid, ref data, num))
			{
				UnityEngine.Debug.Log("NET_GetStatistics:  Wrong size " + num);
			}
			return data;
		}

		public unsafe ulong GetStat(Connection connection, NetworkPeer.StatTypeLong type)
		{
			Native.RaknetStats raknetStats = (connection != null) ? GetStatistics(connection.guid) : GetStatistics(0uL);
			switch (type)
			{
			case NetworkPeer.StatTypeLong.BytesReceived:
				return (ulong)(*(long*)(raknetStats.runningTotal + 48));
			case NetworkPeer.StatTypeLong.BytesReceived_LastSecond:
				return (ulong)(*(long*)(raknetStats.valueOverLastSecond + 48));
			case NetworkPeer.StatTypeLong.BytesSent:
				return (ulong)(*(long*)(raknetStats.runningTotal + 40));
			case NetworkPeer.StatTypeLong.BytesSent_LastSecond:
				return (ulong)(*(long*)(raknetStats.valueOverLastSecond + 40));
			case NetworkPeer.StatTypeLong.BytesInSendBuffer:
				return (ulong)raknetStats.bytesInSendBuffer;
			case NetworkPeer.StatTypeLong.BytesInResendBuffer:
				return raknetStats.bytesInResendBuffer;
			case NetworkPeer.StatTypeLong.PacketLossAverage:
				return (ulong)raknetStats.packetlossTotal * 10000;
			case NetworkPeer.StatTypeLong.PacketLossLastSecond:
				return (ulong)raknetStats.packetlossLastSecond * 10000;
			case NetworkPeer.StatTypeLong.ThrottleBytes:
				if (raknetStats.isLimitedByCongestionControl == 0)
				{
					return 0uL;
				}
				return raknetStats.BPSLimitByCongestionControl;
			default:
				return 0uL;
			}
		}

		public void StartLogging(string logName)
		{
			Native.NET_StartLogging(ptr, logName);
		}

		public void StopLogging()
		{
			Native.NET_StopLogging(ptr);
		}
	}
}
