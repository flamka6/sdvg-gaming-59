// DecompilerFi decompiler from Assembly-CSharp.dll class: LifeInfographic
using ProtoBuf;
using System;
using UnityEngine;
using UnityEngine.UI;

public class LifeInfographic : MonoBehaviour
{
	[NonSerialized]
	public PlayerLifeStory life;

	public GameObject container;

	public void Refresh()
	{
		for (int i = 0; i < container.transform.childCount; i++)
		{
			container.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		if (life != null)
		{
			Refresh_Age();
			Refresh_Death();
			BroadcastMessage("InfographicUpdated", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Refresh_Age()
	{
		if (life.secondsSleeping > 120f)
		{
			Show("age.sleep");
		}
		else
		{
			Show("age");
		}
	}

	private void Refresh_Death()
	{
		if (life.deathInfo.attackerSteamID != 0)
		{
			if (string.IsNullOrEmpty(life.deathInfo.inflictorName))
			{
				Show("death.player");
			}
			else
			{
				Show("death.player.weapon");
			}
		}
		else
		{
			Show("death.unknown");
		}
	}

	private void Show(string name, ulong steamid = 0)
	{
		Transform transform = container.transform.Find(name);
		transform.gameObject.SetActive(value: true);
		if (steamid == 0)
		{
			return;
		}
		Transform transform2 = transform.FindChildRecursive("avatar");
		if ((bool)transform2)
		{
			RawImage component = transform2.GetComponent<RawImage>();
			if ((bool)component)
			{
				component.texture = SingletonComponent<SteamSystem>.Instance.GetAvatarTexture(steamid);
			}
		}
	}
}
