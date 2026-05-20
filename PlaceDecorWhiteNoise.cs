// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceDecorWhiteNoise
using UnityEngine;

public class PlaceDecorWhiteNoise : ProceduralComponent, IProceduralPrePass
{
	public SpawnFilter Filter;

	public string ResourceFolder = string.Empty;

	public float ObjectDensity = 100f;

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
		for (int i = 0; i < num; i++)
		{
			float x2 = SeedRandom.Range(ref seed, x, max);
			float z2 = SeedRandom.Range(ref seed, z, max2);
			float normX = TerrainMeta.NormalizeX(x2);
			float normZ = TerrainMeta.NormalizeZ(z2);
			float num2 = SeedRandom.Value(ref seed);
			float factor = Filter.GetFactor(normX, normZ);
			if (!(factor * factor < num2))
			{
				float height = heightMap.GetHeight(normX, normZ);
				Prefab random = array.GetRandom(ref seed);
				Vector3 pos = new Vector3(x2, height, z2);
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
