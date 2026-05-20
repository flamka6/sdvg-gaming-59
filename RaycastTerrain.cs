// DecompilerFi decompiler from Assembly-CSharp.dll class: RaycastTerrain
using UnityEngine;

public class RaycastTerrain : ProceduralComponent, IProceduralPrePass
{
	public void PrePass(uint seed)
	{
		TerrainMeta.Data.SetHeights(0, 0, TerrainMeta.HeightMap.src);
		LayerMask groundMask = TerrainMeta.Config.GroundMask;
		LayerMask waterMask = TerrainMeta.Config.WaterMask;
		Vector3 position = TerrainMeta.Position;
		Vector3 size = TerrainMeta.Size;
		TerrainTopologyMap topomap = TerrainMeta.TopologyMap;
		TerrainHeightMap heightmap = TerrainMeta.HeightMap;
		int res = heightmap.res;
		float num = 1f / (float)(res - 1);
		for (int i = 0; i < res; i++)
		{
			float num2 = (float)i * num;
			for (int j = 0; j < res; j++)
			{
				float num3 = (float)j * num;
				Vector3 origin = position;
				origin.x += size.x * num3;
				origin.z += size.z * num2;
				origin.y += size.y;
				RaycastHit hitInfo;
				if (topomap.GetTopology(num3, num2, 524288) && Physics.Raycast(origin, -Vector3.up, out hitInfo, size.y * 0.5f, groundMask) && !(hitInfo.collider is TerrainCollider))
				{
					Vector3 point = hitInfo.point;
					float height = TerrainMeta.NormalizeY(point.y);
					heightmap.SetHeight(j, i, height);
				}
			}
		}
		TerrainWaterMap waterMap = TerrainMeta.WaterMap;
		int res2 = waterMap.res;
		float num4 = 1f / (float)(res2 - 1);
		for (int k = 0; k < res2; k++)
		{
			float num5 = (float)k * num4;
			for (int l = 0; l < res2; l++)
			{
				float num6 = (float)l * num4;
				Vector3 origin2 = position;
				origin2.x += size.x * num6;
				origin2.z += size.z * num5;
				origin2.y += size.y;
				if (topomap.GetTopology(num6, num5, 82048) && Physics.Raycast(origin2, -Vector3.up, out RaycastHit hitInfo2, size.y * 0.5f, waterMask))
				{
					Vector3 point2 = hitInfo2.point;
					float height2 = TerrainMeta.NormalizeY(point2.y);
					waterMap.SetHeight(l, k, height2);
				}
			}
		}
		TerrainSplatMap splatmap = TerrainMeta.SplatMap;
		int splatres = splatmap.res;
		float splatfac = 1f / (float)(splatres - 1);
		Parallel.For(0, splatres, delegate(int z)
		{
			float normZ = (float)z * splatfac;
			for (int m = 0; m < splatres; m++)
			{
				float normX = (float)m * splatfac;
				if (!topomap.GetTopology(m, z, 2))
				{
					float slope = heightmap.GetSlope(normX, normZ);
					if (slope > 45f)
					{
						topomap.AddTopology(m, z, 2);
						splatmap.SetSplat(m, z, 64);
					}
				}
			}
		});
	}
}
