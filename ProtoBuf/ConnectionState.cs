// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ConnectionState
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class ConnectionState
	{
		public enum State
		{
			SnapshotStart = 1,
			SnapshotEnd
		}

		public State state
		{
			get;
			set;
		}

		public static ConnectionState Deserialize(Stream stream)
		{
			ConnectionState connectionState = new ConnectionState();
			Deserialize(stream, connectionState);
			return connectionState;
		}

		public static ConnectionState DeserializeLengthDelimited(Stream stream)
		{
			ConnectionState connectionState = new ConnectionState();
			DeserializeLengthDelimited(stream, connectionState);
			return connectionState;
		}

		public static ConnectionState DeserializeLength(Stream stream, int length)
		{
			ConnectionState connectionState = new ConnectionState();
			DeserializeLength(stream, length, connectionState);
			return connectionState;
		}

		public static ConnectionState Deserialize(byte[] buffer)
		{
			ConnectionState connectionState = new ConnectionState();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, connectionState);
				return connectionState;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ConnectionState Deserialize(byte[] buffer, ConnectionState instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ConnectionState Deserialize(Stream stream, ConnectionState instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				int num2 = num;
				if (num2 == 8)
				{
					instance.state = (State)ProtocolParser.ReadUInt64(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				if (key.Field == 0)
				{
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				}
				ProtocolParser.SkipKey(stream, key);
			}
			return instance;
		}

		public static ConnectionState DeserializeLengthDelimited(Stream stream, ConnectionState instance)
		{
			long num = ProtocolParser.ReadUInt32(stream);
			num += stream.Position;
			while (true)
			{
				if (stream.Position >= num)
				{
					if (stream.Position == num)
					{
						break;
					}
					throw new InvalidOperationException("Read past max limit");
				}
				int num2 = stream.ReadByte();
				if (num2 == -1)
				{
					throw new EndOfStreamException();
				}
				int num3 = num2;
				if (num3 == 8)
				{
					instance.state = (State)ProtocolParser.ReadUInt64(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				if (key.Field == 0)
				{
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				}
				ProtocolParser.SkipKey(stream, key);
			}
			return instance;
		}

		public static ConnectionState DeserializeLength(Stream stream, int length, ConnectionState instance)
		{
			long num = stream.Position + length;
			while (true)
			{
				if (stream.Position >= num)
				{
					if (stream.Position == num)
					{
						break;
					}
					throw new InvalidOperationException("Read past max limit");
				}
				int num2 = stream.ReadByte();
				if (num2 == -1)
				{
					throw new EndOfStreamException();
				}
				int num3 = num2;
				if (num3 == 8)
				{
					instance.state = (State)ProtocolParser.ReadUInt64(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				if (key.Field == 0)
				{
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				}
				ProtocolParser.SkipKey(stream, key);
			}
			return instance;
		}

		public static void Serialize(Stream stream, ConnectionState instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.state);
			}
		}

		public byte[] ToProtoBytes()
		{
			return SerializeToBytes(this);
		}

		public void ToProto(Stream stream)
		{
			Serialize(stream, this);
		}

		public static byte[] SerializeToBytes(ConnectionState instance)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Serialize(memoryStream, instance);
				return memoryStream.ToArray();
				IL_0019:
				byte[] result;
				return result;
			}
		}

		public static void SerializeLengthDelimited(Stream stream, ConnectionState instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
