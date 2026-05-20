// DecompilerFi decompiler from Assembly-CSharp.dll class: SteamSystem
using Rust;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Cloud.Analytics;

public class SteamSystem : SingletonComponent<SteamSystem>
{
	private class SteamAvatarCache
	{
		public static List<SteamAvatarCache> avatarsLoading = new List<SteamAvatarCache>();

		public static List<SteamAvatarCache> avatars = new List<SteamAvatarCache>();

		public Texture2D texture;

		public ulong steamid;

		public int imageId = -1;

		public static Texture FindTexture(ulong steamid)
		{
			SteamAvatarCache steamAvatarCache = avatars.Find((SteamAvatarCache x) => x.steamid == steamid);
			if (steamAvatarCache != null)
			{
				return steamAvatarCache.texture;
			}
			SteamAvatarCache steamAvatarCache2 = new SteamAvatarCache();
			steamAvatarCache2.texture = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
			steamAvatarCache2.steamid = steamid;
			steamAvatarCache2.imageId = SteamFriends.GetMediumFriendAvatar(new CSteamID(steamid));
			SteamAvatarCache steamAvatarCache3 = steamAvatarCache2;
			steamAvatarCache3.texture.name = "SteamAvatar_" + steamid;
			steamAvatarCache3.texture.filterMode = FilterMode.Trilinear;
			steamAvatarCache3.texture.wrapMode = TextureWrapMode.Clamp;
			steamAvatarCache3.texture.anisoLevel = 8;
			for (int i = 0; i < steamAvatarCache3.texture.width; i++)
			{
				for (int j = 0; j < steamAvatarCache3.texture.height; j++)
				{
					steamAvatarCache3.texture.SetPixel(i, j, new Color32(0, 0, 0, byte.MaxValue));
				}
			}
			steamAvatarCache3.texture.Apply();
			avatars.Add(steamAvatarCache3);
			avatarsLoading.Add(steamAvatarCache3);
			steamAvatarCache3.Load();
			return steamAvatarCache3.texture;
		}

		public void Load()
		{
			imageId = SteamFriends.GetMediumFriendAvatar(new CSteamID(steamid));
			if (imageId <= 0 || !SteamUtils.GetImageSize(imageId, out uint pnWidth, out uint pnHeight))
			{
				return;
			}
			if (pnWidth != texture.width && pnHeight != texture.height)
			{
				avatarsLoading.Remove(this);
				return;
			}
			int num = (int)(4 * pnWidth * pnHeight);
			byte[] array = new byte[num];
			if (!SteamUtils.GetImageRGBA(imageId, array, num))
			{
				return;
			}
			for (int i = 0; i < pnWidth; i++)
			{
				for (int j = 0; j < pnHeight; j++)
				{
					int num2 = (j * (int)pnWidth + i) * 4;
					byte r = array[num2];
					byte g = array[num2 + 1];
					byte b = array[num2 + 2];
					byte a = array[num2 + 3];
					texture.SetPixel(i, (int)(pnHeight - 1) - j, new Color32(r, g, b, a));
				}
			}
			texture.Apply();
			avatarsLoading.Remove(this);
		}

		public static void Cycle()
		{
			if (avatarsLoading.Count != 0)
			{
				SteamAvatarCache[] array = avatarsLoading.ToArray();
				foreach (SteamAvatarCache steamAvatarCache in array)
				{
					steamAvatarCache.Load();
				}
			}
		}
	}

	public static AppId_t STEAM_APPID = new AppId_t(252490u);

	public static ulong localSteamID = 0uL;

	public static string localName = "localName";

	public static string currentVersion = "unset";

	public static bool isInitialized = false;

	protected Callback<P2PSessionRequest_t> callbackP2PSessionRequest;

	private SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;

	public static string availableVersion
	{
		get
		{
			string pchName = string.Empty;
			SteamApps.GetCurrentBetaName(out pchName, 512);
			if (pchName == "development")
			{
				pchName = "dev";
			}
			return SteamApps.GetAppBuildId().ToString() + pchName;
		}
	}

