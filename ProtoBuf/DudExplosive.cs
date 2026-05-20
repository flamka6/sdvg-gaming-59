// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.DudExplosive
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class DudExplosive
	{
		public float fuseTimeLeft
		{
			get;
			set;
		}

		public static DudExplosive Deserialize(Stream stream)
		{
			DudExplosive dudExplosive = new DudExplosive();
			Deserialize(stream, dudExplosive);
			return dudExplosive;
		}

		public static DudExplosive DeserializeLengthDelimited(Stream stream)
		{
			DudExplosive dudExplosive = new DudExplosive();
			DeserializeLengthDelimited(stream, dudExplosive);
			return dudExplosive;
		}

		public static DudExplosive DeserializeLength(Stream stream, int length)
		{
			DudExplosive dudExplosive = new DudExplosive();
			DeserializeLength(stream, length, dudExplosive);
			return dudExplosive;
		}

		public static DudExplosive Deserialize(byte[] buffer)
		{
			DudExplosive dudExplosive = new DudExplosive();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, dudExplosive);
				return dudExplosive;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static DudExplosive Deserialize(byte[] buffer, DudExplosive instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static DudExplosive Deserialize(Stream stream, DudExplosive instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				int num2 = num;
				if (num2 == 13)
				{
					instance.fuseTimeLeft = binaryReader.ReadSingle();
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

		public static DudExplosive DeserializeLengthDelimited(Stream stream, DudExplosive instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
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
				if (num3 == 13)
				{
					instance.fuseTimeLeft = binaryReader.ReadSingle();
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

		public static DudExplosive DeserializeLength(Stream stream, int length, DudExplosive instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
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
				if (num3 == 13)
				{
					instance.fuseTimeLeft = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, DudExplosive instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.fuseTimeLeft);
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

		public static byte[] SerializeToBytes(DudExplosive instance)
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

		public static void SerializeLengthDelimited(Stream stream, DudExplosive instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
