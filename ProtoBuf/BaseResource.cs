// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BaseResource
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BaseResource
	{
		public int stage
		{
			get;
			set;
		}

		public float health
		{
			get;
			set;
		}

		public static BaseResource Deserialize(Stream stream)
		{
			BaseResource baseResource = new BaseResource();
			Deserialize(stream, baseResource);
			return baseResource;
		}

		public static BaseResource DeserializeLengthDelimited(Stream stream)
		{
			BaseResource baseResource = new BaseResource();
			DeserializeLengthDelimited(stream, baseResource);
			return baseResource;
		}

		public static BaseResource DeserializeLength(Stream stream, int length)
		{
			BaseResource baseResource = new BaseResource();
			DeserializeLength(stream, length, baseResource);
			return baseResource;
		}

		public static BaseResource Deserialize(byte[] buffer)
		{
			BaseResource baseResource = new BaseResource();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, baseResource);
				return baseResource;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BaseResource Deserialize(byte[] buffer, BaseResource instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BaseResource Deserialize(Stream stream, BaseResource instance)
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
				case 8:
					instance.stage = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 21:
					instance.health = binaryReader.ReadSingle();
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

		public static BaseResource DeserializeLengthDelimited(Stream stream, BaseResource instance)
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
				case 8:
					instance.stage = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 21:
					instance.health = binaryReader.ReadSingle();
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

		public static BaseResource DeserializeLength(Stream stream, int length, BaseResource instance)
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
				case 8:
					instance.stage = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 21:
					instance.health = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, BaseResource instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.stage);
				stream.WriteByte(21);
				binaryWriter.Write(instance.health);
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

		public static byte[] SerializeToBytes(BaseResource instance)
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

		public static void SerializeLengthDelimited(Stream stream, BaseResource instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
