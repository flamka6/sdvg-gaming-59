// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainBiomeMap
using UnityEngine;

public class TerrainBiomeMap : TerrainMap3D<byte>
{
	public Texture2D BiomeTexture;

	public AnimationCurve AltitudeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public AnimationCurve LatitudeCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	internal int num;

	public override void Setup()
	{
		if (BiomeTexture != null)
		{
			if (BiomeTexture.width == BiomeTexture.height)
			{
				res = BiomeTexture.width;
				this.num = 4;
				src = (dst = new byte[res, res, this.num]);
				Color32[] pixels = BiomeTexture.GetPixels32();
				int i = 0;
				int num = 0;
				for (; i < res; i++)
				{
					int num2 = 0;
					while (num2 < res)
					{
						Color32 color = pixels[num];
						dst[i, num2, 0] = color.r;
						dst[i, num2, 1] = color.g;
						dst[i, num2, 2] = color.b;
						dst[i, num2, 3] = color.a;
						num2++;
						num++;
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Invalid biome texture: " + BiomeTexture.name);
			}
		}
		else
		{
			res = terrain.terrainData.alphamapResolution;
			this.num = 4;
			src = (dst = new byte[res, res, this.num]);
		}
	}

	public void GenerateTextures()
	{
		BiomeTexture = new Texture2D(res, res, TextureFormat.RGBA32, mipChain: false, linear: true);
		BiomeTexture.name = "BiomeTexture";
		BiomeTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] col = new Color32[res * res];
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				byte r = src[z, i, 0];
				byte g = src[z, i, 1];
				byte b = src[z, i, 2];
				byte a = src[z, i, 3];
				col[z * res + i] = new Color32(r, g, b, a);
			}
		});
		BiomeTexture.SetPixels32(col);
	}

	public void ApplyTextures()
	{
		BiomeTexture.Compress(highQuality: false);
		BiomeTexture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
	}

	public float GetBiomeMax(Vector3 worldPos, int mask = -1)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetBiomeMax(normX, normZ, mask);
	}

	public float GetBiomeMax(float normX, float normZ, int mask = -1)
	{
		int x = Index(normX);
		int z = Index(normZ);
		return GetBiomeMax(x, z, mask);
	}

	public float GetBiomeMax(int x, int z, int mask = -1)
	{
		byte b = 0;
		for (int i = 0; i < num; i++)
		{
			if ((TerrainBiome.IndexToType(i) & mask) != 0)
			{
				byte b2 = src[z, x, i];
				if (b2 >= b)
				{
					b = b2;
				}
			}
		}
		return (int)b;
	}

	public int GetBiomeMaxIndex(Vector3 worldPos, int mask = -1)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetBiomeMaxIndex(normX, normZ, mask);
	}

	public int GetBiomeMaxIndex(float normX, float normZ, int mask = -1)
	{
		int x = Index(normX);
		int z = Index(normZ);
		return GetBiomeMaxIndex(x, z, mask);
	}

	public int GetBiomeMaxIndex(int x, int z, int mask = -1)
	{
		byte b = 0;
		int result = 0;
		for (int i = 0; i < this.num; i++)
		{
			int num = TerrainBiome.IndexToType(i);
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

	public int GetBiomeMaxType(Vector3 worldPos, int mask = -1)
	{
		return TerrainBiome.IndexToType(GetBiomeMaxIndex(worldPos, mask));
	}

	public int GetBiomeMaxType(float normX, float normZ, int mask = -1)
	{
		return TerrainBiome.IndexToType(GetBiomeMaxIndex(normX, normZ, mask));
	}

	public int GetBiomeMaxType(int x, int z, int mask = -1)
	{
		return TerrainBiome.IndexToType(GetBiomeMaxIndex(x, z, mask));
	}

	public float GetBiome(Vector3 worldPos, int mask)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetBiome(normX, normZ, mask);
	}

	public float GetBiome(float normX, float normZ, int mask)
	{
		int x = Index(normX);
		int z = Index(normZ);
		return GetBiome(x, z, mask);
	}

	public float GetBiome(int x, int z, int mask)
	{
		if (Mathf.IsPowerOfTwo(mask))
		{
			return TerrainMap.Byte2Float(src[z, x, TerrainBiome.TypeToIndex(mask)]);
		}
		int num = 0;
		for (int i = 0; i < this.num; i++)
		{
			int num2 = TerrainBiome.IndexToType(i);
			if ((num2 & mask) != 0)
			{
				num += src[z, x, i];
			}
		}
		return Mathf.Clamp01(TerrainMap.Byte2Float(num));
	}

	public void SetBiome(Vector3 worldPos, int id)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		SetBiome(normX, normZ, id);
	}

	public void SetBiome(float normX, float normZ, int id)
	{
		int x = Index(normX);
		int z = Index(normZ);
		SetBiome(x, z, id);
	}

	public void SetBiome(int x, int z, int id)
	{
		int num = TerrainBiome.TypeToIndex(id);
		for (int i = 0; i < this.num; i++)
		{
			if (i == num)
			{
				dst[z, x, i] = byte.MaxValue;
			}
			else
			{
				dst[z, x, i] = 0;
			}
		}
	}
}
