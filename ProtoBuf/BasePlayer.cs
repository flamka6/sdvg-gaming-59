// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.BasePlayer
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class BasePlayer
	{
		public string name
		{
			get;
			set;
		}

		public ulong userid
		{
			get;
			set;
		}

		public PlayerInventory inventory
		{
			get;
			set;
		}

		public PlayerMetabolism metabolism
		{
			get;
			set;
		}

		public ModelState modelState
		{
			get;
			set;
		}

		public int playerFlags
		{
			get;
			set;
		}

		public uint heldEntity
		{
			get;
			set;
		}

		public float health
		{
			get;
			set;
		}

		public PersistantPlayer persistantData
		{
			get;
			set;
		}

		public float skinCol
		{
			get;
			set;
		}

		public float skinTex
		{
			get;
			set;
		}

		public float skinMesh
		{
			get;
			set;
		}

		public PlayerLifeStory currentLife
		{
			get;
			set;
		}

		public PlayerLifeStory previousLife
		{
			get;
			set;
		}

		public static BasePlayer Deserialize(Stream stream)
		{
			BasePlayer basePlayer = new BasePlayer();
			Deserialize(stream, basePlayer);
			return basePlayer;
		}

		public static BasePlayer DeserializeLengthDelimited(Stream stream)
		{
			BasePlayer basePlayer = new BasePlayer();
			DeserializeLengthDelimited(stream, basePlayer);
			return basePlayer;
		}

		public static BasePlayer DeserializeLength(Stream stream, int length)
		{
			BasePlayer basePlayer = new BasePlayer();
			DeserializeLength(stream, length, basePlayer);
			return basePlayer;
		}

		public static BasePlayer Deserialize(byte[] buffer)
		{
			BasePlayer basePlayer = new BasePlayer();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, basePlayer);
				return basePlayer;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static BasePlayer Deserialize(byte[] buffer, BasePlayer instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static BasePlayer Deserialize(Stream stream, BasePlayer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					if (instance.inventory == null)
					{
						instance.inventory = PlayerInventory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerInventory.DeserializeLengthDelimited(stream, instance.inventory);
					}
					continue;
				case 34:
					if (instance.metabolism == null)
					{
						instance.metabolism = PlayerMetabolism.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerMetabolism.DeserializeLengthDelimited(stream, instance.metabolism);
					}
					continue;
				case 50:
					if (instance.modelState == null)
					{
						instance.modelState = ModelState.DeserializeLengthDelimited(stream);
					}
					else
					{
						ModelState.DeserializeLengthDelimited(stream, instance.modelState);
					}
					continue;
				case 56:
					instance.playerFlags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 64:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 77:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 82:
					if (instance.persistantData == null)
					{
						instance.persistantData = PersistantPlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						PersistantPlayer.DeserializeLengthDelimited(stream, instance.persistantData);
					}
					continue;
				case 125:
					instance.skinCol = binaryReader.ReadSingle();
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinTex = binaryReader.ReadSingle();
					}
					break;
				case 17u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinMesh = binaryReader.ReadSingle();
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.currentLife == null)
						{
							instance.currentLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.currentLife);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.previousLife == null)
						{
							instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static BasePlayer DeserializeLengthDelimited(Stream stream, BasePlayer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					if (instance.inventory == null)
					{
						instance.inventory = PlayerInventory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerInventory.DeserializeLengthDelimited(stream, instance.inventory);
					}
					continue;
				case 34:
					if (instance.metabolism == null)
					{
						instance.metabolism = PlayerMetabolism.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerMetabolism.DeserializeLengthDelimited(stream, instance.metabolism);
					}
					continue;
				case 50:
					if (instance.modelState == null)
					{
						instance.modelState = ModelState.DeserializeLengthDelimited(stream);
					}
					else
					{
						ModelState.DeserializeLengthDelimited(stream, instance.modelState);
					}
					continue;
				case 56:
					instance.playerFlags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 64:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 77:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 82:
					if (instance.persistantData == null)
					{
						instance.persistantData = PersistantPlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						PersistantPlayer.DeserializeLengthDelimited(stream, instance.persistantData);
					}
					continue;
				case 125:
					instance.skinCol = binaryReader.ReadSingle();
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinTex = binaryReader.ReadSingle();
					}
					break;
				case 17u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinMesh = binaryReader.ReadSingle();
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.currentLife == null)
						{
							instance.currentLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.currentLife);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.previousLife == null)
						{
							instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static BasePlayer DeserializeLength(Stream stream, int length, BasePlayer instance)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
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
					instance.name = ProtocolParser.ReadString(stream);
					continue;
				case 16:
					instance.userid = ProtocolParser.ReadUInt64(stream);
					continue;
				case 26:
					if (instance.inventory == null)
					{
						instance.inventory = PlayerInventory.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerInventory.DeserializeLengthDelimited(stream, instance.inventory);
					}
					continue;
				case 34:
					if (instance.metabolism == null)
					{
						instance.metabolism = PlayerMetabolism.DeserializeLengthDelimited(stream);
					}
					else
					{
						PlayerMetabolism.DeserializeLengthDelimited(stream, instance.metabolism);
					}
					continue;
				case 50:
					if (instance.modelState == null)
					{
						instance.modelState = ModelState.DeserializeLengthDelimited(stream);
					}
					else
					{
						ModelState.DeserializeLengthDelimited(stream, instance.modelState);
					}
					continue;
				case 56:
					instance.playerFlags = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 64:
					instance.heldEntity = ProtocolParser.ReadUInt32(stream);
					continue;
				case 77:
					instance.health = binaryReader.ReadSingle();
					continue;
				case 82:
					if (instance.persistantData == null)
					{
						instance.persistantData = PersistantPlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						PersistantPlayer.DeserializeLengthDelimited(stream, instance.persistantData);
					}
					continue;
				case 125:
					instance.skinCol = binaryReader.ReadSingle();
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinTex = binaryReader.ReadSingle();
					}
					break;
				case 17u:
					if (key.WireType == Wire.Fixed32)
					{
						instance.skinMesh = binaryReader.ReadSingle();
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.currentLife == null)
						{
							instance.currentLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.currentLife);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.previousLife == null)
						{
							instance.previousLife = PlayerLifeStory.DeserializeLengthDelimited(stream);
						}
						else
						{
							PlayerLifeStory.DeserializeLengthDelimited(stream, instance.previousLife);
						}
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static void Serialize(Stream stream, BasePlayer instance)
		{
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.name != null)
				{
					stream.WriteByte(10);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.name));
				}
				stream.WriteByte(16);
				ProtocolParser.WriteUInt64(stream, instance.userid);
				if (instance.inventory != null)
				{
					stream.WriteByte(26);
					memoryStream.SetLength(0L);
					PlayerInventory.Serialize(memoryStream, instance.inventory);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				if (instance.metabolism != null)
				{
					stream.WriteByte(34);
					memoryStream.SetLength(0L);
					PlayerMetabolism.Serialize(memoryStream, instance.metabolism);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				}
				if (instance.modelState != null)
				{
					stream.WriteByte(50);
					memoryStream.SetLength(0L);
					ModelState.Serialize(memoryStream, instance.modelState);
					uint num3 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num3);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
				}
				stream.WriteByte(56);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.playerFlags);
				stream.WriteByte(64);
				ProtocolParser.WriteUInt32(stream, instance.heldEntity);
				stream.WriteByte(77);
				binaryWriter.Write(instance.health);
				if (instance.persistantData != null)
				{
					stream.WriteByte(82);
					memoryStream.SetLength(0L);
					PersistantPlayer.Serialize(memoryStream, instance.persistantData);
					uint num4 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num4);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num4);
				}
				stream.WriteByte(125);
				binaryWriter.Write(instance.skinCol);
				stream.Write(new byte[2]
				{
					133,
					1
				}, 0, 2);
				binaryWriter.Write(instance.skinTex);
				stream.Write(new byte[2]
				{
					141,
					1
				}, 0, 2);
				binaryWriter.Write(instance.skinMesh);
				if (instance.currentLife != null)
				{
					stream.Write(new byte[2]
					{
						162,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					PlayerLifeStory.Serialize(memoryStream, instance.currentLife);
					uint num5 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num5);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num5);
				}
				if (instance.previousLife != null)
				{
					stream.Write(new byte[2]
					{
						170,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					PlayerLifeStory.Serialize(memoryStream, instance.previousLife);
					uint num6 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num6);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num6);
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

		public static byte[] SerializeToBytes(BasePlayer instance)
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

		public static void SerializeLengthDelimited(Stream stream, BasePlayer instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
