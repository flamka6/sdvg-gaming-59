// DecompilerFi decompiler from Assembly-CSharp.dll class: GenerateSplat
using UnityEngine;

public class GenerateSplat : ProceduralComponent, IProceduralPrePass
{
	public void PrePass(uint seed)
	{
		byte[,,] map = TerrainMeta.SplatMap.dst;
		int res = TerrainMeta.SplatMap.res;
		TerrainTopologyMap topomap = TerrainMeta.TopologyMap;
		TerrainBiomeMap biomemap = TerrainMeta.BiomeMap;
		TerrainHeightMap heightmap = TerrainMeta.HeightMap;
		float noiseX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float noiseZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float normfac = 1f / (float)(res - 1);
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float normX = (float)i * normfac;
				float normZ = (float)z * normfac;
				float num = TerrainMeta.DenormalizeX(normX);
				float num2 = TerrainMeta.DenormalizeZ(normZ);
				float height = heightmap.GetHeight01(normX, normZ);
				float slope = heightmap.GetSlope(normX, normZ);
				float biome = biomemap.GetBiome(normX, normZ, 8);
				float biome2 = biomemap.GetBiome(normX, normZ, 4);
				float biome3 = biomemap.GetBiome(normX, normZ, 2);
				float biome4 = biomemap.GetBiome(normX, normZ, 1);
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				float num8 = 0f;
				float num9 = 0f;
				float num10 = 0f;
				float num11 = Mathf.InverseLerp(0.505f, 0.504f, height);
				float num12 = Mathf.Clamp01(Noise.Billow(num + noiseX, num2 + noiseZ, 4, 0.05000000074505806, 0.5));
				float num13 = Mathf.InverseLerp(35f, 40f, slope);
				num4 += num11 * num13;
				num9 += num11 * (1f - num13) * num12;
				num6 += num11 * (1f - num13) * (1f - num12);
				num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				if (biome > 0f)
				{
					float num14 = (1f - num3) * biome;
					float num15 = Mathf.Clamp01(Noise.Billow(num + noiseX, num2 + noiseZ, 4, 0.0099999997764825821, 0.5));
					float num16 = num15 * Mathf.InverseLerp(45f, 50f, slope);
					num4 += num14 * num16;
					num10 += num14 * (1f - num16);
					num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				}
				if (topomap.GetTopology(normX, normZ, 32))
				{
					float num17 = 1f - num3;
					float num18 = Mathf.Clamp01(Noise.Billow(num + noiseX, num2 + noiseZ, 4, 0.05000000074505806, 0.75));
					num5 += num17 * num18;
					num8 += num17 * (1f - num18);
					num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				}
				if (biome2 > 0f)
				{
					float num19 = (1f - num3) * biome2;
					float num20 = Mathf.Clamp01(Noise.Billow(num + noiseX, num2 + noiseZ, 4, 0.05000000074505806, 0.75));
					float num21 = Mathf.InverseLerp(45f, 50f, slope);
					num4 += num19 * num21;
					num5 += num19 * (1f - num21) * num20;
					num7 += num19 * (1f - num21) * (1f - num20);
					num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				}
				if (biome3 > 0f)
				{
					float num22 = (1f - num3) * biome3;
					float num23 = Mathf.InverseLerp(45f, 50f, slope);
					num4 += num22 * num23;
					num5 += num22 * (1f - num23);
					num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				}
				if (biome4 > 0f)
				{
					float num24 = (1f - num3) * biome4;
					float num25 = Mathf.Clamp01(Noise.Billow(num + noiseX, num2 + noiseZ, 4, 0.05000000074505806, 0.5));
					float num26 = Mathf.InverseLerp(45f, 50f, slope);
					num4 += num24 * num26;
					num7 += num24 * (1f - num26) * num25;
					num6 += num24 * (1f - num26) * (1f - num25);
					num3 = num4 + num5 + num6 + num7 + num8 + num9 + num10;
				}
				map[z, i, 3] = TerrainMap.Float2Byte(num4);
				map[z, i, 4] = TerrainMap.Float2Byte(num5);
				map[z, i, 2] = TerrainMap.Float2Byte(num6);
				map[z, i, 0] = TerrainMap.Float2Byte(num7);
				map[z, i, 5] = TerrainMap.Float2Byte(num8);
				map[z, i, 6] = TerrainMap.Float2Byte(num9);
				map[z, i, 1] = TerrainMap.Float2Byte(num10);
			}
		});
	}
}
