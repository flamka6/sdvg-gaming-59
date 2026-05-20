// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceMonuments
using System.Collections.Generic;
using UnityEngine;

public class PlaceMonuments : ProceduralComponent, IProceduralPrePass
{
	public SpawnFilter Filter;

	public string ResourceFolder = string.Empty;

	public int Attempts = 1000;

	public int Distance = 500;

	private List<GameObject> spawns = new List<GameObject>();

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
		Prefab[] array2 = array;
		foreach (Prefab prefab in array2)
		{
			for (int j = 0; j < Attempts; j++)
			{
				float num = SeedRandom.Value(ref seed);
				float num2 = SeedRandom.Value(ref seed);
				float num3 = SeedRandom.Range(ref seed, 0f, 1f);
				float factor = Filter.GetFactor(num, num2);
				if (factor * factor < num3)
				{
					continue;
				}
				float height = heightMap.GetHeight(num, num2);
				float x = position.x + num * size.x;
				float z = position.z + num2 * size.z;
				Vector3 pos = new Vector3(x, height, z);
				Quaternion rot = prefab.Object.transform.localRotation;
				Vector3 scale = prefab.Object.transform.localScale;
				if (CheckRadius(pos, Distance))
				{
					continue;
				}
				prefab.ApplyDecorComponents(ref pos, ref rot, ref scale);
				if (prefab.ApplyTerrainAnchors(ref pos, rot, scale))
				{
					prefab.ApplyTerrainModifiers(pos, rot, scale);
					GameObject gameObject = prefab.Spawn(pos, rot, scale);
					if ((bool)gameObject)
					{
						spawns.Add(gameObject);
						break;
					}
				}
			}
		}
	}

	private bool CheckRadius(Vector3 pos, float radius)
	{
		float num = radius * radius;
		foreach (GameObject spawn in spawns)
		{
			float sqrMagnitude = (spawn.transform.position - pos).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				return true;
			}
		}
		return false;
	}
}
