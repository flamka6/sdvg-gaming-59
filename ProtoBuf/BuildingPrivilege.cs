// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BuildingPrivilege
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class BuildingPrivilege
	{
		public List<PlayerNameID> users
		{
			get;
			set;
		}

		public static BuildingPrivilege Deserialize(Stream stream)
		{
			BuildingPrivilege buildingPrivilege = new BuildingPrivilege();
			Deserialize(stream, buildingPrivilege);
			return buildingPrivilege;
		}

		public static BuildingPrivilege DeserializeLengthDelimited(Stream stream)
		{
			BuildingPrivilege buildingPrivilege = new BuildingPrivilege();
			DeserializeLengthDelimited(stream, buildingPrivilege);
			return buildingPrivilege;
		}

		public static BuildingPrivilege DeserializeLength(Stream stream, int length)
		{
			BuildingPrivilege buildingPrivilege = new BuildingPrivilege();
			DeserializeLength(stream, length, buildingPrivilege);
			return buildingPrivilege;
		}

		public static BuildingPrivilege Deserialize(byte[] buffer)
		{
			BuildingPrivilege buildingPrivilege = new BuildingPrivilege();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, buildingPrivilege);
				return buildingPrivilege;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BuildingPrivilege Deserialize(byte[] buffer, BuildingPrivilege instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BuildingPrivilege Deserialize(Stream stream, BuildingPrivilege instance)
		{
			if (instance.users == null)
			{
				instance.users = new List<PlayerNameID>();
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
					instance.users.Add(PlayerNameID.DeserializeLengthDelimited(stream));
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

		public static BuildingPrivilege DeserializeLengthDelimited(Stream stream, BuildingPrivilege instance)
		{
			if (instance.users == null)
			{
				instance.users = new List<PlayerNameID>();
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
					instance.users.Add(PlayerNameID.DeserializeLengthDelimited(stream));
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

		public static BuildingPrivilege DeserializeLength(Stream stream, int length, BuildingPrivilege instance)
		{
			if (instance.users == null)
			{
				instance.users = new List<PlayerNameID>();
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
					instance.users.Add(PlayerNameID.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, BuildingPrivilege instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.users != null)
				{
					foreach (PlayerNameID user in instance.users)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						PlayerNameID.Serialize(memoryStream, user);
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

		public static byte[] SerializeToBytes(BuildingPrivilege instance)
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

		public static void SerializeLengthDelimited(Stream stream, BuildingPrivilege instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
