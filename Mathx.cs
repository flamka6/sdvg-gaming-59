// DecompilerFi decompiler from Assembly-CSharp.dll class: Mathx
using System;
using UnityEngine;

public static class Mathx
{
	public static float Above(float latitude, float lower, float fade = 0.1f)
	{
		latitude -= fade * 0.5f;
		return Mathf.Clamp01((latitude - lower + fade) / fade);
	}

	public static float Tween(float latitude, float lower, float upper, float fade = 0.1f)
	{
		latitude -= fade * 0.5f;
		return Mathf.Clamp01((latitude - lower + fade) / fade) * Mathf.Clamp01((upper - latitude) / fade);
	}

	public static float Below(float latitude, float upper, float fade = 0.1f)
	{
		latitude -= fade * 0.5f;
		return Mathf.Clamp01((upper - latitude) / fade);
	}

	public static Color Lerp3(float f1, Color c1, float f2, Color c2, float f3, Color c3)
	{
		if (f1 == 1f)
		{
			return c1;
		}
		if (f2 == 1f)
		{
			return c2;
		}
		if (f3 == 1f)
		{
			return c3;
		}
		if (f3 == 0f)
		{
			return f1 * c1 + f2 * c2;
		}
		if (f1 == 0f)
		{
			return f2 * c2 + f3 * c3;
		}
		return f1 * c1 + f2 * c2 + f3 * c3;
	}

	public static int Clamp(int v, int min, int max)
	{
		return (v < min) ? min : ((v <= max) ? v : max);
	}

	public static int Sign(int v)
	{
		return Math.Sign(v);
	}
}
