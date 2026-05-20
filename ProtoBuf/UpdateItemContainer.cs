// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.UpdateItemContainer
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class UpdateItemContainer
	{
		public int type
		{
			get;
			set;
		}

		public List<ItemContainer> container
		{
			get;
			set;
		}

		public static UpdateItemContainer Deserialize(Stream stream)
		{
			UpdateItemContainer updateItemContainer = new UpdateItemContainer();
			Deserialize(stream, updateItemContainer);
			return updateItemContainer;
		}

		public static UpdateItemContainer DeserializeLengthDelimited(Stream stream)
		{
			UpdateItemContainer updateItemContainer = new UpdateItemContainer();
			DeserializeLengthDelimited(stream, updateItemContainer);
			return updateItemContainer;
		}

		public static UpdateItemContainer DeserializeLength(Stream stream, int length)
		{
			UpdateItemContainer updateItemContainer = new UpdateItemContainer();
			DeserializeLength(stream, length, updateItemContainer);
			return updateItemContainer;
		}

		public static UpdateItemContainer Deserialize(byte[] buffer)
		{
			UpdateItemContainer updateItemContainer = new UpdateItemContainer();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, updateItemContainer);
				return updateItemContainer;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static UpdateItemContainer Deserialize(byte[] buffer, UpdateItemContainer instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static UpdateItemContainer Deserialize(Stream stream, UpdateItemContainer instance)
		{
			if (instance.container == null)
			{
				instance.container = new List<ItemContainer>();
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
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.container.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static UpdateItemContainer DeserializeLengthDelimited(Stream stream, UpdateItemContainer instance)
		{
			if (instance.container == null)
			{
				instance.container = new List<ItemContainer>();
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
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.container.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static UpdateItemContainer DeserializeLength(Stream stream, int length, UpdateItemContainer instance)
		{
			if (instance.container == null)
			{
				instance.container = new List<ItemContainer>();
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
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.container.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, UpdateItemContainer instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.type);
				if (instance.container != null)
				{
					foreach (ItemContainer item in instance.container)
					{
						stream.WriteByte(18);
						memoryStream.SetLength(0L);
						ItemContainer.Serialize(memoryStream, item);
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

		public static byte[] SerializeToBytes(UpdateItemContainer instance)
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

		public static void SerializeLengthDelimited(Stream stream, UpdateItemContainer instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
