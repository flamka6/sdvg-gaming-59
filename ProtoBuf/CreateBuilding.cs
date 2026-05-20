// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.CreateBuilding
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class CreateBuilding
	{
		public Vector3 position;

		public Vector3 normal;

		public Ray ray;

		public uint entity
		{
			get;
			set;
		}

		public uint socket
		{
			get;
			set;
		}

		public bool onterrain
		{
			get;
			set;
		}

		public uint blockID
		{
			get;
			set;
		}

		public static CreateBuilding Deserialize(Stream stream)
		{
			CreateBuilding createBuilding = new CreateBuilding();
			Deserialize(stream, createBuilding);
			return createBuilding;
		}

		public static CreateBuilding DeserializeLengthDelimited(Stream stream)
		{
			CreateBuilding createBuilding = new CreateBuilding();
			DeserializeLengthDelimited(stream, createBuilding);
			return createBuilding;
		}

		public static CreateBuilding DeserializeLength(Stream stream, int length)
		{
			CreateBuilding createBuilding = new CreateBuilding();
			DeserializeLength(stream, length, createBuilding);
			return createBuilding;
		}

		public static CreateBuilding Deserialize(byte[] buffer)
		{
			CreateBuilding createBuilding = new CreateBuilding();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, createBuilding);
				return createBuilding;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static CreateBuilding Deserialize(byte[] buffer, CreateBuilding instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static CreateBuilding Deserialize(Stream stream, CreateBuilding instance)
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
					instance.entity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.socket = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.onterrain = ProtocolParser.ReadBool(stream);
					continue;
				case 34:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
					continue;
				case 50:
					RaySerialized.DeserializeLengthDelimited(stream, ref instance.ray);
					continue;
				case 56:
					instance.blockID = ProtocolParser.ReadUInt32(stream);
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

		public static CreateBuilding DeserializeLengthDelimited(Stream stream, CreateBuilding instance)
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
					instance.entity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.socket = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.onterrain = ProtocolParser.ReadBool(stream);
					continue;
				case 34:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
					continue;
				case 50:
					RaySerialized.DeserializeLengthDelimited(stream, ref instance.ray);
					continue;
				case 56:
					instance.blockID = ProtocolParser.ReadUInt32(stream);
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

		public static CreateBuilding DeserializeLength(Stream stream, int length, CreateBuilding instance)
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
					instance.entity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 16:
					instance.socket = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.onterrain = ProtocolParser.ReadBool(stream);
					continue;
				case 34:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
					continue;
				case 50:
					RaySerialized.DeserializeLengthDelimited(stream, ref instance.ray);
					continue;
				case 56:
					instance.blockID = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, CreateBuilding instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt32(stream, instance.entity);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt32(stream, instance.socket);
				stream.WriteByte(24);
				ProtocolParser.WriteBool(stream, instance.onterrain);
				stream.WriteByte(34);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.position);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(42);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.normal);
				uint num2 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num2);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				stream.WriteByte(50);
				memoryStream.SetLength(0L);
				RaySerialized.Serialize(memoryStream, instance.ray);
				uint num3 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num3);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
				stream.WriteByte(56);
				ProtocolParser.WriteUInt32(stream, instance.blockID);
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

		public static byte[] SerializeToBytes(CreateBuilding instance)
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

		public static void SerializeLengthDelimited(Stream stream, CreateBuilding instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
