// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.Vector3Serialized
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace UnityEngine
{
	public class Vector3Serialized
	{
		public static Vector3 Deserialize(byte[] buffer, ref Vector3 instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, ref instance);
			}
			return instance;
		}

		public static Vector3 Deserialize(Stream stream, ref Vector3 instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			instance.x = 0f;
			instance.y = 0f;
			instance.z = 0f;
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
					instance.x = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.y = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.z = binaryReader.ReadSingle();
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

		public static Vector3 DeserializeLengthDelimited(Stream stream, ref Vector3 instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			instance.x = 0f;
			instance.y = 0f;
			instance.z = 0f;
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
					instance.x = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.y = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.z = binaryReader.ReadSingle();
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

		public static Vector3 DeserializeLength(Stream stream, int length, ref Vector3 instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			instance.x = 0f;
			instance.y = 0f;
			instance.z = 0f;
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
					instance.x = binaryReader.ReadSingle();
					continue;
				case 21:
					instance.y = binaryReader.ReadSingle();
					continue;
				case 29:
					instance.z = binaryReader.ReadSingle();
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

		public static void Serialize(Stream stream, Vector3 instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (new MemoryStream(0))
			{
				stream.WriteByte(13);
				binaryWriter.Write(instance.x);
				stream.WriteByte(21);
				binaryWriter.Write(instance.y);
				stream.WriteByte(29);
				binaryWriter.Write(instance.z);
			}
		}

		public static byte[] SerializeToBytes(Vector3 instance)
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

		public static void SerializeLengthDelimited(Stream stream, Vector3 instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
