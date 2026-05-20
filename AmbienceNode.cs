// DecompilerFi decompiler from Assembly-CSharp.dll class: AmbienceNode
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbienceNode : MonoBehaviour
{
	private Sound sound;

	private float tickInterval = 0.75f;

	private float crossfadeTime = 5f;

	private float lastCrossfade;

	private int readingsToKeep = 5;

	private Queue<int> biomeReadings = new Queue<int>();

	private Queue<int> topologyReadings = new Queue<int>();

	private TerrainTopology.Enum currentTopology;

	private TerrainBiome.Enum currentBiome;

	private AmbienceManager manager;

	private void Start()
	{
		manager = base.gameObject.GetComponentInParent<AmbienceManager>();
		SoundDefinition soundToPlay = GetSoundToPlay();
		if (!(soundToPlay == null))
		{
			StartSound(soundToPlay);
			StartTick();
		}
	}

	public void StartTick()
	{
		StartCoroutine("Tick");
	}

	private IEnumerator Tick()
	{
		while (true)
		{
			ReadEnvironment();
			UpdateCurrentEnvironment();
			UpdateSound();
			yield return new WaitForSeconds(tickInterval);
		}
	}

	private void UpdateSound()
	{
		if (Time.time > lastCrossfade + crossfadeTime)
		{
			SoundDefinition soundToPlay = GetSoundToPlay();
			if (sound.definition != soundToPlay)
			{
				CrossfadeTo(soundToPlay);
			}
		}
	}

	public void PlaySting()
	{
		SoundDefinition stingToPlay = GetStingToPlay();
		if (!(stingToPlay == null))
		{
			SoundManager.PlayOneshot(GetStingToPlay(), base.gameObject);
		}
	}

	private SoundDefinition GetSoundToPlay()
	{
		return manager.GetSoundForEnvironment(currentBiome, currentTopology);
	}

	private SoundDefinition GetStingToPlay()
	{
		return manager.GetStingForEnvironment(currentBiome, currentTopology);
	}

	private void ReadEnvironment()
	{
		if ((bool)TerrainMeta.BiomeMap)
		{
			biomeReadings.Enqueue(TerrainMeta.BiomeMap.GetBiomeMaxType(base.gameObject.transform.position));
			if (biomeReadings.Count > readingsToKeep)
			{
				biomeReadings.Dequeue();
			}
		}
		if ((bool)TerrainMeta.TopologyMap)
		{
			topologyReadings.Enqueue(TerrainMeta.TopologyMap.GetTopology(base.gameObject.transform.position));
			if (topologyReadings.Count > readingsToKeep)
			{
				topologyReadings.Dequeue();
			}
		}
	}

	private void UpdateCurrentEnvironment()
	{
		currentBiome = (TerrainBiome.Enum)GetMostCommonReading(biomeReadings);
		currentTopology = (TerrainTopology.Enum)GetMostCommonReading(topologyReadings);
	}

	private int GetMostCommonReading(Queue<int> readings)
	{
		if (readings.Count > 0)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num = readings.Peek();
			{
				foreach (int reading in readings)
				{
					if (dictionary.ContainsKey(reading))
					{
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3 = dictionary2 = dictionary;
						int key;
						int key2 = key = reading;
						key = dictionary2[key];
						dictionary3[key2] = key + 1;
						if (dictionary[reading] > dictionary[num])
						{
							num = reading;
						}
					}
					else
					{
						dictionary.Add(reading, 1);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private void StartSound(SoundDefinition def)
	{
		sound = SoundManager.CreateSound(def, base.gameObject);
		sound.FadeIn(crossfadeTime * 0.75f);
		sound.Play();
	}

	private void CrossfadeTo(SoundDefinition def)
	{
		lastCrossfade = Time.time;
		sound.FadeOutAndRecycle(crossfadeTime);
		StartSound(def);
	}
}
