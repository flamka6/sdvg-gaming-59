// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerLifeStory
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerLifeStory
	{
		[Serializable]
		public class DeathInfo
		{
			public string attackerName
			{
				get;
				set;
			}

			public ulong attackerSteamID
			{
				get;
				set;
			}

			public string hitBone
			{
				get;
				set;
			}

			public string inflictorName
			{
				get;
				set;
			}

			public static DeathInfo Deserialize(Stream stream)
			{
				DeathInfo deathInfo = new DeathInfo();
				Deserialize(stream, deathInfo);
				return deathInfo;
			}

			public static DeathInfo DeserializeLengthDelimited(Stream stream)
			{
				DeathInfo deathInfo = new DeathInfo();
				DeserializeLengthDelimited(stream, deathInfo);
				return deathInfo;
			}

			public static DeathInfo DeserializeLength(Stream stream, int length)
			{
				DeathInfo deathInfo = new DeathInfo();
				DeserializeLength(stream, length, deathInfo);
				return deathInfo;
			}

			public static DeathInfo Deserialize(byte[] buffer)
			{
				DeathInfo deathInfo = new DeathInfo();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, deathInfo);
					return deathInfo;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static DeathInfo Deserialize(byte[] buffer, DeathInfo instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static DeathInfo Deserialize(Stream stream, DeathInfo instance)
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
						instance.attackerName = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.attackerSteamID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 26:
						instance.hitBone = ProtocolParser.ReadString(stream);
						continue;
					case 34:
						instance.inflictorName = ProtocolParser.ReadString(stream);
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

			public static DeathInfo DeserializeLengthDelimited(Stream stream, DeathInfo instance)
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
						instance.attackerName = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.attackerSteamID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 26:
						instance.hitBone = ProtocolParser.ReadString(stream);
						continue;
					case 34:
						instance.inflictorName = ProtocolParser.ReadString(stream);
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

			public static DeathInfo DeserializeLength(Stream stream, int length, DeathInfo instance)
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
						instance.attackerName = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.attackerSteamID = ProtocolParser.ReadUInt64(stream);
						continue;
					case 26:
						instance.hitBone = ProtocolParser.ReadString(stream);
						continue;
					case 34:
						instance.inflictorName = ProtocolParser.ReadString(stream);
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

			public static void Serialize(Stream stream, DeathInfo instance)
			{
				using (new MemoryStream(0))
				{
					if (instance.attackerName != null)
					{
						stream.WriteByte(10);
						ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.attackerName));
					}
					stream.WriteByte(16);
					ProtocolParser.WriteUInt64(stream, instance.attackerSteamID);
					if (instance.hitBone != null)
					{
						stream.WriteByte(26);
						ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.hitBone));
					}
					if (instance.inflictorName != null)
					{
						stream.WriteByte(34);
						ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.inflictorName));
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

			public static byte[] SerializeToBytes(DeathInfo instance)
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

			public static void SerializeLengthDelimited(Stream stream, DeathInfo instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public float secondsAlive
		{
			get;
			set;
		}

		public float metersWalked
		{
			get;
			set;
		}

		public float metersRun
		{
			get;
			set;
		}

		public float secondsSleeping
		{
			get;
			set;
		}

		public DeathInfo deathInfo
		{
			get;
			set;
		}

		public static PlayerLifeStory Deserialize(Stream stream)
		{
			PlayerLifeStory playerLifeStory = new PlayerLifeStory();
			Deserialize(stream, playerLifeStory);
			return playerLifeStory;
		}

		public static PlayerLifeStory DeserializeLengthDelimited(Stream stream)
		{
			PlayerLifeStory playerLifeStory = new PlayerLifeStory();
			DeserializeLengthDelimited(stream, playerLifeStory);
			return playerLifeStory;
		}

		public static PlayerLifeStory DeserializeLength(Stream stream, int length)
		{
			PlayerLifeStory playerLifeStory = new PlayerLifeStory();
			DeserializeLength(stream, length, playerLifeStory);
			return playerLifeStory;
		}

		public static PlayerLifeStory Deserialize(byte[] buffer)
		{
			PlayerLifeStory playerLifeStory = new PlayerLifeStory();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerLifeStory);
				return playerLifeStory;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerLifeStory Deserialize(byte[] buffer, PlayerLifeStory instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerLifeStory Deserialize(Stream stream, PlayerLifeStory instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsAlive = binaryReader.ReadSingle();
					}
					break;
				case 101u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersWalked = binaryReader.ReadSingle();
					}
					break;
				case 102u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersRun = binaryReader.ReadSingle();
					}
					break;
				case 103u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsSleeping = binaryReader.ReadSingle();
					}
					break;
				case 200u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.deathInfo == null)
						{
							instance.deathInfo = DeathInfo.DeserializeLengthDelimited(stream);
						}
						else
						{
							DeathInfo.DeserializeLengthDelimited(stream, instance.deathInfo);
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

		public static PlayerLifeStory DeserializeLengthDelimited(Stream stream, PlayerLifeStory instance)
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
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsAlive = binaryReader.ReadSingle();
					}
					break;
				case 101u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersWalked = binaryReader.ReadSingle();
					}
					break;
				case 102u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersRun = binaryReader.ReadSingle();
					}
					break;
				case 103u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsSleeping = binaryReader.ReadSingle();
					}
					break;
				case 200u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.deathInfo == null)
						{
							instance.deathInfo = DeathInfo.DeserializeLengthDelimited(stream);
						}
						else
						{
							DeathInfo.DeserializeLengthDelimited(stream, instance.deathInfo);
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

		public static PlayerLifeStory DeserializeLength(Stream stream, int length, PlayerLifeStory instance)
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
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsAlive = binaryReader.ReadSingle();
					}
					break;
				case 101u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersWalked = binaryReader.ReadSingle();
					}
					break;
				case 102u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.metersRun = binaryReader.ReadSingle();
					}
					break;
				case 103u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.secondsSleeping = binaryReader.ReadSingle();
					}
					break;
				case 200u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.deathInfo == null)
						{
							instance.deathInfo = DeathInfo.DeserializeLengthDelimited(stream);
						}
						else
						{
							DeathInfo.DeserializeLengthDelimited(stream, instance.deathInfo);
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

		public static void Serialize(Stream stream, PlayerLifeStory instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.Write(new byte[2]
				{
					165,
					6
				}, 0, 2);
				binaryWriter.Write(instance.secondsAlive);
				stream.Write(new byte[2]
				{
					173,
					6
				}, 0, 2);
				binaryWriter.Write(instance.metersWalked);
				stream.Write(new byte[2]
				{
					181,
					6
				}, 0, 2);
				binaryWriter.Write(instance.metersRun);
				stream.Write(new byte[2]
				{
					189,
					6
				}, 0, 2);
				binaryWriter.Write(instance.secondsSleeping);
				if (instance.deathInfo != null)
				{
					stream.Write(new byte[2]
					{
						194,
						12
					}, 0, 2);
					memoryStream.SetLength(0L);
					DeathInfo.Serialize(memoryStream, instance.deathInfo);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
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

		public static byte[] SerializeToBytes(PlayerLifeStory instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerLifeStory instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
