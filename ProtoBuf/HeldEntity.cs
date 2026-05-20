// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.HeldEntity
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class HeldEntity
	{
		public uint itemUID
		{
			get;
			set;
		}

		public static HeldEntity Deserialize(Stream stream)
		{
			HeldEntity heldEntity = new HeldEntity();
			Deserialize(stream, heldEntity);
			return heldEntity;
		}

		public static HeldEntity DeserializeLengthDelimited(Stream stream)
		{
			HeldEntity heldEntity = new HeldEntity();
			DeserializeLengthDelimited(stream, heldEntity);
			return heldEntity;
		}

		public static HeldEntity DeserializeLength(Stream stream, int length)
		{
			HeldEntity heldEntity = new HeldEntity();
			DeserializeLength(stream, length, heldEntity);
			return heldEntity;
		}

		public static HeldEntity Deserialize(byte[] buffer)
		{
			HeldEntity heldEntity = new HeldEntity();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, heldEntity);
				return heldEntity;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static HeldEntity Deserialize(byte[] buffer, HeldEntity instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static HeldEntity Deserialize(Stream stream, HeldEntity instance)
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
					instance.itemUID = ProtocolParser.ReadUInt32(stream);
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

		public static HeldEntity DeserializeLengthDelimited(Stream stream, HeldEntity instance)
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
					instance.itemUID = ProtocolParser.ReadUInt32(stream);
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

		public static HeldEntity DeserializeLength(Stream stream, int length, HeldEntity instance)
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
					instance.itemUID = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, HeldEntity instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.itemUID);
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

		public static byte[] SerializeToBytes(HeldEntity instance)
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

		public static void SerializeLengthDelimited(Stream stream, HeldEntity instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
