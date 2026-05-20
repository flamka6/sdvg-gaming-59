// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.SleepingBag
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class SleepingBag
	{
		[Serializable]
		public class Private
		{
			public ulong deployerID
			{
				get;
				set;
			}

			public string deployerName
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
						instance.deployerID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						instance.deployerName = ProtocolParser.ReadString(stream);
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
						instance.deployerID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						instance.deployerName = ProtocolParser.ReadString(stream);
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
						instance.deployerID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						instance.deployerName = ProtocolParser.ReadString(stream);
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
				using (new MemoryStream(0))
				{
					stream.WriteByte(8);
					ProtocolParser.WriteUInt64(stream, instance.deployerID);
					if (instance.deployerName != null)
					{
						stream.WriteByte(18);
						ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.deployerName));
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

		public string name
		{
			get;
			set;
		}

		public Private privateData
		{
			get;
			set;
		}

		public ulong deployerID
		{
			get;
			set;
		}

		public static SleepingBag Deserialize(Stream stream)
		{
			SleepingBag sleepingBag = new SleepingBag();
			Deserialize(stream, sleepingBag);
			return sleepingBag;
		}

		public static SleepingBag DeserializeLengthDelimited(Stream stream)
		{
			SleepingBag sleepingBag = new SleepingBag();
			DeserializeLengthDelimited(stream, sleepingBag);
			return sleepingBag;
		}

		public static SleepingBag DeserializeLength(Stream stream, int length)
		{
			SleepingBag sleepingBag = new SleepingBag();
			DeserializeLength(stream, length, sleepingBag);
			return sleepingBag;
		}

		public static SleepingBag Deserialize(byte[] buffer)
		{
			SleepingBag sleepingBag = new SleepingBag();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, sleepingBag);
				return sleepingBag;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static SleepingBag Deserialize(byte[] buffer, SleepingBag instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static SleepingBag Deserialize(Stream stream, SleepingBag instance)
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 18:
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 24:
					instance.deployerID = ProtocolParser.ReadUInt64(stream);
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

		public static SleepingBag DeserializeLengthDelimited(Stream stream, SleepingBag instance)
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 18:
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 24:
					instance.deployerID = ProtocolParser.ReadUInt64(stream);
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

		public static SleepingBag DeserializeLength(Stream stream, int length, SleepingBag instance)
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 18:
					if (instance.privateData == null)
					{
						instance.privateData = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.privateData);
					}
					continue;
				case 24:
					instance.deployerID = ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, SleepingBag instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.name != null)
				{
					stream.WriteByte(10);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.name));
				}
				if (instance.privateData != null)
				{
					stream.WriteByte(18);
					memoryStream.SetLength(0L);
					Private.Serialize(memoryStream, instance.privateData);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, instance.deployerID);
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

		public static byte[] SerializeToBytes(SleepingBag instance)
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

		public static void SerializeLengthDelimited(Stream stream, SleepingBag instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
