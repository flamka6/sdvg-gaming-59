// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.StringTableEntry
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class StringTableEntry
	{
		public uint id
		{
			get;
			set;
		}

		public string val
		{
			get;
			set;
		}

		public static StringTableEntry Deserialize(Stream stream)
		{
			StringTableEntry stringTableEntry = new StringTableEntry();
			Deserialize(stream, stringTableEntry);
			return stringTableEntry;
		}

		public static StringTableEntry DeserializeLengthDelimited(Stream stream)
		{
			StringTableEntry stringTableEntry = new StringTableEntry();
			DeserializeLengthDelimited(stream, stringTableEntry);
			return stringTableEntry;
		}

		public static StringTableEntry DeserializeLength(Stream stream, int length)
		{
			StringTableEntry stringTableEntry = new StringTableEntry();
			DeserializeLength(stream, length, stringTableEntry);
			return stringTableEntry;
		}

		public static StringTableEntry Deserialize(byte[] buffer)
		{
			StringTableEntry stringTableEntry = new StringTableEntry();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, stringTableEntry);
				return stringTableEntry;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static StringTableEntry Deserialize(byte[] buffer, StringTableEntry instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static StringTableEntry Deserialize(Stream stream, StringTableEntry instance)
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
				case 8:
					instance.id = ProtocolParser.ReadUInt32(stream);
					continue;
				case 18:
					instance.val = ProtocolParser.ReadString(stream);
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

		public static StringTableEntry DeserializeLengthDelimited(Stream stream, StringTableEntry instance)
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
				case 8:
					instance.id = ProtocolParser.ReadUInt32(stream);
					continue;
				case 18:
					instance.val = ProtocolParser.ReadString(stream);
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

		public static StringTableEntry DeserializeLength(Stream stream, int length, StringTableEntry instance)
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
				case 8:
					instance.id = ProtocolParser.ReadUInt32(stream);
					continue;
				case 18:
					instance.val = ProtocolParser.ReadString(stream);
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

		public static void Serialize(Stream stream, StringTableEntry instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.id);
				if (instance.val == null)
				{
					throw new ArgumentNullException("val", "Required by proto specification.");
				}
				stream.WriteByte(18);
				ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.val));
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

		public static byte[] SerializeToBytes(StringTableEntry instance)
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

		public static void SerializeLengthDelimited(Stream stream, StringTableEntry instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
