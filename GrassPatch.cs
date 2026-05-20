// DecompilerFi decompiler from Assembly-CSharp.dll class: GrassPatch
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class GrassPatch : MonoBehaviour
{
	public bool ForceRefresh = true;

	private GrassSpawn grassSpawn;

	private MeshFilter meshFilter;

	private MeshRenderer meshRenderer;

	private bool refreshInProgress;

	private float LOD;

	private float shift;

	private float maxdist;

	private Vector3 offset;

	public static GrassPatch CreateNew(GrassSpawn grassSpawn, int i, int j)
	{
		float num = grassSpawn.PatchSize;
		float num2 = grassSpawn.PatchCount * grassSpawn.PatchSize;
		float num3 = (0f - num2) / 2f;
		float num4 = (float)(-grassSpawn.PatchSize) / 2f;
		GameObject gameObject = new GameObject();
		gameObject.layer = grassSpawn.gameObject.layer;
		gameObject.SetHierarchyGroup("Grass Patches");
		gameObject.name = "Grass " + grassSpawn.Material.name + " Patch (" + i + ", " + j + ")";
		GrassPatch grassPatch = gameObject.AddComponent<GrassPatch>();
		grassPatch.meshFilter = gameObject.AddComponent<MeshFilter>();
		grassPatch.meshRenderer = gameObject.AddComponent<MeshRenderer>();
		grassPatch.meshRenderer.sharedMaterial = grassSpawn.Material;
		grassPatch.meshRenderer.receiveShadows = grassSpawn.ReceiveShadows;
		grassPatch.meshRenderer.shadowCastingMode = (grassSpawn.CastShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off);
		grassPatch.grassSpawn = grassSpawn;
		grassPatch.offset = new Vector3(num4 + num3 + (float)i * num, 0f, num4 + num3 + (float)j * num);
		grassPatch.shift = num2;
		grassPatch.maxdist = 0f - num3;
		return grassPatch;
	}

	public bool Shift()
	{
		Vector3 position = grassSpawn.Anchor.position;
		Vector3 vector = position - offset;
		float x = (float)Mathf.RoundToInt(vector.x / shift) * shift;
		float z = (float)Mathf.RoundToInt(vector.z / shift) * shift;
		Vector3 position2 = base.transform.position;
		Vector3 vector2 = offset + new Vector3(x, 0f, z);
		base.transform.position = vector2;
		Vector3 vector3 = vector2;
		float num = (position - vector3).SqrMagnitude2D();
		float num2 = num / (maxdist * maxdist);
		float num3 = Mathf.Lerp(0.1f, 1f, grass.quality / 100f);
		float lOD = LOD;
		float num4 = LOD = Mathf.Clamp01((float)Mathf.RoundToInt((1f - num2) * num3 * 5f) / 5f);
		if (LOD <= 0f)
		{
			ForceRefresh = false;
			meshRenderer.enabled = false;
			return false;
		}
		bool flag = vector3 != position2;
		bool flag2 = num4 != lOD || ForceRefresh;
		ForceRefresh = false;
		MeshRenderer obj = meshRenderer;
		obj.enabled = (obj.enabled && !flag);
		return flag || flag2;
	}

	public void Spawn()
	{
		IEnumerator enumerator = Spawn(async: false);
		enumerator.MoveNext();
	}

	public IEnumerator SpawnAsync()
	{
		return Spawn(async: true);
	}

	private IEnumerator Spawn(bool async)
	{
		refreshInProgress = true;
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		TerrainColors color2 = TerrainMeta.Colors;
		Vector3 position5 = TerrainMeta.Position;
		Vector3 size = TerrainMeta.Size;
		Vector3 patchpos = base.transform.position;
		patchpos.Seed();
		GrassMesh[] types = grassSpawn.Types;
		int meshCount = grassSpawn.MeshCount;
		float meshTapering = grassSpawn.MeshTapering;
		float meshScaling = grassSpawn.MeshScaling;
		float meshCutoff = grassSpawn.MeshCutoff;
		float num7 = 1f / (float)types.Length;
		float dist = (float)grassSpawn.PatchSize / 2f;
		Vector3 position = base.transform.position;
		float num8 = position.x - dist;
		Vector3 position2 = base.transform.position;
		float num9 = position2.z - dist;
		Vector3 position3 = base.transform.position;
		float num10 = position3.x + dist;
		Vector3 position4 = base.transform.position;
		float num11 = position4.z + dist;
		GrassMeshInfo res = (!async) ? grassSpawn.MainMeshInfo : grassSpawn.ThreadMeshInfo;
		float scaling = meshScaling;
		float texwidth = num7;
		float cutoff = meshCutoff;
		float tapering = meshTapering;
		Vector3 terpos = position5;
		Vector3 tersize = size;
		uint seed = (uint)patchpos.GetHashCode();
		Action buildMesh = delegate
		{
			for (int i = 0; i < meshCount; i++)
			{
				float num = SeedRandom.Value(seed);
				float num2 = SeedRandom.Range(seed, (int)cutoff, (int)tapering);
				float num3 = SeedRandom.Range(seed, (int)num8, (int)num10);
				float num4 = SeedRandom.Range(seed, (int)num9, (int)num11);
				if (!(LOD < num))
				{
					float normX = (num3 - terpos.x) / tersize.x;
					float normZ = (num4 - terpos.z) / tersize.z;
					int num5 = 0;
					GrassMesh grassMesh = types[0];
					float num6 = grassMesh.GetFactor(normX, normZ);
					for (int j = 1; j < types.Length; j++)
					{
						GrassMesh grassMesh2 = types[j];
						float factor = grassMesh2.GetFactor(normX, normZ);
						if (factor > num6)
						{
							num5 = j;
							grassMesh = grassMesh2;
							num6 = factor;
						}
					}
					if (!(num6 < num2))
					{
						float height = heightMap.GetHeight(normX, normZ);
						Vector3 a = new Vector3(num3, height, num4);
						float scale = Mathf.Lerp(scaling, 1f, num6);
						Vector3 normal = heightMap.GetNormal(normX, normZ);
						Color color = color2.GetColor(normX, normZ);
						grassMesh.Add(uv: new Rect((float)num5 * texwidth, 0f, texwidth, 1f), pos: a - patchpos, scale: scale, lod: LOD, normal: normal, color: color, res: res);
					}
				}
			}
		};
		if (async)
		{
			yield return StartCoroutine(Parallel.Coroutine(buildMesh));
			if (!refreshInProgress)
			{
				res.Clear();
				yield break;
			}
		}
		else
		{
			buildMesh();
		}
		if ((bool)meshFilter.sharedMesh)
		{
			meshFilter.sharedMesh.Clear();
			meshFilter.sharedMesh.vertices = res.vertices.ToArray();
			meshFilter.sharedMesh.normals = res.normals.ToArray();
			meshFilter.sharedMesh.triangles = res.triangles.ToArray();
			meshFilter.sharedMesh.uv = res.uv.ToArray();
			meshFilter.sharedMesh.colors = res.colors.ToArray();
		}
		else
		{
			meshFilter.sharedMesh = new Mesh
			{
				vertices = res.vertices.ToArray(),
				normals = res.normals.ToArray(),
				triangles = res.triangles.ToArray(),
				uv = res.uv.ToArray(),
				colors = res.colors.ToArray()
			};
			meshFilter.sharedMesh.MarkDynamic();
			meshFilter.sharedMesh.name = "GrassPatch";
		}
		meshRenderer.enabled = (res.vertices.Count > 0);
		res.Clear();
		refreshInProgress = false;
	}

	protected void OnDisable()
	{
		if ((bool)meshFilter && (bool)meshFilter.sharedMesh)
		{
			UnityEngine.Object.Destroy(meshFilter.sharedMesh);
		}
	}
}
