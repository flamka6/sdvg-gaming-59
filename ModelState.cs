// DecompilerFi decompiler from Assembly-CSharp.dll class: ModelState
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

public class ModelState
{
	public bool ducked;

	public bool jumped;

	public bool onground = true;

	public bool sleeping;

	public bool sprinting;

	public float waterLevel;

	public float aiming;

	public HoldType holdType;

	public static bool Equal(ModelState a, ModelState b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if (a == null || b == null)
		{
			return false;
		}
		if (a.ducked != b.ducked)
		{
			return false;
		}
		if (a.jumped != b.jumped)
		{
			return false;
		}
		if (a.onground != b.onground)
		{
			return false;
		}
		if (a.sleeping != b.sleeping)
		{
			return false;
		}
		if (a.waterLevel != b.waterLevel)
		{
			return false;
		}
		if (a.aiming != b.aiming)
		{
			return false;
		}
		if (a.sprinting != b.sprinting)
		{
			return false;
		}
		return true;
	}

	public static ModelState Deserialize(Stream stream)
	{
		ModelState modelState = new ModelState();
		Deserialize(stream, modelState);
		return modelState;
	}

	public static ModelState DeserializeLengthDelimited(Stream stream)
	{
		ModelState modelState = new ModelState();
		DeserializeLengthDelimited(stream, modelState);
		return modelState;
	}

	public static ModelState DeserializeLength(Stream stream, int length)
	{
		ModelState modelState = new ModelState();
		DeserializeLength(stream, length, modelState);
		return modelState;
	}

	public static ModelState Deserialize(byte[] buffer)
	{
		ModelState modelState = new ModelState();
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, modelState);
			return modelState;
		}
	}

	public void FromProto(Stream stream)
	{
		Deserialize(stream, this);
	}

	public static ModelState Deserialize(byte[] buffer, ModelState instance)
	{
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, instance);
			return instance;
		}
	}

	public static ModelState Deserialize(Stream stream, ModelState instance)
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
				instance.ducked = ProtocolParser.ReadBool(stream);
				continue;
			case 16:
				instance.jumped = ProtocolParser.ReadBool(stream);
				continue;
			case 24:
				instance.onground = ProtocolParser.ReadBool(stream);
				continue;
			case 37:
				instance.waterLevel = binaryReader.ReadSingle();
				continue;
			case 40:
				instance.sleeping = ProtocolParser.ReadBool(stream);
				continue;
			case 48:
				instance.sprinting = ProtocolParser.ReadBool(stream);
				continue;
			case 61:
				instance.aiming = binaryReader.ReadSingle();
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

	public static ModelState DeserializeLengthDelimited(Stream stream, ModelState instance)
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
				instance.ducked = ProtocolParser.ReadBool(stream);
				continue;
			case 16:
				instance.jumped = ProtocolParser.ReadBool(stream);
				continue;
			case 24:
				instance.onground = ProtocolParser.ReadBool(stream);
				continue;
			case 37:
				instance.waterLevel = binaryReader.ReadSingle();
				continue;
			case 40:
				instance.sleeping = ProtocolParser.ReadBool(stream);
				continue;
			case 48:
				instance.sprinting = ProtocolParser.ReadBool(stream);
				continue;
			case 61:
				instance.aiming = binaryReader.ReadSingle();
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

	public static ModelState DeserializeLength(Stream stream, int length, ModelState instance)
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
				instance.ducked = ProtocolParser.ReadBool(stream);
				continue;
			case 16:
				instance.jumped = ProtocolParser.ReadBool(stream);
				continue;
			case 24:
				instance.onground = ProtocolParser.ReadBool(stream);
				continue;
			case 37:
				instance.waterLevel = binaryReader.ReadSingle();
				continue;
			case 40:
				instance.sleeping = ProtocolParser.ReadBool(stream);
				continue;
			case 48:
				instance.sprinting = ProtocolParser.ReadBool(stream);
				continue;
			case 61:
				instance.aiming = binaryReader.ReadSingle();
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

	public static void Serialize(Stream stream, ModelState instance)
	{
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		using (new MemoryStream(0))
		{
			stream.WriteByte(8);
			ProtocolParser.WriteBool(stream, instance.ducked);
			stream.WriteByte(16);
			ProtocolParser.WriteBool(stream, instance.jumped);
			stream.WriteByte(24);
			ProtocolParser.WriteBool(stream, instance.onground);
			stream.WriteByte(37);
			binaryWriter.Write(instance.waterLevel);
			stream.WriteByte(40);
			ProtocolParser.WriteBool(stream, instance.sleeping);
			stream.WriteByte(48);
			ProtocolParser.WriteBool(stream, instance.sprinting);
			stream.WriteByte(61);
			binaryWriter.Write(instance.aiming);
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

	public static byte[] SerializeToBytes(ModelState instance)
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

	public static void SerializeLengthDelimited(Stream stream, ModelState instance)
	{
		byte[] array = SerializeToBytes(instance);
		ProtocolParser.WriteUInt32(stream, (uint)array.Length);
		stream.Write(array, 0, array.Length);
	}
}
