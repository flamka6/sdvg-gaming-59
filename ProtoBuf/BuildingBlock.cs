// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BuildingBlock
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BuildingBlock
	{
		public float health
		{
			get;
			set;
		}

		public int grade
		{
			get;
			set;
		}

		public bool beingDemolished
		{
			get;
			set;
		}

		public float stability
		{
			get;
			set;
		}

		public static BuildingBlock Deserialize(Stream stream)
		{
			BuildingBlock buildingBlock = new BuildingBlock();
			Deserialize(stream, buildingBlock);
			return buildingBlock;
		}

		public static BuildingBlock DeserializeLengthDelimited(Stream stream)
		{
			BuildingBlock buildingBlock = new BuildingBlock();
			DeserializeLengthDelimited(stream, buildingBlock);
			return buildingBlock;
		}

		public static BuildingBlock DeserializeLength(Stream stream, int length)
		{
			BuildingBlock buildingBlock = new BuildingBlock();
			DeserializeLength(stream, length, buildingBlock);
			return buildingBlock;
		}

		public static BuildingBlock Deserialize(byte[] buffer)
		{
			BuildingBlock buildingBlock = new BuildingBlock();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, buildingBlock);
				return buildingBlock;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BuildingBlock Deserialize(byte[] buffer, BuildingBlock instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BuildingBlock Deserialize(Stream stream, BuildingBlock instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch (num)
				{
				case 13:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 16:
					instance.grade = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.beingDemolished = ProtocolParser.ReadBool(stream);
					continue;
				case 37:
					instance.stability = binaryReader.ReadSingle();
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

		public static BuildingBlock DeserializeLengthDelimited(Stream stream, BuildingBlock instance)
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
				switch (num2)
				{
				case 13:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 16:
					instance.grade = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.beingDemolished = ProtocolParser.ReadBool(stream);
					continue;
				case 37:
					instance.stability = binaryReader.ReadSingle();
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

		public static BuildingBlock DeserializeLength(Stream stream, int length, BuildingBlock instance)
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
				switch (num2)
				{
				case 13:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 16:
					instance.grade = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.beingDemolished = ProtocolParser.ReadBool(stream);
					continue;
				case 37:
					instance.stability = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, BuildingBlock instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.health);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.grade);
				stream.WriteByte(24);
				ProtocolParser.WriteBool(stream, instance.beingDemolished);
				stream.WriteByte(37);
				binaryWriter.Write(instance.stability);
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

		public static byte[] SerializeToBytes(BuildingBlock instance)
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

		public static void SerializeLengthDelimited(Stream stream, BuildingBlock instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
