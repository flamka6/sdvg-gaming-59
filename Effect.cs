// DecompilerFi decompiler from Assembly-CSharp.dll class: Effect
using Network;
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class Effect
{
	public enum Type : uint
	{
		Generic,
		Projectile
	}

	public static class client
	{
		public static void Run(Type fxtype, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal)
		{
			reusableInstace.Init(fxtype, ent, boneID, posLocal, normLocal);
			EffectLibrary.Run(reusableInstace);
		}

		public static void Run(string strName, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal)
		{
			reusableInstace.Init(Type.Generic, ent, boneID, posLocal, normLocal);
			reusableInstace.pooledString = strName;
			EffectLibrary.Run(reusableInstace);
		}

		public static void Run(Type fxtype, Vector3 posWorld, Vector3 normWorld)
		{
			reusableInstace.Init(fxtype, posWorld, normWorld);
			EffectLibrary.Run(reusableInstace);
		}

		public static void Run(string strName, [Optional] Vector3 posWorld, [Optional] Vector3 normWorld)
		{
			reusableInstace.Init(Type.Generic, posWorld, normWorld);
			reusableInstace.pooledString = strName;
			EffectLibrary.Run(reusableInstace);
		}

		public static void Run(string strName, GameObject obj)
		{
			reusableInstace.Init(Type.Generic, Vector3.zero, Vector3.zero);
			reusableInstace.pooledString = strName;
			reusableInstace.gameObject = obj;
			EffectLibrary.Run(reusableInstace);
		}

		public static void ImpactEffect(HitInfo info)
		{
			if (info.HitMaterial == 0)
			{
				return;
			}
			string text = StringPool.Get(info.HitMaterial);
			if (text == string.Empty)
			{
				return;
			}
			string impact = ParticleDictionary.GetImpact(info.damageTypes.GetMajorityDamageType(), text);
			if (info.HitEntity.IsValid())
			{
				BaseCombatEntity baseCombatEntity = info.HitEntity as BaseCombatEntity;
				if (baseCombatEntity == null || baseCombatEntity.impactEffect.targetObject == null)
				{
					Run(impact, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal);
				}
				else
				{
					Run(baseCombatEntity.impactEffect.resourcePath, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal);
				}
			}
			else
			{
				Run(impact, info.HitPositionWorld, info.HitNormalWorld);
			}
			if (!info.Weapon)
			{
				return;
			}
			BaseMelee baseMelee = info.Weapon as BaseMelee;
			if (!(baseMelee == null))
			{
				if (info.HitEntity.IsValid())
				{
					Run(baseMelee.strikeEffect, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal);
				}
				else
				{
					Run(baseMelee.strikeEffect, info.HitPositionWorld, info.HitNormalWorld);
				}
			}
		}
	}

	public static class server
	{
		public static void Run(Type fxtype, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null, bool broadcast = false)
		{
		}

		public static void Run(string strName, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null, bool broadcast = false)
		{
		}

		public static void Run(Type fxtype, Vector3 posWorld, Vector3 normWorld, Connection sourceConnection = null, bool broadcast = false)
		{
		}

		public static void Run(string strName, [Optional] Vector3 posWorld, [Optional] Vector3 normWorld, Connection sourceConnection = null, bool broadcast = false)
		{
		}

		public static void ImpactEffect(HitInfo info)
		{
			if (info.HitMaterial == 0)
			{
				return;
			}
			string text = StringPool.Get(info.HitMaterial);
			if (text == string.Empty)
			{
				return;
			}
			string impact = ParticleDictionary.GetImpact(info.damageTypes.GetMajorityDamageType(), text);
			if (info.HitEntity.IsValid())
			{
				BaseCombatEntity baseCombatEntity = info.HitEntity as BaseCombatEntity;
				if (baseCombatEntity == null || baseCombatEntity.impactEffect.targetObject == null)
				{
					Run(impact, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted);
				}
				else
				{
					Run(baseCombatEntity.impactEffect.resourcePath, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted);
				}
			}
			else
			{
				Run(impact, info.HitPositionWorld, info.HitNormalWorld, info.Predicted);
			}
			if (!info.Weapon)
			{
				return;
			}
			BaseMelee baseMelee = info.Weapon as BaseMelee;
			if (!(baseMelee == null))
			{
				if (info.HitEntity.IsValid())
				{
					Run(baseMelee.strikeEffect, info.HitEntity, info.HitBone, info.HitPositionLocal, info.HitNormalLocal, info.Predicted);
				}
				else
				{
					Run(baseMelee.strikeEffect, info.HitPositionWorld, info.HitNormalWorld, info.Predicted);
				}
			}
		}
	}

	public Vector3 worldPos;

	public Vector3 worldNrm;

	public bool attached;

	public Transform transform;

	public GameObject gameObject;

	public string pooledString;

	public bool broadcast;

	public Type type;

	public uint pooledstringid;

	public int number;

	public Vector3 origin;

	public Vector3 normal;

	public float scale;

	public uint entity;

	public uint bone;

	public ulong source;

	private static Effect reusableInstace = new Effect();

	public Effect()
	{
	}

	public Effect(string effectName, Vector3 posWorld, Vector3 normWorld, Connection sourceConnection = null)
	{
		Init(Type.Generic, posWorld, normWorld, sourceConnection);
		pooledString = effectName;
	}

	public Effect(string effectName, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null)
	{
		Init(Type.Generic, ent, boneID, posLocal, normLocal, sourceConnection);
		pooledString = effectName;
	}

	public void Init(Type fxtype, BaseEntity ent, uint boneID, Vector3 posLocal, Vector3 normLocal, Connection sourceConnection = null)
	{
		type = fxtype;
		attached = true;
		origin = posLocal;
		normal = normLocal;
		gameObject = null;
		transform = ent.FindBone(StringPool.Get(boneID));
		worldPos = transform.localToWorldMatrix.MultiplyPoint(posLocal);
		worldNrm = transform.localToWorldMatrix.MultiplyVector(normLocal);
		if (ent != null && !ent.IsValid())
		{
			UnityEngine.Debug.LogWarning("Effect.Init - invalid entity");
		}
		entity = (ent.IsValid() ? ent.net.ID : 0u);
		source = (sourceConnection?.userid ?? 0);
		bone = boneID;
	}

	public void Init(Type fxtype, Vector3 posWorld, Vector3 normWorld, Connection sourceConnection = null)
	{
		type = fxtype;
		attached = false;
		worldPos = posWorld;
		worldNrm = normWorld;
		gameObject = null;
		entity = 0u;
		origin = worldPos;
		normal = worldNrm;
		bone = 0u;
		source = (sourceConnection?.userid ?? 0);
	}

	public bool NetworkConstruct()
	{
		transform = null;
		attached = false;
		pooledString = StringPool.Get(pooledstringid);
		if (entity != 0)
		{
			BaseEntity baseEntity = BaseNetworkable.clientEntities.Find(entity) as BaseEntity;
			if (baseEntity == null)
			{
				UnityEngine.Debug.LogWarning("Missing entity " + entity + " for effect " + pooledString + " (" + pooledstringid + ")");
				return false;
			}
			if (bone != 0)
			{
				if (bone == StringPool.closest)
				{
					transform = baseEntity.FindClosestBone(origin);
					worldPos = transform.position;
					worldNrm = (worldPos - origin).normalized;
					worldPos += worldNrm * 0.1f;
					origin = transform.worldToLocalMatrix.MultiplyPoint(worldPos);
					normal = transform.worldToLocalMatrix.MultiplyVector(worldNrm);
					attached = true;
					return true;
				}
				transform = baseEntity.FindBone(StringPool.Get(bone));
				if (transform == null)
				{
					UnityEngine.Debug.LogWarning("Missing bone " + bone + " on entity " + baseEntity + " for effect " + pooledString + " (" + pooledstringid + ")");
					return false;
				}
			}
			else
			{
				transform = baseEntity.transform;
			}
			worldPos = transform.localToWorldMatrix.MultiplyPoint(origin);
			worldNrm = transform.localToWorldMatrix.MultiplyVector(normal);
			attached = true;
			return true;
		}
		worldPos = origin;
		worldNrm = normal;
		return true;
	}

	public static void Strip(GameObject obj)
	{
		EffectRecycle[] componentsInChildren = obj.GetComponentsInChildren<EffectRecycle>();
		foreach (EffectRecycle effectRecycle in componentsInChildren)
		{
			effectRecycle.Recycle();
		}
	}

	public static Effect Deserialize(Stream stream)
	{
		Effect effect = new Effect();
		Deserialize(stream, effect);
		return effect;
	}

	public static Effect DeserializeLengthDelimited(Stream stream)
	{
		Effect effect = new Effect();
		DeserializeLengthDelimited(stream, effect);
		return effect;
	}

	public static Effect DeserializeLength(Stream stream, int length)
	{
		Effect effect = new Effect();
		DeserializeLength(stream, length, effect);
		return effect;
	}

	public static Effect Deserialize(byte[] buffer)
	{
		Effect effect = new Effect();
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, effect);
			return effect;
		}
	}

	public void FromProto(Stream stream)
	{
		Deserialize(stream, this);
	}

	public static Effect Deserialize(byte[] buffer, Effect instance)
	{
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, instance);
			return instance;
		}
	}

	public static Effect Deserialize(Stream stream, Effect instance)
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
			case 8:
				instance.type = (Type)ProtocolParser.ReadUInt32(stream);
				continue;
			case 16:
				instance.pooledstringid = ProtocolParser.ReadUInt32(stream);
				continue;
			case 24:
				instance.number = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 34:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.origin);
				continue;
			case 42:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
				continue;
			case 53:
				instance.scale = binaryReader.ReadSingle();
				continue;
			case 56:
				instance.entity = ProtocolParser.ReadUInt32(stream);
				continue;
			case 64:
				instance.bone = ProtocolParser.ReadUInt32(stream);
				continue;
			case 72:
				instance.source = ProtocolParser.ReadUInt64(stream);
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

	public static Effect DeserializeLengthDelimited(Stream stream, Effect instance)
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
			case 8:
				instance.type = (Type)ProtocolParser.ReadUInt32(stream);
				continue;
			case 16:
				instance.pooledstringid = ProtocolParser.ReadUInt32(stream);
				continue;
			case 24:
				instance.number = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 34:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.origin);
				continue;
			case 42:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
				continue;
			case 53:
				instance.scale = binaryReader.ReadSingle();
				continue;
			case 56:
				instance.entity = ProtocolParser.ReadUInt32(stream);
				continue;
			case 64:
				instance.bone = ProtocolParser.ReadUInt32(stream);
				continue;
			case 72:
				instance.source = ProtocolParser.ReadUInt64(stream);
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

	public static Effect DeserializeLength(Stream stream, int length, Effect instance)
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
			case 8:
				instance.type = (Type)ProtocolParser.ReadUInt32(stream);
				continue;
			case 16:
				instance.pooledstringid = ProtocolParser.ReadUInt32(stream);
				continue;
			case 24:
				instance.number = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 34:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.origin);
				continue;
			case 42:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.normal);
				continue;
			case 53:
				instance.scale = binaryReader.ReadSingle();
				continue;
			case 56:
				instance.entity = ProtocolParser.ReadUInt32(stream);
				continue;
			case 64:
				instance.bone = ProtocolParser.ReadUInt32(stream);
				continue;
			case 72:
				instance.source = ProtocolParser.ReadUInt64(stream);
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

	public static void Serialize(Stream stream, Effect instance)
	{
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		using (MemoryStream memoryStream = new MemoryStream(0))
		{
			stream.WriteByte(8);
			ProtocolParser.WriteUInt32(stream, (uint)instance.type);
			stream.WriteByte(16);
			ProtocolParser.WriteUInt32(stream, instance.pooledstringid);
			stream.WriteByte(24);
			ProtocolParser.WriteUInt64(stream, (ulong)instance.number);
			stream.WriteByte(34);
			memoryStream.SetLength(0L);
			Vector3Serialized.Serialize(memoryStream, instance.origin);
			uint num = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num);
			stream.WriteByte(42);
			memoryStream.SetLength(0L);
			Vector3Serialized.Serialize(memoryStream, instance.normal);
			uint num2 = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num2);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
			stream.WriteByte(53);
			binaryWriter.Write(instance.scale);
			stream.WriteByte(56);
			ProtocolParser.WriteUInt32(stream, instance.entity);
			stream.WriteByte(64);
			ProtocolParser.WriteUInt32(stream, instance.bone);
			stream.WriteByte(72);
			ProtocolParser.WriteUInt64(stream, instance.source);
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

	public static byte[] SerializeToBytes(Effect instance)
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

	public static void SerializeLengthDelimited(Stream stream, Effect instance)
	{
		byte[] array = SerializeToBytes(instance);
		ProtocolParser.WriteUInt32(stream, (uint)array.Length);
		stream.Write(array, 0, array.Length);
	}
}
