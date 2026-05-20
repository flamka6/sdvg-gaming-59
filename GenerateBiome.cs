// DecompilerFi decompiler from Assembly-CSharp.dll class: GenerateBiome
using UnityEngine;

public class GenerateBiome : ProceduralComponent, IProceduralPrePass
{
	public void PrePass(uint seed)
	{
		int res = TerrainMeta.BiomeMap.res;
		byte[,,] map = TerrainMeta.BiomeMap.dst;
		TerrainHeightMap heightmap = TerrainMeta.HeightMap;
		float noiseX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float noiseZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float normfac = 1f / (float)(res - 1);
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float normX = (float)i * normfac;
				float num = (float)z * normfac;
				float num2 = TerrainMeta.DenormalizeX(normX);
				float num3 = TerrainMeta.DenormalizeZ(num);
				float height = heightmap.GetHeight01(normX, num);
				float num4 = num - 0.1f;
				float num5 = 3f * Mathf.Clamp01(height - 0.5f);
				float num6 = Noise.Turbulence(num2 + noiseX, num3 + noiseZ, 6, 0.0099999997764825821, 0.05000000074505806);
				float num7 = Mathf.Clamp01(num4 + num5 + num6);
				if (num7 <= 0.350000024f)
				{
					float num8 = Mathf.InverseLerp(0.350000024f, 0.25f, num7);
					map[z, i, 0] = TerrainMap.Float2Byte(num8);
					map[z, i, 1] = TerrainMap.Float2Byte(1f - num8);
				}
				else if (num7 <= 0.650000036f)
				{
					float num9 = Mathf.InverseLerp(0.650000036f, 0.55f, num7);
					map[z, i, 1] = TerrainMap.Float2Byte(num9);
					map[z, i, 2] = TerrainMap.Float2Byte(1f - num9);
				}
				else
				{
					float num10 = Mathf.InverseLerp(0.75f, 0.65f, num7);
					map[z, i, 2] = TerrainMap.Float2Byte(num10);
					map[z, i, 3] = TerrainMap.Float2Byte(1f - num10);
				}
			}
		});
	}
}
