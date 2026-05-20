// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainGenerator
using UnityEngine;

public class TerrainGenerator : SingletonComponent<TerrainGenerator>
{
	public TerrainConfig config;

	public float HeightMapRes = 0.25f;

	public float SplatMapRes = 0.25f;

	public float BaseMapRes = 0.01f;

	public uint EditorSize = 2000u;

	public GameObject CreateTerrain()
	{
		UnityEngine.Debug.Log("Generating terrain of size " + World.Size + " with seed " + World.Seed);
		TerrainData terrainData = new TerrainData();
		terrainData.baseMapResolution = Mathf.ClosestPowerOfTwo((int)((float)(double)World.Size * BaseMapRes));
		terrainData.heightmapResolution = Mathf.ClosestPowerOfTwo((int)((float)(double)World.Size * HeightMapRes)) + 1;
		terrainData.alphamapResolution = Mathf.ClosestPowerOfTwo((int)((float)(double)World.Size * SplatMapRes));
		terrainData.size = new Vector3((float)(double)World.Size, 1000f, (float)(double)World.Size);
		Terrain component = Terrain.CreateTerrainGameObject(terrainData).GetComponent<Terrain>();
		component.transform.position = base.transform.position + new Vector3((float)(0L - World.Size) * 0.5f, 0f, (float)(0L - World.Size) * 0.5f);
		component.castShadows = config.CastShadows;
		component.materialType = Terrain.MaterialType.Custom;
		component.materialTemplate = config.Material;
		component.gameObject.tag = base.gameObject.tag;
		component.gameObject.layer = base.gameObject.layer;
		TerrainCollider component2 = component.gameObject.GetComponent<TerrainCollider>();
		component2.sharedMaterial = config.GenericMaterial;
		TerrainMeta terrainMeta = component.gameObject.AddComponent<TerrainMeta>();
		component.gameObject.AddComponent<TerrainPhysics>();
		component.gameObject.AddComponent<TerrainColors>();
		component.gameObject.AddComponent<TerrainCollision>();
		component.gameObject.AddComponent<TerrainTreeBatch>();
		component.gameObject.AddComponent<TerrainBiomeMap>();
		component.gameObject.AddComponent<TerrainAlphaMap>();
		component.gameObject.AddComponent<TerrainHeightMap>();
		component.gameObject.AddComponent<TerrainSplatMap>();
		component.gameObject.AddComponent<TerrainTopologyMap>();
		component.gameObject.AddComponent<TerrainWaterMap>();
		component.gameObject.AddComponent<TerrainPath>();
		component.gameObject.AddComponent<TerrainQuality>();
		component.gameObject.AddComponent<TerrainTexturing>();
		terrainMeta.terrain = component;
		terrainMeta.config = config;
		UnityEngine.Object.DestroyImmediate(base.gameObject);
		return component.gameObject;
	}
}
