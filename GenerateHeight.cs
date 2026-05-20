// DecompilerFi decompiler from Assembly-CSharp.dll class: GenerateHeight
using UnityEngine;

public class GenerateHeight : ProceduralComponent, IProceduralPrePass
{
	private NoiseParameters Shape = new NoiseParameters(6, 0.5f, 0.5f, 0f);

	private NoiseParameters Base = new NoiseParameters(6, 0.3f, 1f, 0f);

	private NoiseParameters Lake = new NoiseParameters(6, 0.5f, 0.5f, 0f);

	private NoiseParameters Dune = new NoiseParameters(8, 1f, 0.03f, 0.02f);

	private NoiseParameters Plain = new NoiseParameters(8, 1f, 0.03f, 0.01f);

	private NoiseParameters Hill = new NoiseParameters(8, 0.8f, 0.1f, 0f);

	private NoiseParameters Mountain = new NoiseParameters(8, 0.8f, 0.1f, 0f);

	public void PrePass(uint seed)
	{
		int res = TerrainMeta.HeightMap.res;
		float[,] map = TerrainMeta.HeightMap.dst;
		Vector3 size = TerrainMeta.Size;
		Vector3 lowestPoint = Vector3.zero;
		Vector3 highestPoint = Vector3.zero;
		float terrainFalloff = 500f / (0.5f * size.x);
		float terrainPadding = 10f / (0.5f * size.x);
		float num = SeedRandom.Range(ref seed, 0.0009f, 0.0011f);
		float shapeX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float shapeZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int shapeO = Shape.Octaves;
		float shapeK = 0f - Shape.Cutoff;
		float shapeF = Shape.Frequency * num;
		float shapeA = Shape.Amplitude * terrainFalloff;
		float baseX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float baseZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int baseO = Base.Octaves;
		float baseK = 0f - Base.Cutoff;
		float baseF = Base.Frequency * num;
		float baseA = Base.Amplitude;
		float lakeX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float lakeZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int lakeO = Lake.Octaves;
		float lakeK = 0f - Lake.Cutoff;
		float lakeF = Lake.Frequency * num;
		float lakeA = Lake.Amplitude;
		float duneX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float duneZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int duneO = Dune.Octaves;
		float duneK = 0f - Dune.Cutoff;
		float duneF = Dune.Frequency * num;
		float duneA = Dune.Amplitude;
		float hillX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float hillZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int hillO = Hill.Octaves;
		float hillK = 0f - Hill.Cutoff;
		float hillF = Hill.Frequency * num;
		float hillA = Hill.Amplitude;
		float mountX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float mountZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int mountO = Mountain.Octaves;
		float mountK = 0f - Mountain.Cutoff;
		float mountF = Mountain.Frequency * num;
		float mountA = Mountain.Amplitude;
		float plainX = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float plainZ = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int plainO = Plain.Octaves;
		float plainK = 0f - Plain.Cutoff;
		float plainF = Plain.Frequency * num;
		float plainA = Plain.Amplitude;
		float normfac = 1f / (float)(res - 1);
		Parallel.For(0, res, delegate(int z)
		{
			for (int i = 0; i < res; i++)
			{
				float num2 = ((float)i + Noise.Simplex1D((float)i * 0.001f) * 0.25f) * normfac;
				float num3 = ((float)z + Noise.Simplex1D((float)z * 0.001f) * 0.25f) * normfac;
				float num4 = num2 * size.x;
				float num5 = num3 * size.z;
				float num6 = num2 * 2f - 1f;
				float num7 = num3 * 2f - 1f;
				float a = (num6 * num6 + num7 * num7) * 0.75f;
				float b = Mathf.Max(Mathf.Abs(num6), Mathf.Abs(num7));
				float num8 = shapeK + Noise.Sharp(shapeX + num4, shapeZ + num5, shapeO, shapeF, shapeA);
				float value = Mathf.Max(a, b) + num8;
				float num9 = Mathf.InverseLerp(1f - terrainPadding - terrainFalloff, 1f - terrainPadding, value);
				float num10 = Mathx.Above(num3, 0.7f);
				float num11 = Mathx.Below(num3, 0.3f);
				float num12 = 1f - num10 - num11;
				float num13 = 0.25f;
				if (num9 < 1f)
				{
					float num14 = baseK + Noise.Jordan(baseX + num4, baseZ + num5, baseO, baseF, baseA);
					if (num14 > 0f)
					{
						num13 += num14;
					}
				}
				float num15 = lakeK + Noise.Turbulence(lakeX + num4, lakeZ + num5, lakeO, lakeF, lakeA);
				if (num15 > 0f)
				{
					num13 -= num15;
				}
				num13 *= 1f - num9;
				float num16 = Mathf.SmoothStep(0.495f, 0.4f, num9);
				if (num13 < 0.1f)
				{
					float num17 = Mathf.InverseLerp(0f, 0.1f, num13);
					map[z, i] = num16 + 0.005f * num17;
				}
				else
				{
					num16 += 0.005f;
					if (num13 < 0.15f)
					{
						float num18 = Mathf.InverseLerp(0.1f, 0.15f, num13);
						map[z, i] = num16 + 0.005f * num18;
					}
					else
					{
						num16 += 0.005f;
						float num19 = 0f;
						float num20 = 0f;
						float to = 0f;
						if (num11 > 0f)
						{
							float num21 = duneK + Noise.Ridge(duneX + num4, duneZ + num5, duneO, duneF, duneA);
							if (num21 > 0f)
							{
								num20 += num21 * num11;
							}
						}
						if (num10 + num12 > 0f)
						{
							float num22 = plainK + Noise.Billow(plainX + num4, plainZ + num5, plainO, plainF, plainA);
							if (num22 > 0f)
							{
								num20 += num22 * (num10 + num12);
							}
						}
						if (num10 + num12 > 0f)
						{
							float num23 = hillK + Noise.TurbulenceIQ(hillX + num4, hillZ + num5, hillO, hillF, hillA);
							if (num23 > 0f)
							{
								num19 += num23 * (num10 + num12);
							}
						}
						if (num10 + num12 > 0f)
						{
							float num24 = mountK + Noise.RidgeWarp(mountX + num4, mountZ + num5, mountO, mountF, mountA);
							if (num24 > 0f)
							{
								to = num24 * (num10 + num12);
							}
						}
						float t = Mathf.InverseLerp(0.15f, 0.25f, num13);
						float t2 = Mathf.InverseLerp(0.35f, 0.75f, num13);
						num20 = Mathf.SmoothStep(0f, num20, t);
						num19 = Mathf.SmoothStep(0f, num19, t);
						to = Mathf.SmoothStep(0f, to, t2);
						num16 += Mathf.Max(Mathf.Max(num20, num19), to);
						map[z, i] = num16;
						if (num16 < lowestPoint.y)
						{
							lowestPoint = new Vector3(num2, num16, num3);
						}
						if (num16 > highestPoint.y)
						{
							highestPoint = new Vector3(num2, num16, num3);
						}
					}
				}
			}
		});
		TerrainMeta.LowestPoint = TerrainMeta.Denormalize(lowestPoint);
		TerrainMeta.HighestPoint = TerrainMeta.Denormalize(highestPoint);
	}
}
