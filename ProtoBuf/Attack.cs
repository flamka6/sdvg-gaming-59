// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Attack
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class Attack
	{
		public Vector3 pointStart;

		public Vector3 pointEnd;

		public Vector3 hitNormalLocal;

		public Vector3 hitPositionLocal;

		public Vector3 hitNormalWorld;

		public Vector3 hitPositionWorld;

		public uint hitID
		{
			get;
			set;
		}

		public uint hitBone
		{
			get;
			set;
		}

		public uint hitPartID
		{
			get;
			set;
		}

		public uint hitMaterialID
		{
			get;
			set;
		}

		public static Attack Deserialize(Stream stream)
		{
			Attack attack = new Attack();
			Deserialize(stream, attack);
			return attack;
		}

		public static Attack DeserializeLengthDelimited(Stream stream)
		{
			Attack attack = new Attack();
			DeserializeLengthDelimited(stream, attack);
			return attack;
		}

		public static Attack DeserializeLength(Stream stream, int length)
		{
			Attack attack = new Attack();
			DeserializeLength(stream, length, attack);
			return attack;
		}

		public static Attack Deserialize(byte[] buffer)
		{
			Attack attack = new Attack();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, attack);
				return attack;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Attack Deserialize(byte[] buffer, Attack instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Attack Deserialize(Stream stream, Attack instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointStart);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointEnd);
					continue;
				case 24:
					instance.hitID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 32:
					instance.hitBone = ProtocolParser.ReadUInt32(stream);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalLocal);
					continue;
				case 50:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionLocal);
					continue;
				case 58:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalWorld);
					continue;
				case 66:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionWorld);
					continue;
				case 72:
					instance.hitPartID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.hitMaterialID = ProtocolParser.ReadUInt32(stream);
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

		public static Attack DeserializeLengthDelimited(Stream stream, Attack instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointStart);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointEnd);
					continue;
				case 24:
					instance.hitID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 32:
					instance.hitBone = ProtocolParser.ReadUInt32(stream);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalLocal);
					continue;
				case 50:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionLocal);
					continue;
				case 58:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalWorld);
					continue;
				case 66:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionWorld);
					continue;
				case 72:
					instance.hitPartID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.hitMaterialID = ProtocolParser.ReadUInt32(stream);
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

		public static Attack DeserializeLength(Stream stream, int length, Attack instance)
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
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointStart);
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.pointEnd);
					continue;
				case 24:
					instance.hitID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 32:
					instance.hitBone = ProtocolParser.ReadUInt32(stream);
					continue;
				case 42:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalLocal);
					continue;
				case 50:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionLocal);
					continue;
				case 58:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitNormalWorld);
					continue;
				case 66:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitPositionWorld);
					continue;
				case 72:
					instance.hitPartID = ProtocolParser.ReadUInt32(stream);
					continue;
				case 80:
					instance.hitMaterialID = ProtocolParser.ReadUInt32(stream);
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

		public static void Serialize(Stream stream, Attack instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.pointStart);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(18);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.pointEnd);
				uint num2 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num2);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt32(stream, instance.hitID);
				stream.WriteByte(32);
				ProtocolParser.WriteUInt32(stream, instance.hitBone);
				stream.WriteByte(42);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.hitNormalLocal);
				uint num3 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num3);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
				stream.WriteByte(50);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.hitPositionLocal);
				uint num4 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num4);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num4);
				stream.WriteByte(58);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.hitNormalWorld);
				uint num5 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num5);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num5);
				stream.WriteByte(66);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.hitPositionWorld);
				uint num6 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num6);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num6);
				stream.WriteByte(72);
				ProtocolParser.WriteUInt32(stream, instance.hitPartID);
				stream.WriteByte(80);
				ProtocolParser.WriteUInt32(stream, instance.hitMaterialID);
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

		public static byte[] SerializeToBytes(Attack instance)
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

		public static void SerializeLengthDelimited(Stream stream, Attack instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
