// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainPaint
using System;
using UnityEngine;

[ExecuteInEditMode]
public class TerrainPaint : MonoBehaviour
{
	public enum SplatOverrideSlot
	{
		_Disabled = -1,
		_0_R0,
		_1_G0,
		_2_B0,
		_3_A0,
		_4_R1,
		_5_G1,
		_6_B1,
		_7_A1
	}

	[Serializable]
	public class SplatOverride
	{
		public SplatOverrideSlot slot = SplatOverrideSlot._Disabled;

		public Texture2D albedo;

		public Texture2D normal;

		public Texture2D specularity;

		public Texture2D smoothness;

		public Texture2D height;
	}

	public TerrainAtlasSet terrainAtlasSet;

	public bool blendMasking = true;

	public bool vertexNormals;

	[HideInInspector]
	public SplatOverride splatOverride = new SplatOverride();

	private Terrain terrain;

	private bool editMode = true;

	private bool currentEditMode;

	private bool currentBlendMasking;

	private bool currentVertexNormals;

	private SplatOverrideSlot currentOverrideSlot;

	private void Start()
	{
		terrain = GetComponent<Terrain>();
		currentEditMode = !editMode;
		currentOverrideSlot = SplatOverrideSlot._Disabled;
		UpdateTerrainMaterial();
	}

	private void UpdateGlobalShaderKeywords()
	{
		if (!blendMasking)
		{
			Shader.EnableKeyword("_TERRAIN_BLEND_LINEAR");
		}
		else
		{
			Shader.DisableKeyword("_TERRAIN_BLEND_LINEAR");
		}
		if (vertexNormals)
		{
			Shader.EnableKeyword("_TERRAIN_VERTEX_NORMALS");
		}
		else
		{
			Shader.DisableKeyword("_TERRAIN_VERTEX_NORMALS");
		}
		for (int i = 0; i < 8; i++)
		{
			if (splatOverride.slot == (SplatOverrideSlot)i)
			{
				Shader.EnableKeyword("_TERRAIN_OVERRIDE_SPLAT" + i);
			}
			else
			{
				Shader.DisableKeyword("_TERRAIN_OVERRIDE_SPLAT" + i);
			}
		}
	}

	private void UpdateGlobalShaderConstants()
	{
		bool flag = splatOverride.slot != SplatOverrideSlot._Disabled;
		Shader.SetGlobalTexture("_OverrideAlbedo", (!flag) ? null : splatOverride.albedo);
		Shader.SetGlobalTexture("_OverrideNormal", (!flag) ? null : splatOverride.normal);
		Shader.SetGlobalTexture("_OverrideSpecularity", (!flag) ? null : splatOverride.specularity);
		Shader.SetGlobalTexture("_OverrideSmoothness", (!flag) ? null : splatOverride.smoothness);
		Shader.SetGlobalTexture("_OverrideHeight", (!flag) ? null : splatOverride.height);
	}

	private void UpdateTerrainMaterial()
	{
		editMode = (Application.isEditor && !Application.isPlaying);
		if (editMode != currentEditMode || blendMasking != currentBlendMasking || vertexNormals != currentVertexNormals || splatOverride.slot != currentOverrideSlot)
		{
			UpdateGlobalShaderKeywords();
			UpdateGlobalShaderConstants();
			currentEditMode = editMode;
			currentBlendMasking = blendMasking;
			currentVertexNormals = vertexNormals;
			currentOverrideSlot = splatOverride.slot;
		}
	}

	public void Update()
	{
	}
}
