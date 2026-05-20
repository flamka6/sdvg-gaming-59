// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerUpdateLoot
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerUpdateLoot
	{
		public uint itemID
		{
			get;
			set;
		}

		public uint entityID
		{
			get;
			set;
		}

		public List<ItemContainer> containers
		{
			get;
			set;
		}

		public static PlayerUpdateLoot Deserialize(Stream stream)
		{
			PlayerUpdateLoot playerUpdateLoot = new PlayerUpdateLoot();
			Deserialize(stream, playerUpdateLoot);
			return playerUpdateLoot;
		}

		public static PlayerUpdateLoot DeserializeLengthDelimited(Stream stream)
		{
			PlayerUpdateLoot playerUpdateLoot = new PlayerUpdateLoot();
			DeserializeLengthDelimited(stream, playerUpdateLoot);
			return playerUpdateLoot;
		}

		public static PlayerUpdateLoot DeserializeLength(Stream stream, int length)
		{
			PlayerUpdateLoot playerUpdateLoot = new PlayerUpdateLoot();
			DeserializeLength(stream, length, playerUpdateLoot);
			return playerUpdateLoot;
		}

		public static PlayerUpdateLoot Deserialize(byte[] buffer)
		{
			PlayerUpdateLoot playerUpdateLoot = new PlayerUpdateLoot();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerUpdateLoot);
				return playerUpdateLoot;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerUpdateLoot Deserialize(byte[] buffer, PlayerUpdateLoot instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerUpdateLoot Deserialize(Stream stream, PlayerUpdateLoot instance)
		{
			if (instance.containers == null)
			{
				instance.containers = new List<ItemContainer>();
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
					instance.itemID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.entityID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 26:
					instance.containers.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static PlayerUpdateLoot DeserializeLengthDelimited(Stream stream, PlayerUpdateLoot instance)
		{
			if (instance.containers == null)
			{
				instance.containers = new List<ItemContainer>();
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
					instance.itemID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.entityID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 26:
					instance.containers.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static PlayerUpdateLoot DeserializeLength(Stream stream, int length, PlayerUpdateLoot instance)
		{
			if (instance.containers == null)
			{
				instance.containers = new List<ItemContainer>();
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
					instance.itemID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.entityID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 26:
					instance.containers.Add(ItemContainer.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, PlayerUpdateLoot instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.itemID);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt32(stream, instance.entityID);
				if (instance.containers != null)
				{
					foreach (ItemContainer container in instance.containers)
					{
						stream.WriteByte(26);
						memoryStream.SetLength(0L);
						ItemContainer.Serialize(memoryStream, container);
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

		public static byte[] SerializeToBytes(PlayerUpdateLoot instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerUpdateLoot instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
