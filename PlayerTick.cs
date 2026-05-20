// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerTick
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

public class PlayerTick
{
	public InputMessage inputState;

	public Vector3 position;

	public Vector3 eyePos;

	public ModelState modelState = new ModelState();

	public uint activeItem;

	public static PlayerTick Deserialize(Stream stream)
	{
		PlayerTick playerTick = new PlayerTick();
		Deserialize(stream, playerTick);
		return playerTick;
	}

	public static PlayerTick DeserializeLengthDelimited(Stream stream)
	{
		PlayerTick playerTick = new PlayerTick();
		DeserializeLengthDelimited(stream, playerTick);
		return playerTick;
	}

	public static PlayerTick DeserializeLength(Stream stream, int length)
	{
		PlayerTick playerTick = new PlayerTick();
		DeserializeLength(stream, length, playerTick);
		return playerTick;
	}

	public static PlayerTick Deserialize(byte[] buffer)
	{
		PlayerTick playerTick = new PlayerTick();
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, playerTick);
			return playerTick;
		}
	}

	public void FromProto(Stream stream)
	{
		Deserialize(stream, this);
	}

	public static PlayerTick Deserialize(byte[] buffer, PlayerTick instance)
	{
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, instance);
			return instance;
		}
	}

	public static PlayerTick Deserialize(Stream stream, PlayerTick instance)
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
				if (instance.inputState == null)
				{
					instance.inputState = InputMessage.DeserializeLengthDelimited(stream);
				}
				else
				{
					InputMessage.DeserializeLengthDelimited(stream, instance.inputState);
				}
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
				continue;
			case 34:
				if (instance.modelState == null)
				{
					instance.modelState = ModelState.DeserializeLengthDelimited(stream);
				}
				else
				{
					ModelState.DeserializeLengthDelimited(stream, instance.modelState);
				}
				continue;
			case 40:
				instance.activeItem = ProtocolParser.ReadUInt32(stream);
				continue;
			case 50:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.eyePos);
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

	public static PlayerTick DeserializeLengthDelimited(Stream stream, PlayerTick instance)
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
				if (instance.inputState == null)
				{
					instance.inputState = InputMessage.DeserializeLengthDelimited(stream);
				}
				else
				{
					InputMessage.DeserializeLengthDelimited(stream, instance.inputState);
				}
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
				continue;
			case 34:
				if (instance.modelState == null)
				{
					instance.modelState = ModelState.DeserializeLengthDelimited(stream);
				}
				else
				{
					ModelState.DeserializeLengthDelimited(stream, instance.modelState);
				}
				continue;
			case 40:
				instance.activeItem = ProtocolParser.ReadUInt32(stream);
				continue;
			case 50:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.eyePos);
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

	public static PlayerTick DeserializeLength(Stream stream, int length, PlayerTick instance)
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
				if (instance.inputState == null)
				{
					instance.inputState = InputMessage.DeserializeLengthDelimited(stream);
				}
				else
				{
					InputMessage.DeserializeLengthDelimited(stream, instance.inputState);
				}
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.position);
				continue;
			case 34:
				if (instance.modelState == null)
				{
					instance.modelState = ModelState.DeserializeLengthDelimited(stream);
				}
				else
				{
					ModelState.DeserializeLengthDelimited(stream, instance.modelState);
				}
				continue;
			case 40:
				instance.activeItem = ProtocolParser.ReadUInt32(stream);
				continue;
			case 50:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.eyePos);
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

	public static void Serialize(Stream stream, PlayerTick instance)
	{
		using (MemoryStream memoryStream = new MemoryStream(0))
		{
			if (instance.inputState == null)
			{
				throw new ArgumentNullException("inputState", "Required by proto specification.");
			}
			stream.WriteByte(10);
			memoryStream.SetLength(0L);
			InputMessage.Serialize(memoryStream, instance.inputState);
			uint num = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num);
			stream.WriteByte(18);
			memoryStream.SetLength(0L);
			Vector3Serialized.Serialize(memoryStream, instance.position);
			uint num2 = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num2);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
			if (instance.modelState == null)
			{
				throw new ArgumentNullException("modelState", "Required by proto specification.");
			}
			stream.WriteByte(34);
			memoryStream.SetLength(0L);
			ModelState.Serialize(memoryStream, instance.modelState);
			uint num3 = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num3);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
			stream.WriteByte(40);
			ProtocolParser.WriteUInt32(stream, instance.activeItem);
			stream.WriteByte(50);
			memoryStream.SetLength(0L);
			Vector3Serialized.Serialize(memoryStream, instance.eyePos);
			uint num4 = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num4);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num4);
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

	public static byte[] SerializeToBytes(PlayerTick instance)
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

	public static void SerializeLengthDelimited(Stream stream, PlayerTick instance)
	{
		byte[] array = SerializeToBytes(instance);
		ProtocolParser.WriteUInt32(stream, (uint)array.Length);
		stream.Write(array, 0, array.Length);
	}
}
