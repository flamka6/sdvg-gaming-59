// DecompilerFi decompiler from Assembly-CSharp.dll class: Compression
using LZ4n;
using System;

public class Compression
{
	private const int WRAP_OFFSET_0 = 0;

	private const int WRAP_OFFSET_4 = 4;

	private const int WRAP_OFFSET_8 = 8;

	private const int WRAP_LENGTH = 8;

	private static void Poke4(byte[] buffer, int offset, uint value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
		buffer[offset + 2] = (byte)(value >> 16);
		buffer[offset + 3] = (byte)(value >> 24);
	}

	private static uint Peek4(byte[] buffer, int offset)
	{
		return (uint)(buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16) | (buffer[offset + 3] << 24));
	}

	public static byte[] Wrap(byte[] inputBuffer, int inputOffset = 0, int inputLength = int.MaxValue)
	{
		inputLength = Math.Min(inputBuffer.Length - inputOffset, inputLength);
		if (inputLength < 0)
		{
			throw new ArgumentException("inputBuffer size of inputLength is invalid");
		}
		if (inputLength == 0)
		{
			return new byte[8];
		}
		int num = inputLength;
		byte[] array = new byte[num];
		num = LZ4Codec.Encode64(inputBuffer, inputOffset, inputLength, array, 0, num);
		byte[] array2;
		if (num >= inputLength || num == 0)
		{
			array2 = new byte[inputLength + 8];
			Poke4(array2, 0, (uint)inputLength);
			Poke4(array2, 4, (uint)inputLength);
			Buffer.BlockCopy(inputBuffer, inputOffset, array2, 8, inputLength);
		}
		else
		{
			array2 = new byte[num + 8];
			Poke4(array2, 0, (uint)inputLength);
			Poke4(array2, 4, (uint)num);
			Buffer.BlockCopy(array, 0, array2, 8, num);
		}
		return array2;
	}

	public static byte[] Unwrap(byte[] inputBuffer, int inputOffset = 0)
	{
		int num = inputBuffer.Length - inputOffset;
		if (num < 8)
		{
			throw new ArgumentException("inputBuffer size is invalid");
		}
		int num2 = (int)Peek4(inputBuffer, inputOffset);
		num = (int)Peek4(inputBuffer, inputOffset + 4);
		if (num > inputBuffer.Length - inputOffset - 8)
		{
			throw new ArgumentException("inputBuffer size is invalid or has been corrupted");
		}
		byte[] array;
		if (num >= num2)
		{
			array = new byte[num];
			Buffer.BlockCopy(inputBuffer, inputOffset + 8, array, 0, num);
		}
		else
		{
			array = new byte[num2];
			LZ4Codec.Decode64(inputBuffer, inputOffset + 8, num, array, 0, num2, knownOutputLength: true);
		}
		return array;
	}
}
