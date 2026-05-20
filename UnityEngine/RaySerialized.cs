// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.RaySerialized
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace UnityEngine
{
	public class RaySerialized
	{
		public static Ray Deserialize(byte[] buffer, ref Ray instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, ref instance);
			}
			return instance;
		}

		public static Ray Deserialize(Stream stream, ref Ray instance)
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
				{
					Vector3 instance3 = instance.origin;
					instance.origin = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance3);
					continue;
				}
				case 18:
				{
					Vector3 instance2 = instance.direction;
					instance.direction = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance2);
					continue;
				}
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

		public static Ray DeserializeLengthDelimited(Stream stream, ref Ray instance)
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
				{
					Vector3 instance3 = instance.origin;
					instance.origin = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance3);
					continue;
				}
				case 18:
				{
					Vector3 instance2 = instance.direction;
					instance.direction = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance2);
					continue;
				}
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

		public static Ray DeserializeLength(Stream stream, int length, ref Ray instance)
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
				{
					Vector3 instance3 = instance.origin;
					instance.origin = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance3);
					continue;
				}
				case 18:
				{
					Vector3 instance2 = instance.direction;
					instance.direction = Vector3Serialized.DeserializeLengthDelimited(stream, ref instance2);
					continue;
				}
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

		public static void Serialize(Stream stream, Ray instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.origin);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(18);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.direction);
				uint num2 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num2);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
			}
		}

		public static byte[] SerializeToBytes(Ray instance)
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

		public static void SerializeLengthDelimited(Stream stream, Ray instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
