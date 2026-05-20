// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceDecorUniform
using UnityEngine;

public class PlaceDecorUniform : ProceduralComponent, IProceduralPrePass
{
	public SpawnFilter Filter;

	public string ResourceFolder = string.Empty;

	public float ObjectDistance = 10f;

	public float ObjectDithering = 5f;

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
		float x = position.x;
		float z = position.z;
		float num = position.x + size.x;
		float num2 = position.z + size.z;
		for (float num3 = z; num3 < num2; num3 += ObjectDistance)
		{
			for (float num4 = x; num4 < num; num4 += ObjectDistance)
			{
				float x2 = num4 + SeedRandom.Range(ref seed, 0f - ObjectDithering, ObjectDithering);
				float z2 = num3 + SeedRandom.Range(ref seed, 0f - ObjectDithering, ObjectDithering);
				float normX = TerrainMeta.NormalizeX(x2);
				float normZ = TerrainMeta.NormalizeZ(z2);
				float num5 = SeedRandom.Value(ref seed);
				float factor = Filter.GetFactor(normX, normZ);
				if (!(factor * factor < num5))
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
}
