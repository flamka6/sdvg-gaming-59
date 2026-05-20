// DecompilerFi decompiler from Assembly-CSharp.dll class: SpawnPopulation
using UnityEngine;

public class SpawnPopulation : ScriptableObject
{
	public string ResourceFolder = string.Empty;

	public float InitialDensity = 1f;

	public float TargetDensity = 1f;

	public float SpawnRate = 1f;

	public int ClusterSizeMin = 1;

	public int ClusterSizeMax = 1;

	public int ClusterDithering = 1;

	public bool LogIfSpawnFailed;

	public bool ScaleWithServerPopulation;

	public bool AlignToNormal;

	public SpawnFilter Filter;

	public int CurrentPopulation;
}
