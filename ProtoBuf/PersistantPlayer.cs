// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PersistantPlayer
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class PersistantPlayer
	{
		public BlueprintList blueprints
		{
			get;
			set;
		}

		public int protocolVersion
		{
			get;
			set;
		}

		public static PersistantPlayer Deserialize(Stream stream)
		{
			PersistantPlayer persistantPlayer = new PersistantPlayer();
			Deserialize(stream, persistantPlayer);
			return persistantPlayer;
		}

		public static PersistantPlayer DeserializeLengthDelimited(Stream stream)
		{
			PersistantPlayer persistantPlayer = new PersistantPlayer();
			DeserializeLengthDelimited(stream, persistantPlayer);
			return persistantPlayer;
		}

		public static PersistantPlayer DeserializeLength(Stream stream, int length)
		{
			PersistantPlayer persistantPlayer = new PersistantPlayer();
			DeserializeLength(stream, length, persistantPlayer);
			return persistantPlayer;
		}

		public static PersistantPlayer Deserialize(byte[] buffer)
		{
			PersistantPlayer persistantPlayer = new PersistantPlayer();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, persistantPlayer);
				return persistantPlayer;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PersistantPlayer Deserialize(byte[] buffer, PersistantPlayer instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PersistantPlayer Deserialize(Stream stream, PersistantPlayer instance)
		{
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
					if (instance.blueprints == null)
					{
						instance.blueprints = BlueprintList.DeserializeLengthDelimited(stream);
					}
					else
					{
						BlueprintList.DeserializeLengthDelimited(stream, instance.blueprints);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.protocolVersion = (int)ProtocolParser.ReadUInt64(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static PersistantPlayer DeserializeLengthDelimited(Stream stream, PersistantPlayer instance)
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
				if (num3 == 10)
				{
					if (instance.blueprints == null)
					{
						instance.blueprints = BlueprintList.DeserializeLengthDelimited(stream);
					}
					else
					{
						BlueprintList.DeserializeLengthDelimited(stream, instance.blueprints);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.protocolVersion = (int)ProtocolParser.ReadUInt64(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static PersistantPlayer DeserializeLength(Stream stream, int length, PersistantPlayer instance)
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
				if (num3 == 10)
				{
					if (instance.blueprints == null)
					{
						instance.blueprints = BlueprintList.DeserializeLengthDelimited(stream);
					}
					else
					{
						BlueprintList.DeserializeLengthDelimited(stream, instance.blueprints);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.protocolVersion = (int)ProtocolParser.ReadUInt64(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static void Serialize(Stream stream, PersistantPlayer instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.blueprints != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					BlueprintList.Serialize(memoryStream, instance.blueprints);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				stream.Write(new byte[2]
				{
					160,
					6
				}, 0, 2);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.protocolVersion);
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

		public static byte[] SerializeToBytes(PersistantPlayer instance)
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

		public static void SerializeLengthDelimited(Stream stream, PersistantPlayer instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
