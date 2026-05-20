// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BaseEntity
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class BaseEntity
	{
		public Vector3 pos;

		public Vector3 rot;

		public int flags
		{
			get;
			set;
		}

		public static BaseEntity Deserialize(Stream stream)
		{
			BaseEntity baseEntity = new BaseEntity();
			Deserialize(stream, baseEntity);
			return baseEntity;
		}

		public static BaseEntity DeserializeLengthDelimited(Stream stream)
		{
			BaseEntity baseEntity = new BaseEntity();
			DeserializeLengthDelimited(stream, baseEntity);
			return baseEntity;
		}

		public static BaseEntity DeserializeLength(Stream stream, int length)
		{
			BaseEntity baseEntity = new BaseEntity();
			DeserializeLength(stream, length, baseEntity);
			return baseEntity;
		}

		public static BaseEntity Deserialize(byte[] buffer)
		{
			BaseEntity baseEntity = new BaseEntity();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, baseEntity);
				return baseEntity;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BaseEntity Deserialize(byte[] buffer, BaseEntity instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BaseEntity Deserialize(Stream stream, BaseEntity instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pos);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.rot);
					continue;
				case 24:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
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

		public static BaseEntity DeserializeLengthDelimited(Stream stream, BaseEntity instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pos);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.rot);
					continue;
				case 24:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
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

		public static BaseEntity DeserializeLength(Stream stream, int length, BaseEntity instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pos);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.rot);
					continue;
				case 24:
					instance.flags = (int)ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, BaseEntity instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.pos);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(18);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.rot);
				uint num2 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num2);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.flags);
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

		public static byte[] SerializeToBytes(BaseEntity instance)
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

		public static void SerializeLengthDelimited(Stream stream, BaseEntity instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
