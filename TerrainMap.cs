// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainMap
using System;
using UnityEngine;

public abstract class TerrainMap : TerrainExtension
{
	private const float byte2float = 0.003921569f;

	private const float float2byte = 255f;

	internal int res;

	protected void ApplyFilter(float normX, float normZ, float radius, float fade, Action<int, int, float> action)
	{
		Vector3 oneOverSize = TerrainMeta.OneOverSize;
		float num = oneOverSize.x * radius;
		Vector3 oneOverSize2 = TerrainMeta.OneOverSize;
		float num2 = oneOverSize2.x * fade;
		float num3 = normX * (float)(res - 1);
		float num4 = normZ * (float)(res - 1);
		int num5 = Mathf.Clamp((int)((normX - num) * (float)res), 0, res - 1);
		int num6 = Mathf.Clamp((int)((normZ - num) * (float)res), 0, res - 1);
		int num7 = Mathf.Clamp((int)((normX + num) * (float)res), 0, res - 1);
		int num8 = Mathf.Clamp((int)((normZ + num) * (float)res), 0, res - 1);
		float num9 = (float)res * (num - num2);
		float num10 = (float)res * num;
		if (num9 != num10)
		{
			for (int i = num6; i <= num8; i++)
			{
				for (int j = num5; j <= num7; j++)
				{
					float magnitude = new Vector2((float)j - num3, (float)i - num4).magnitude;
					float arg = Mathf.InverseLerp(num10, num9, magnitude);
					action(j, i, arg);
				}
			}
			return;
		}
		for (int k = num6; k <= num8; k++)
		{
			for (int l = num5; l <= num7; l++)
			{
				float magnitude2 = new Vector2((float)l - num3, (float)k - num4).magnitude;
				float arg2 = (magnitude2 < num10) ? 1 : 0;
				action(l, k, arg2);
			}
		}
	}

	protected float RandomMultiplier(int x, int z)
	{
		return 1f - Noise.Billow(x, z, 4, 1.0, 0.5);
	}

	public int Index(float normalized)
	{
		int num = (int)(normalized * (float)res);
		return (num >= 0) ? ((num <= res - 1) ? num : (res - 1)) : 0;
	}

	public static byte Float2Byte(float f)
	{
		return (byte)(f * 255f + 0.5f);
	}

	public static float Byte2Float(int b)
	{
		return (float)b * 0.003921569f;
	}

	public static Color32 EncodeFloat32(float value32)
	{
		Union32 union = default(Union32);
		union.f = value32;
		return new Color32(union.b1, union.b2, union.b3, union.b4);
	}

	public static float DecodeFloat32(Color32 color)
	{
		Union32 union = default(Union32);
		union.b1 = color.r;
		union.b2 = color.g;
		union.b3 = color.b;
		union.b4 = color.a;
		return union.f;
	}

	public static Color32 EncodeInt32(int value32)
	{
		Union32 union = default(Union32);
		union.i = value32;
		return new Color32(union.b1, union.b2, union.b3, union.b4);
	}

	public static int DecodeInt32(Color32 color)
	{
		Union32 union = default(Union32);
		union.b1 = color.r;
		union.b2 = color.g;
		union.b3 = color.b;
		union.b4 = color.a;
		return union.i;
	}

	public static Color EncodeNormal(Vector3 normal)
	{
		normal = (normal + Vector3.one) * 0.5f;
		return new Color(normal.z, normal.z, normal.z, normal.x);
	}

	public static Vector3 DecodeNormal(Color color)
	{
		float num = color.a * 2f - 1f;
		float num2 = color.g * 2f - 1f;
		float y = Mathf.Sqrt(1f - Mathf.Clamp01(num * num + num2 * num2));
		return new Vector3(num, y, num2);
	}
}
