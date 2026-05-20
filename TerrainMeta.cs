// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainMeta
using UnityEngine;

[ExecuteInEditMode]
public class TerrainMeta : MonoBehaviour
{
	public enum PaintMode
	{
		None,
		Splats,
		Biomes,
		Alpha,
		Field,
		Cliff,
		Summit,
		Beachside,
		Beach,
		Forest,
		Forestside,
		Ocean,
		Oceanside,
		Decor,
		Monument,
		Road,
		Roadside,
		Bridge,
		River,
		Riverside,
		Lake,
		Lakeside,
		Offshore,
		Blended
	}

	public Terrain terrain;

	public TerrainConfig config;

	public PaintMode paint;

	[HideInInspector]
	public PaintMode currentPaintMode;

	public static TerrainConfig Config
	{
		get;
		private set;
	}

	public static Terrain Terrain
	{
		get;
		private set;
	}

	public static Transform Transform
	{
		get;
		private set;
	}

	public static Vector3 Position
	{
		get;
		private set;
	}

	public static Vector3 Size
	{
		get;
		private set;
	}

	public static Vector3 OneOverSize
	{
		get;
		private set;
	}

	public static Vector3 HighestPoint
	{
		get;
		set;
	}

	public static Vector3 LowestPoint
	{
		get;
		set;
	}

	public static TerrainData Data
	{
		get;
		private set;
	}

	public static TerrainCollider Collider
	{
		get;
		private set;
	}

	public static TerrainCollision Collision
	{
		get;
		private set;
	}

	public static TerrainPhysics Physics
	{
		get;
		private set;
	}

	public static TerrainColors Colors
	{
		get;
		private set;
	}

	public static TerrainTreeBatch TreeBatch
	{
		get;
		private set;
	}

	public static TerrainQuality Quality
	{
		get;
		private set;
	}

	public static TerrainPath Path
	{
		get;
		private set;
	}

	public static TerrainBiomeMap BiomeMap
	{
		get;
		private set;
	}

	public static TerrainAlphaMap AlphaMap
	{
		get;
		private set;
	}

	public static TerrainHeightMap HeightMap
	{
		get;
		private set;
	}

	public static TerrainSplatMap SplatMap
	{
		get;
		private set;
	}

	public static TerrainTopologyMap TopologyMap
	{
		get;
		private set;
	}

	public static TerrainWaterMap WaterMap
	{
		get;
		private set;
	}

	public static TerrainTexturing Texturing
	{
		get;
		private set;
	}

	public static bool OutOfBounds(Vector3 worldPos)
	{
		float x = worldPos.x;
		Vector3 position = Position;
		int result;
		if (!(x < position.x))
		{
			float z = worldPos.z;
			Vector3 position2 = Position;
			if (!(z < position2.z))
			{
				float x2 = worldPos.x;
				Vector3 position3 = Position;
				float x3 = position3.x;
				Vector3 size = Size;
				if (!(x2 > x3 + size.x))
				{
					float z2 = worldPos.z;
					Vector3 position4 = Position;
					float z3 = position4.z;
					Vector3 size2 = Size;
					result = ((z2 > z3 + size2.z) ? 1 : 0);
					goto IL_0082;
				}
			}
		}
		result = 1;
		goto IL_0082;
		IL_0082:
		return (byte)result != 0;
	}

	public static Vector3 Normalize(Vector3 worldPos)
	{
		float x = worldPos.x;
		Vector3 position = Position;
		float num = x - position.x;
		Vector3 oneOverSize = OneOverSize;
		float x2 = num * oneOverSize.x;
		float y = worldPos.y;
		Vector3 position2 = Position;
		float num2 = y - position2.y;
		Vector3 oneOverSize2 = OneOverSize;
		float y2 = num2 * oneOverSize2.y;
		float z = worldPos.z;
		Vector3 position3 = Position;
		float num3 = z - position3.z;
		Vector3 oneOverSize3 = OneOverSize;
		float z2 = num3 * oneOverSize3.z;
		return new Vector3(x2, y2, z2);
	}

	public static float NormalizeX(float x)
	{
		Vector3 position = Position;
		float num = x - position.x;
		Vector3 oneOverSize = OneOverSize;
		return num * oneOverSize.x;
	}

	public static float NormalizeY(float y)
	{
		Vector3 position = Position;
		float num = y - position.y;
		Vector3 oneOverSize = OneOverSize;
		return num * oneOverSize.y;
	}

