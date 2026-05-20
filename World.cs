// DecompilerFi decompiler from Assembly-CSharp.dll class: World
using UnityEngine;

public static class World
{
	public static uint Seed
	{
		get;
		set;
	}

	public static uint Size
	{
		get;
		set;
	}

	public static string Checksum
	{
		get;
		set;
	}

	public static uint ValidateSeed(uint seed)
	{
		if (seed == 0)
		{
			seed = (uint)SystemInfo.deviceUniqueIdentifier.GetHashCode();
		}
		return (seed == 0) ? 123456u : seed;
	}

	public static uint ValidateSize(uint size)
	{
		if (size == 0)
		{
			return 4000u;
		}
		if (size < 1000)
		{
			return 1000u;
		}
		if (size > 8000)
		{
			return 8000u;
		}
		return size;
	}
}
