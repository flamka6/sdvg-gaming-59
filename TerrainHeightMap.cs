// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainHeightMap
using System;
using UnityEngine;

public class TerrainHeightMap : TerrainMap2D<float>
{
	public Texture2D HeightTexture;

	public Texture2D NormalTexture;

	private float normY;

	public override void Setup()
	{
		if (HeightTexture != null)
		{
			if (HeightTexture.width == HeightTexture.height)
			{
				res = HeightTexture.width;
				src = (dst = new float[res, res]);
				Color32[] pixels = HeightTexture.GetPixels32();
				int i = 0;
				int num = 0;
				for (; i < res; i++)
				{
					int num2 = 0;
					while (num2 < res)
					{
						Color32 color = pixels[num];
						dst[i, num2] = TerrainMap.DecodeFloat32(color);
						num2++;
						num++;
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Invalid height texture: " + HeightTexture.name);
			}
		}
		else
		{
			res = terrain.terrainData.heightmapResolution;
			src = (dst = new float[res, res]);
		}
		Vector3 size = TerrainMeta.Size;
		float x = size.x;
		Vector3 size2 = TerrainMeta.Size;
		normY = x / size2.y / (float)res;
	}

	public void GenerateTextures()
	{
		Color32[] heights = new Color32[res * res];
		Parallel.For(0, res, delegate(int z)
		{
			for (int j = 0; j < res; j++)
			{
				float height = GetHeight01(j, z);
				heights[z * res + j] = TerrainMap.EncodeFloat32(height);
			}
		});
		HeightTexture = new Texture2D(res, res, TextureFormat.RGBA32, mipChain: false, linear: true);
		HeightTexture.name = "HeightTexture";
		HeightTexture.wrapMode = TextureWrapMode.Clamp;
		HeightTexture.SetPixels32(heights);
		int normalres = res - 1;
		float normalfac = 1f / (float)(normalres - 1);
		Color32[] normals = new Color32[normalres * normalres];
		Parallel.For(0, normalres, delegate(int z)
		{
			float normZ = (float)z * normalfac;
			for (int i = 0; i < normalres; i++)
			{
				float normX = (float)i * normalfac;
				Vector3 normal = GetNormal(normX, normZ);
				normals[z * normalres + i] = TerrainMap.EncodeNormal(normal);
			}
		});
		NormalTexture = new Texture2D(normalres, normalres, TextureFormat.RGBA32, mipChain: false, linear: true);
		NormalTexture.name = "NormalTexture";
		NormalTexture.wrapMode = TextureWrapMode.Clamp;
		NormalTexture.SetPixels32(normals);
	}

	public void ApplyTextures()
	{
		NormalTexture.Compress(highQuality: false);
		HeightTexture.Apply(updateMipmaps: true, makeNoLongerReadable: true);
		NormalTexture.Apply(updateMipmaps: true, makeNoLongerReadable: true);
	}

	public float GetHeight(Vector3 worldPos)
	{
		Vector3 position = TerrainMeta.Position;
		float y = position.y;
		float height = GetHeight01(worldPos);
		Vector3 size = TerrainMeta.Size;
		return y + height * size.y;
	}

	public float GetHeight(float normX, float normZ)
	{
		Vector3 position = TerrainMeta.Position;
		float y = position.y;
		float height = GetHeight01(normX, normZ);
		Vector3 size = TerrainMeta.Size;
		return y + height * size.y;
	}

	public float GetHeight(int x, int z)
	{
		Vector3 position = TerrainMeta.Position;
		float y = position.y;
		float height = GetHeight01(x, z);
		Vector3 size = TerrainMeta.Size;
		return y + height * size.y;
	}

	public float GetHeight01(Vector3 worldPos)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetHeight01(normX, normZ);
	}

	public float GetHeight01(float normX, float normZ)
	{
		int num = res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int num6 = Mathf.Min(num4 + 1, num);
		int num7 = Mathf.Min(num5 + 1, num);
		float from = Mathf.Lerp(src[num5, num4], src[num5, num6], num2 - (float)num4);
		float to = Mathf.Lerp(src[num7, num4], src[num7, num6], num2 - (float)num4);
		return Mathf.Lerp(from, to, num3 - (float)num5);
	}

	public float GetHeight01(int x, int z)
	{
		return src[z, x];
	}

	public Vector3 GetNormal(Vector3 worldPos)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetNormal(normX, normZ);
	}

