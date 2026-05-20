// DecompilerFi decompiler from Assembly-CSharp.dll class: GenerateTopology
using UnityEngine;

public class GenerateTopology : ProceduralComponent, IProceduralPrePass
{
	public void PrePass(uint seed)
	{
		int res = TerrainMeta.TopologyMap.res;
		int[,] map = TerrainMeta.TopologyMap.dst;
		TerrainBiomeMap biomemap = TerrainMeta.BiomeMap;
		TerrainHeightMap heightmap = TerrainMeta.HeightMap;
		float noiseX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float noiseZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float normfac = 1f / (float)(res - 1);
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float num = (float)i * normfac;
				float num2 = (float)z * normfac;
				float height = heightmap.GetHeight01(num, num2);
				float slope = heightmap.GetSlope(num, num2);
				int num3 = 0;
				if (height < 0.5f)
				{
					num3 |= 0x10000;
					float num4 = num * 2f - 1f;
					float num5 = num2 * 2f - 1f;
					float a = (num4 * num4 + num5 * num5) * 0.75f;
					float b = Mathf.Max(Mathf.Abs(num4), Mathf.Abs(num5));
					if (Mathf.Max(a, b) > 0.9f)
					{
						num3 |= 0x40000;
					}
				}
				else if (height < 0.505f)
				{
					num3 |= 0x10;
				}
				else if (height > 0.6f)
				{
					num3 |= 4;
				}
				else
				{
					switch (biomemap.GetBiomeMaxIndex(num, num2))
					{
					case 0:
					{
						float num8 = Noise.Billow((float)(i / 2) + noiseX, (float)z + noiseZ, 6, 0.0060000000521540642);
						num3 |= ((!(num8 > 1f)) ? 1 : 32);
						break;
					}
					case 3:
					{
						float num7 = Noise.Billow((float)(i / 2) + noiseX, (float)z + noiseZ, 6, 0.0030000000260770321);
						num3 |= ((!(num7 > 0.75f)) ? 1 : 32);
						break;
					}
					default:
					{
						float num6 = Noise.Billow((float)(i / 2) + noiseX, (float)z + noiseZ, 6, 0.0030000000260770321);
						num3 |= ((!(num6 > 0.75f)) ? 1 : 32);
						break;
					}
					}
				}
				if ((num3 & 0x30198) != 0)
				{
					if (slope > 35f)
					{
						num3 |= 2;
					}
				}
				else if (slope > 45f)
				{
					num3 |= 2;
				}
				map[z, i] = num3;
			}
		});
		ImageProcessing.FloodFill2D(0, 0, map, 65536, (int v) => (v & -65537) | 0x80);
		ImageProcessing.Dilate2D(map, map, 24, 33, 2, (int s, int d) => d | 8);
		ImageProcessing.Dilate2D(map, map, 41, 16, 2, (int s, int d) => d | 8);
		ImageProcessing.Dilate2D(map, map, 384, 16, 4, (int s, int d) => d | 0x100);
		ImageProcessing.Dilate2D(map, map, 272, 128, 4, (int s, int d) => d | 0x100);
		ImageProcessing.Dilate2D(map, map, 196608, 16, 4, (int s, int d) => d | 0x20000);
		ImageProcessing.Dilate2D(map, map, 131088, 65536, 4, (int s, int d) => d | 0x20000);
		ImageProcessing.Dilate2D(map, map, 96, 1, 4, (int s, int d) => d | 0x40);
	}
}
