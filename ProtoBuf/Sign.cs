// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Sign
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class Sign
	{
		public uint imageid
		{
			get;
			set;
		}

		public static Sign Deserialize(Stream stream)
		{
			Sign sign = new Sign();
			Deserialize(stream, sign);
			return sign;
		}

		public static Sign DeserializeLengthDelimited(Stream stream)
		{
			Sign sign = new Sign();
			DeserializeLengthDelimited(stream, sign);
			return sign;
		}

		public static Sign DeserializeLength(Stream stream, int length)
		{
			Sign sign = new Sign();
			DeserializeLength(stream, length, sign);
			return sign;
		}

		public static Sign Deserialize(byte[] buffer)
		{
			Sign sign = new Sign();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, sign);
				return sign;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Sign Deserialize(byte[] buffer, Sign instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Sign Deserialize(Stream stream, Sign instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				int num2 = num;
				if (num2 == 24)
				{
					instance.imageid = ProtocolParser.ReadUInt32(stream);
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

		public static Sign DeserializeLengthDelimited(Stream stream, Sign instance)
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
				if (num3 == 24)
				{
					instance.imageid = ProtocolParser.ReadUInt32(stream);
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

		public static Sign DeserializeLength(Stream stream, int length, Sign instance)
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
				if (num3 == 24)
				{
					instance.imageid = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, Sign instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(24);
				ProtocolParser.WriteUInt32(stream, instance.imageid);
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

		public static byte[] SerializeToBytes(Sign instance)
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

		public static void SerializeLengthDelimited(Stream stream, Sign instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
