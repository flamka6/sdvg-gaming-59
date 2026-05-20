// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.PlayerAttack
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class PlayerAttack
	{
		public Attack attack
		{
			get;
			set;
		}

		public uint sourceWeapon
		{
			get;
			set;
		}

		public int projectileID
		{
			get;
			set;
		}

		public static PlayerAttack Deserialize(Stream stream)
		{
			PlayerAttack playerAttack = new PlayerAttack();
			Deserialize(stream, playerAttack);
			return playerAttack;
		}

		public static PlayerAttack DeserializeLengthDelimited(Stream stream)
		{
			PlayerAttack playerAttack = new PlayerAttack();
			DeserializeLengthDelimited(stream, playerAttack);
			return playerAttack;
		}

		public static PlayerAttack DeserializeLength(Stream stream, int length)
		{
			PlayerAttack playerAttack = new PlayerAttack();
			DeserializeLength(stream, length, playerAttack);
			return playerAttack;
		}

		public static PlayerAttack Deserialize(byte[] buffer)
		{
			PlayerAttack playerAttack = new PlayerAttack();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, playerAttack);
				return playerAttack;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static PlayerAttack Deserialize(byte[] buffer, PlayerAttack instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static PlayerAttack Deserialize(Stream stream, PlayerAttack instance)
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
					if (instance.attack == null)
					{
						instance.attack = Attack.DeserializeLengthDelimited(stream);
					}
					else
					{
						Attack.DeserializeLengthDelimited(stream, instance.attack);
					}
					continue;
				case 16:
					instance.sourceWeapon = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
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

		public static PlayerAttack DeserializeLengthDelimited(Stream stream, PlayerAttack instance)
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
					if (instance.attack == null)
					{
						instance.attack = Attack.DeserializeLengthDelimited(stream);
					}
					else
					{
						Attack.DeserializeLengthDelimited(stream, instance.attack);
					}
					continue;
				case 16:
					instance.sourceWeapon = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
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

		public static PlayerAttack DeserializeLength(Stream stream, int length, PlayerAttack instance)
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
					if (instance.attack == null)
					{
						instance.attack = Attack.DeserializeLengthDelimited(stream);
					}
					else
					{
						Attack.DeserializeLengthDelimited(stream, instance.attack);
					}
					continue;
				case 16:
					instance.sourceWeapon = ProtocolParser.ReadUInt32(stream);
					continue;
				case 24:
					instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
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

		public static void Serialize(Stream stream, PlayerAttack instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.attack == null)
				{
					throw new ArgumentNullException("attack", "Required by proto specification.");
				}
				stream.WriteByte(10);
				memoryStream.SetLength(0L);
				Attack.Serialize(memoryStream, instance.attack);
				uint num = (uint)memoryStream.Length;
				ProtocolParser.WriteUInt32(stream, num);
				stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				stream.WriteByte(16);
				ProtocolParser.WriteUInt32(stream, instance.sourceWeapon);
				stream.WriteByte(24);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.projectileID);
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

		public static byte[] SerializeToBytes(PlayerAttack instance)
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

		public static void SerializeLengthDelimited(Stream stream, PlayerAttack instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
