// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Item
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class Item
	{
		[Serializable]
		public class InstanceData
		{
			public int dataInt
			{
				get;
				set;
			}

			public static InstanceData Deserialize(Stream stream)
			{
				InstanceData instanceData = new InstanceData();
				Deserialize(stream, instanceData);
				return instanceData;
			}

			public static InstanceData DeserializeLengthDelimited(Stream stream)
			{
				InstanceData instanceData = new InstanceData();
				DeserializeLengthDelimited(stream, instanceData);
				return instanceData;
			}

			public static InstanceData DeserializeLength(Stream stream, int length)
			{
				InstanceData instanceData = new InstanceData();
				DeserializeLength(stream, length, instanceData);
				return instanceData;
			}

			public static InstanceData Deserialize(byte[] buffer)
			{
				InstanceData instanceData = new InstanceData();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instanceData);
					return instanceData;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static InstanceData Deserialize(byte[] buffer, InstanceData instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static InstanceData Deserialize(Stream stream, InstanceData instance)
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
						instance.dataInt = (int)ProtocolParser.ReadUInt64(stream);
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

			public static InstanceData DeserializeLengthDelimited(Stream stream, InstanceData instance)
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
						instance.dataInt = (int)ProtocolParser.ReadUInt64(stream);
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

			public static InstanceData DeserializeLength(Stream stream, int length, InstanceData instance)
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
						instance.dataInt = (int)ProtocolParser.ReadUInt64(stream);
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

			public static void Serialize(Stream stream, InstanceData instance)
			{
				using (new MemoryStream(0))
				{
					stream.WriteByte(8);
					ProtocolParser.WriteUInt64(stream, (ulong)instance.dataInt);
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

			public static byte[] SerializeToBytes(InstanceData instance)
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

			public static void SerializeLengthDelimited(Stream stream, InstanceData instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		[Serializable]
		public class ConditionData
		{
			public float condition
			{
				get;
				set;
			}

			public float maxCondition
			{
				get;
				set;
			}

			public static ConditionData Deserialize(Stream stream)
			{
				ConditionData conditionData = new ConditionData();
				Deserialize(stream, conditionData);
				return conditionData;
			}

			public static ConditionData DeserializeLengthDelimited(Stream stream)
			{
				ConditionData conditionData = new ConditionData();
				DeserializeLengthDelimited(stream, conditionData);
				return conditionData;
			}

			public static ConditionData DeserializeLength(Stream stream, int length)
			{
				ConditionData conditionData = new ConditionData();
				DeserializeLength(stream, length, conditionData);
				return conditionData;
			}

			public static ConditionData Deserialize(byte[] buffer)
			{
				ConditionData conditionData = new ConditionData();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, conditionData);
					return conditionData;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static ConditionData Deserialize(byte[] buffer, ConditionData instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static ConditionData Deserialize(Stream stream, ConditionData instance)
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
						instance.condition = binaryReader.ReadSingle();
						continue;
					case 21:
						instance.maxCondition = binaryReader.ReadSingle();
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

			public static ConditionData DeserializeLengthDelimited(Stream stream, ConditionData instance)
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
						instance.condition = binaryReader.ReadSingle();
						continue;
					case 21:
						instance.maxCondition = binaryReader.ReadSingle();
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

			public static ConditionData DeserializeLength(Stream stream, int length, ConditionData instance)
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
						instance.condition = binaryReader.ReadSingle();
						continue;
					case 21:
						instance.maxCondition = binaryReader.ReadSingle();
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

			public static void Serialize(Stream stream, ConditionData instance)
			{
				BinaryWriter binaryWriter = new BinaryWriter(stream);
				using (new MemoryStream(0))
				{
					stream.WriteByte(13);
					binaryWriter.Write(instance.condition);
					stream.WriteByte(21);
					binaryWriter.Write(instance.maxCondition);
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

			public static byte[] SerializeToBytes(ConditionData instance)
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

			public static void SerializeLengthDelimited(Stream stream, ConditionData instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public uint UID
		{
			get;
			set;
		}

		public int itemid
		{
			get;
			set;
		}

		public int slot
		{
			get;
			set;
		}

		public int amount
		{
			get;
			set;
		}

		public int flags
		{
			get;
			set;
		}

		public float removetime
		{
			get;
			set;
		}

		public float locktime
		{
			get;
			set;
		}

		public uint worldEntity
		{
			get;
			set;
		}

		public InstanceData instanceData
		{
			get;
			set;
		}

		public uint heldEntity
		{
			get;
			set;
		}

		public bool isBlueprint
		{
			get;
			set;
		}

		public ConditionData conditionData
		{
			get;
			set;
		}

		public ItemContainer contents
		{
			get;
			set;
		}

		public static Item Deserialize(Stream stream)
		{
			Item item = new Item();
			Deserialize(stream, item);
			return item;
		}

		public static Item DeserializeLengthDelimited(Stream stream)
		{
			Item item = new Item();
			DeserializeLengthDelimited(stream, item);
			return item;
		}

		public static Item DeserializeLength(Stream stream, int length)
		{
			Item item = new Item();
			DeserializeLength(stream, length, item);
			return item;
		}

		public static Item Deserialize(byte[] buffer)
		{
			Item item = new Item();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, item);
				return item;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Item Deserialize(byte[] buffer, Item instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Item Deserialize(Stream stream, Item instance)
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.itemid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.slot = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 32:
					instance.amount = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 40:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 53:
					instance.removetime = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.locktime = binaryReader.ReadSingle();
					continue;
				case 64:
					instance.worldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 74:
					if (instance.instanceData == null)
					{
						instance.instanceData = InstanceData.DeserializeLengthDelimited(stream);
					}
					else
					{
						InstanceData.DeserializeLengthDelimited(stream, instance.instanceData);
					}
					continue;
				case 80:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 88:
					instance.isBlueprint = ProtocolParser.ReadBool(stream);
					continue;
				case 98:
					if (instance.conditionData == null)
					{
						instance.conditionData = ConditionData.DeserializeLengthDelimited(stream);
					}
					else
					{
						ConditionData.DeserializeLengthDelimited(stream, instance.conditionData);
					}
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
						if (instance.contents == null)
						{
							instance.contents = ItemContainer.DeserializeLengthDelimited(stream);
						}
						else
						{
							ItemContainer.DeserializeLengthDelimited(stream, instance.contents);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static Item DeserializeLengthDelimited(Stream stream, Item instance)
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.itemid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.slot = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 32:
					instance.amount = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 40:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 53:
					instance.removetime = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.locktime = binaryReader.ReadSingle();
					continue;
				case 64:
					instance.worldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 74:
					if (instance.instanceData == null)
					{
						instance.instanceData = InstanceData.DeserializeLengthDelimited(stream);
					}
					else
					{
						InstanceData.DeserializeLengthDelimited(stream, instance.instanceData);
					}
					continue;
				case 80:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 88:
					instance.isBlueprint = ProtocolParser.ReadBool(stream);
					continue;
				case 98:
					if (instance.conditionData == null)
					{
						instance.conditionData = ConditionData.DeserializeLengthDelimited(stream);
					}
					else
					{
						ConditionData.DeserializeLengthDelimited(stream, instance.conditionData);
					}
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
						if (instance.contents == null)
						{
							instance.contents = ItemContainer.DeserializeLengthDelimited(stream);
						}
						else
						{
							ItemContainer.DeserializeLengthDelimited(stream, instance.contents);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static Item DeserializeLength(Stream stream, int length, Item instance)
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
					instance.UID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.itemid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.slot = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 32:
					instance.amount = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 40:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 53:
					instance.removetime = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.locktime = binaryReader.ReadSingle();
					continue;
				case 64:
					instance.worldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 74:
					if (instance.instanceData == null)
					{
						instance.instanceData = InstanceData.DeserializeLengthDelimited(stream);
					}
					else
					{
						InstanceData.DeserializeLengthDelimited(stream, instance.instanceData);
					}
					continue;
				case 80:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 88:
					instance.isBlueprint = ProtocolParser.ReadBool(stream);
					continue;
				case 98:
					if (instance.conditionData == null)
					{
						instance.conditionData = ConditionData.DeserializeLengthDelimited(stream);
					}
					else
					{
						ConditionData.DeserializeLengthDelimited(stream, instance.conditionData);
					}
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
						if (instance.contents == null)
						{
							instance.contents = ItemContainer.DeserializeLengthDelimited(stream);
						}
						else
						{
							ItemContainer.DeserializeLengthDelimited(stream, instance.contents);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static void Serialize(Stream stream, Item instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.UID);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.itemid);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.slot);
				stream.WriteByte(32);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.amount);
				stream.WriteByte(40);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.flags);
				stream.WriteByte(53);
				binaryWriter.Write(instance.removetime);
				stream.WriteByte(61);
				binaryWriter.Write(instance.locktime);
				stream.WriteByte(64);
				ProtocolParser.WriteUInt32(stream, instance.worldEntity);
				if (instance.instanceData != null)
				{
					stream.WriteByte(74);
					memoryStream.SetLength(0L);
					InstanceData.Serialize(memoryStream, instance.instanceData);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				stream.WriteByte(80);
				ProtocolParser.WriteUInt32(stream, instance.heldEntity);
				stream.WriteByte(88);
				ProtocolParser.WriteBool(stream, instance.isBlueprint);
				if (instance.conditionData != null)
				{
					stream.WriteByte(98);
					memoryStream.SetLength(0L);
					ConditionData.Serialize(memoryStream, instance.conditionData);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				}
				if (instance.contents != null)
				{
					stream.Write(new byte[2]
					{
						162,
						6
					}, 0, 2);
					memoryStream.SetLength(0L);
					ItemContainer.Serialize(memoryStream, instance.contents);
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

		public static byte[] SerializeToBytes(Item instance)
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

		public static void SerializeLengthDelimited(Stream stream, Item instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
