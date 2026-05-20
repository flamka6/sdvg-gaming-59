// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.NetworkPeer
namespace Network
{
	public abstract class NetworkPeer
	{
		public enum StatTypeLong
		{
			BytesSent,
			BytesSent_LastSecond,
			BytesReceived,
			BytesReceived_LastSecond,
			MessagesInSendBuffer,
			BytesInSendBuffer,
			MessagesInResendBuffer,
			BytesInResendBuffer,
			PacketLossAverage,
			PacketLossLastSecond,
			ThrottleBytes
		}

		public Write write;

		public Read read;

		public StandardCallback onMessage;

		protected Message StartMessage(Message.Type type, Connection connection, float packetTimestamp)
		{
			Message message = new Message();
			message.peer = this;
			message.type = type;
			message.connection = connection;
			message.time = packetTimestamp;
			return message;
		}

		public abstract string GetDebug(Connection connection);

		public abstract ulong GetStat(Connection connection, StatTypeLong type);
	}
}
