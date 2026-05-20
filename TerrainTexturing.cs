// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainTexturing
using PVT;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

[ExecuteInEditMode]
public class TerrainTexturing : TerrainExtension
{
	public CloudCoverage CloudCoverage = new CloudCoverage();

	public PVTCustomConfig PVTCustomConfig = new PVTCustomConfig();

	private Param paramPVT;

	private bool initialized;

	private RenderTexture diffuseBasePyramid;

	private RenderTexture normalBasePyramid;

	private bool pyramidCached;

	private Texture2D coarseHeightMap;

	private bool coarseHeightCached;

	public Param ParamPVT => paramPVT;

	public RenderTexture DiffuseBasePyramid => diffuseBasePyramid;

	public RenderTexture NormalBasePyramid => normalBasePyramid;

	[DllImport("RustNative")]
	private static extern IntPtr GPU_Texture_ForceMipLevelCount(IntPtr target, int levels);

	public override void Setup()
	{
	}

	public override void PostSetup()
	{
		TerrainMeta component = GetComponent<TerrainMeta>();
		if (component == null || component.config == null)
		{
			UnityEngine.Debug.LogError("[TerrainTexturing] Missing TerrainMeta or TerrainConfig not assigned.");
			return;
		}
		if (PVTCustomConfig.enabled)
		{
			paramPVT = new Param(PVTCustomConfig.virtualSize, PVTCustomConfig.tileSize, PVTCustomConfig.cacheSize, PVTCustomConfig.pagesPerFrame);
		}
		else
		{
			paramPVT = new PreConfigParamList().FindClosest(component);
		}
		InitializeBasePyramid();
		InitializeCoarseHeightMap();
		UpdateGlobalShaderConstants();
		UpdateTerrainToGlobal();
		CacheBasePyramid();
		CacheCoarseHeightMap();
		FixAtlasMipLevels();
		initialized = true;
	}

	private void OnDisable()
	{
		ReleaseBasePyramid();
		ReleaseHeightMap();
		initialized = false;
	}

	private void FixAtlasMipLevels()
	{
		try
		{
			IntPtr intPtr = GPU_Texture_ForceMipLevelCount(config.SplatAtlas.GetNativeTexturePtr(), 7);
			if (intPtr != IntPtr.Zero)
			{
				config.SplatAtlas.UpdateExternalTexture(intPtr);
			}
			IntPtr intPtr2 = GPU_Texture_ForceMipLevelCount(config.NormalAtlas.GetNativeTexturePtr(), 7);
			if (intPtr2 != IntPtr.Zero)
			{
				config.NormalAtlas.UpdateExternalTexture(intPtr2);
			}
		}
		catch (Exception)
		{
			UnityEngine.Debug.LogWarning("[TerrainPaint] Couldn't force Terrain Atlas mip level count.");
		}
	}

	private void InitializeBasePyramid()
	{
		diffuseBasePyramid = Common.CreateBasePyramidRT("Terrain_DiffuseBase", paramPVT.baseSize, linear: true);
		normalBasePyramid = Common.CreateBasePyramidRT("Terrain_NormalBase", paramPVT.baseSize, linear: true);
		pyramidCached = false;
	}

	private void InitializeCoarseHeightMap()
	{
		int num = paramPVT.baseSize / 4;
		coarseHeightMap = Common.CreateTEX("Terrain_Height", num, num, TextureFormat.RFloat, mips: true, linear: true);
		coarseHeightCached = false;
	}

	private void ReleaseBasePyramid()
	{
		Common.DestroyRT(ref diffuseBasePyramid);
		Common.DestroyRT(ref normalBasePyramid);
	}

	private void ReleaseHeightMap()
	{
		Common.DestroyTEX(ref coarseHeightMap);
	}

