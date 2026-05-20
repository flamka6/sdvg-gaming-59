// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainPath
using System.Collections.Generic;
using UnityEngine;

public class TerrainPath : TerrainExtension
{
	public const float MinRoadRadius = 3f;

	public const float MaxRoadRadius = 6f;

	public const float MinRiverRadius = 8f;

	public const float MaxRiverRadius = 8f;

	public List<Vector3> RoadNodes = new List<Vector3>();
}
