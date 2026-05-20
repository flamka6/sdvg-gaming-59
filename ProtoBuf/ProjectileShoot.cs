// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.ProjectileShoot
using SilentOrbit.ProtocolBuffers;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ProtoBuf
{
	[Serializable]
	public class ProjectileShoot
	{
		[Serializable]
		public class Projectile
		{
			public Vector3 startPos;

			public Vector3 startVel;

			public int projectileID
			{
				get;
				set;
			}

			public int seed
			{
				get;
				set;
			}

			public static Projectile Deserialize(Stream stream)
			{
				Projectile projectile = new Projectile();
				Deserialize(stream, projectile);
				return projectile;
			}

			public static Projectile DeserializeLengthDelimited(Stream stream)
			{
				Projectile projectile = new Projectile();
				DeserializeLengthDelimited(stream, projectile);
				return projectile;
			}

			public static Projectile DeserializeLength(Stream stream, int length)
			{
				Projectile projectile = new Projectile();
				DeserializeLength(stream, length, projectile);
				return projectile;
			}

			public static Projectile Deserialize(byte[] buffer)
			{
				Projectile projectile = new Projectile();
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, projectile);
					return projectile;
				}
			}

			public void FromProto(Stream stream)
			{
				Deserialize(stream, this);
			}

			public static Projectile Deserialize(byte[] buffer, Projectile instance)
			{
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					Deserialize(stream, instance);
					return instance;
				}
			}

			public static Projectile Deserialize(Stream stream, Projectile instance)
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
						instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startPos);
						continue;
					case 26:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startVel);
						continue;
					case 32:
						instance.seed = (int)ProtocolParser.ReadUInt64(stream);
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

			public static Projectile DeserializeLengthDelimited(Stream stream, Projectile instance)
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
						instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startPos);
						continue;
					case 26:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startVel);
						continue;
					case 32:
						instance.seed = (int)ProtocolParser.ReadUInt64(stream);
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

			public static Projectile DeserializeLength(Stream stream, int length, Projectile instance)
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
						instance.projectileID = (int)ProtocolParser.ReadUInt64(stream);
						continue;
					case 18:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startPos);
						continue;
					case 26:
						Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.startVel);
						continue;
					case 32:
						instance.seed = (int)ProtocolParser.ReadUInt64(stream);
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

			public static void Serialize(Stream stream, Projectile instance)
			{
				using (MemoryStream memoryStream = new MemoryStream(0))
				{
					stream.WriteByte(8);
					ProtocolParser.WriteUInt64(stream, (ulong)instance.projectileID);
					stream.WriteByte(18);
					memoryStream.SetLength(0L);
					Vector3Serialized.Serialize(memoryStream, instance.startPos);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
					stream.WriteByte(26);
					memoryStream.SetLength(0L);
					Vector3Serialized.Serialize(memoryStream, instance.startVel);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
					stream.WriteByte(32);
					ProtocolParser.WriteUInt64(stream, (ulong)instance.seed);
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

			public static byte[] SerializeToBytes(Projectile instance)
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

			public static void SerializeLengthDelimited(Stream stream, Projectile instance)
			{
				byte[] array = SerializeToBytes(instance);
				ProtocolParser.WriteUInt32(stream, (uint)array.Length);
				stream.Write(array, 0, array.Length);
			}
		}

		public int ammoType
		{
			get;
			set;
		}

		public List<Projectile> projectiles
		{
			get;
			set;
		}

		public static ProjectileShoot Deserialize(Stream stream)
		{
			ProjectileShoot projectileShoot = new ProjectileShoot();
			Deserialize(stream, projectileShoot);
			return projectileShoot;
		}

		public static ProjectileShoot DeserializeLengthDelimited(Stream stream)
		{
			ProjectileShoot projectileShoot = new ProjectileShoot();
			DeserializeLengthDelimited(stream, projectileShoot);
			return projectileShoot;
		}

		public static ProjectileShoot DeserializeLength(Stream stream, int length)
		{
			ProjectileShoot projectileShoot = new ProjectileShoot();
			DeserializeLength(stream, length, projectileShoot);
			return projectileShoot;
		}

		public static ProjectileShoot Deserialize(byte[] buffer)
		{
			ProjectileShoot projectileShoot = new ProjectileShoot();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, projectileShoot);
				return projectileShoot;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static ProjectileShoot Deserialize(byte[] buffer, ProjectileShoot instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static ProjectileShoot Deserialize(Stream stream, ProjectileShoot instance)
		{
			if (instance.projectiles == null)
			{
				instance.projectiles = new List<Projectile>();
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
				case 8:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.projectiles.Add(Projectile.DeserializeLengthDelimited(stream));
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

		public static ProjectileShoot DeserializeLengthDelimited(Stream stream, ProjectileShoot instance)
		{
			if (instance.projectiles == null)
			{
				instance.projectiles = new List<Projectile>();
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
				case 8:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.projectiles.Add(Projectile.DeserializeLengthDelimited(stream));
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

		public static ProjectileShoot DeserializeLength(Stream stream, int length, ProjectileShoot instance)
		{
			if (instance.projectiles == null)
			{
				instance.projectiles = new List<Projectile>();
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
				case 8:
					instance.ammoType = (int)ProtocolParser.ReadUInt64(stream);
					continue;
				case 18:
					instance.projectiles.Add(Projectile.DeserializeLengthDelimited(stream));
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

		public static void Serialize(Stream stream, ProjectileShoot instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				stream.WriteByte(8);
				ProtocolParser.WriteUInt64(stream, (ulong)instance.ammoType);
				if (instance.projectiles != null)
				{
					foreach (Projectile projectile in instance.projectiles)
					{
						stream.WriteByte(18);
						memoryStream.SetLength(0L);
						Projectile.Serialize(memoryStream, projectile);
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

		public static byte[] SerializeToBytes(ProjectileShoot instance)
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

		public static void SerializeLengthDelimited(Stream stream, ProjectileShoot instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
