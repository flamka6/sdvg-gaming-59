// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BaseProjectile
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BaseProjectile
	{
		public Magazine primaryMagazine
		{
			get;
			set;
		}

		public static BaseProjectile Deserialize(Stream stream)
		{
			BaseProjectile baseProjectile = new BaseProjectile();
			Deserialize(stream, baseProjectile);
			return baseProjectile;
		}

		public static BaseProjectile DeserializeLengthDelimited(Stream stream)
		{
			BaseProjectile baseProjectile = new BaseProjectile();
			DeserializeLengthDelimited(stream, baseProjectile);
			return baseProjectile;
		}

		public static BaseProjectile DeserializeLength(Stream stream, int length)
		{
			BaseProjectile baseProjectile = new BaseProjectile();
			DeserializeLength(stream, length, baseProjectile);
			return baseProjectile;
		}

		public static BaseProjectile Deserialize(byte[] buffer)
		{
			BaseProjectile baseProjectile = new BaseProjectile();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, baseProjectile);
				return baseProjectile;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BaseProjectile Deserialize(byte[] buffer, BaseProjectile instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BaseProjectile Deserialize(Stream stream, BaseProjectile instance)
		{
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
					if (instance.primaryMagazine == null)
					{
						instance.primaryMagazine = Magazine.DeserializeLengthDelimited(stream);
					}
					else
					{
						Magazine.DeserializeLengthDelimited(stream, instance.primaryMagazine);
					}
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

		public static BaseProjectile DeserializeLengthDelimited(Stream stream, BaseProjectile instance)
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
				int num3 = num2;
				if (num3 == 10)
				{
					if (instance.primaryMagazine == null)
					{
						instance.primaryMagazine = Magazine.DeserializeLengthDelimited(stream);
					}
					else
					{
						Magazine.DeserializeLengthDelimited(stream, instance.primaryMagazine);
					}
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

		public static BaseProjectile DeserializeLength(Stream stream, int length, BaseProjectile instance)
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
				int num3 = num2;
				if (num3 == 10)
				{
					if (instance.primaryMagazine == null)
					{
						instance.primaryMagazine = Magazine.DeserializeLengthDelimited(stream);
					}
					else
					{
						Magazine.DeserializeLengthDelimited(stream, instance.primaryMagazine);
					}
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

		public static void Serialize(Stream stream, BaseProjectile instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.primaryMagazine != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					Magazine.Serialize(memoryStream, instance.primaryMagazine);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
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

		public static byte[] SerializeToBytes(BaseProjectile instance)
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

		public static void SerializeLengthDelimited(Stream stream, BaseProjectile instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
