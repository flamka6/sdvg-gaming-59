// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ClientReady
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProtoBuf
{
	[Serializable]
	public class ClientReady
	{
		[Serializable]
		public class ClientInfo
		{
			public string name
			{
				get;
				set;
			}

			public string value
			{
				[CompilerGenerated]
				get
				{
					return value;
				}
				[CompilerGenerated]
				set
				{
					this.value = value;
				}
			}

			public static ClientInfo Deserialize(Stream stream)
			{
				ClientInfo clientInfo = new ClientInfo();
				Deserialize(stream, clientInfo);
				return clientInfo;
			}

			public static ClientInfo DeserializeLengthDelimited(Stream stream)
			{
				ClientInfo clientInfo = new ClientInfo();
				DeserializeLengthDelimited(stream, clientInfo);
				return clientInfo;
			}

			public static ClientInfo DeserializeLength(Stream stream, int length)
			{
				ClientInfo clientInfo = new ClientInfo();
				DeserializeLength(stream, length, clientInfo);
				return clientInfo;
			}

			public static ClientInfo Deserialize(byte[] buffer)
			{
				ClientInfo clientInfo = new ClientInfo();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, clientInfo);
					return clientInfo;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static ClientInfo Deserialize(byte[] buffer, ClientInfo instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static ClientInfo Deserialize(Stream stream, ClientInfo instance)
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
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 18:
						instance.value = ProtocolParser.ReadString(stream);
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

			public static ClientInfo DeserializeLengthDelimited(Stream stream, ClientInfo instance)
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
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 18:
						instance.value = ProtocolParser.ReadString(stream);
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

			public static ClientInfo DeserializeLength(Stream stream, int length, ClientInfo instance)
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
						instance.name = ProtocolParser.ReadString(stream);
						continue;
					case 18:
						instance.value = ProtocolParser.ReadString(stream);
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

			public static void Serialize(Stream stream, ClientInfo instance)
			{
				using (new MemoryStream(0))
				{
					if (instance.name == null)
					{
						throw new ArgumentNullException("name", "Required by proto specification.");
					}
					stream.WriteByte(10);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.name));
					if (instance.value == null)
					{
						throw new ArgumentNullException("value", "Required by proto specification.");
					}
					stream.WriteByte(18);
					ProtocolParser.WriteBytes(stream, Encoding.UTF8.GetBytes(instance.value));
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

			public static byte[] SerializeToBytes(ClientInfo instance)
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

			public static void SerializeLengthDelimited(Stream stream, ClientInfo instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public List<ClientInfo> clientInfo
		{
			get;
			set;
		}

		public static ClientReady Deserialize(Stream stream)
		{
			ClientReady clientReady = new ClientReady();
			Deserialize(stream, clientReady);
			return clientReady;
		}

		public static ClientReady DeserializeLengthDelimited(Stream stream)
		{
			ClientReady clientReady = new ClientReady();
			DeserializeLengthDelimited(stream, clientReady);
			return clientReady;
		}

		public static ClientReady DeserializeLength(Stream stream, int length)
		{
			ClientReady clientReady = new ClientReady();
			DeserializeLength(stream, length, clientReady);
			return clientReady;
		}

		public static ClientReady Deserialize(byte[] buffer)
		{
			ClientReady clientReady = new ClientReady();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, clientReady);
				return clientReady;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ClientReady Deserialize(byte[] buffer, ClientReady instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ClientReady Deserialize(Stream stream, ClientReady instance)
		{
			if (instance.clientInfo == null)
			{
				instance.clientInfo = new List<ClientInfo>();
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
					instance.clientInfo.Add(ClientInfo.DeserializeLengthDelimited(stream));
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

		public static ClientReady DeserializeLengthDelimited(Stream stream, ClientReady instance)
		{
			if (instance.clientInfo == null)
			{
				instance.clientInfo = new List<ClientInfo>();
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
					instance.clientInfo.Add(ClientInfo.DeserializeLengthDelimited(stream));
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

		public static ClientReady DeserializeLength(Stream stream, int length, ClientReady instance)
		{
			if (instance.clientInfo == null)
			{
				instance.clientInfo = new List<ClientInfo>();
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
					instance.clientInfo.Add(ClientInfo.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, ClientReady instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.clientInfo != null)
				{
					foreach (ClientInfo item in instance.clientInfo)
					{
						stream.WriteByte(10);
						memoryStream.SetLength(0L);
						ClientInfo.Serialize(memoryStream, item);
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

		public static byte[] SerializeToBytes(ClientReady instance)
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

		public static void SerializeLengthDelimited(Stream stream, ClientReady instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
