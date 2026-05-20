// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerNameID
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerNameID
	{
		public string username
		{
			get;
			set;
		}

		public ulong userid
		{
			get;
			set;
		}

		public static PlayerNameID Deserialize(Stream stream)
		{
			PlayerNameID playerNameID = new PlayerNameID();
			Deserialize(stream, playerNameID);
			return playerNameID;
		}

		public static PlayerNameID DeserializeLengthDelimited(Stream stream)
		{
			PlayerNameID playerNameID = new PlayerNameID();
			DeserializeLengthDelimited(stream, playerNameID);
			return playerNameID;
		}

		public static PlayerNameID DeserializeLength(Stream stream, int length)
		{
			PlayerNameID playerNameID = new PlayerNameID();
			DeserializeLength(stream, length, playerNameID);
			return playerNameID;
		}

		public static PlayerNameID Deserialize(byte[] buffer)
		{
			PlayerNameID playerNameID = new PlayerNameID();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerNameID);
				return playerNameID;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerNameID Deserialize(byte[] buffer, PlayerNameID instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerNameID Deserialize(Stream stream, PlayerNameID instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch (num)
				{
				case 10:
					instance.username = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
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

		public static PlayerNameID DeserializeLengthDelimited(Stream stream, PlayerNameID instance)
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
				switch (num2)
				{
				case 10:
					instance.username = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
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

		public static PlayerNameID DeserializeLength(Stream stream, int length, PlayerNameID instance)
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
				switch (num2)
				{
				case 10:
					instance.username = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, PlayerNameID instance)
		{
			using (new MemoryStream(0))
			{
				if (instance.username == null)
				{
					throw new ArgumentNullException("username", "Required by proto specification.");
				}
				stream.WriteByte(10);
				ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.username));
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, instance.userid);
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

		public static byte[] SerializeToBytes(PlayerNameID instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerNameID instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
