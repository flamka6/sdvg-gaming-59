// DecompilerFi decompiler from Assembly-CSharp.dll class: GenerateTextures
public class GenerateTextures : ProceduralComponent, IProceduralPrePass
{
	public void PrePass(uint seed)
	{
		TerrainMeta.SplatMap.GenerateTextures();
		TerrainMeta.SplatMap.ApplyTextures();
		TerrainMeta.BiomeMap.GenerateTextures();
		TerrainMeta.BiomeMap.ApplyTextures();
		TerrainMeta.TopologyMap.GenerateTextures();
		TerrainMeta.TopologyMap.ApplyTextures();
		TerrainMeta.AlphaMap.GenerateTextures();
		TerrainMeta.AlphaMap.ApplyTextures();
		TerrainMeta.HeightMap.GenerateTextures();
		TerrainMeta.HeightMap.ApplyTextures();
	}
}
