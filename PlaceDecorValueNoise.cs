// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceDecorValueNoise
using UnityEngine;

public class PlaceDecorValueNoise : ProceduralComponent, IProceduralPrePass
{
	public SpawnFilter Filter;

	public string ResourceFolder = string.Empty;

	public float ObjectDensity = 100f;

	private NoiseParameters Cluster = new NoiseParameters(2, 0.5f, 1f, 0f);

	public void PrePass(uint seed)
	{
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Prefab[] array = Prefab.Load("autospawn/" + ResourceFolder);
		if (array == null || array.Length == 0)
		{
			return;
		}
		Vector3 position = TerrainMeta.Position;
		Vector3 size = TerrainMeta.Size;
		int num = Mathf.RoundToInt(ObjectDensity * size.x * size.z * 1E-06f);
		float x = position.x;
		float z = position.z;
		float max = position.x + size.x;
		float max2 = position.z + size.z;
		float num2 = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		float num3 = SeedRandom.Range(ref seed, -1E+09f, 1E+09f);
		int octaves = Cluster.Octaves;
		float num4 = 0f - Cluster.Cutoff;
		float num5 = Cluster.Frequency * 0.01f;
		float amplitude = Cluster.Amplitude;
		for (int i = 0; i < num; i++)
		{
			float num6 = SeedRandom.Range(ref seed, x, max);
			float num7 = SeedRandom.Range(ref seed, z, max2);
			float normX = TerrainMeta.NormalizeX(num6);
			float normZ = TerrainMeta.NormalizeZ(num7);
			float factor = Filter.GetFactor(normX, normZ);
			if (factor <= 0f)
			{
				continue;
			}
			float num8 = SeedRandom.Value(ref seed);
			float num9 = num4 + Noise.Turbulence(num2 + num6, num3 + num7, octaves, num5, amplitude);
			if (!(num9 * factor * factor < num8))
			{
				float height = heightMap.GetHeight(normX, normZ);
				Prefab random = array.GetRandom(ref seed);
				Vector3 pos = new Vector3(num6, height, num7);
				Quaternion rot = random.Object.transform.localRotation;
				Vector3 scale = random.Object.transform.localScale;
				random.ApplyDecorComponents(ref pos, ref rot, ref scale);
				if (random.ApplyTerrainAnchors(ref pos, rot, scale))
				{
					random.ApplyTerrainModifiers(pos, rot, scale);
					GameObject gameObject = random.Spawn(pos, rot, scale);
				}
			}
		}
	}
}
