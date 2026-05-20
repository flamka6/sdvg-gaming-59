// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainAtlasSet
using System;
using UnityEngine;

public class TerrainAtlasSet : ScriptableObject
{
	public enum SourceType
	{
		ALBEDO,
		NORMAL,
		SPECULARITY,
		SMOOTHNESS,
		HEIGHT,
		COUNT
	}

	[Serializable]
	public class SourceMapSet
	{
		public Texture2D[] maps;

		internal void CheckReset()
		{
			if (maps == null)
			{
				maps = new Texture2D[8];
			}
			else if (maps.Length != 8)
			{
				Array.Resize(ref maps, 8);
			}
		}
	}

	public const int SplatCount = 8;

	public const int SplatSize = 2048;

	public const int MaxSplatSize = 2047;

	public const int SplatPadding = 256;

	public const int AtlasSize = 8192;

	public const int AtlasMipCount = 7;

	public const int RegionSize = 2560;

	public const int SplatsPerLine = 3;

	public const int SourceTypeCount = 5;

	public static string[] sourceTypeNames = new string[5]
	{
		"Albedo",
		"Normal",
		"Specularity",
		"Smoothness",
		"Height"
	};

	public static string[] sourceTypeNamesExt = new string[5]
	{
		"Albedo_Smoothness (rgba)",
		"Normal_Height (rgba)",
		"Specularity (gray)",
		"Smoothness (gray)",
		"Height (gray)"
	};

	public static string[] sourceTypePostfix = new string[5]
	{
		"<unused>",
		"_normal",
		"_specularity",
		"_smoothness",
		"_height"
	};

	public string[] splatNames;

	public bool[] albedoHighpass;

	public string[] albedoPaths;

	public Color[] defaultValues;

	public SourceMapSet[] sourceMaps;

	public string splatSearchPrefix = "terrain_";

	public string splatSearchFolder = "Assets/Content/Nature/Terrain";

	public string splatAtlasSavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_splat_atlas.png";

	public string normalAtlasSavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_normal_atlas.png";

	public void CheckReset()
	{
		if (splatNames == null)
		{
			splatNames = new string[8]
			{
				"Rock",
				"Grass",
				"Sand",
				"Dirt",
				"Forest",
				"Tundra",
				"Snow",
				"Path"
			};
		}
		else if (splatNames.Length != 8)
		{
			Array.Resize(ref splatNames, 8);
		}
		if (albedoHighpass == null)
		{
			albedoHighpass = new bool[8];
		}
		else if (albedoHighpass.Length != 8)
		{
			Array.Resize(ref albedoHighpass, 8);
		}
		if (albedoPaths == null)
		{
			albedoPaths = new string[8];
		}
		else if (albedoPaths.Length != 8)
		{
			Array.Resize(ref albedoPaths, 8);
		}
		if (defaultValues == null)
		{
			defaultValues = new Color[5]
			{
				new Color(1f, 1f, 1f, 0.5f),
				new Color(0.5f, 0.5f, 1f, 0f),
				Color.gray,
				Color.gray,
				Color.black
			};
		}
		else if (defaultValues.Length != 5)
		{
			Array.Resize(ref defaultValues, 5);
		}
		if (sourceMaps == null)
		{
			sourceMaps = new SourceMapSet[5];
		}
		else if (sourceMaps.Length != 5)
		{
			Array.Resize(ref sourceMaps, 5);
		}
		for (int i = 0; i < 5; i++)
		{
			sourceMaps[i] = ((sourceMaps[i] == null) ? new SourceMapSet() : sourceMaps[i]);
			sourceMaps[i].CheckReset();
		}
	}
}
