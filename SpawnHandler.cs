// DecompilerFi decompiler from Assembly-CSharp.dll class: SpawnHandler
using UnityEngine;

public class SpawnHandler : SingletonComponent<SpawnHandler>
{
	public enum InstantiateTypes
	{
		Network,
		Local
	}

	public float Resolution = 0.15f;

	public float TickInterval = 60f;

	public int MinSpawnsPerTick = 100;

	public int MaxSpawnsPerTick = 100;

	public InstantiateTypes InstantiateType;

	public LayerMask PlacementMask = default(LayerMask);

	public LayerMask PlacementCheckMask = default(LayerMask);

	public float PlacementCheckHeight = 10f;

	public SpawnFilter CharacterSpawn;

	public SpawnPopulation[] SpawnPopulations;

	internal SpawnDistribution[] SpawnDistributions;

	internal SpawnDistribution CharDistribution;
}
