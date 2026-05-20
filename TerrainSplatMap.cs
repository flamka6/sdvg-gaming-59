// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainSplatMap
using System;
using UnityEngine;

public class TerrainSplatMap : TerrainMap3D<byte>
{
	public Texture2D SplatTexture0;

	public Texture2D SplatTexture1;

	internal int num;

	public override void Setup()
	{
		res = terrain.terrainData.alphamapResolution;
		this.num = config.Splats.Length;
		src = (dst = new byte[res, res, this.num]);
		if (SplatTexture0 != null)
		{
			if (SplatTexture0.width == SplatTexture0.height && SplatTexture0.width == res)
			{
				Color32[] pixels = SplatTexture0.GetPixels32();
				int i = 0;
				int num = 0;
				for (; i < res; i++)
				{
					int num2 = 0;
					while (num2 < res)
					{
						Color32 color = pixels[num];
						if (this.num > 0)
						{
							dst[i, num2, 0] = color.r;
						}
						if (this.num > 1)
						{
							dst[i, num2, 1] = color.g;
						}
						if (this.num > 2)
						{
							dst[i, num2, 2] = color.b;
						}
						if (this.num > 3)
						{
							dst[i, num2, 3] = color.a;
						}
						num2++;
						num++;
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Invalid splat texture: " + SplatTexture0.name, SplatTexture0);
			}
		}
		if (!(SplatTexture1 != null))
		{
			return;
		}
		if (SplatTexture1.width == SplatTexture1.height && SplatTexture1.width == res && this.num > 5)
		{
			Color32[] pixels2 = SplatTexture1.GetPixels32();
			int j = 0;
			int num3 = 0;
			for (; j < res; j++)
			{
				int num4 = 0;
				while (num4 < res)
				{
					Color32 color2 = pixels2[num3];
					if (this.num > 4)
					{
						dst[j, num4, 4] = color2.r;
					}
					if (this.num > 5)
					{
						dst[j, num4, 5] = color2.g;
					}
					if (this.num > 6)
					{
						dst[j, num4, 6] = color2.b;
					}
					if (this.num > 7)
					{
						dst[j, num4, 7] = color2.a;
					}
					num4++;
					num3++;
				}
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Invalid splat texture: " + SplatTexture1.name, SplatTexture1);
		}
	}

	public void GenerateTextures()
	{
		SplatTexture0 = new Texture2D(res, res, TextureFormat.RGBA32, mipChain: false, linear: true);
		SplatTexture0.name = "SplatTexture0";
		SplatTexture0.wrapMode = TextureWrapMode.Clamp;
		Color32[] cols2 = new Color32[res * res];
		Parallel.For(0, res, delegate(int z)
		{
			for (int j = 0; j < res; j++)
			{
				byte r2 = (byte)((num > 0) ? src[z, j, 0] : 0);
				byte g2 = (byte)((num > 1) ? src[z, j, 1] : 0);
				byte b2 = (byte)((num > 2) ? src[z, j, 2] : 0);
				byte a2 = (byte)((num > 3) ? src[z, j, 3] : 0);
				cols2[z * res + j] = new Color32(r2, g2, b2, a2);
			}
		});
		SplatTexture0.SetPixels32(cols2);
		SplatTexture1 = new Texture2D(res, res, TextureFormat.RGBA32, mipChain: false, linear: true);
		SplatTexture1.name = "SplatTexture1";
		SplatTexture1.wrapMode = TextureWrapMode.Clamp;
		Color32[] cols = new Color32[res * res];
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				byte r = (byte)((num > 4) ? src[z, i, 4] : 0);
				byte g = (byte)((num > 5) ? src[z, i, 5] : 0);
				byte b = (byte)((num > 6) ? src[z, i, 6] : 0);
				byte a = (byte)((num > 7) ? src[z, i, 7] : 0);
				cols[z * res + i] = new Color32(r, g, b, a);
			}
		});
		SplatTexture1.SetPixels32(cols);
	}

	public void ApplyTextures()
	{
		SplatTexture0.Apply(updateMipmaps: true, makeNoLongerReadable: true);
		SplatTexture1.Apply(updateMipmaps: true, makeNoLongerReadable: true);
	}

