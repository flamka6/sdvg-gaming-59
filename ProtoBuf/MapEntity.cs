// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.MapEntity
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class MapEntity
	{
		public List<uint> fogImages
		{
			get;
			set;
		}

		public List<uint> paintImages
		{
			get;
			set;
		}

		public static MapEntity Deserialize(Stream stream)
		{
			MapEntity mapEntity = new MapEntity();
			Deserialize(stream, mapEntity);
			return mapEntity;
		}

		public static MapEntity DeserializeLengthDelimited(Stream stream)
		{
			MapEntity mapEntity = new MapEntity();
			DeserializeLengthDelimited(stream, mapEntity);
			return mapEntity;
		}

		public static MapEntity DeserializeLength(Stream stream, int length)
		{
			MapEntity mapEntity = new MapEntity();
			DeserializeLength(stream, length, mapEntity);
			return mapEntity;
		}

		public static MapEntity Deserialize(byte[] buffer)
		{
			MapEntity mapEntity = new MapEntity();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, mapEntity);
				return mapEntity;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static MapEntity Deserialize(byte[] buffer, MapEntity instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static MapEntity Deserialize(Stream stream, MapEntity instance)
		{
			if (instance.fogImages == null)
			{
				instance.fogImages = new List<uint>();
			}
			if (instance.paintImages == null)
			{
				instance.paintImages = new List<uint>();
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
				case 8:
					instance.fogImages.Add(ProtocolParser.ReadUInt32(stream));
					continue;
				case 16:
					instance.paintImages.Add(ProtocolParser.ReadUInt32(stream));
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

		public static MapEntity DeserializeLengthDelimited(Stream stream, MapEntity instance)
		{
			if (instance.fogImages == null)
			{
				instance.fogImages = new List<uint>();
			}
			if (instance.paintImages == null)
			{
				instance.paintImages = new List<uint>();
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
				case 8:
					instance.fogImages.Add(ProtocolParser.ReadUInt32(stream));
					continue;
				case 16:
					instance.paintImages.Add(ProtocolParser.ReadUInt32(stream));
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

		public static MapEntity DeserializeLength(Stream stream, int length, MapEntity instance)
		{
			if (instance.fogImages == null)
			{
				instance.fogImages = new List<uint>();
			}
			if (instance.paintImages == null)
			{
				instance.paintImages = new List<uint>();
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
				case 8:
					instance.fogImages.Add(ProtocolParser.ReadUInt32(stream));
					continue;
				case 16:
					instance.paintImages.Add(ProtocolParser.ReadUInt32(stream));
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

		public static void Serialize(Stream stream, MapEntity instance)
		{
			using (new MemoryStream(0))
			{
				if (instance.fogImages != null)
				{
					foreach (uint fogImage in instance.fogImages)
					{
						stream.WriteByte(8);
						ProtocolParser.WriteUInt32(stream, fogImage);
					}
				}
				if (instance.paintImages != null)
				{
					foreach (uint paintImage in instance.paintImages)
					{
						stream.WriteByte(16);
						ProtocolParser.WriteUInt32(stream, paintImage);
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

		public static byte[] SerializeToBytes(MapEntity instance)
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

		public static void SerializeLengthDelimited(Stream stream, MapEntity instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