	public static float NormalizeZ(float z)
	{
		Vector3 position = Position;
		float num = z - position.z;
		Vector3 oneOverSize = OneOverSize;
		return num * oneOverSize.z;
	}

	public static Vector3 Denormalize(Vector3 normPos)
	{
		Vector3 position = Position;
		float x = position.x;
		float x2 = normPos.x;
		Vector3 size = Size;
		float x3 = x + x2 * size.x;
		Vector3 position2 = Position;
		float y = position2.y;
		float y2 = normPos.y;
		Vector3 size2 = Size;
		float y3 = y + y2 * size2.y;
		Vector3 position3 = Position;
		float z = position3.z;
		float z2 = normPos.z;
		Vector3 size3 = Size;
		float z3 = z + z2 * size3.z;
		return new Vector3(x3, y3, z3);
	}

	public static float DenormalizeX(float normX)
	{
		Vector3 position = Position;
		float x = position.x;
		Vector3 size = Size;
		return x + normX * size.x;
	}

	public static float DenormalizeY(float normY)
	{
		Vector3 position = Position;
		float y = position.y;
		Vector3 size = Size;
		return y + normY * size.y;
	}

	public static float DenormalizeZ(float normZ)
	{
		Vector3 position = Position;
		float z = position.z;
		Vector3 size = Size;
		return z + normZ * size.z;
	}

	protected void Awake()
	{
		if (Application.isPlaying)
		{
			Shader.DisableKeyword("TERRAIN_PAINTING");
		}
	}

	public void Init(Terrain terrainOverride = null, TerrainConfig configOverride = null)
	{
		if (terrainOverride != null)
		{
			terrain = terrainOverride;
		}
		if (configOverride != null)
		{
			config = configOverride;
		}
		Terrain = terrain;
		Config = config;
		Transform = terrain.transform;
		Data = terrain.terrainData;
		Size = terrain.terrainData.size;
		OneOverSize = Size.Inverse();
		Position = terrain.GetPosition();
		Collider = terrain.GetComponent<TerrainCollider>();
		Collision = terrain.GetComponent<TerrainCollision>();
		Physics = terrain.GetComponent<TerrainPhysics>();
		Colors = terrain.GetComponent<TerrainColors>();
		TreeBatch = terrain.GetComponent<TerrainTreeBatch>();
		Quality = terrain.GetComponent<TerrainQuality>();
		Path = terrain.GetComponent<TerrainPath>();
		BiomeMap = terrain.GetComponent<TerrainBiomeMap>();
		AlphaMap = terrain.GetComponent<TerrainAlphaMap>();
		HeightMap = terrain.GetComponent<TerrainHeightMap>();
		SplatMap = terrain.GetComponent<TerrainSplatMap>();
		TopologyMap = terrain.GetComponent<TerrainTopologyMap>();
		WaterMap = terrain.GetComponent<TerrainWaterMap>();
		Texturing = terrain.GetComponent<TerrainTexturing>();
		Vector3 position = Position;
		float x = position.x;
		Vector3 position2 = Position;
		float y = position2.y;
		Vector3 size = Size;
		float y2 = y + size.y;
		Vector3 position3 = Position;
		HighestPoint = new Vector3(x, y2, position3.z);
		Vector3 position4 = Position;
		float x2 = position4.x;
		Vector3 position5 = Position;
		float y3 = position5.y;
		Vector3 size2 = Size;
		float y4 = y3 - size2.y;
		Vector3 position6 = Position;
		LowestPoint = new Vector3(x2, y4, position6.z);
		TerrainExtension[] components = GetComponents<TerrainExtension>();
		foreach (TerrainExtension terrainExtension in components)
		{
			terrainExtension.Init(terrain, config);
		}
	}

	public void SetupComponents()
	{
		TerrainExtension[] components = GetComponents<TerrainExtension>();
		foreach (TerrainExtension terrainExtension in components)
		{
			terrainExtension.Setup();
		}
	}

	public void PostSetupComponents()
	{
		TerrainExtension[] components = GetComponents<TerrainExtension>();
		foreach (TerrainExtension terrainExtension in components)
		{
			terrainExtension.PostSetup();
		}
	}

	public void CalculateChecksum()
	{
		Checksum checksum = new Checksum();
		TerrainTopologyMap component = GetComponent<TerrainTopologyMap>();
		int res = component.res;
		for (int i = 0; i < res; i++)
		{
			for (int j = 0; j < res; j++)
			{
				checksum.Add(component.GetTopology(j, i));
			}
		}
		World.Checksum = checksum.MD5();
	}

