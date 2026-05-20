// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ModuleMessage
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class ModuleMessage
	{
		public uint itemid
		{
			get;
			set;
		}

		public int moduleid
		{
			get;
			set;
		}

		public int type
		{
			get;
			set;
		}

		public byte[] data
		{
			get;
			set;
		}

		public static ModuleMessage Deserialize(Stream stream)
		{
			ModuleMessage moduleMessage = new ModuleMessage();
			Deserialize(stream, moduleMessage);
			return moduleMessage;
		}

		public static ModuleMessage DeserializeLengthDelimited(Stream stream)
		{
			ModuleMessage moduleMessage = new ModuleMessage();
			DeserializeLengthDelimited(stream, moduleMessage);
			return moduleMessage;
		}

		public static ModuleMessage DeserializeLength(Stream stream, int length)
		{
			ModuleMessage moduleMessage = new ModuleMessage();
			DeserializeLength(stream, length, moduleMessage);
			return moduleMessage;
		}

		public static ModuleMessage Deserialize(byte[] buffer)
		{
			ModuleMessage moduleMessage = new ModuleMessage();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, moduleMessage);
				return moduleMessage;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ModuleMessage Deserialize(byte[] buffer, ModuleMessage instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ModuleMessage Deserialize(Stream stream, ModuleMessage instance)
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
					instance.itemid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.moduleid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.data = ProtocolParser.ReadBytes(stream);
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

		public static ModuleMessage DeserializeLengthDelimited(Stream stream, ModuleMessage instance)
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
					instance.itemid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.moduleid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.data = ProtocolParser.ReadBytes(stream);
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

		public static ModuleMessage DeserializeLength(Stream stream, int length, ModuleMessage instance)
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
					instance.itemid = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.moduleid = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.data = ProtocolParser.ReadBytes(stream);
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

		public static void Serialize(Stream stream, ModuleMessage instance)
		{
			using (new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.itemid);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.moduleid);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.type);
				if (instance.data != null)
				{
					stream.WriteByte(34);
					ProtocolParser.WriteBytes(stream, instance.data);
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

		public static byte[] SerializeToBytes(ModuleMessage instance)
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

		public static void SerializeLengthDelimited(Stream stream, ModuleMessage instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
