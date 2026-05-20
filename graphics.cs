// DecompilerFi decompiler from Assembly-CSharp.dll class: graphics
using UnityEngine;

[Factory("graphics")]
public class graphics : ConsoleSystem
{
	[Saved]
	[Client]
	public static float drawdistance = 2500f;

	[Client]
	[Saved]
	public static float fov = 75f;

	[Client]
	public static bool hud = true;

	[Client]
	public static bool chat = true;

	[Client]
	public static bool branding = true;

	internal static int _shaderlod = 500;

	internal static string[] lodShaders = new string[13]
	{
		"Rust/Standard Terrain",
		"Rust/Standard Terrain Blend (Specular setup)",
		"Rust/Standard Blend Layer",
		"Rust/Standard Blend Layer (Specular setup)",
		"Nature/Water",
		"Rust/Nature/SpeedTree",
		"Rust/Nature/SpeedTree Billboard",
		"Rust/Standard (Specular setup)",
		"Standard",
		"Standard (Specular setup)",
		"Nature/River",
		"FX/Pixelate",
		"Nature/Grass"
	};

	[Client]
	[Help("The currently selected quality level", "")]
	public static int quality
	{
		get
		{
			return QualitySettings.GetQualityLevel();
		}
		set
		{
			QualitySettings.SetQualityLevel(value, applyExpensiveChanges: true);
		}
	}

	[Client]
	public static float shadowdistance
	{
		get
		{
			return QualitySettings.shadowDistance;
		}
		set
		{
			QualitySettings.shadowDistance = value;
		}
	}

	[Client]
	[Saved]
	public static float lodbias
	{
		get
		{
			return QualitySettings.lodBias;
		}
		set
		{
			QualitySettings.lodBias = Mathf.Clamp(value, 0.25f, 5f);
		}
	}

	[Client]
	[Saved]
	public static int shaderlod
	{
		get
		{
			return _shaderlod;
		}
		set
		{
			_shaderlod = Mathf.Clamp(value, 100, 1000);
			string[] array = lodShaders;
			foreach (string name in array)
			{
				Shader shader = Shader.Find(name);
				if (!(shader == null))
				{
					shader.maximumLOD = _shaderlod;
				}
			}
		}
	}

	[Client]
	public static bool trees
	{
		get
		{
			return Terrain.activeTerrain.drawTreesAndFoliage;
		}
		set
		{
			Terrain.activeTerrain.drawTreesAndFoliage = value;
		}
	}
}
