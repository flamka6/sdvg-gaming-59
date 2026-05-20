// DecompilerFi decompiler from Assembly-CSharp.dll class: PlaceRivers
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlaceRivers : ProceduralComponent, IProceduralPrePass, IProceduralFinalPass
{
	public PathList.SideObject[] RiversideObjects;

	public PathList.PathObject[] RiverObjects;

	public PathList.SourceObject SourceObjects;

	public Material RiverMaterial;

	public PhysicMaterial RiverPhysicMaterial;

	private List<PathList> rivers = new List<PathList>();

	public void PrePass(uint seed)
	{
		TerrainHeightMap heightMap = TerrainMeta.HeightMap;
		TerrainSplatMap splatMap = TerrainMeta.SplatMap;
		TerrainTopologyMap topologyMap = TerrainMeta.TopologyMap;
		float num = TerrainMeta.DenormalizeY(0.5f);
		float num2 = TerrainMeta.DenormalizeY(0.5f);
		float num3 = TerrainMeta.DenormalizeY(0.6f);
		Vector3 size = TerrainMeta.Size;
		float num4 = 40f * size.x;
		Vector3 size2 = TerrainMeta.Size;
		int num5 = Mathf.RoundToInt(num4 * size2.z * 1E-06f);
		int num6 = Mathf.NextPowerOfTwo((int)((float)(double)World.Size / 8f));
		bool[,] array = new bool[num6, num6];
		bool[,] array2 = new bool[num6, num6];
		for (int i = 0; i < num5; i++)
		{
			Vector3 position = TerrainMeta.Position;
			float x = position.x;
			Vector3 position2 = TerrainMeta.Position;
			float x2 = position2.x;
			Vector3 size3 = TerrainMeta.Size;
			float x3 = SeedRandom.Range(ref seed, x, x2 + size3.x);
			Vector3 position3 = TerrainMeta.Position;
			float z = position3.z;
			Vector3 position4 = TerrainMeta.Position;
			float z2 = position4.z;
			Vector3 size4 = TerrainMeta.Size;
			float z3 = SeedRandom.Range(ref seed, z, z2 + size4.z);
			Vector3 vector = new Vector3(x3, 0f, z3);
			vector.y = heightMap.GetHeight(vector);
			if (vector.y < num2 || vector.y > num3)
			{
				continue;
			}
			Vector3 normal = heightMap.GetNormal(vector);
			Vector2 normalized = new Vector2(normal.x, normal.z).normalized;
			Vector2 vector2 = normalized;
			PathList pathList = new PathList();
			pathList.Points.Add(vector);
			int num7 = -1;
			int num8 = -1;
			for (int j = 0; j < 5000; j++)
			{
				vector.x += vector2.x;
				vector.z += vector2.y;
				vector.y = heightMap.GetHeight(vector);
				int num9 = Mathf.Clamp((int)(TerrainMeta.NormalizeX(vector.x) * (float)num6), 0, num6 - 1);
				int num10 = Mathf.Clamp((int)(TerrainMeta.NormalizeZ(vector.z) * (float)num6), 0, num6 - 1);
				if (num7 != num9 || num8 != num10)
				{
					if (array[num10, num9] || array2[num10, num9])
					{
						break;
					}
					num7 = num9;
					num8 = num10;
					array2[num10, num9] = true;
				}
				pathList.Points.Add(vector);
				if (vector.y < num)
				{
					if (pathList.Points.Count <= 250)
					{
						break;
					}
					for (int k = 0; k < num6; k++)
					{
						for (int l = 0; l < num6; l++)
						{
							array[k, l] |= array2[k, l];
						}
					}
					rivers.Add(pathList);
					break;
				}
				normal = heightMap.GetNormal(vector);
				vector2 = new Vector2(vector2.x + 0.25f * normal.x, vector2.y + 0.25f * normal.z).normalized;
			}
			Array.Clear(array2, 0, array2.Length);
		}
		foreach (PathList river in rivers)
		{
			foreach (Vector3 point in river.Points)
			{
				Vector3 current2 = point;
				float normX = TerrainMeta.NormalizeX(current2.x);
				float normZ = TerrainMeta.NormalizeZ(current2.z);
				float slope = heightMap.GetSlope01(normX, normZ);
				float num11 = SeedRandom.Range(ref seed, 8f, 8f);
				float num12 = Mathf.Lerp(1f, 3f, slope);
				Vector3 oneOverSize = TerrainMeta.OneOverSize;
				float num13 = num12 * oneOverSize.y / num11;
				heightMap.AddHeight(normX, normZ, 0f - num13, num11, 2f);
				int id = (!(SeedRandom.Value(ref seed) > 0.5f)) ? 1 : 64;
				splatMap.SetSplat(normX, normZ, id, 1f, num11, 1f);
				topologyMap.SetTopology(normX, normZ, 16384, num11, 1f);
			}
		}
		ImageProcessing.Dilate2D(topologyMap.dst, topologyMap.dst, 49152, 49, 4, (int s, int d) => d | 0x8000);
		if (RiverMaterial != null)
		{
			foreach (PathList river2 in rivers)
			{
				GameObject gameObject = new GameObject("River Mesh");
				Mesh sharedMesh = river2.CreateMesh(9.5f, -0.5f);
				MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
				meshFilter.sharedMesh = sharedMesh;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = RiverMaterial;
				MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
				meshCollider.sharedMaterial = RiverPhysicMaterial;
				meshCollider.sharedMesh = sharedMesh;
				gameObject.layer = LayerMask.NameToLayer("Water");
			}
		}
	}

	public void FinalPass(uint seed)
	{
		foreach (PathList river in rivers)
		{
			PathList.PathObject[] riverObjects = RiverObjects;
			foreach (PathList.PathObject obj in riverObjects)
			{
				river.SpawnAlong(ref seed, obj);
			}
		}
		foreach (PathList river2 in rivers)
		{
			PathList.SideObject[] riversideObjects = RiversideObjects;
			foreach (PathList.SideObject obj2 in riversideObjects)
			{
				river2.SpawnSide(ref seed, obj2, 10f);
			}
		}
		foreach (PathList river3 in rivers)
		{
			river3.SpawnSource(ref seed, SourceObjects);
		}
	}
}
