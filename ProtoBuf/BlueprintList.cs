// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BlueprintList
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BlueprintList
	{
		public List<int> complete
		{
			get;
			set;
		}

		public static BlueprintList Deserialize(Stream stream)
		{
			BlueprintList blueprintList = new BlueprintList();
			Deserialize(stream, blueprintList);
			return blueprintList;
		}

		public static BlueprintList DeserializeLengthDelimited(Stream stream)
		{
			BlueprintList blueprintList = new BlueprintList();
			DeserializeLengthDelimited(stream, blueprintList);
			return blueprintList;
		}

		public static BlueprintList DeserializeLength(Stream stream, int length)
		{
			BlueprintList blueprintList = new BlueprintList();
			DeserializeLength(stream, length, blueprintList);
			return blueprintList;
		}

		public static BlueprintList Deserialize(byte[] buffer)
		{
			BlueprintList blueprintList = new BlueprintList();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, blueprintList);
				return blueprintList;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BlueprintList Deserialize(byte[] buffer, BlueprintList instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BlueprintList Deserialize(Stream stream, BlueprintList instance)
		{
			if (instance.complete == null)
			{
				instance.complete = new List<int>();
			}
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				int num2 = num;
				if (num2 == 8)
				{
					instance.complete.Add((int)ProtocolParser.ReadUInt64(stream));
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

		public static BlueprintList DeserializeLengthDelimited(Stream stream, BlueprintList instance)
		{
			if (instance.complete == null)
			{
				instance.complete = new List<int>();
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
				if (num3 == 8)
				{
					instance.complete.Add((int)ProtocolParser.ReadUInt64(stream));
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

		public static BlueprintList DeserializeLength(Stream stream, int length, BlueprintList instance)
		{
			if (instance.complete == null)
			{
				instance.complete = new List<int>();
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
				if (num3 == 8)
				{
					instance.complete.Add((int)ProtocolParser.ReadUInt64(stream));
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

		public static void Serialize(Stream stream, BlueprintList instance)
		{
			using (new MemoryStream(0))
			{
				if (instance.complete != null)
				{
					foreach (int item in instance.complete)
					{
						stream.WriteByte(8);
						ProtocolParser.WriteUInt64(stream, (ulong)item);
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

		public static byte[] SerializeToBytes(BlueprintList instance)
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

		public static void SerializeLengthDelimited(Stream stream, BlueprintList instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
