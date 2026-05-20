// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BaseNetworkable
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BaseNetworkable
	{
		public uint uid
		{
			get;
			set;
		}

		public uint group
		{
			get;
			set;
		}

		public uint prefabID
		{
			get;
			set;
		}

		public static BaseNetworkable Deserialize(Stream stream)
		{
			BaseNetworkable baseNetworkable = new BaseNetworkable();
			Deserialize(stream, baseNetworkable);
			return baseNetworkable;
		}

		public static BaseNetworkable DeserializeLengthDelimited(Stream stream)
		{
			BaseNetworkable baseNetworkable = new BaseNetworkable();
			DeserializeLengthDelimited(stream, baseNetworkable);
			return baseNetworkable;
		}

		public static BaseNetworkable DeserializeLength(Stream stream, int length)
		{
			BaseNetworkable baseNetworkable = new BaseNetworkable();
			DeserializeLength(stream, length, baseNetworkable);
			return baseNetworkable;
		}

		public static BaseNetworkable Deserialize(byte[] buffer)
		{
			BaseNetworkable baseNetworkable = new BaseNetworkable();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, baseNetworkable);
				return baseNetworkable;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BaseNetworkable Deserialize(byte[] buffer, BaseNetworkable instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BaseNetworkable Deserialize(Stream stream, BaseNetworkable instance)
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
					instance.uid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.group = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.prefabID = ProtocolParser.ReadUInt32(stream);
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

		public static BaseNetworkable DeserializeLengthDelimited(Stream stream, BaseNetworkable instance)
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
					instance.uid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.group = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.prefabID = ProtocolParser.ReadUInt32(stream);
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

		public static BaseNetworkable DeserializeLength(Stream stream, int length, BaseNetworkable instance)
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
					instance.uid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.group = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.prefabID = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, BaseNetworkable instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.uid);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt32(stream, instance.group);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt32(stream, instance.prefabID);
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

		public static byte[] SerializeToBytes(BaseNetworkable instance)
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

		public static void SerializeLengthDelimited(Stream stream, BaseNetworkable instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
