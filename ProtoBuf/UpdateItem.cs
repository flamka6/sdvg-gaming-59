// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.UpdateItem
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class UpdateItem
	{
		public Item item
		{
			get;
			set;
		}

		public static UpdateItem Deserialize(Stream stream)
		{
			UpdateItem updateItem = new UpdateItem();
			Deserialize(stream, updateItem);
			return updateItem;
		}

		public static UpdateItem DeserializeLengthDelimited(Stream stream)
		{
			UpdateItem updateItem = new UpdateItem();
			DeserializeLengthDelimited(stream, updateItem);
			return updateItem;
		}

		public static UpdateItem DeserializeLength(Stream stream, int length)
		{
			UpdateItem updateItem = new UpdateItem();
			DeserializeLength(stream, length, updateItem);
			return updateItem;
		}

		public static UpdateItem Deserialize(byte[] buffer)
		{
			UpdateItem updateItem = new UpdateItem();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, updateItem);
				return updateItem;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static UpdateItem Deserialize(byte[] buffer, UpdateItem instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static UpdateItem Deserialize(Stream stream, UpdateItem instance)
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

		public static UpdateItem DeserializeLengthDelimited(Stream stream, UpdateItem instance)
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

		public static UpdateItem DeserializeLength(Stream stream, int length, UpdateItem instance)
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

		public static void Serialize(Stream stream, UpdateItem instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.item == null)
				{
					throw new ArgumentNullException("item", "Required by proto specification.");
				}
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				Item.Serialize(memoryStream, instance.item);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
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

		public static byte[] SerializeToBytes(UpdateItem instance)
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

		public static void SerializeLengthDelimited(Stream stream, UpdateItem instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