	private void CacheBasePyramid()
	{
		DateTime now = DateTime.Now;
		Vector4 vector = default(Vector4);
		vector.x = 1f;
		vector.y = -1f;
		vector.z = 0f;
		vector.w = 1f;
		int num = paramPVT.mipCount - 1;
		int baseSize = paramPVT.baseSize;
		float num2 = 1f / (float)baseSize;
		Vector4 vector2 = default(Vector4);
		vector2.x = -0.5f * num2;
		vector2.y = 0.5f * num2;
		Material mat = Common.CreateMAT("Hidden/PVT/RenderBase");
		mat.SetVector("_viewport", vector);
		mat.SetVector("_offsets", vector2);
		mat.SetVector("_page", new Vector4(0f, 0f, num, 0f));
		RenderBuffer[] colorBuffers = new RenderBuffer[2]
		{
			diffuseBasePyramid.colorBuffer,
			normalBasePyramid.colorBuffer
		};
		Graphics.SetRenderTarget(colorBuffers, diffuseBasePyramid.depthBuffer);
		GL.sRGBWrite = false;
		Graphics.Blit(null, mat, 0);
		Common.DestroyMAT(ref mat);
		pyramidCached = true;
		double totalMilliseconds = (DateTime.Now - now).TotalMilliseconds;
		if (totalMilliseconds > 50.0)
		{
			UnityEngine.Debug.Log("[TerrainTexturing] Caching base pyramid took " + totalMilliseconds + " ms");
		}
	}

	private void CacheCoarseHeightMap()
	{
		DateTime now = DateTime.Now;
		int size = coarseHeightMap.width;
		float rcpSize = 1f / (float)size;
		Color[] pixels = new Color[size * size];
		float hmin = float.MaxValue;
		float hmax = float.MinValue;
		if (Application.isEditor && !Application.isPlaying)
		{
			TerrainData terrainData = terrain.terrainData;
			Vector3 position = terrain.GetPosition();
			float y = position.y;
			for (int i = 0; i < size; i++)
			{
				int num = i * size;
				float y2 = (float)i * rcpSize;
				for (int j = 0; j < size; j++)
				{
					float x = (float)j * rcpSize;
					float num2 = terrainData.GetInterpolatedHeight(x, y2) + y;
					pixels[num + j] = new Color(num2, 0f, 0f, 0f);
					hmin = Mathf.Min(hmin, num2);
					hmax = Mathf.Min(hmax, num2);
				}
			}
		}
		else
		{
			Vector3 position2 = terrain.GetPosition();
			float terrainPosY = position2.y;
			TerrainHeightMap terrainHeightMap = GetComponent<TerrainHeightMap>();
			Parallel.For(0, size, Environment.ProcessorCount * 2, delegate(int z)
			{
				int num3 = z * size;
				float normZ = (float)z * rcpSize;
				for (int k = 0; k < size; k++)
				{
					float normX = (float)k * rcpSize;
					float num4 = terrainHeightMap.GetHeight(normX, normZ) + terrainPosY;
					pixels[num3 + k] = new Color(num4, 0f, 0f, 0f);
					hmin = Mathf.Min(hmin, num4);
					hmax = Mathf.Min(hmax, num4);
				}
			});
		}
		coarseHeightMap.SetPixels(pixels);
		coarseHeightMap.Apply(updateMipmaps: false);
		coarseHeightCached = true;
		double totalMilliseconds = (DateTime.Now - now).TotalMilliseconds;
		if (totalMilliseconds > 200.0)
		{
			UnityEngine.Debug.Log("[TerrainTexturing] Caching coarse height map took " + totalMilliseconds + " ms (min: " + hmin + ", max: " + hmax + ")");
		}
	}

