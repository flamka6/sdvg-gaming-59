// DecompilerFi decompiler from Assembly-CSharp.dll class: UIDeathScreen
using ProtoBuf;
using System.Collections.Generic;
using UnityEngine;

public class UIDeathScreen : SingletonComponent<UIDeathScreen>
{
	public GameObject sleepingBagIconPrefab;

	public GameObject sleepingBagContainer;

	public LifeInfographic previousLifeInfographic;

	public Animator screenAnimator;

	public void OnRespawn()
	{
		ConsoleSystem.Run.Client.Normal("respawn");
	}

	private void UpdateRespawnInformation(RespawnInformation info)
	{
		previousLifeInfographic.life = info.previousLife;
		previousLifeInfographic.Refresh();
		UpdateRespawnOptions(info.spawnOptions);
	}

	private void UpdateRespawnOptions(List<RespawnInformation.SpawnOptions> spawnOptions)
	{
		sleepingBagContainer.transform.DestroyChildren();
		foreach (RespawnInformation.SpawnOptions spawnOption in spawnOptions)
		{
			GameObject gameObject = Object.Instantiate(sleepingBagIconPrefab);
			gameObject.transform.SetParent(sleepingBagContainer.transform, worldPositionStays: false);
			gameObject.GetComponent<SleepingBagButton>().Setup(spawnOption);
		}
	}

	public static void OnRespawnInformation(RespawnInformation info)
	{
		if (!(SingletonComponent<UIDeathScreen>.Instance == null))
		{
			SingletonComponent<UIDeathScreen>.Instance.UpdateRespawnInformation(info);
		}
	}

	public static void StartDeathScreenIntro()
	{
		if (!(SingletonComponent<UIDeathScreen>.Instance == null))
		{
			SingletonComponent<UIDeathScreen>.Instance.gameObject.SetActive(value: true);
			SingletonComponent<UIDeathScreen>.Instance.screenAnimator.SetTrigger("intro");
		}
	}
}
