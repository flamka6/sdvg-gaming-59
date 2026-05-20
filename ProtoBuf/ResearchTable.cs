// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ResearchTable
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class ResearchTable
	{
		public float researchTimeLeft
		{
			get;
			set;
		}

		public static ResearchTable Deserialize(Stream stream)
		{
			ResearchTable researchTable = new ResearchTable();
			Deserialize(stream, researchTable);
			return researchTable;
		}

		public static ResearchTable DeserializeLengthDelimited(Stream stream)
		{
			ResearchTable researchTable = new ResearchTable();
			DeserializeLengthDelimited(stream, researchTable);
			return researchTable;
		}

		public static ResearchTable DeserializeLength(Stream stream, int length)
		{
			ResearchTable researchTable = new ResearchTable();
			DeserializeLength(stream, length, researchTable);
			return researchTable;
		}

		public static ResearchTable Deserialize(byte[] buffer)
		{
			ResearchTable researchTable = new ResearchTable();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, researchTable);
				return researchTable;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ResearchTable Deserialize(byte[] buffer, ResearchTable instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ResearchTable Deserialize(Stream stream, ResearchTable instance)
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
					instance.researchTimeLeft = binaryReader.ReadSingle();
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

		public static ResearchTable DeserializeLengthDelimited(Stream stream, ResearchTable instance)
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
					instance.researchTimeLeft = binaryReader.ReadSingle();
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

		public static ResearchTable DeserializeLength(Stream stream, int length, ResearchTable instance)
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
					instance.researchTimeLeft = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, ResearchTable instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.researchTimeLeft);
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

		public static byte[] SerializeToBytes(ResearchTable instance)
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

		public static void SerializeLengthDelimited(Stream stream, ResearchTable instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
