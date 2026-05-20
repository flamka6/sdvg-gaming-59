// DecompilerFi decompiler from Assembly-CSharp.dll class: GenericSpawner
using System;
using System.Collections.Generic;
using UnityEngine;

public class GenericSpawner : MonoBehaviour
{
	[Serializable]
	public class SpawnEntry
	{
		public GameObject prefab;

		public int weight = 1;

		public bool mobile;
	}

	private List<GenericSpawnPoint> spawnPoints;

	public List<SpawnEntry> prefabs;

	public int maxPopulation = 5;

	public int numToSpawnPerTickMin = 1;

	public int numToSpawnPerTickMax = 2;

	public float respawnDelayMin = 10f;

	public float respawnDelayMax = 20f;

	private bool fillOnSpawn;

	private List<GenericSpawned> spawnedObjects;

	public int currentPopulation => spawnedObjects.Count;
}
