// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerProjectileAttack
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerProjectileAttack
	{
		public Vector3 hitVelocity;

		public PlayerAttack playerAttack
		{
			get;
			set;
		}

		public static PlayerProjectileAttack Deserialize(Stream stream)
		{
			PlayerProjectileAttack playerProjectileAttack = new PlayerProjectileAttack();
			Deserialize(stream, playerProjectileAttack);
			return playerProjectileAttack;
		}

		public static PlayerProjectileAttack DeserializeLengthDelimited(Stream stream)
		{
			PlayerProjectileAttack playerProjectileAttack = new PlayerProjectileAttack();
			DeserializeLengthDelimited(stream, playerProjectileAttack);
			return playerProjectileAttack;
		}

		public static PlayerProjectileAttack DeserializeLength(Stream stream, int length)
		{
			PlayerProjectileAttack playerProjectileAttack = new PlayerProjectileAttack();
			DeserializeLength(stream, length, playerProjectileAttack);
			return playerProjectileAttack;
		}

		public static PlayerProjectileAttack Deserialize(byte[] buffer)
		{
			PlayerProjectileAttack playerProjectileAttack = new PlayerProjectileAttack();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerProjectileAttack);
				return playerProjectileAttack;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerProjectileAttack Deserialize(byte[] buffer, PlayerProjectileAttack instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerProjectileAttack Deserialize(Stream stream, PlayerProjectileAttack instance)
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
					if (instance.playerAttack == null)
					{
						instance.playerAttack = PlayerAttack.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerAttack.DeserializeLengthDelimited(stream, instance.playerAttack);
					}
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitVelocity);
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

		public static PlayerProjectileAttack DeserializeLengthDelimited(Stream stream, PlayerProjectileAttack instance)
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
					if (instance.playerAttack == null)
					{
						instance.playerAttack = PlayerAttack.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerAttack.DeserializeLengthDelimited(stream, instance.playerAttack);
					}
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitVelocity);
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

		public static PlayerProjectileAttack DeserializeLength(Stream stream, int length, PlayerProjectileAttack instance)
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
					if (instance.playerAttack == null)
					{
						instance.playerAttack = PlayerAttack.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerAttack.DeserializeLengthDelimited(stream, instance.playerAttack);
					}
					continue;
				case 18:
					Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.hitVelocity);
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

		public static void Serialize(Stream stream, PlayerProjectileAttack instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.playerAttack == null)
				{
					throw new ArgumentNullException("playerAttack", "Required by proto specification.");
				}
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				PlayerAttack.Serialize(memoryStream, instance.playerAttack);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(18);
				memoryStream.SetLength(0L);
				Vector3Serialized.Serialize(memoryStream, instance.hitVelocity);
				uint num2 = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num2);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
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

		public static byte[] SerializeToBytes(PlayerProjectileAttack instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerProjectileAttack instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