	public float GetSplatMax(Vector3 worldPos, int mask = -1)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetSplatMax(normX, normZ, mask);
	}

	public float GetSplatMax(float normX, float normZ, int mask = -1)
	{
		int x = Index(normX);
		int z = Index(normZ);
		return GetSplatMax(x, z, mask);
	}

	public float GetSplatMax(int x, int z, int mask = -1)
	{
		byte b = 0;
		for (int i = 0; i < num; i++)
		{
			if ((TerrainSplat.IndexToType(i) & mask) != 0)
			{
				byte b2 = src[z, x, i];
				if (b2 >= b)
				{
					b = b2;
				}
			}
		}
		return TerrainMap.Byte2Float(b);
	}

	public int GetSplatMaxIndex(Vector3 worldPos, int mask = -1)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetSplatMaxIndex(normX, normZ, mask);
	}

	public int GetSplatMaxIndex(float normX, float normZ, int mask = -1)
	{
		int x = Index(normX);
		int z = Index(normZ);
		return GetSplatMaxIndex(x, z, mask);
	}

	public int GetSplatMaxIndex(int x, int z, int mask = -1)
	{
		byte b = 0;
		int result = 0;
		for (int i = 0; i < this.num; i++)
		{
			int num = TerrainSplat.IndexToType(i);
			if ((num & mask) != 0)
			{
				byte b2 = src[z, x, i];
				if (b2 >= b)
				{
					b = b2;
					result = i;
				}
			}
		}
		return result;
	}

	public int GetSplatMaxType(Vector3 worldPos, int mask = -1)
	{
		return TerrainSplat.IndexToType(GetSplatMaxIndex(worldPos, mask));
	}

	public int GetSplatMaxType(float normX, float normZ, int mask = -1)
	{
		return TerrainSplat.IndexToType(GetSplatMaxIndex(normX, normZ, mask));
	}

	public int GetSplatMaxType(int x, int z, int mask = -1)
	{
		return TerrainSplat.IndexToType(GetSplatMaxIndex(x, z, mask));
	}

	public float GetSplat(Vector3 worldPos, int mask)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetSplat(normX, normZ, mask);
	}

	public float GetSplat(float normX, float normZ, int mask)
	{
		int num = res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float from = Mathf.Lerp(GetSplat(num4, num5, mask), GetSplat(x, num5, mask), num2 - (float)num4);
		float to = Mathf.Lerp(GetSplat(num4, z, mask), GetSplat(x, z, mask), num2 - (float)num4);
		return Mathf.Lerp(from, to, num3 - (float)num5);
	}

	public float GetSplat(int x, int z, int mask)
	{
		if (Mathf.IsPowerOfTwo(mask))
		{
			return TerrainMap.Byte2Float(src[z, x, TerrainSplat.TypeToIndex(mask)]);
		}
		int num = 0;
		for (int i = 0; i < this.num; i++)
		{
			int num2 = TerrainSplat.IndexToType(i);
			if ((num2 & mask) != 0)
			{
				num += src[z, x, i];
			}
		}
		return Mathf.Clamp01(TerrainMap.Byte2Float(num));
	}

	public void SetSplat(Vector3 worldPos, int id)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		SetSplat(normX, normZ, id);
	}

	public void SetSplat(float normX, float normZ, int id)
	{
		int x = Index(normX);
		int z = Index(normZ);
		SetSplat(x, z, id);
	}

	public void SetSplat(int x, int z, int id)
	{
		for (int i = 0; i < this.num; i++)
		{
			int num = TerrainSplat.IndexToType(i);
			if (num == id)
			{
				dst[z, x, i] = byte.MaxValue;
			}
			else
			{
				dst[z, x, i] = 0;
			}
		}
	}

	public void SetSplat(Vector3 worldPos, int id, float opacity, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		SetSplat(normX, normZ, id, opacity, radius, fade);
	}

	public void SetSplat(float normX, float normZ, int id, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			lerp *= RandomMultiplier(x, z);
			if (lerp > 0f)
			{
				float num = (int)dst[z, x, TerrainSplat.TypeToIndex(id)];
				float new_val = Mathf.Lerp(num, 1f, lerp * opacity);
				SetSplat(x, z, id, num, new_val);
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}

	public void AddSplat(Vector3 worldPos, int id, float delta, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		AddSplat(normX, normZ, id, delta, radius, fade);
	}

	public void AddSplat(float normX, float normZ, int id, float delta, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float num = (int)dst[z, x, TerrainSplat.TypeToIndex(id)];
				float new_val = Mathf.Clamp01(num + lerp * delta);
				SetSplat(x, z, id, num, new_val);
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}

	private void SetSplat(int x, int z, int id, float old_val, float new_val)
	{
		int num = TerrainSplat.TypeToIndex(id);
		if (old_val >= 1f)
		{
			return;
		}
		float num2 = (1f - new_val) / (1f - old_val);
		for (int i = 0; i < this.num; i++)
		{
			if (i == num)
			{
				dst[z, x, i] = TerrainMap.Float2Byte(new_val);
			}
			else
			{
				dst[z, x, i] = TerrainMap.Float2Byte(num2 * TerrainMap.Byte2Float(dst[z, x, i]));
			}
		}
	}
}
