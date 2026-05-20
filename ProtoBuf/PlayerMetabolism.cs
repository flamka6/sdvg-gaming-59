// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerMetabolism
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerMetabolism
	{
		public float health
		{
			get;
			set;
		}

		public float calories
		{
			get;
			set;
		}

		public float hydration
		{
			get;
			set;
		}

		public float heartrate
		{
			get;
			set;
		}

		public float temperature
		{
			get;
			set;
		}

		public float poison
		{
			get;
			set;
		}

		public float radiation_level
		{
			get;
			set;
		}

		public float wetness
		{
			get;
			set;
		}

		public float dirtyness
		{
			get;
			set;
		}

		public float oxygen
		{
			get;
			set;
		}

		public float bleeding
		{
			get;
			set;
		}

		public float radiation_poisoning
		{
			get;
			set;
		}

		public float comfort
		{
			get;
			set;
		}

		public float pending_health
		{
			get;
			set;
		}

		public static PlayerMetabolism Deserialize(Stream stream)
		{
			PlayerMetabolism playerMetabolism = new PlayerMetabolism();
			Deserialize(stream, playerMetabolism);
			return playerMetabolism;
		}

		public static PlayerMetabolism DeserializeLengthDelimited(Stream stream)
		{
			PlayerMetabolism playerMetabolism = new PlayerMetabolism();
			DeserializeLengthDelimited(stream, playerMetabolism);
			return playerMetabolism;
		}

		public static PlayerMetabolism DeserializeLength(Stream stream, int length)
		{
			PlayerMetabolism playerMetabolism = new PlayerMetabolism();
			DeserializeLength(stream, length, playerMetabolism);
			return playerMetabolism;
		}

		public static PlayerMetabolism Deserialize(byte[] buffer)
		{
			PlayerMetabolism playerMetabolism = new PlayerMetabolism();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerMetabolism);
				return playerMetabolism;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerMetabolism Deserialize(byte[] buffer, PlayerMetabolism instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerMetabolism Deserialize(Stream stream, PlayerMetabolism instance)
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
					instance.health = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.calories = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.hydration = binaryReader.ReadSingle();
					continue;
				case 37:
					instance.heartrate = binaryReader.ReadSingle();
					continue;
				case 45:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 53:
					instance.poison = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.radiation_level = binaryReader.ReadSingle();
					continue;
				case 69:
					instance.wetness = binaryReader.ReadSingle();
					continue;
				case 77:
					instance.dirtyness = binaryReader.ReadSingle();
					continue;
				case 85:
					instance.oxygen = binaryReader.ReadSingle();
					continue;
				case 93:
					instance.bleeding = binaryReader.ReadSingle();
					continue;
				case 101:
					instance.radiation_poisoning = binaryReader.ReadSingle();
					continue;
				case 109:
					instance.comfort = binaryReader.ReadSingle();
					continue;
				case 117:
					instance.pending_health = binaryReader.ReadSingle();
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

		public static PlayerMetabolism DeserializeLengthDelimited(Stream stream, PlayerMetabolism instance)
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
					instance.health = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.calories = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.hydration = binaryReader.ReadSingle();
					continue;
				case 37:
					instance.heartrate = binaryReader.ReadSingle();
					continue;
				case 45:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 53:
					instance.poison = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.radiation_level = binaryReader.ReadSingle();
					continue;
				case 69:
					instance.wetness = binaryReader.ReadSingle();
					continue;
				case 77:
					instance.dirtyness = binaryReader.ReadSingle();
					continue;
				case 85:
					instance.oxygen = binaryReader.ReadSingle();
					continue;
				case 93:
					instance.bleeding = binaryReader.ReadSingle();
					continue;
				case 101:
					instance.radiation_poisoning = binaryReader.ReadSingle();
					continue;
				case 109:
					instance.comfort = binaryReader.ReadSingle();
					continue;
				case 117:
					instance.pending_health = binaryReader.ReadSingle();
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

		public static PlayerMetabolism DeserializeLength(Stream stream, int length, PlayerMetabolism instance)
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
					instance.health = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.calories = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.hydration = binaryReader.ReadSingle();
					continue;
				case 37:
					instance.heartrate = binaryReader.ReadSingle();
					continue;
				case 45:
					instance.temperature = binaryReader.ReadSingle();
					continue;
				case 53:
					instance.poison = binaryReader.ReadSingle();
					continue;
				case 61:
					instance.radiation_level = binaryReader.ReadSingle();
					continue;
				case 69:
					instance.wetness = binaryReader.ReadSingle();
					continue;
				case 77:
					instance.dirtyness = binaryReader.ReadSingle();
					continue;
				case 85:
					instance.oxygen = binaryReader.ReadSingle();
					continue;
				case 93:
					instance.bleeding = binaryReader.ReadSingle();
					continue;
				case 101:
					instance.radiation_poisoning = binaryReader.ReadSingle();
					continue;
				case 109:
					instance.comfort = binaryReader.ReadSingle();
					continue;
				case 117:
					instance.pending_health = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, PlayerMetabolism instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.health);
				stream.WriteByte(21);
				binaryWriter.Write(instance.calories);
				stream.WriteByte(29);
				binaryWriter.Write(instance.hydration);
				stream.WriteByte(37);
				binaryWriter.Write(instance.heartrate);
				stream.WriteByte(45);
				binaryWriter.Write(instance.temperature);
				stream.WriteByte(53);
				binaryWriter.Write(instance.poison);
				stream.WriteByte(61);
				binaryWriter.Write(instance.radiation_level);
				stream.WriteByte(69);
				binaryWriter.Write(instance.wetness);
				stream.WriteByte(77);
				binaryWriter.Write(instance.dirtyness);
				stream.WriteByte(85);
				binaryWriter.Write(instance.oxygen);
				stream.WriteByte(93);
				binaryWriter.Write(instance.bleeding);
				stream.WriteByte(101);
				binaryWriter.Write(instance.radiation_poisoning);
				stream.WriteByte(109);
				binaryWriter.Write(instance.comfort);
				stream.WriteByte(117);
				binaryWriter.Write(instance.pending_health);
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

		public static byte[] SerializeToBytes(PlayerMetabolism instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerMetabolism instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
