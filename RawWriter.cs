// DecompilerFi decompiler from Assembly-CSharp.dll class: RawWriter
using System.Collections.Generic;
using System.IO;

public static class RawWriter
{
	public static void Write(IEnumerable<byte> data, string path)
	{
		using (FileStream output = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(output))
			{
				foreach (byte datum in data)
				{
					binaryWriter.Write(datum);
				}
			}
		}
	}

	public static void Write(IEnumerable<int> data, string path)
	{
		using (FileStream output = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(output))
			{
				foreach (int datum in data)
				{
					binaryWriter.Write(datum);
				}
			}
		}
	}

	public static void Write(IEnumerable<float> data, string path)
	{
		using (FileStream output = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(output))
			{
				foreach (float datum in data)
				{
					float value = datum;
					binaryWriter.Write(value);
				}
			}
		}
	}
}
