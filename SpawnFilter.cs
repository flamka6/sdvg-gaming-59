// DecompilerFi decompiler from Assembly-CSharp.dll class: SpawnFilter
using System;
using UnityEngine;

[Serializable]
public class SpawnFilter
{
	[InspectorFlags]
	public TerrainSplat.Enum SplatType = (TerrainSplat.Enum)(-1);

	[InspectorFlags]
	public TerrainBiome.Enum BiomeType = (TerrainBiome.Enum)(-1);

	[InspectorFlags]
	public TerrainTopology.Enum TopologyAny = (TerrainTopology.Enum)(-1);

	[InspectorFlags]
	public TerrainTopology.Enum TopologyAll;

	[InspectorFlags]
	public TerrainTopology.Enum TopologyNot;

	public float GetFactor(Vector3 worldPos)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetFactor(normX, normZ);
	}

	public float GetFactor(float normX, float normZ)
	{
		if (TerrainMeta.TopologyMap == null)
		{
			return 0f;
		}
		int splatType = (int)SplatType;
		int biomeType = (int)BiomeType;
		int topologyAny = (int)TopologyAny;
		int topologyAll = (int)TopologyAll;
		int topologyNot = (int)TopologyNot;
		if (topologyAny != -1 || topologyAll != 0 || topologyNot != 0)
		{
			int topology = TerrainMeta.TopologyMap.GetTopology(normX, normZ);
			if ((topology & topologyAny) == 0)
			{
				return 0f;
			}
			if ((topology & topologyNot) != 0)
			{
				return 0f;
			}
			if ((topology & topologyAll) != topologyAll)
			{
				return 0f;
			}
		}
		float num = 1f;
		if (biomeType != -1)
		{
			num *= TerrainMeta.BiomeMap.GetBiome(normX, normZ, biomeType);
		}
		if (splatType != -1)
		{
			num *= TerrainMeta.SplatMap.GetSplat(normX, normZ, splatType);
		}
		return num;
	}
}
