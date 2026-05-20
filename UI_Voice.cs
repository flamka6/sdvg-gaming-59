// DecompilerFi decompiler from Assembly-CSharp.dll class: UI_Voice
using System.Collections.Generic;
using UnityEngine;

public class UI_Voice : SingletonComponent<UI_Voice>
{
	public GameObject voiceIcon;

	private Dictionary<ulong, UIVoiceIcon> iconList = new Dictionary<ulong, UIVoiceIcon>();

	public static void Started(ulong steamid, string name)
	{
		if (!(SingletonComponent<UI_Voice>.Instance == null))
		{
			UIVoiceIcon value = null;
			if (!SingletonComponent<UI_Voice>.Instance.iconList.TryGetValue(steamid, out value))
			{
				GameObject gameObject = Object.Instantiate(SingletonComponent<UI_Voice>.Instance.voiceIcon);
				gameObject.transform.SetParent(SingletonComponent<UI_Voice>.Instance.transform, worldPositionStays: false);
				UIVoiceIcon component = gameObject.GetComponent<UIVoiceIcon>();
				component.Setup(steamid, name);
				SingletonComponent<UI_Voice>.Instance.iconList.Add(steamid, component);
			}
		}
	}

	public static void Stopped(ulong steamid)
	{
		if (!(SingletonComponent<UI_Voice>.Instance == null))
		{
			UIVoiceIcon value = null;
			if (SingletonComponent<UI_Voice>.Instance.iconList.TryGetValue(steamid, out value) && (bool)value && (bool)value.gameObject)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
			SingletonComponent<UI_Voice>.Instance.iconList.Remove(steamid);
		}
	}

	public static void Volume(ulong steamid, float f)
	{
		if (!(SingletonComponent<UI_Voice>.Instance == null))
		{
			UIVoiceIcon value = null;
			if (SingletonComponent<UI_Voice>.Instance.iconList.TryGetValue(steamid, out value))
			{
				value.UpdateVolume(f);
			}
		}
	}
}
