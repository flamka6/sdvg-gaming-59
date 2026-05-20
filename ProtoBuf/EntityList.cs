// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.EntityList
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class EntityList
	{
		public List<Entity> entity
		{
			get;
			set;
		}

		public static EntityList Deserialize(Stream stream)
		{
			EntityList entityList = new EntityList();
			Deserialize(stream, entityList);
			return entityList;
		}

		public static EntityList DeserializeLengthDelimited(Stream stream)
		{
			EntityList entityList = new EntityList();
			DeserializeLengthDelimited(stream, entityList);
			return entityList;
		}

		public static EntityList DeserializeLength(Stream stream, int length)
		{
			EntityList entityList = new EntityList();
			DeserializeLength(stream, length, entityList);
			return entityList;
		}

		public static EntityList Deserialize(byte[] buffer)
		{
			EntityList entityList = new EntityList();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, entityList);
				return entityList;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static EntityList Deserialize(byte[] buffer, EntityList instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static EntityList Deserialize(Stream stream, EntityList instance)
		{
			if (instance.entity == null)
			{
				instance.entity = new List<Entity>();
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
					instance.entity.Add(Entity.DeserializeLengthDelimited(stream));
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

		public static EntityList DeserializeLengthDelimited(Stream stream, EntityList instance)
		{
			if (instance.entity == null)
			{
				instance.entity = new List<Entity>();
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
					instance.entity.Add(Entity.DeserializeLengthDelimited(stream));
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

		public static EntityList DeserializeLength(Stream stream, int length, EntityList instance)
		{
			if (instance.entity == null)
			{
				instance.entity = new List<Entity>();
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
					instance.entity.Add(Entity.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, EntityList instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.entity != null)
				{
					foreach (Entity item in instance.entity)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						Entity.Serialize(memoryStream, item);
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

		public static byte[] SerializeToBytes(EntityList instance)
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

		public static void SerializeLengthDelimited(Stream stream, EntityList instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
