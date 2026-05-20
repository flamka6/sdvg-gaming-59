// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Message
namespace Network
{
	public class Message
	{
		public enum Type : byte
		{
			Welcome = 1,
			Auth = 2,
			Approved = 3,
			Ready = 4,
			Entities = 5,
			EntityDestroy = 6,
			GroupChange = 7,
			GroupDestroy = 8,
			RPCMessage = 9,
			EntityPosition = 10,
			ConsoleMessage = 11,
			ConsoleCommand = 12,
			Effect = 13,
			DisconnectReason = 14,
			Tick = 0xF,
			Last = 0xF
		}

		public Type type;

		public NetworkPeer peer;

		public Connection connection;

		public float time;

		public Read read => peer.read;

		public Write write => peer.write;

		public virtual void Clear()
		{
			connection = null;
			peer = null;
		}
	}
}
