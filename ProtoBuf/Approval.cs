// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Approval
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class Approval
	{
		public string level
		{
			get;
			set;
		}

		public string hostname
		{
			get;
			set;
		}

		public bool modded
		{
			get;
			set;
		}

		public bool official
		{
			get;
			set;
		}

		public ulong steamid
		{
			get;
			set;
		}

		public uint ipaddress
		{
			get;
			set;
		}

		public int port
		{
			get;
			set;
		}

		public uint levelSeed
		{
			get;
			set;
		}

		public uint levelSize
		{
			get;
			set;
		}

		public string checksum
		{
			get;
			set;
		}

		public static Approval Deserialize(Stream stream)
		{
			Approval approval = new Approval();
			Deserialize(stream, approval);
			return approval;
		}

		public static Approval DeserializeLengthDelimited(Stream stream)
		{
			Approval approval = new Approval();
			DeserializeLengthDelimited(stream, approval);
			return approval;
		}

		public static Approval DeserializeLength(Stream stream, int length)
		{
			Approval approval = new Approval();
			DeserializeLength(stream, length, approval);
			return approval;
		}

		public static Approval Deserialize(byte[] buffer)
		{
			Approval approval = new Approval();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, approval);
				return approval;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Approval Deserialize(byte[] buffer, Approval instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Approval Deserialize(Stream stream, Approval instance)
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
				case 18:
					instance.level = ProtocolParser.ReadString(stream);
					continue;
				case 26:
					instance.hostname = ProtocolParser.ReadString(stream);
					continue;
				case 32:
					instance.modded = ProtocolParser.ReadBool(stream);
					continue;
				case 40:
					instance.official = ProtocolParser.ReadBool(stream);
					continue;
				case 48:
					instance.steamid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 56:
					instance.ipaddress = ProtocolParser.ReadUInt32(stream);
					continue;
				case 64:
					instance.port = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 72:
					instance.levelSeed = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.levelSize = ProtocolParser.ReadUInt32(stream);
					continue;
				case 90:
					instance.checksum = ProtocolParser.ReadString(stream);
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

		public static Approval DeserializeLengthDelimited(Stream stream, Approval instance)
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
				case 18:
					instance.level = ProtocolParser.ReadString(stream);
					continue;
				case 26:
					instance.hostname = ProtocolParser.ReadString(stream);
					continue;
				case 32:
					instance.modded = ProtocolParser.ReadBool(stream);
					continue;
				case 40:
					instance.official = ProtocolParser.ReadBool(stream);
					continue;
				case 48:
					instance.steamid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 56:
					instance.ipaddress = ProtocolParser.ReadUInt32(stream);
					continue;
				case 64:
					instance.port = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 72:
					instance.levelSeed = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.levelSize = ProtocolParser.ReadUInt32(stream);
					continue;
				case 90:
					instance.checksum = ProtocolParser.ReadString(stream);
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

		public static Approval DeserializeLength(Stream stream, int length, Approval instance)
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
				case 18:
					instance.level = ProtocolParser.ReadString(stream);
					continue;
				case 26:
					instance.hostname = ProtocolParser.ReadString(stream);
					continue;
				case 32:
					instance.modded = ProtocolParser.ReadBool(stream);
					continue;
				case 40:
					instance.official = ProtocolParser.ReadBool(stream);
					continue;
				case 48:
					instance.steamid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 56:
					instance.ipaddress = ProtocolParser.ReadUInt32(stream);
					continue;
				case 64:
					instance.port = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 72:
					instance.levelSeed = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.levelSize = ProtocolParser.ReadUInt32(stream);
					continue;
				case 90:
					instance.checksum = ProtocolParser.ReadString(stream);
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

		public static void Serialize(Stream stream, Approval instance)
		{
			using (new MemoryStream(0))
			{
				if (instance.level == null)
				{
					throw new ArgumentNullException("level", "Required by proto specification.");
				}
				stream.WriteByte(18);
				ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.level));
				if (instance.hostname != null)
				{
					stream.WriteByte(26);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.hostname));
				}
				stream.WriteByte(32);
				ProtocolParser.WriteBool(stream, instance.modded);
				stream.WriteByte(40);
				ProtocolParser.WriteBool(stream, instance.official);
				stream.WriteByte(48);
				ProtocolParser.WriteUInt64(stream, instance.steamid);
				stream.WriteByte(56);
				ProtocolParser.WriteUInt32(stream, instance.ipaddress);
				stream.WriteByte(64);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.port);
				stream.WriteByte(72);
				ProtocolParser.WriteUInt32(stream, instance.levelSeed);
				stream.WriteByte(80);
				ProtocolParser.WriteUInt32(stream, instance.levelSize);
				if (instance.checksum != null)
				{
					stream.WriteByte(90);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.checksum));
				}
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

		public static byte[] SerializeToBytes(Approval instance)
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

		public static void SerializeLengthDelimited(Stream stream, Approval instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
