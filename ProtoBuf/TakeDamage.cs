// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.TakeDamage
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class TakeDamage
	{
		public Vector3 direction;

		public float amount
		{
			get;
			set;
		}

		public int type
		{
			get;
			set;
		}

		public static TakeDamage Deserialize(Stream stream)
		{
			TakeDamage takeDamage = new TakeDamage();
			Deserialize(stream, takeDamage);
			return takeDamage;
		}

		public static TakeDamage DeserializeLengthDelimited(Stream stream)
		{
			TakeDamage takeDamage = new TakeDamage();
			DeserializeLengthDelimited(stream, takeDamage);
			return takeDamage;
		}

		public static TakeDamage DeserializeLength(Stream stream, int length)
		{
			TakeDamage takeDamage = new TakeDamage();
			DeserializeLength(stream, length, takeDamage);
			return takeDamage;
		}

		public static TakeDamage Deserialize(byte[] buffer)
		{
			TakeDamage takeDamage = new TakeDamage();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, takeDamage);
				return takeDamage;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static TakeDamage Deserialize(byte[] buffer, TakeDamage instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static TakeDamage Deserialize(Stream stream, TakeDamage instance)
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
					instance.amount = binaryReader.ReadSingle();
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.direction);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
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

		public static TakeDamage DeserializeLengthDelimited(Stream stream, TakeDamage instance)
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
					instance.amount = binaryReader.ReadSingle();
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.direction);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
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

		public static TakeDamage DeserializeLength(Stream stream, int length, TakeDamage instance)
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
					instance.amount = binaryReader.ReadSingle();
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.direction);
					continue;
				case 24:
					instance.type = (int)ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, TakeDamage instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.amount);
				stream.WriteByte(18);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.direction);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.type);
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

		public static byte[] SerializeToBytes(TakeDamage instance)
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

		public static void SerializeLengthDelimited(Stream stream, TakeDamage instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
