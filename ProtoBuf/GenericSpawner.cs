// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.GenericSpawner
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class GenericSpawner
	{
		[Serializable]
		public class SpawnedEnt
		{
			public uint uid
			{
				get;
				set;
			}

			public uint spawnPointIndex
			{
				get;
				set;
			}

			public bool mobile
			{
				get;
				set;
			}

			public static SpawnedEnt Deserialize(Stream stream)
			{
				SpawnedEnt spawnedEnt = new SpawnedEnt();
				Deserialize(stream, spawnedEnt);
				return spawnedEnt;
			}

			public static SpawnedEnt DeserializeLengthDelimited(Stream stream)
			{
				SpawnedEnt spawnedEnt = new SpawnedEnt();
				DeserializeLengthDelimited(stream, spawnedEnt);
				return spawnedEnt;
			}

			public static SpawnedEnt DeserializeLength(Stream stream, int length)
			{
				SpawnedEnt spawnedEnt = new SpawnedEnt();
				DeserializeLength(stream, length, spawnedEnt);
				return spawnedEnt;
			}

			public static SpawnedEnt Deserialize(byte[] buffer)
			{
				SpawnedEnt spawnedEnt = new SpawnedEnt();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, spawnedEnt);
					return spawnedEnt;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static SpawnedEnt Deserialize(byte[] buffer, SpawnedEnt instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static SpawnedEnt Deserialize(Stream stream, SpawnedEnt instance)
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
						instance.spawnPointIndex = ProtocolParser.ReadUInt32(stream);
						continue;
					case 24:
						instance.mobile = ProtocolParser.ReadBool(stream);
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

			public static SpawnedEnt DeserializeLengthDelimited(Stream stream, SpawnedEnt instance)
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
						instance.spawnPointIndex = ProtocolParser.ReadUInt32(stream);
						continue;
					case 24:
						instance.mobile = ProtocolParser.ReadBool(stream);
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

			public static SpawnedEnt DeserializeLength(Stream stream, int length, SpawnedEnt instance)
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
						instance.spawnPointIndex = ProtocolParser.ReadUInt32(stream);
						continue;
					case 24:
						instance.mobile = ProtocolParser.ReadBool(stream);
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

			public static void Serialize(Stream stream, SpawnedEnt instance)
			{
				using (new MemoryStream(0))
				{
					stream.WriteByte(8);
					ProtocolParser.WriteUInt32(stream, instance.uid);
					stream.WriteByte(16);
					ProtocolParser.WriteUInt32(stream, instance.spawnPointIndex);
					stream.WriteByte(24);
					ProtocolParser.WriteBool(stream, instance.mobile);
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

			public static byte[] SerializeToBytes(SpawnedEnt instance)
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

			public static void SerializeLengthDelimited(Stream stream, SpawnedEnt instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public List<SpawnedEnt> ents
		{
			get;
			set;
		}

		public static GenericSpawner Deserialize(Stream stream)
		{
			GenericSpawner genericSpawner = new GenericSpawner();
			Deserialize(stream, genericSpawner);
			return genericSpawner;
		}

		public static GenericSpawner DeserializeLengthDelimited(Stream stream)
		{
			GenericSpawner genericSpawner = new GenericSpawner();
			DeserializeLengthDelimited(stream, genericSpawner);
			return genericSpawner;
		}

		public static GenericSpawner DeserializeLength(Stream stream, int length)
		{
			GenericSpawner genericSpawner = new GenericSpawner();
			DeserializeLength(stream, length, genericSpawner);
			return genericSpawner;
		}

		public static GenericSpawner Deserialize(byte[] buffer)
		{
			GenericSpawner genericSpawner = new GenericSpawner();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, genericSpawner);
				return genericSpawner;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static GenericSpawner Deserialize(byte[] buffer, GenericSpawner instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static GenericSpawner Deserialize(Stream stream, GenericSpawner instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<SpawnedEnt>();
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
					instance.ents.Add(SpawnedEnt.DeserializeLengthDelimited(stream));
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

		public static GenericSpawner DeserializeLengthDelimited(Stream stream, GenericSpawner instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<SpawnedEnt>();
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
					instance.ents.Add(SpawnedEnt.DeserializeLengthDelimited(stream));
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

		public static GenericSpawner DeserializeLength(Stream stream, int length, GenericSpawner instance)
		{
			if (instance.ents == null)
			{
				instance.ents = new List<SpawnedEnt>();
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
					instance.ents.Add(SpawnedEnt.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, GenericSpawner instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.ents != null)
				{
					foreach (SpawnedEnt ent in instance.ents)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						SpawnedEnt.Serialize(memoryStream, ent);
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

		public static byte[] SerializeToBytes(GenericSpawner instance)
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

		public static void SerializeLengthDelimited(Stream stream, GenericSpawner instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