	public static void Init()
	{
		if (SingletonComponent<SteamSystem>.Instance == null)
		{
			UnityEngine.Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/steam"));
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (!isInitialized)
		{
			if (!SelfTest())
			{
				return;
			}
			if (!isInitialized)
			{
				UnityEngine.Debug.LogError("[Steamworks.NET] Not initialized!");
				return;
			}
		}
		m_SteamAPIWarningMessageHook = SteamAPIDebugTextHook;
		SteamClient.SetWarningMessageHook(m_SteamAPIWarningMessageHook);
		CSteamID steamID = SteamUser.GetSteamID();
		localSteamID = steamID.m_SteamID;
		localName = SteamFriends.GetPersonaName();
		try
		{
			CSteamID steamID2 = SteamUser.GetSteamID();
			UnityAnalytics.SetUserId(steamID2.m_SteamID.ToString());
			UnityAnalytics.StartSDK("de8e4725-b1c5-4a1c-bc6e-94ab2065f140");
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning("UnityAnalytics Error: " + ex.Message);
		}
		callbackP2PSessionRequest = Callback<P2PSessionRequest_t>.Create(CBACK_P2PSessionRequest);
	}

	private void CBACK_P2PSessionRequest(P2PSessionRequest_t rq)
	{
		SteamNetworking.AcceptP2PSessionWithUser(rq.m_steamIDRemote);
	}

	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
		UnityEngine.Debug.LogWarning("[Steam] " + pchDebugText);
	}

	private void Update()
	{
		SteamAPI.RunCallbacks();
		SteamAvatarCache.Cycle();
		using (new TimeWarning("SteamNetworking.IsP2PPacketAvailable", 5L))
		{
			uint pcubMsgSize = 0u;
			while (SteamNetworking.IsP2PPacketAvailable(out pcubMsgSize))
			{
				byte[] array = new byte[pcubMsgSize];
				if (SteamNetworking.ReadP2PPacket(array, pcubMsgSize, out pcubMsgSize, out CSteamID psteamIDRemote))
				{
					ProcessSteamNetworkingPacket(array, psteamIDRemote);
				}
			}
		}
	}

	public void ProcessSteamNetworkingPacket(byte[] data, CSteamID steamid)
	{
		BasePlayer basePlayer = BasePlayer.FindByID_Clientside(steamid.m_SteamID);
		if (!(basePlayer == null))
		{
			using (MemoryStream input = new MemoryStream(data, writable: false))
			{
				using (BinaryReader binaryReader = new BinaryReader(input))
				{
					P2PMessages.Type type = (P2PMessages.Type)binaryReader.ReadByte();
					basePlayer.P2PMessage(type, binaryReader);
				}
			}
		}
	}

	private void OnDestroy()
	{
		using (new TimeWarning("Steamapid Shutdown"))
		{
			SteamAPI.Shutdown();
		}
	}

	public Texture GetAvatarTexture(ulong steamid)
	{
		SteamFriends.RequestUserInformation(new CSteamID(steamid), bRequireNameOnly: false);
		return SteamAvatarCache.FindTexture(steamid);
	}

	public static bool SelfTest()
	{
		if (!Packsize.Test())
		{
			UnityEngine.Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.");
			return false;
		}
		if (!DllCheck.Test())
		{
			UnityEngine.Debug.LogWarning("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.");
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(STEAM_APPID))
			{
				Rust.Application.Quit();
				return false;
			}
		}
		catch (DllNotFoundException arg)
		{
			UnityEngine.Debug.LogWarning("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. Running without Steam integration.\n" + arg);
			isInitialized = false;
			return true; // Allow game to run without Steam
		}
		isInitialized = SteamAPI.Init();
		if (!isInitialized)
		{
			UnityEngine.Debug.LogWarning("[Steamworks.NET] SteamAPI_Init() failed. Running without Steam integration. Is Steam running?");
			isInitialized = false;
			return true; // Allow game to run without Steam
		}
		currentVersion = availableVersion;
		return true;
	}
}
