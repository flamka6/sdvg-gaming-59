// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Save
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class Save
	{
		public List<Entity> ents
		{
			get;
			set;
		}

		public List<StringTableEntry> strings
		{
			get;
			set;
		}

		public int protocol
		{
			get;
			set;
		}

		public string worldchecksum
		{
			get;
			set;
		}

		public static Save Deserialize(Stream stream)
		{
			Save save = new Save();
			Deserialize(stream, save);
			return save;
		}

		public static Save DeserializeLengthDelimited(Stream stream)
		{
			Save save = new Save();
			DeserializeLengthDelimited(stream, save);
			return save;
		}

		public static Save DeserializeLength(Stream stream, int length)
		{
			Save save = new Save();
			DeserializeLength(stream, length, save);
			return save;
		}

		public static Save Deserialize(byte[] buffer)
		{
			Save save = new Save();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, save);
				return save;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Save Deserialize(byte[] buffer, Save instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Save Deserialize(Stream stream, Save instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<Entity>();
			}
			if (instance.strings == null)
			{
				instance.strings = new List<StringTableEntry>();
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
					instance.ents.Add(Entity.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					instance.strings.Add(StringTableEntry.DeserializeLengthDelimited(stream));
					continue;
				case 24:
					instance.protocol = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.worldchecksum = ProtocolParser.ReadString(stream);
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

		public static Save DeserializeLengthDelimited(Stream stream, Save instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<Entity>();
			}
			if (instance.strings == null)
			{
				instance.strings = new List<StringTableEntry>();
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
					instance.ents.Add(Entity.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					instance.strings.Add(StringTableEntry.DeserializeLengthDelimited(stream));
					continue;
				case 24:
					instance.protocol = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.worldchecksum = ProtocolParser.ReadString(stream);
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

		public static Save DeserializeLength(Stream stream, int length, Save instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<Entity>();
			}
			if (instance.strings == null)
			{
				instance.strings = new List<StringTableEntry>();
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
					instance.ents.Add(Entity.DeserializeLengthDelimited(stream));
					continue;
				case 18:
					instance.strings.Add(StringTableEntry.DeserializeLengthDelimited(stream));
					continue;
				case 24:
					instance.protocol = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 34:
					instance.worldchecksum = ProtocolParser.ReadString(stream);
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

		public static void Serialize(Stream stream, Save instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.ents != null)
				{
					foreach (Entity ent in instance.ents)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						Entity.Serialize(memoryStream, ent);
						uint num = (uint)memoryStream.Length;
						ProtocolParser.WriteUInt32(stream, num);
						stream.Write(memoryStream.GetBuffer(), 0, (int)num);
					}
				}
				if (instance.strings != null)
				{
					foreach (StringTableEntry @string in instance.strings)
					{
						stream.WriteByte(18);
						memoryStream.SetLength(0L);
						StringTableEntry.Serialize(memoryStream, @string);
						uint num2 = (uint)memoryStream.Length;
						ProtocolParser.WriteUInt32(stream, num2);
						stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
					}
				}
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.protocol);
				if (instance.worldchecksum != null)
				{
					stream.WriteByte(34);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.worldchecksum));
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

		public static byte[] SerializeToBytes(Save instance)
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

		public static void SerializeLengthDelimited(Stream stream, Save instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
