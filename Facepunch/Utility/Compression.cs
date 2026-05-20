// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.Utility.Compression
using Ionic.Zlib;
using System;

namespace Facepunch.Utility
{
	public class Compression
	{
		public static byte[] Compress(byte[] data)
		{
			try
			{
				return GZipStream.CompressBuffer(data);
				IL_000e:
				byte[] result;
				return result;
			}
			catch (Exception)
			{
				return null;
				IL_001b:
				byte[] result;
				return result;
			}
		}

		public static byte[] Uncompress(byte[] data)
		{
			return GZipStream.UncompressBuffer(data);
		}
	}
}
