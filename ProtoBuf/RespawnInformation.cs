// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.RespawnInformation
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class RespawnInformation
	{
		[Serializable]
		public class SpawnOptions
		{
			public enum RespawnType
			{
				SleepingBag = 1,
				Bed
			}

			public RespawnType type
			{
				get;
				set;
			}

			public uint id
			{
				get;
				set;
			}

			public string name
			{
				get;
				set;
			}

			public float unlockSeconds
			{
				get;
				set;
			}

			public static SpawnOptions Deserialize(Stream stream)
			{
				SpawnOptions spawnOptions = new SpawnOptions();
				Deserialize(stream, spawnOptions);
				return spawnOptions;
			}

			public static SpawnOptions DeserializeLengthDelimited(Stream stream)
			{
				SpawnOptions spawnOptions = new SpawnOptions();
				DeserializeLengthDelimited(stream, spawnOptions);
				return spawnOptions;
			}

			public static SpawnOptions DeserializeLength(Stream stream, int length)
			{
				SpawnOptions spawnOptions = new SpawnOptions();
				DeserializeLength(stream, length, spawnOptions);
				return spawnOptions;
			}

			public static SpawnOptions Deserialize(byte[] buffer)
			{
				SpawnOptions spawnOptions = new SpawnOptions();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, spawnOptions);
					return spawnOptions;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static SpawnOptions Deserialize(byte[] buffer, SpawnOptions instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static SpawnOptions Deserialize(Stream stream, SpawnOptions instance)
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
						instance.type = (RespawnType)ProtocolParser.ReadUInt64(stream);
						continue;
					case 16:
						instance.id = ProtocolParser.ReadUInt32(stream);
						continue;
					case 26:
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 37:
						instance.unlockSeconds = binaryReader.ReadSingle();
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

			public static SpawnOptions DeserializeLengthDelimited(Stream stream, SpawnOptions instance)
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
						instance.type = (RespawnType)ProtocolParser.ReadUInt64(stream);
						continue;
					case 16:
						instance.id = ProtocolParser.ReadUInt32(stream);
						continue;
					case 26:
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 37:
						instance.unlockSeconds = binaryReader.ReadSingle();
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

			public static SpawnOptions DeserializeLength(Stream stream, int length, SpawnOptions instance)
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
						instance.type = (RespawnType)ProtocolParser.ReadUInt64(stream);
						continue;
					case 16:
						instance.id = ProtocolParser.ReadUInt32(stream);
						continue;
					case 26:
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 37:
						instance.unlockSeconds = binaryReader.ReadSingle();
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

			public static void Serialize(Stream stream, SpawnOptions instance)
			{
				BinaryWriter binaryWriter = new BinaryWriter(stream);
				using (new MemoryStream(0))
				{
					stream.WriteByte(8);
					ProtocolParser.WriteUInt64(stream, (ulong)instance.type);
					stream.WriteByte(16);
					ProtocolParser.WriteUInt32(stream, instance.id);
					if (instance.name == null)
					{
						throw new ArgumentNullException("name", "Required by proto specification.");
					}
					stream.WriteByte(26);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.name));
					stream.WriteByte(37);
					binaryWriter.Write(instance.unlockSeconds);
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

			public static byte[] SerializeToBytes(SpawnOptions instance)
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

			public static void SerializeLengthDelimited(Stream stream, SpawnOptions instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public List<SpawnOptions> spawnOptions
		{
			get;
			set;
		}

		public PlayerLifeStory previousLife
		{
			get;
			set;
		}

		public static RespawnInformation Deserialize(Stream stream)
		{
			RespawnInformation respawnInformation = new RespawnInformation();
			Deserialize(stream, respawnInformation);
			return respawnInformation;
		}

		public static RespawnInformation DeserializeLengthDelimited(Stream stream)
		{
			RespawnInformation respawnInformation = new RespawnInformation();
			DeserializeLengthDelimited(stream, respawnInformation);
			return respawnInformation;
		}

		public static RespawnInformation DeserializeLength(Stream stream, int length)
		{
			RespawnInformation respawnInformation = new RespawnInformation();
			DeserializeLength(stream, length, respawnInformation);
			return respawnInformation;
		}

		public static RespawnInformation Deserialize(byte[] buffer)
		{
			RespawnInformation respawnInformation = new RespawnInformation();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, respawnInformation);
				return respawnInformation;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static RespawnInformation Deserialize(byte[] buffer, RespawnInformation instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static RespawnInformation Deserialize(Stream stream, RespawnInformation instance)
		{
			if (instance.spawnOptions == null)
			{
				instance.spawnOptions = new List<SpawnOptions>();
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
				case 10:
					instance.spawnOptions.Add(SpawnOptions.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					if (instance.previousLife == null)
					{
						instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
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

		public static RespawnInformation DeserializeLengthDelimited(Stream stream, RespawnInformation instance)
		{
			if (instance.spawnOptions == null)
			{
				instance.spawnOptions = new List<SpawnOptions>();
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
				case 10:
					instance.spawnOptions.Add(SpawnOptions.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					if (instance.previousLife == null)
					{
						instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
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

		public static RespawnInformation DeserializeLength(Stream stream, int length, RespawnInformation instance)
		{
			if (instance.spawnOptions == null)
			{
				instance.spawnOptions = new List<SpawnOptions>();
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
				case 10:
					instance.spawnOptions.Add(SpawnOptions.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					if (instance.previousLife == null)
					{
						instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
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

		public static void Serialize(Stream stream, RespawnInformation instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.spawnOptions != null)
				{
					foreach (SpawnOptions spawnOption in instance.spawnOptions)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						SpawnOptions.Serialize(memoryStream, spawnOption);
						uint num = (uint)memoryStream.Length;
						ProtocolParser.WriteUInt32(stream, num);
						stream.Write(memoryStream.GetBuffer(), 0, (int)num);
					}
				}
				if (instance.previousLife != null)
				{
					stream.WriteByte(18);
					memoryStream.SetLength(0L);
					PlayerLifeStory.Serialize(memoryStream, instance.previousLife);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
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

		public static byte[] SerializeToBytes(RespawnInformation instance)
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

		public static void SerializeLengthDelimited(Stream stream, RespawnInformation instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