	private void UpdateGlobalShaderConstants()
	{
		Shader.SetGlobalTexture("Terrain_DiffuseBasePyramid", diffuseBasePyramid);
		Shader.SetGlobalTexture("Terrain_NormalBasePyramid", normalBasePyramid);
		if (Application.isPlaying)
		{
			TerrainSplatMap component = GetComponent<TerrainSplatMap>();
			Shader.SetGlobalTexture("Terrain_Control0", component.SplatTexture0);
			Shader.SetGlobalTexture("Terrain_Control1", component.SplatTexture1);
		}
		Shader.SetGlobalTexture("Terrain_SplatAtlas", config.SplatAtlas);
		Shader.SetGlobalTexture("Terrain_NormalAtlas", config.NormalAtlas);
		Shader.SetGlobalTexture("Terrain_Height", coarseHeightMap);
		Vector3 position = terrain.GetPosition();
		Vector3 size = terrain.terrainData.size;
		Shader.SetGlobalVector("Terrain_Position", position);
		Shader.SetGlobalVector("Terrain_Size", size);
		Shader.SetGlobalVector("Terrain_RcpSize", size.Inverse());
		Vector2 v = new Vector2(1f / config.GetMinSplatTiling(), 1f / config.GetMinSplatTiling());
		float[] splatTiling = config.GetSplatTiling();
		Vector3[] packedUVMIX = config.GetPackedUVMIX();
		Vector4 vec = new Vector4(1f / splatTiling[0], 1f / splatTiling[1], 1f / splatTiling[2], 1f / splatTiling[3]);
		Vector4 vec2 = new Vector4(1f / splatTiling[4], 1f / splatTiling[5], 1f / splatTiling[6], 1f / splatTiling[7]);
		Shader.SetGlobalVector("Terrain_TexelSize", v);
		Shader.SetGlobalVector("Terrain_TexelSize0", vec);
		Shader.SetGlobalVector("Terrain_TexelSize1", vec2);
		Color[] aridColors = config.GetAridColors();
		Color[] temperateColors = config.GetTemperateColors();
		Color[] tundraColors = config.GetTundraColors();
		Color[] arcticColors = config.GetArcticColors();
		float num = packedUVMIX[0].x;
		float num2 = packedUVMIX[0].y;
		float num3 = packedUVMIX[0].z;
		for (int i = 0; i < 8; i++)
		{
			Shader.SetGlobalVector("Splat" + i + "_UVMIX", new Vector3(packedUVMIX[i].x, packedUVMIX[i].y, 1f / packedUVMIX[i].z));
			Shader.SetGlobalColor("Splat" + i + "_AridColor", aridColors[i].linear);
			Shader.SetGlobalColor("Splat" + i + "_TemperateColor", temperateColors[i].linear);
			Shader.SetGlobalColor("Splat" + i + "_TundraColor", tundraColors[i].linear);
			Shader.SetGlobalColor("Splat" + i + "_ArcticColor", arcticColors[i].linear);
			num = Mathf.Max(num, packedUVMIX[i].x);
			num2 = Mathf.Min(num2, packedUVMIX[i].y);
			num3 = Mathf.Max(num3, packedUVMIX[i].z);
		}
		Shader.SetGlobalFloat("_UVMIXMult", num);
		Shader.SetGlobalFloat("_UVMIXStart", num2);
		Shader.SetGlobalFloat("_UVMIXDist", num3);
		Shader.SetGlobalTexture("_CloudShadowMap", (!(CloudCoverage.shadowMap == null)) ? CloudCoverage.shadowMap : Texture2D.whiteTexture);
		Shader.SetGlobalFloat("_CloudShadowMap_Strength", CloudCoverage.shadowStrength);
		Shader.SetGlobalFloat("_CloudShadowMap_Scale", CloudCoverage.shadowMapScale);
		Shader.SetGlobalVector("_CloudShadowMap_AnimVector", CloudCoverage.animDirection.normalized * CloudCoverage.animSpeed);
	}

	private void UpdateTerrainToGlobal()
	{
		Material material = config.Material;
		Shader.SetGlobalFloat("_TerrainParallax", material.GetFloat("_TerrainParallax"));
		for (int i = 0; i < 8; i++)
		{
			string str = "_Layer" + i;
			Shader.SetGlobalFloat(str + "_Specularity", material.GetFloat(str + "_Specularity"));
			Shader.SetGlobalFloat(str + "_Smoothness", material.GetFloat(str + "_Smoothness"));
			Shader.SetGlobalFloat(str + "_Factor", material.GetFloat(str + "_Factor"));
			Shader.SetGlobalFloat(str + "_Falloff", material.GetFloat(str + "_Falloff"));
		}
	}

	private bool LostData()
	{
		return (diffuseBasePyramid != null && !diffuseBasePyramid.IsCreated()) || (normalBasePyramid != null && !normalBasePyramid.IsCreated());
	}

	private void Update()
	{
		if (initialized)
		{
			if (Application.isPlaying && SingletonComponent<PVT_Control>.Instance != null && !SingletonComponent<PVT_Control>.Instance.Initialized)
			{
				SingletonComponent<PVT_Control>.Instance.Initialize(terrain);
			}
			bool flag = LostData();
			if (Application.isEditor && !Application.isPlaying)
			{
				UpdateGlobalShaderConstants();
				UpdateTerrainToGlobal();
			}
			if (!pyramidCached || flag)
			{
				CacheBasePyramid();
			}
			if (!coarseHeightCached)
			{
				CacheCoarseHeightMap();
			}
			UpdateTime();
		}
	}

	public static void UpdateTime()
	{
		float num = (!Application.isPlaying) ? Time.realtimeSinceStartup : Time.time;
		Shader.SetGlobalVector("_Time2", new Vector4(num / 20f, num, num * 2f, num * 3f));
	}
}
