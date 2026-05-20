// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.LootableCorpse
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class LootableCorpse
	{
		[Serializable]
		public class Private
		{
			public List<ItemContainer> container
			{
				get;
				set;
			}

			public static Private Deserialize(Stream stream)
			{
				Private @private = new Private();
				Deserialize(stream, @private);
				return @private;
			}

			public static Private DeserializeLengthDelimited(Stream stream)
			{
				Private @private = new Private();
				DeserializeLengthDelimited(stream, @private);
				return @private;
			}

			public static Private DeserializeLength(Stream stream, int length)
			{
				Private @private = new Private();
				DeserializeLength(stream, length, @private);
				return @private;
			}

			public static Private Deserialize(byte[] buffer)
			{
				Private @private = new Private();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, @private);
					return @private;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static Private Deserialize(byte[] buffer, Private instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static Private Deserialize(Stream stream, Private instance)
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
					int num2 = num;
					if (num2 == 10)
					{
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

			public static Private DeserializeLengthDelimited(Stream stream, Private instance)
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
					int num3 = num2;
					if (num3 == 10)
					{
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

			public static Private DeserializeLength(Stream stream, int length, Private instance)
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
					int num3 = num2;
					if (num3 == 10)
					{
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

			public static void Serialize(Stream stream, Private instance)
			{
				using (MemoryStream memoryStream = new MemoryStream(0))
				{
					if (instance.container != null)
					{
						foreach (ItemContainer item in instance.container)
						{
							stream.WriteByte(10);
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

			public static byte[] SerializeToBytes(Private instance)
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

			public static void SerializeLengthDelimited(Stream stream, Private instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public Private privateData
		{
			get;
			set;
		}

		public ulong playerID
		{
			get;
			set;
		}

		public string playerName
		{
			get;
			set;
		}

		public static LootableCorpse Deserialize(Stream stream)
		{
			LootableCorpse lootableCorpse = new LootableCorpse();
			Deserialize(stream, lootableCorpse);
			return lootableCorpse;
		}

		public static LootableCorpse DeserializeLengthDelimited(Stream stream)
		{
			LootableCorpse lootableCorpse = new LootableCorpse();
			DeserializeLengthDelimited(stream, lootableCorpse);
			return lootableCorpse;
		}

		public static LootableCorpse DeserializeLength(Stream stream, int length)
		{
			LootableCorpse lootableCorpse = new LootableCorpse();
			DeserializeLength(stream, length, lootableCorpse);
			return lootableCorpse;
		}

		public static LootableCorpse Deserialize(byte[] buffer)
		{
			LootableCorpse lootableCorpse = new LootableCorpse();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, lootableCorpse);
				return lootableCorpse;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static LootableCorpse Deserialize(byte[] buffer, LootableCorpse instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static LootableCorpse Deserialize(Stream stream, LootableCorpse instance)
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
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 16:
					instance.playerID = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					instance.playerName = ProtocolParser.ReadString(stream);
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

		public static LootableCorpse DeserializeLengthDelimited(Stream stream, LootableCorpse instance)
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
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 16:
					instance.playerID = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					instance.playerName = ProtocolParser.ReadString(stream);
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

		public static LootableCorpse DeserializeLength(Stream stream, int length, LootableCorpse instance)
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
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 16:
					instance.playerID = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					instance.playerName = ProtocolParser.ReadString(stream);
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

		public static void Serialize(Stream stream, LootableCorpse instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.privateData != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					Private.Serialize(memoryStream, instance.privateData);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, instance.playerID);
				if (instance.playerName != null)
				{
					stream.WriteByte(26);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.playerName));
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

		public static byte[] SerializeToBytes(LootableCorpse instance)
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

		public static void SerializeLengthDelimited(Stream stream, LootableCorpse instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
