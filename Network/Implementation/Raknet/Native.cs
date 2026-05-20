// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Implementation.Raknet.Native
using System;
using System.Runtime.InteropServices;

namespace Network.Implementation.Raknet
{
	public class Native
	{
		public enum Metrics
		{
			USER_MESSAGE_BYTES_PUSHED,
			USER_MESSAGE_BYTES_SENT,
			USER_MESSAGE_BYTES_RESENT,
			USER_MESSAGE_BYTES_RECEIVED_PROCESSED,
			USER_MESSAGE_BYTES_RECEIVED_IGNORED,
			ACTUAL_BYTES_SENT,
			ACTUAL_BYTES_RECEIVED,
			RNS_PER_SECOND_METRICS_COUNT
		}

		public enum PacketPriority
		{
			IMMEDIATE_PRIORITY,
			HIGH_PRIORITY,
			MEDIUM_PRIORITY,
			LOW_PRIORITY,
			NUMBER_OF_PRIORITIES
		}

		public struct RaknetStats
		{
			public unsafe fixed ulong valueOverLastSecond[56];

			public unsafe fixed ulong runningTotal[56];

			public ulong connectionStartTime;

			public byte isLimitedByCongestionControl;

			public ulong BPSLimitByCongestionControl;

			public byte isLimitedByOutgoingBandwidthLimit;

			public ulong BPSLimitByOutgoingBandwidthLimit;

			public unsafe fixed uint messageInSendBuffer[16];

			public unsafe fixed double bytesInSendBuffer[32];

			public uint messagesInResendBuffer;

			public ulong bytesInResendBuffer;

			public float packetlossLastSecond;

			public float packetlossTotal;
		}

		[DllImport("RustNative")]
		public static extern IntPtr NET_Create();

		[DllImport("RustNative")]
		public static extern void NET_Close(IntPtr nw);

		[DllImport("RustNative")]
		public static extern int NET_StartClient(IntPtr nw, string hostName, int port, int retries, int retryDelay, int timeout);

		[DllImport("RustNative")]
		public static extern int NET_StartServer(IntPtr nw, string ip, int port, int maxConnections);

		[DllImport("RustNative")]
		public static extern void NET_StartLogging(IntPtr nw, string filename);

		[DllImport("RustNative")]
		public static extern void NET_StopLogging(IntPtr nw);

		[DllImport("RustNative")]
		public static extern IntPtr NET_LastStartupError(IntPtr nw);

		[DllImport("RustNative")]
		public static extern bool NET_Receive(IntPtr nw);

		[DllImport("RustNative")]
		public static extern ulong NETRCV_GUID(IntPtr nw);

		[DllImport("RustNative")]
		public static extern int NETRCV_LengthBits(IntPtr nw);

		[DllImport("RustNative")]
		public static extern int NETRCV_UnreadBits(IntPtr nw);

		[DllImport("RustNative")]
		public static extern float NETRCV_GetAge(IntPtr nw);

		[DllImport("RustNative")]
		public unsafe static extern bool NETRCV_ReadBytes(IntPtr nw, byte* data, int length);

		[DllImport("RustNative")]
		public static extern void NETSND_Start(IntPtr nw);

		[DllImport("RustNative")]
		public unsafe static extern void NETSND_WriteBytes(IntPtr nw, byte* data, int length);

		[DllImport("RustNative")]
		public static extern uint NETSND_Size(IntPtr nw);

		[DllImport("RustNative")]
		public static extern uint NETSND_Broadcast(IntPtr nw, int priority, int reliability, int channel);

		[DllImport("RustNative")]
		public static extern uint NETSND_Send(IntPtr nw, ulong connectionID, int priority, int reliability, int channel);

		[DllImport("RustNative")]
		public static extern void NET_CloseConnection(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern IntPtr NET_GetAddress(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern IntPtr NET_GetStatisticsString(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern bool NET_GetStatistics(IntPtr nw, ulong connectionID, ref RaknetStats data, int dataLength);

		[DllImport("RustNative")]
		public static extern int NET_GetAveragePing(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern int NET_GetLastPing(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern int NET_GetLowestPing(IntPtr nw, ulong connectionID);

		[DllImport("RustNative")]
		public static extern void NET_ErrorDump(string headerName);
	}
}
