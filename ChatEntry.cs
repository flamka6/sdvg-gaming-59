// DecompilerFi decompiler from Assembly-CSharp.dll class: ChatEntry
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class ChatEntry : MonoBehaviour
{
	public Text text;

	public RawImage avatar;

	public CanvasGroup canvasGroup;

	public float lifeStarted;

	public ulong steamid;

	public float age => Time.realtimeSinceStartup - lifeStarted;

	private void Awake()
	{
		lifeStarted = Time.realtimeSinceStartup;
	}

	public void Setup(ulong steamid, string message, float volume)
	{
		this.steamid = steamid;
		text.text = message;
		if (steamid != 0 && (bool)SingletonComponent<SteamSystem>.Instance)
		{
			avatar.texture = SingletonComponent<SteamSystem>.Instance.GetAvatarTexture(steamid);
		}
	}

	private void RemoveSelf()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		float to = 1f;
		if (age > 20f && !UIChat.isOpen)
		{
			to = 0f;
		}
		canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, to, Time.smoothDeltaTime * 6f);
	}

	public void ViewSteamProfile()
	{
		if (steamid != 0L)
		{
			SteamFriends.ActivateGameOverlayToUser("steamid", new CSteamID(steamid));
		}
	}
}
