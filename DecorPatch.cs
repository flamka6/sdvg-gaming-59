// DecompilerFi decompiler from Assembly-CSharp.dll class: DecorPatch
using System.Collections.Generic;
using UnityEngine;

public class DecorPatch : MonoBehaviour
{
	private class DecorInfo
	{
		private List<GameObject> objects = new List<GameObject>();

		public void Clear()
		{
			foreach (GameObject @object in objects)
			{
				UnityEngine.Object.Destroy(@object);
			}
			objects.Clear();
		}

		public void Add(GameObject go)
		{
			objects.Add(go);
		}
	}

	private bool initialized;

	private float LOD;

	private float shift;

	private float extent;

	private Vector3 offset;

	private DecorSpawn decorSpawn;

	private DecorInfo spawns = new DecorInfo();

	public static DecorPatch CreateNew(DecorSpawn decorSpawn, int i, int j)
	{
		int patchSize = decorSpawn.PatchSize;
		int patchCount = decorSpawn.PatchCount;
		float num = (float)(patchSize - patchCount * patchSize) / 2f;
		GameObject gameObject = new GameObject();
		gameObject.SetHierarchyGroup("Decor (Dynamic Patches)");
		gameObject.name = "Decor " + decorSpawn.ResourceFolder + " Patch (" + i + ", " + j + ")";
		DecorPatch decorPatch = gameObject.AddComponent<DecorPatch>();
		decorPatch.decorSpawn = decorSpawn;
		decorPatch.shift = patchCount * patchSize;
		decorPatch.extent = (float)patchSize * 0.5f;
		decorPatch.offset = new Vector3(num + (float)(i * patchSize), 0f, num + (float)(j * patchSize));
		return decorPatch;
	}

	public bool Shift()
	{
		Vector3 position = decorSpawn.Anchor.position;
		Vector3 vector = position - offset;
		float x = (float)Mathf.RoundToInt(vector.x / shift) * shift;
		float z = (float)Mathf.RoundToInt(vector.z / shift) * shift;
		Vector3 position2 = base.transform.position;
		Vector3 vector2 = offset + new Vector3(x, 0f, z);
		base.transform.position = vector2;
		Vector3 lhs = vector2;
		float lOD = LOD;
		float num = LOD = ((!decorSpawn.LOD) ? 1f : Mathf.Clamp01(decor.quality / 100f));
		if (!initialized)
		{
			return initialized = true;
		}
		if (lOD != num)
		{
			return true;
		}
		return lhs != position2;
	}

	public void Spawn()
	{
		spawns.Clear();
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		Vector3 position = TerrainMeta.Position;
		Vector3 size = TerrainMeta.Size;
		int clusterSizeMin = decorSpawn.ClusterSizeMin;
		int max = decorSpawn.ClusterSizeMax + 1;
		float clusterRadius = decorSpawn.ClusterRadius;
		int num = decorSpawn.ObjectsPerPatch;
		float objectCutoff = decorSpawn.ObjectCutoff;
		float objectTapering = decorSpawn.ObjectTapering;
		Vector3 position2 = base.transform.position;
		float min = position2.x - extent;
		Vector3 position3 = base.transform.position;
		float min2 = position3.z - extent;
		Vector3 position4 = base.transform.position;
		float max2 = position4.x + extent;
		Vector3 position5 = base.transform.position;
		float max3 = position5.z + extent;
		uint seed = base.transform.position.Seed(decorSpawn.Seed);
		while (num > 0)
		{
			float num2 = SeedRandom.Range(ref seed, min, max2);
			float num3 = SeedRandom.Range(ref seed, min2, max3);
			int num4 = SeedRandom.Range(ref seed, clusterSizeMin, max);
			for (int i = 0; i < num4; i++)
			{
				float num5 = SeedRandom.Value(ref seed);
				float num6 = SeedRandom.Range(ref seed, objectCutoff, objectTapering);
				float num7 = num2 + SeedRandom.Range(ref seed, 0f - clusterRadius, clusterRadius);
				float num8 = num3 + SeedRandom.Range(ref seed, 0f - clusterRadius, clusterRadius);
				Prefab random = decorSpawn.Prefabs.GetRandom(ref seed);
				if (LOD < num5 || num7 < position.x || num7 > position.x + size.x || num8 < position.z || num8 > position.z + size.z)
				{
					continue;
				}
				float normX = (num7 - position.x) / size.x;
				float normZ = (num8 - position.z) / size.z;
				float factor = decorSpawn.Filter.GetFactor(normX, normZ);
				if (!(factor * factor < num6))
				{
					float height = heightMap.GetHeight(normX, normZ);
					Vector3 pos = new Vector3(num7, height, num8);
					Quaternion rot = random.Object.transform.rotation;
					Vector3 scale = random.Object.transform.localScale;
					random.ApplyDecorComponents(ref pos, ref rot, ref scale);
					GameObject gameObject = random.Spawn(pos, rot, scale);
					if ((bool)gameObject)
					{
						spawns.Add(gameObject);
					}
				}
			}
			num -= num4;
		}
	}

	protected void OnDisable()
	{
		spawns.Clear();
	}
}
