// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainQuality
using UnityEngine;

public class TerrainQuality : TerrainExtension
{
	internal float HeightMapError;

	internal float BaseMapDistance;

	internal int TerrainShaderLod;

	private ConsoleSystem.Command terrain_quality;

	private ConsoleSystem.Command graphics_shaderlod;

	public override void Setup()
	{
		if (terrain_quality == null)
		{
			FindCommand();
		}
		TerrainQuality_OnValueChanged(terrain_quality);
	}

	protected void OnEnable()
	{
		if (terrain_quality == null)
		{
			FindCommand();
		}
		terrain_quality.OnValueChanged += TerrainQuality_OnValueChanged;
		graphics_shaderlod.OnValueChanged += TerrainQuality_OnValueChanged;
	}

	protected void OnDisable()
	{
		if (terrain_quality == null)
		{
			FindCommand();
		}
		terrain_quality.OnValueChanged -= TerrainQuality_OnValueChanged;
		graphics_shaderlod.OnValueChanged -= TerrainQuality_OnValueChanged;
	}

	private void FindCommand()
	{
		terrain_quality = ConsoleSystem.Index.Find("terrain.quality");
		graphics_shaderlod = ConsoleSystem.Index.Find("graphics.shaderlod");
	}

	private void TerrainQuality_OnValueChanged(ConsoleSystem.Command obj)
	{
		if (!(config == null))
		{
			float quality = global::terrain.quality;
			HeightMapError = Mathf.FloorToInt(Mathf.Lerp(config.HeightMapErrorMax, config.HeightMapErrorMin, quality / 100f));
			BaseMapDistance = Mathf.FloorToInt(Mathf.Lerp(config.BaseMapDistanceMin, config.BaseMapDistanceMax, quality / 100f));
			TerrainShaderLod = Mathf.FloorToInt(Mathf.Lerp(config.ShaderLodMin, config.ShaderLodMax, quality / 100f));
			terrain.heightmapPixelError = HeightMapError;
			terrain.basemapDistance = BaseMapDistance;
			if (terrain.materialTemplate != null && terrain.materialTemplate.shader != null)
			{
				terrain.materialTemplate.shader.maximumLOD = Mathf.Min(TerrainShaderLod, graphics.shaderlod);
			}
		}
	}
}
