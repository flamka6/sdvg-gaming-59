// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.EntitySlots
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class EntitySlots
	{
		public uint slotLock
		{
			get;
			set;
		}

		public static EntitySlots Deserialize(Stream stream)
		{
			EntitySlots entitySlots = new EntitySlots();
			Deserialize(stream, entitySlots);
			return entitySlots;
		}

		public static EntitySlots DeserializeLengthDelimited(Stream stream)
		{
			EntitySlots entitySlots = new EntitySlots();
			DeserializeLengthDelimited(stream, entitySlots);
			return entitySlots;
		}

		public static EntitySlots DeserializeLength(Stream stream, int length)
		{
			EntitySlots entitySlots = new EntitySlots();
			DeserializeLength(stream, length, entitySlots);
			return entitySlots;
		}

		public static EntitySlots Deserialize(byte[] buffer)
		{
			EntitySlots entitySlots = new EntitySlots();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, entitySlots);
				return entitySlots;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static EntitySlots Deserialize(byte[] buffer, EntitySlots instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static EntitySlots Deserialize(Stream stream, EntitySlots instance)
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
					instance.slotLock = ProtocolParser.ReadUInt32(stream);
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

		public static EntitySlots DeserializeLengthDelimited(Stream stream, EntitySlots instance)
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
					instance.slotLock = ProtocolParser.ReadUInt32(stream);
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

		public static EntitySlots DeserializeLength(Stream stream, int length, EntitySlots instance)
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
					instance.slotLock = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, EntitySlots instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.slotLock);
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

		public static byte[] SerializeToBytes(EntitySlots instance)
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

		public static void SerializeLengthDelimited(Stream stream, EntitySlots instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
