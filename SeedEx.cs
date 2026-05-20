// DecompilerFi decompiler from Assembly-CSharp.dll class: SeedEx
using UnityEngine;

public static class SeedEx
{
	public static uint Seed(this Vector2 v)
	{
		return v.Seed(World.Seed);
	}

	public static uint Seed(this Vector3 v)
	{
		return v.Seed(World.Seed);
	}

	public static uint Seed(this Vector4 v)
	{
		return v.Seed(World.Seed);
	}

	public static uint Seed(this Vector2 v, uint baseSeed)
	{
		return baseSeed + (uint)(v.x * 10f + v.y * 100f);
	}

	public static uint Seed(this Vector3 v, uint baseSeed)
	{
		return baseSeed + (uint)(v.x * 10f + v.y * 100f + v.z * 1000f);
	}

	public static uint Seed(this Vector4 v, uint baseSeed)
	{
		return baseSeed + (uint)(v.x * 10f + v.y * 100f + v.z * 1000f + v.w * 10000f);
	}

	public static T GetRandom<T>(this T[] array, uint seed)
	{
		return (array != null && array.Length != 0) ? array[SeedRandom.Range(ref seed, 0, array.Length)] : default(T);
	}

	public static T GetRandom<T>(this T[] array, ref uint seed)
	{
		return (array != null && array.Length != 0) ? array[SeedRandom.Range(ref seed, 0, array.Length)] : default(T);
	}
}
