// DecompilerFi decompiler from Assembly-CSharp.dll class: RockConfig
using System;
using UnityEngine;

public class RockConfig : ScriptableObject
{
	[Serializable]
	public class ShaderParameters
	{
		public Color Albedo = Color.white;
	}

	public ShaderParameters Arid;

	public ShaderParameters Temperate;

	public ShaderParameters Tundra;

	public ShaderParameters Arctic;

	private ShaderParameters[] climates;

	private MaterialPropertyBlock properties = new MaterialPropertyBlock();

	public MaterialPropertyBlock GetMaterialPropertyBlock(Vector3 pos)
	{
		ShaderParameters src;
		ShaderParameters dst;
		float t = FindBlendParameters(pos, out src, out dst);
		properties.Clear();
		properties.SetColor("_Color", Color.Lerp(src.Albedo, dst.Albedo, t));
		return properties;
	}

	private float FindBlendParameters(Vector3 pos, out ShaderParameters src, out ShaderParameters dst)
	{
		if (climates == null || climates.Length == 0)
		{
			climates = new ShaderParameters[4]
			{
				Arid,
				Temperate,
				Tundra,
				Arctic
			};
		}
		int biomeMaxType = TerrainMeta.BiomeMap.GetBiomeMaxType(pos);
		int biomeMaxType2 = TerrainMeta.BiomeMap.GetBiomeMaxType(pos, ~biomeMaxType);
		src = climates[TerrainBiome.TypeToIndex(biomeMaxType)];
		dst = climates[TerrainBiome.TypeToIndex(biomeMaxType2)];
		return TerrainMeta.BiomeMap.GetBiome(pos, biomeMaxType2);
	}
}
