// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Magazine
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class Magazine
	{
		public int capacity
		{
			get;
			set;
		}

		public int contents
		{
			get;
			set;
		}

		public int ammoType
		{
			get;
			set;
		}

		public static Magazine Deserialize(Stream stream)
		{
			Magazine magazine = new Magazine();
			Deserialize(stream, magazine);
			return magazine;
		}

		public static Magazine DeserializeLengthDelimited(Stream stream)
		{
			Magazine magazine = new Magazine();
			DeserializeLengthDelimited(stream, magazine);
			return magazine;
		}

		public static Magazine DeserializeLength(Stream stream, int length)
		{
			Magazine magazine = new Magazine();
			DeserializeLength(stream, length, magazine);
			return magazine;
		}

		public static Magazine Deserialize(byte[] buffer)
		{
			Magazine magazine = new Magazine();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, magazine);
				return magazine;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Magazine Deserialize(byte[] buffer, Magazine instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Magazine Deserialize(Stream stream, Magazine instance)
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
					instance.capacity = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 16:
					instance.contents = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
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

		public static Magazine DeserializeLengthDelimited(Stream stream, Magazine instance)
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
					instance.capacity = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 16:
					instance.contents = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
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

		public static Magazine DeserializeLength(Stream stream, int length, Magazine instance)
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
					instance.capacity = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 16:
					instance.contents = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, Magazine instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.capacity);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.contents);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.ammoType);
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

		public static byte[] SerializeToBytes(Magazine instance)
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

		public static void SerializeLengthDelimited(Stream stream, Magazine instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