	public Vector3 GetNormal(float normX, float normZ)
	{
		int num = res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int num6 = Mathf.Min(num4 + 1, num);
		int num7 = Mathf.Min(num5 + 1, num);
		float num8 = src[num5, num6] - src[num5, num4];
		float num9 = src[num7, num4] - src[num5, num4];
		return new Vector3(0f - num8, normY, 0f - num9).normalized;
	}

	public Vector3 GetNormal(int x, int z)
	{
		int max = res - 1;
		int num = Mathf.Clamp(x - 1, 0, max);
		int num2 = Mathf.Clamp(z - 1, 0, max);
		int num3 = Mathf.Clamp(x + 1, 0, max);
		int num4 = Mathf.Clamp(z + 1, 0, max);
		float num5 = (src[num2, num3] - src[num2, num]) * 0.5f;
		float num6 = (src[num4, num] - src[num2, num]) * 0.5f;
		return new Vector3(0f - num5, normY, 0f - num6).normalized;
	}

	public float GetSlope(Vector3 worldPos)
	{
		return Vector3.Angle(Vector3.up, GetNormal(worldPos));
	}

	public float GetSlope(float normX, float normZ)
	{
		return Vector3.Angle(Vector3.up, GetNormal(normX, normZ));
	}

	public float GetSlope(int x, int z)
	{
		return Vector3.Angle(Vector3.up, GetNormal(x, z));
	}

	public float GetSlope01(Vector3 worldPos)
	{
		return GetSlope(worldPos) * 0.0111111114f;
	}

	public float GetSlope01(float normX, float normZ)
	{
		return GetSlope(normX, normZ) * 0.0111111114f;
	}

	public float GetSlope01(int x, int z)
	{
		return GetSlope(x, z) * 0.0111111114f;
	}

	public void SetHeight(Vector3 worldPos, float height)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		SetHeight(normX, normZ, height);
	}

	public void SetHeight(float normX, float normZ, float height)
	{
		int x = Index(normX);
		int z = Index(normZ);
		SetHeight(x, z, height);
	}

	public void SetHeight(int x, int z, float height)
	{
		dst[z, x] = height;
	}

	public void SetHeight(int x, int z, float height, float opacity)
	{
		dst[z, x] = Mathf.Lerp(dst[z, x], height, opacity);
	}

	public void SetHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		float height = TerrainMeta.NormalizeY(worldPos.y);
		SetHeight(normX, normZ, height, opacity, radius, fade);
	}

	public void SetHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float height2 = Mathf.Lerp(dst[z, x], height, lerp * opacity);
				SetHeight(x, z, height2);
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}

	public void LowerHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		float height = TerrainMeta.NormalizeY(worldPos.y);
		LowerHeight(normX, normZ, height, opacity, radius, fade);
	}

	public void LowerHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float num = dst[z, x];
				if (num > height)
				{
					float height2 = Mathf.Lerp(dst[z, x], height, lerp * opacity);
					SetHeight(x, z, height2);
				}
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}

	public void RaiseHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		float height = TerrainMeta.NormalizeY(worldPos.y);
		RaiseHeight(normX, normZ, height, opacity, radius, fade);
	}

	public void RaiseHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float num = dst[z, x];
				if (num < height)
				{
					float height2 = Mathf.Lerp(dst[z, x], height, lerp * opacity);
					SetHeight(x, z, height2);
				}
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}

	public void AddHeight(Vector3 worldPos, float delta, float radius, float fade = 0f)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		AddHeight(normX, normZ, delta, radius, fade);
	}

	public void AddHeight(float normX, float normZ, float delta, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float height = Mathf.Clamp01(dst[z, x] + lerp * delta);
				SetHeight(x, z, height);
			}
		};
		ApplyFilter(normX, normZ, radius, fade, action);
	}
}
