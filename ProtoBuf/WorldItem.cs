// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.WorldItem
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class WorldItem
	{
		public Item item
		{
			get;
			set;
		}

		public static WorldItem Deserialize(Stream stream)
		{
			WorldItem worldItem = new WorldItem();
			Deserialize(stream, worldItem);
			return worldItem;
		}

		public static WorldItem DeserializeLengthDelimited(Stream stream)
		{
			WorldItem worldItem = new WorldItem();
			DeserializeLengthDelimited(stream, worldItem);
			return worldItem;
		}

		public static WorldItem DeserializeLength(Stream stream, int length)
		{
			WorldItem worldItem = new WorldItem();
			DeserializeLength(stream, length, worldItem);
			return worldItem;
		}

		public static WorldItem Deserialize(byte[] buffer)
		{
			WorldItem worldItem = new WorldItem();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, worldItem);
				return worldItem;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static WorldItem Deserialize(byte[] buffer, WorldItem instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static WorldItem Deserialize(Stream stream, WorldItem instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				int num2 = num;
				if (num2 == 10)
				{
					if (instance.item == null)
					{
						instance.item = Item.DeserializeLengthDelimited(stream);
					}
					else
					{
						Item.DeserializeLengthDelimited(stream, instance.item);
					}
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

		public static WorldItem DeserializeLengthDelimited(Stream stream, WorldItem instance)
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
				if (num3 == 10)
				{
					if (instance.item == null)
					{
						instance.item = Item.DeserializeLengthDelimited(stream);
					}
					else
					{
						Item.DeserializeLengthDelimited(stream, instance.item);
					}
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

		public static WorldItem DeserializeLength(Stream stream, int length, WorldItem instance)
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
				if (num3 == 10)
				{
					if (instance.item == null)
					{
						instance.item = Item.DeserializeLengthDelimited(stream);
					}
					else
					{
						Item.DeserializeLengthDelimited(stream, instance.item);
					}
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

		public static void Serialize(Stream stream, WorldItem instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.item != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					Item.Serialize(memoryStream, instance.item);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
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

		public static byte[] SerializeToBytes(WorldItem instance)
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

		public static void SerializeLengthDelimited(Stream stream, WorldItem instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
