// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerInventory
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerInventory
	{
		public ItemContainer invMain
		{
			get;
			set;
		}

		public ItemContainer invBelt
		{
			get;
			set;
		}

		public ItemContainer invWear
		{
			get;
			set;
		}

		public static PlayerInventory Deserialize(Stream stream)
		{
			PlayerInventory playerInventory = new PlayerInventory();
			Deserialize(stream, playerInventory);
			return playerInventory;
		}

		public static PlayerInventory DeserializeLengthDelimited(Stream stream)
		{
			PlayerInventory playerInventory = new PlayerInventory();
			DeserializeLengthDelimited(stream, playerInventory);
			return playerInventory;
		}

		public static PlayerInventory DeserializeLength(Stream stream, int length)
		{
			PlayerInventory playerInventory = new PlayerInventory();
			DeserializeLength(stream, length, playerInventory);
			return playerInventory;
		}

		public static PlayerInventory Deserialize(byte[] buffer)
		{
			PlayerInventory playerInventory = new PlayerInventory();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerInventory);
				return playerInventory;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerInventory Deserialize(byte[] buffer, PlayerInventory instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerInventory Deserialize(Stream stream, PlayerInventory instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch (num)
				{
				case 10:
					if (instance.invMain == null)
					{
						instance.invMain = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invMain);
					}
					continue;
				case 18:
					if (instance.invBelt == null)
					{
						instance.invBelt = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invBelt);
					}
					continue;
				case 26:
					if (instance.invWear == null)
					{
						instance.invWear = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invWear);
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

		public static PlayerInventory DeserializeLengthDelimited(Stream stream, PlayerInventory instance)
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
				switch (num2)
				{
				case 10:
					if (instance.invMain == null)
					{
						instance.invMain = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invMain);
					}
					continue;
				case 18:
					if (instance.invBelt == null)
					{
						instance.invBelt = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invBelt);
					}
					continue;
				case 26:
					if (instance.invWear == null)
					{
						instance.invWear = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invWear);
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

		public static PlayerInventory DeserializeLength(Stream stream, int length, PlayerInventory instance)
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
				switch (num2)
				{
				case 10:
					if (instance.invMain == null)
					{
						instance.invMain = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invMain);
					}
					continue;
				case 18:
					if (instance.invBelt == null)
					{
						instance.invBelt = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invBelt);
					}
					continue;
				case 26:
					if (instance.invWear == null)
					{
						instance.invWear = ItemContainer.DeserializeLengthDelimited(stream);
					}
					else
					{
						ItemContainer.DeserializeLengthDelimited(stream, instance.invWear);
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

		public static void Serialize(Stream stream, PlayerInventory instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.invMain != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					ItemContainer.Serialize(memoryStream, instance.invMain);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				if (instance.invBelt != null)
				{
					stream.WriteByte(18);
					memoryStream.SetLength(0L);
					ItemContainer.Serialize(memoryStream, instance.invBelt);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				}
				if (instance.invWear != null)
				{
					stream.WriteByte(26);
					memoryStream.SetLength(0L);
					ItemContainer.Serialize(memoryStream, instance.invWear);
					uint num3 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num3);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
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

		public static byte[] SerializeToBytes(PlayerInventory instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerInventory instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
