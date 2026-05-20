// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.CodeLock
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class CodeLock
	{
		[Serializable]
		public class Private
		{
			public string code
			{
				get;
				set;
			}

			public List<ulong> users
			{
				get;
				set;
			}

			public static Private Deserialize(Stream stream)
			{
				Private @private = new Private();
				Deserialize(stream, @private);
				return @private;
			}

			public static Private DeserializeLengthDelimited(Stream stream)
			{
				Private @private = new Private();
				DeserializeLengthDelimited(stream, @private);
				return @private;
			}

			public static Private DeserializeLength(Stream stream, int length)
			{
				Private @private = new Private();
				DeserializeLength(stream, length, @private);
				return @private;
			}

			public static Private Deserialize(byte[] buffer)
			{
				Private @private = new Private();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, @private);
					return @private;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static Private Deserialize(byte[] buffer, Private instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static Private Deserialize(Stream stream, Private instance)
			{
				if (instance.users == null)
				{
					instance.users = new List<ulong>();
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
					case 10:
						instance.code = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.users.Add(ProtocolParser.ReadUInt64(stream));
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

			public static Private DeserializeLengthDelimited(Stream stream, Private instance)
			{
				if (instance.users == null)
				{
					instance.users = new List<ulong>();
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
					case 10:
						instance.code = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.users.Add(ProtocolParser.ReadUInt64(stream));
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

			public static Private DeserializeLength(Stream stream, int length, Private instance)
			{
				if (instance.users == null)
				{
					instance.users = new List<ulong>();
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
					case 10:
						instance.code = ProtocolParser.ReadString(stream);
						continue;
					case 16:
						instance.users.Add(ProtocolParser.ReadUInt64(stream));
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

			public static void Serialize(Stream stream, Private instance)
			{
				using (new MemoryStream(0))
				{
					if (instance.code != null)
					{
						stream.WriteByte(10);
						ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.code));
					}
					if (instance.users != null)
					{
						foreach (ulong user in instance.users)
						{
							stream.WriteByte(16);
							ProtocolParser.WriteUInt64(stream, user);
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

			public static byte[] SerializeToBytes(Private instance)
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

			public static void SerializeLengthDelimited(Stream stream, Private instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public Private pv
		{
			get;
			set;
		}

		public bool hasCode
		{
			get;
			set;
		}

		public static CodeLock Deserialize(Stream stream)
		{
			CodeLock codeLock = new CodeLock();
			Deserialize(stream, codeLock);
			return codeLock;
		}

		public static CodeLock DeserializeLengthDelimited(Stream stream)
		{
			CodeLock codeLock = new CodeLock();
			DeserializeLengthDelimited(stream, codeLock);
			return codeLock;
		}

		public static CodeLock DeserializeLength(Stream stream, int length)
		{
			CodeLock codeLock = new CodeLock();
			DeserializeLength(stream, length, codeLock);
			return codeLock;
		}

		public static CodeLock Deserialize(byte[] buffer)
		{
			CodeLock codeLock = new CodeLock();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, codeLock);
				return codeLock;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static CodeLock Deserialize(byte[] buffer, CodeLock instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static CodeLock Deserialize(Stream stream, CodeLock instance)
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
					if (instance.pv == null)
					{
						instance.pv = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.pv);
					}
					continue;
				case 16:
					instance.hasCode = ProtocolParser.ReadBool(stream);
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

		public static CodeLock DeserializeLengthDelimited(Stream stream, CodeLock instance)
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
					if (instance.pv == null)
					{
						instance.pv = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.pv);
					}
					continue;
				case 16:
					instance.hasCode = ProtocolParser.ReadBool(stream);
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

		public static CodeLock DeserializeLength(Stream stream, int length, CodeLock instance)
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
					if (instance.pv == null)
					{
						instance.pv = Private.DeserializeLengthDelimited(stream);
					}
					else
					{
						Private.DeserializeLengthDelimited(stream, instance.pv);
					}
					continue;
				case 16:
					instance.hasCode = ProtocolParser.ReadBool(stream);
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

		public static void Serialize(Stream stream, CodeLock instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.pv != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					Private.Serialize(memoryStream, instance.pv);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				stream.WriteByte(16);
				ProtocolParser.WriteBool(stream, instance.hasCode);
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

		public static byte[] SerializeToBytes(CodeLock instance)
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

		public static void SerializeLengthDelimited(Stream stream, CodeLock instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
