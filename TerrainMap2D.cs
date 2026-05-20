// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainMap2D
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

public abstract class TerrainMap2D<T> : TerrainMap
{
	internal T[,] src;

	internal T[,] dst;

	public void Push()
	{
		if (src == dst)
		{
			dst = (T[,])src.Clone();
		}
	}

	public void Pop()
	{
		if (src != dst)
		{
			Array.Copy(dst, src, src.Length);
			dst = src;
		}
	}

	public IEnumerable<T> ToEnumerable()
	{
		return src.Cast<T>();
	}

	public long GetMemoryUsage()
	{
		return (long)Marshal.SizeOf(default(T)) * (long)src.Length;
	}
}