	public void BindShaderProperties()
	{
		if ((bool)config)
		{
			Shader.SetGlobalTexture("Terrain_SplatAtlas", config.SplatAtlas);
			Shader.SetGlobalTexture("Terrain_NormalAtlas", config.NormalAtlas);
			Shader.SetGlobalVector("Terrain_TexelSize", new Vector2(1f / config.GetMinSplatTiling(), 1f / config.GetMinSplatTiling()));
			Shader.SetGlobalVector("Terrain_TexelSize0", new Vector4(1f / config.Splats[0].SplatTiling, 1f / config.Splats[1].SplatTiling, 1f / config.Splats[2].SplatTiling, 1f / config.Splats[3].SplatTiling));
			Shader.SetGlobalVector("Terrain_TexelSize1", new Vector4(1f / config.Splats[4].SplatTiling, 1f / config.Splats[5].SplatTiling, 1f / config.Splats[6].SplatTiling, 1f / config.Splats[7].SplatTiling));
			Shader.SetGlobalVector("Splat0_UVMIX", new Vector3(config.Splats[0].UVMIXMult, config.Splats[0].UVMIXStart, 1f / config.Splats[0].UVMIXDist));
			Shader.SetGlobalVector("Splat1_UVMIX", new Vector3(config.Splats[1].UVMIXMult, config.Splats[1].UVMIXStart, 1f / config.Splats[1].UVMIXDist));
			Shader.SetGlobalVector("Splat2_UVMIX", new Vector3(config.Splats[2].UVMIXMult, config.Splats[2].UVMIXStart, 1f / config.Splats[2].UVMIXDist));
			Shader.SetGlobalVector("Splat3_UVMIX", new Vector3(config.Splats[3].UVMIXMult, config.Splats[3].UVMIXStart, 1f / config.Splats[3].UVMIXDist));
			Shader.SetGlobalVector("Splat4_UVMIX", new Vector3(config.Splats[4].UVMIXMult, config.Splats[4].UVMIXStart, 1f / config.Splats[4].UVMIXDist));
			Shader.SetGlobalVector("Splat5_UVMIX", new Vector3(config.Splats[5].UVMIXMult, config.Splats[5].UVMIXStart, 1f / config.Splats[5].UVMIXDist));
			Shader.SetGlobalVector("Splat6_UVMIX", new Vector3(config.Splats[6].UVMIXMult, config.Splats[6].UVMIXStart, 1f / config.Splats[6].UVMIXDist));
			Shader.SetGlobalVector("Splat7_UVMIX", new Vector3(config.Splats[7].UVMIXMult, config.Splats[7].UVMIXStart, 1f / config.Splats[7].UVMIXDist));
		}
		if ((bool)HeightMap)
		{
			Shader.SetGlobalTexture("Terrain_Normal", HeightMap.NormalTexture);
		}
		if ((bool)AlphaMap)
		{
			Shader.SetGlobalTexture("Terrain_Alpha", AlphaMap.AlphaTexture);
		}
		if ((bool)BiomeMap)
		{
			Shader.SetGlobalTexture("Terrain_Biome", BiomeMap.BiomeTexture);
		}
		if ((bool)SplatMap)
		{
			Shader.SetGlobalTexture("Terrain_Control0", SplatMap.SplatTexture0);
			Shader.SetGlobalTexture("Terrain_Control1", SplatMap.SplatTexture1);
		}
		if ((bool)WaterMap)
		{
		}
		if (!terrain)
		{
			return;
		}
		Shader.SetGlobalVector("Terrain_Position", Position);
		Shader.SetGlobalVector("Terrain_Size", Size);
		Shader.SetGlobalVector("Terrain_RcpSize", OneOverSize);
		if ((bool)terrain.materialTemplate)
		{
			if (terrain.materialTemplate.IsKeywordEnabled("_TERRAIN_BLEND_LINEAR"))
			{
				terrain.materialTemplate.DisableKeyword("_TERRAIN_BLEND_LINEAR");
			}
			if (terrain.materialTemplate.IsKeywordEnabled("_TERRAIN_VERTEX_NORMALS"))
			{
				terrain.materialTemplate.DisableKeyword("_TERRAIN_VERTEX_NORMALS");
			}
		}
	}
}
