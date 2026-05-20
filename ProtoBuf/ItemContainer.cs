// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ItemContainer
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class ItemContainer
	{
		public uint UID
		{
			get;
			set;
		}

		public int slots
		{
			get;
			set;
		}

		public float temperature
		{
			get;
			set;
		}

		public bool locked
		{
			get;
			set;
		}

		public List<Item> contents
		{
			get;
			set;
		}

		public static ItemContainer Deserialize(Stream stream)
		{
			ItemContainer itemContainer = new ItemContainer();
			Deserialize(stream, itemContainer);
			return itemContainer;
		}

		public static ItemContainer DeserializeLengthDelimited(Stream stream)
		{
			ItemContainer itemContainer = new ItemContainer();
			DeserializeLengthDelimited(stream, itemContainer);
			return itemContainer;
		}

		public static ItemContainer DeserializeLength(Stream stream, int length)
		{
			ItemContainer itemContainer = new ItemContainer();
			DeserializeLength(stream, length, itemContainer);
			return itemContainer;
		}

		public static ItemContainer Deserialize(byte[] buffer)
		{
			ItemContainer itemContainer = new ItemContainer();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, itemContainer);
				return itemContainer;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ItemContainer Deserialize(byte[] buffer, ItemContainer instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ItemContainer Deserialize(Stream stream, ItemContainer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			if (instance.contents == null)
			{
				instance.contents = new List<Item>();
			}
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.slots = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 29:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 32:
					instance.locked = ProtocolParser.ReadBool(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.LengthDelimited)
					{
						instance.contents.Add(Item.DeserializeLengthDelimited(stream));
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static ItemContainer DeserializeLengthDelimited(Stream stream, ItemContainer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			if (instance.contents == null)
			{
				instance.contents = new List<Item>();
			}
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.slots = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 29:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 32:
					instance.locked = ProtocolParser.ReadBool(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.LengthDelimited)
					{
						instance.contents.Add(Item.DeserializeLengthDelimited(stream));
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static ItemContainer DeserializeLength(Stream stream, int length, ItemContainer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			if (instance.contents == null)
			{
				instance.contents = new List<Item>();
			}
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.slots = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 29:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 32:
					instance.locked = ProtocolParser.ReadBool(stream);
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.LengthDelimited)
					{
						instance.contents.Add(Item.DeserializeLengthDelimited(stream));
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static void Serialize(Stream stream, ItemContainer instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.UID);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.slots);
				stream.WriteByte(29);
				binaryWriter.Write(instance.temperature);
				stream.WriteByte(32);
				ProtocolParser.WriteBool(stream, instance.locked);
				if (instance.contents != null)
				{
					foreach (Item content in instance.contents)
					{
						stream.Write(new byte[2]
						{
							162,
							6
						}, 0, 2);
						memoryStream.SetLength(0L);
						Item.Serialize(memoryStream, content);
						uint num = (uint)memoryStream.Length;
						ProtocolParser.WriteUInt32(stream, num);
						stream.Write(memoryStream.GetBuffer(), 0, (int)num);
					}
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

		public static byte[] SerializeToBytes(ItemContainer instance)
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

		public static void SerializeLengthDelimited(Stream stream, ItemContainer instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
