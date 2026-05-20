// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainColors
using UnityEngine;

public class TerrainColors : TerrainExtension
{
	private TerrainSplatMap splat;

	private TerrainBiomeMap biome;

	private Color[] aridColors;

	private Color[] temperateColors;

	private Color[] tundraColors;

	private Color[] arcticColors;

	public override void Setup()
	{
		splat = terrain.GetComponent<TerrainSplatMap>();
		biome = terrain.GetComponent<TerrainBiomeMap>();
		aridColors = config.GetAridColors();
		temperateColors = config.GetTemperateColors();
		tundraColors = config.GetTundraColors();
		arcticColors = config.GetArcticColors();
	}

	public Color GetColor(Vector3 worldPos, int id)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetColor(normX, normZ, id);
	}

	public Color GetColor(float normX, float normZ, int id)
	{
		float b = biome.GetBiome(normX, normZ, 1);
		float b2 = biome.GetBiome(normX, normZ, 2);
		float b3 = biome.GetBiome(normX, normZ, 4);
		float b4 = biome.GetBiome(normX, normZ, 8);
		int num = TerrainSplat.TypeToIndex(id);
		return b * aridColors[num] + b2 * temperateColors[num] + b3 * tundraColors[num] + b4 * arcticColors[num];
	}

	public Color GetColor(Vector3 worldPos)
	{
		float normX = TerrainMeta.NormalizeX(worldPos.x);
		float normZ = TerrainMeta.NormalizeZ(worldPos.z);
		return GetColor(normX, normZ, splat.GetSplatMaxType(normX, normZ));
	}

	public Color GetColor(float normX, float normZ)
	{
		return GetColor(normX, normZ, splat.GetSplatMaxType(normX, normZ));
	}
}
