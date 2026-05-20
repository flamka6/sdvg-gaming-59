// DecompilerFi decompiler from Assembly-CSharp.dll class: InputMessage
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;
using UnityEngine;

public class InputMessage
{
	public int buttons;

	public Vector3 aimAngles;

	public static InputMessage Deserialize(Stream stream)
	{
		InputMessage inputMessage = new InputMessage();
		Deserialize(stream, inputMessage);
		return inputMessage;
	}

	public static InputMessage DeserializeLengthDelimited(Stream stream)
	{
		InputMessage inputMessage = new InputMessage();
		DeserializeLengthDelimited(stream, inputMessage);
		return inputMessage;
	}

	public static InputMessage DeserializeLength(Stream stream, int length)
	{
		InputMessage inputMessage = new InputMessage();
		DeserializeLength(stream, length, inputMessage);
		return inputMessage;
	}

	public static InputMessage Deserialize(byte[] buffer)
	{
		InputMessage inputMessage = new InputMessage();
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, inputMessage);
			return inputMessage;
		}
	}

	public void FromProto(Stream stream)
	{
		Deserialize(stream, this);
	}

	public static InputMessage Deserialize(byte[] buffer, InputMessage instance)
	{
		using (MemoryStream stream = new MemoryStream(buffer))
		{
			Deserialize(stream, instance);
			return instance;
		}
	}

	public static InputMessage Deserialize(Stream stream, InputMessage instance)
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
				instance.buttons = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.aimAngles);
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

	public static InputMessage DeserializeLengthDelimited(Stream stream, InputMessage instance)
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
				instance.buttons = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.aimAngles);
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

	public static InputMessage DeserializeLength(Stream stream, int length, InputMessage instance)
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
				instance.buttons = (int)ProtocolParser.ReadUInt64(stream);
				continue;
			case 18:
				Vector3Serialized.DeserializeLengthDelimited(stream, ref instance.aimAngles);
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

	public static void Serialize(Stream stream, InputMessage instance)
	{
		using (MemoryStream memoryStream = new MemoryStream(0))
		{
			stream.WriteByte(8);
			ProtocolParser.WriteUInt64(stream, (ulong)instance.buttons);
			stream.WriteByte(18);
			memoryStream.SetLength(0L);
			Vector3Serialized.Serialize(memoryStream, instance.aimAngles);
			uint num = (uint)memoryStream.Length;
			ProtocolParser.WriteUInt32(stream, num);
			stream.Write(memoryStream.GetBuffer(), 0, (int)num);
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

	public static byte[] SerializeToBytes(InputMessage instance)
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

	public static void SerializeLengthDelimited(Stream stream, InputMessage instance)
	{
		byte[] array = SerializeToBytes(instance);
		ProtocolParser.WriteUInt32(stream, (uint)array.Length);
		stream.Write(array, 0, array.Length);
	}
}
