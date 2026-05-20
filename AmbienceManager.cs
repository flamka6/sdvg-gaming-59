// DecompilerFi decompiler from Assembly-CSharp.dll class: AmbienceManager
using System;
using System.Collections.Generic;
using UnityEngine;

public class AmbienceManager : MonoBehaviour
{
	[Serializable]
	public class AmbienceEnvironment
	{
		public string environmentName;

		public SoundDefinition baseSound;

		public SoundDefinition[] stingSounds;

		[InspectorFlags]
		public TerrainBiome.Enum biomes = (TerrainBiome.Enum)(-1);

		[InspectorFlags]
		public TerrainTopology.Enum topologies = (TerrainTopology.Enum)(-1);

		public bool night;

		public bool day;
	}

	public int nodeCount = 5;

	public int nodeDistance = 10;

	public float stingFrequency = 30f;

	public float stingFrequencyVariance = 15f;

	public GameObject ambienceNode;

	private List<AmbienceNode> nodes = new List<AmbienceNode>();

	public List<AmbienceEnvironment> ambienceMappings = new List<AmbienceEnvironment>();

	private void Start()
	{
		CreateNodes();
		QueueSting();
	}

	private void CreateNodes()
	{
		for (int i = 0; i < nodeCount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(ambienceNode);
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.localPosition = Vector3.zero;
			if (nodeCount > 1)
			{
				gameObject.transform.Translate(nodeDistance, 0f, 0f);
				gameObject.transform.RotateAround(base.gameObject.transform.position, Vector3.up, 360 / nodeCount * i);
			}
			nodes.Add(gameObject.GetComponent<AmbienceNode>());
		}
	}

	private void PlaySting()
	{
		AmbienceNode ambienceNode = nodes.PickRandom();
		ambienceNode.PlaySting();
		QueueSting();
	}

	private void QueueSting()
	{
		Invoke("PlaySting", stingFrequency + UnityEngine.Random.Range(0f - stingFrequencyVariance, stingFrequencyVariance));
	}

	public SoundDefinition GetSoundForEnvironment(TerrainBiome.Enum biome, TerrainTopology.Enum topology)
	{
		return GetAmbienceEnvironment(biome, topology).baseSound;
	}

	public SoundDefinition GetStingForEnvironment(TerrainBiome.Enum biome, TerrainTopology.Enum topology)
	{
		AmbienceEnvironment ambienceEnvironment = GetAmbienceEnvironment(biome, topology);
		if (ambienceEnvironment.stingSounds.Length == 0)
		{
			return null;
		}
		return ambienceEnvironment.stingSounds[UnityEngine.Random.Range(0, ambienceEnvironment.stingSounds.Length)];
	}

	private AmbienceEnvironment GetAmbienceEnvironment(TerrainBiome.Enum biome, TerrainTopology.Enum topology)
	{
		int num = 0;
		AmbienceEnvironment result = ambienceMappings[0];
		foreach (AmbienceEnvironment ambienceMapping in ambienceMappings)
		{
			int num2 = MappingScore(ambienceMapping, biome, topology);
			if (num2 > num)
			{
				num = num2;
				result = ambienceMapping;
			}
		}
		return result;
	}

	private int MappingScore(AmbienceEnvironment environment, TerrainBiome.Enum biome, TerrainTopology.Enum topology)
	{
		int num = 0;
		if (environment.day && TOD_Sky.Instance.IsDay)
		{
			num++;
		}
		if (environment.night && TOD_Sky.Instance.IsNight)
		{
			num++;
		}
		if (environment.biomes != (TerrainBiome.Enum)(-1))
		{
			num -= 10;
			if ((environment.biomes & biome) != 0)
			{
				num += 11;
			}
		}
		if (environment.topologies != (TerrainTopology.Enum)(-1))
		{
			num -= 10;
			if ((environment.topologies & topology) != 0)
			{
				num += 12;
			}
		}
		return num;
	}
}
