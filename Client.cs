// DecompilerFi decompiler from Assembly-CSharp.dll class: Client
using EasyAntiCheat.Client;
using JSON;
using Network;
using ProtoBuf;
using Rust;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Client : SingletonComponent<Client>
{
	public enum ServerStatus
	{
		Normal,
		Official,
		Blacklisted
	}

	private HAuthTicket steamAuthTicket;

	private GameConfig gameConfig;

	private void OnNetworkMessage(Message packet)
	{
		if (packet.read.length > 1000)
		{
		}
		switch (packet.type)
		{
		case Message.Type.Welcome:
			OnWelcome(packet);
			break;
		case Message.Type.Approved:
			OnApproved(packet);
			break;
		case Message.Type.Entities:
			OnEntities(packet);
			break;
		case Message.Type.RPCMessage:
			OnRPCMessage(packet);
			break;
		case Message.Type.GroupChange:
			OnGroupChange(packet);
			break;
		case Message.Type.GroupDestroy:
			OnGroupDestroy(packet);
			break;
		case Message.Type.EntityDestroy:
			OnEntityDestroy(packet);
			break;
		case Message.Type.EntityPosition:
			OnEntityPositions(packet);
			break;
		case Message.Type.ConsoleCommand:
			ConsoleSystem.OnConsoleCommand(packet);
			break;
		case Message.Type.ConsoleMessage:
			ConsoleSystem.OnConsoleMessage(packet);
			break;
		case Message.Type.Effect:
			EffectNetwork.OnReceivedEffect(packet);
			break;
		case Message.Type.DisconnectReason:
		{
			string text = packet.read.String();
			UnityEngine.Debug.Log("Disconnect Reason: " + text);
			Network.Client.disconnectReason = text;
			break;
		}
		default:
			UnityEngine.Debug.LogWarning("[CLIENT][UNHANDLED] " + packet.type);
			break;
		}
	}

	private void OnWelcome(Message packet)
	{
		if (NativeMethods.SteamClient() == IntPtr.Zero)
		{
			UnityEngine.Debug.LogWarning("SteamClient isn't initialized!" + UnityEngine.Object.FindObjectOfType<SteamSystem>());
			Net.cl.Disconnect("No Steam");
			return;
		}
		byte[] authTicket = GetAuthTicket();
		if (authTicket == null)
		{
			UnityEngine.Debug.LogWarning("No Token Data!");
			Net.cl.Disconnect("No Token Data");
			return;
		}
		Runtime.UserToken = authTicket;
		if (packet.peer.write.Start())
		{
			packet.peer.write.PacketID(Message.Type.Auth);
			packet.peer.write.UInt8(228);
			Write write = packet.peer.write;
			CSteamID steamID = SteamUser.GetSteamID();
			write.UInt64(steamID.m_SteamID);
			packet.peer.write.UInt32(1252u);
			packet.peer.write.UInt32(GameManifest.Get().hash);
			packet.peer.write.BytesWithSize(authTicket);
			packet.peer.write.String(GetOSName());
			packet.peer.write.String(SteamFriends.GetPersonaName());
			packet.peer.write.Send(new SendInfo(broadcast: true));
		}
		else
		{
			UnityEngine.Debug.LogWarning("Couldn't send auth packet");
			Net.cl.Disconnect("Couldn't write auth packet");
		}
		TerrainTreeBatch.pendingRefresh = true;
	}

	private void OnApproved(Message packet)
	{
		ConnectionScreen.SetStatus("connected");
		Approval msg = Approval.Deserialize(packet.read.BytesWithSize());
		StartCoroutine(DoClientConnected(msg));
	}

	private void OnRPCMessage(Message packet)
	{
		uint uid = packet.read.UInt32();
		uint nameID = packet.read.UInt32();
		ulong sourceConnection = packet.read.UInt64();
		BaseEntity baseEntity = BaseNetworkable.clientEntities.Find(uid) as BaseEntity;
		if (!(baseEntity == null))
		{
			baseEntity.CL_RPCMessage(nameID, sourceConnection, packet);
		}
	}

	private string GetOSName()
	{
		return "windows";
	}

	public void CancelAuthTicket()
	{
		if (steamAuthTicket != HAuthTicket.Invalid)
		{
			if (NativeMethods.SteamUser() != IntPtr.Zero)
			{
				SteamUser.CancelAuthTicket(steamAuthTicket);
			}
			steamAuthTicket = HAuthTicket.Invalid;
		}
	}

	private byte[] GetAuthTicket()
	{
		CancelAuthTicket();
		byte[] array = new byte[1024];
		uint pcbTicket = 0u;
		steamAuthTicket = SteamUser.GetAuthSessionTicket(array, array.Length, out pcbTicket);
		if (pcbTicket != 0 && steamAuthTicket != HAuthTicket.Invalid)
		{
			return array.Take((int)pcbTicket).ToArray();
		}
		return null;
	}

	public void Connect(string strAddress, int port)
	{
		if (!Net.cl.Connect(strAddress, port))
		{
			UnityEngine.Debug.Log("Connect failed!");
		}
		else
		{
			NetworkInit();
		}
	}

	private void DestroyNetworkables()
	{
		if (!Engine.IsServer)
		{
			BaseEntity[] array = UnityEngine.Object.FindObjectsOfType<BaseEntity>();
			BaseEntity[] array2 = array;
			foreach (BaseEntity baseEntity in array2)
			{
				UnityEngine.Object.Destroy(baseEntity.gameObject);
			}
			UnityEngine.Debug.Log("Destroyed " + array.Length + " map networkables");
		}
	}

	private IEnumerator DoClientConnected(Approval msg)
	{
		LoadingScreen.Show();
		LoadingScreen.Update("Connection accepted");
		yield return new WaitForEndOfFrame();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != msg.level)
		{
			if (!LevelManager.IsValid(msg.level))
			{
				LoadingScreen.Update("Couldn't Load Level " + msg.level.ToUpper());
				yield return new WaitForSeconds(2f);
				Net.cl.Disconnect("Couldn't Load Level " + msg.level.ToUpper());
				yield break;
			}
			LoadingScreen.Update("Loading Level " + msg.level.ToUpper());
			yield return new WaitForEndOfFrame();
			World.Size = msg.levelSize;
			World.Seed = msg.levelSeed;
			LevelManager.LoadLevel(msg.level);
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
		}
		MainCamera.SetShouldRender(should: false);
		if ((bool)SingletonComponent<WorldSetup>.Instance)
		{
			yield return StartCoroutine(SingletonComponent<WorldSetup>.Instance.InitCoroutine());
		}
		if (World.Checksum != msg.checksum)
		{
			if (Noise.IsUsingNativeBackend())
			{
				ErrorLogger.CaptureLog("Checksum does not match (client is using native backend)", string.Empty, LogType.Error);
			}
			else
			{
				ErrorLogger.CaptureLog("Checksum does not match (client is using managed backend)", string.Empty, LogType.Error);
			}
			if (ConsoleGlobal.debugmode)
			{
				ConsoleSystem.Run.Client.Normal("data.export heightmap");
				ConsoleSystem.Run.Client.Normal("data.export topologymap");
			}
			UnityEngine.Debug.Log("Checksum does not match\n\tClient=" + World.Checksum + "\n\tServer=" + msg.checksum);
		}
		LoadingScreen.Update("Client Ready");
		if (Net.cl.IsConnected())
		{
			if (Net.cl.write.Start())
			{
				ClientReady ready = new ClientReady
				{
					clientInfo = (from x in ConsoleSystem.Index.GetAll()
						where x.isClientInfo
						select new ClientReady.ClientInfo
						{
							name = x.namefull,
							value = x.GetString()
						}).ToList()
				};
				Net.cl.write.PacketID(Message.Type.Ready);
				Net.cl.write.BytesWithSize(ready.ToProtoBytes());
				Net.cl.write.Send(new SendInfo(broadcast: true));
			}
			DestroyNetworkables();
			MainMenuSystem.Hide();
			uiPlayerPreview.Create();
		}
	}

	private void OnClientDisconnected(string strReason)
	{
		CancelAuthTicket();
		if (!Rust.Application.isQuitting)
		{
			LoadingScreen.Hide();
			GameObjectUtil.GlobalBroadcast("ClientDisconnect");
			UnityEngine.Debug.Log("Disconnected (" + strReason + ") - returning to main menu");
			LevelManager.UnloadLevel();
			ConnectionScreen.DisconnectReason(strReason);
		}
	}

	private void RunDebugCommands()
	{
		if (!BasePlayer.LocalPlayer || (!BasePlayer.LocalPlayer.IsAdmin() && !BasePlayer.LocalPlayer.IsDeveloper()) || NeedsKeyboard.AnyActive())
		{
			return;
		}
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.lookingAtEntity != null && BasePlayer.LocalPlayer.IsDeveloper())
		{
			if (UnityEngine.Input.GetKeyDown(KeyCode.X))
			{
				ConsoleSystem.Run.Client.Normal("entity.debug_toggle", BasePlayer.LocalPlayer.lookingAtEntity.net.ID);
			}
			if (UnityEngine.Input.GetKeyDown(KeyCode.Z))
			{
				ConsoleSystem.Run.Client.Normal("entity.nudge", BasePlayer.LocalPlayer.lookingAtEntity.net.ID);
			}
		}
		if (UnityEngine.Input.GetKeyDown(KeyCode.F5))
		{
			UnityEngine.Debug.Log("Looking At: " + BasePlayer.LocalPlayer.lookingAt);
			UnityEngine.Debug.Log("       Ent: " + BasePlayer.LocalPlayer.lookingAtEntity);
			UnityEngine.Debug.Log("       Pos: " + BasePlayer.LocalPlayer.lookingAtPoint);
			UnityEngine.Debug.Log("     Layer: " + ((!BasePlayer.LocalPlayer.lookingAt) ? string.Empty : LayerMask.LayerToName(BasePlayer.LocalPlayer.lookingAt.layer)));
			DDraw.Box(BasePlayer.LocalPlayer.lookingAtPoint, 0.1f, Color.yellow, 5f);
			DDraw.Text("ent: " + BasePlayer.LocalPlayer.lookingAtEntity, BasePlayer.LocalPlayer.lookingAtPoint, Color.yellow, 5f);
		}
		if (UnityEngine.Input.GetKey(KeyCode.RightShift))
		{
			if (UnityEngine.Input.GetKeyDown(KeyCode.P))
			{
				if (!SingletonComponent<CameraMan>.Instance)
				{
					GameManager.client.CreatePrefab("system/debug/debug_camera");
				}
				else
				{
					SingletonComponent<CameraMan>.Instance.enabled = !SingletonComponent<CameraMan>.Instance.enabled;
				}
			}
			if (UnityEngine.Input.GetKeyDown(KeyCode.L))
			{
				BasePlayer.LocalPlayer.movement.adminCheat = !BasePlayer.LocalPlayer.movement.adminCheat;
				UnityEngine.Debug.Log("Noclip: " + BasePlayer.LocalPlayer.movement.adminCheat);
			}
		}
		if (UnityEngine.Input.GetKey(KeyCode.F6))
		{
			DrawColliders();
		}
	}

	private void DrawColliders()
	{
		Material material = Resources.Load<Material>("materials/collider_mesh");
		Material material2 = Resources.Load<Material>("materials/collider_mesh_convex");
		Material material3 = Resources.Load<Material>("materials/collider_trigger");
		Collider[] array = Physics.OverlapSphere(MainCamera.position, 10f);
		foreach (Collider collider in array)
		{
			Material material4 = material;
			if (collider is MeshCollider)
			{
				MeshCollider meshCollider = collider as MeshCollider;
				if (meshCollider.convex)
				{
					material4 = material2;
				}
				if (collider.isTrigger)
				{
					material4 = material3;
				}
				Graphics.DrawMesh(meshCollider.sharedMesh, meshCollider.transform.localToWorldMatrix, material4, LayerMask.NameToLayer("Default"));
			}
		}
	}

	private void OnEntityDestroy(Message msg)
	{
		uint uid = msg.read.UInt32();
		BaseNetworkable.DestroyMode mode = (BaseNetworkable.DestroyMode)msg.read.UInt8();
		BaseEntity baseEntity = BaseNetworkable.clientEntities.Find(uid) as BaseEntity;
		if (!(baseEntity == null))
		{
			baseEntity.DoDestroyEffects(mode, msg);
			baseEntity.NetworkDestroy();
		}
	}

	private void OnGroupDestroy(Message msg)
	{
		uint uid = msg.read.GroupID();
		List<BaseNetworkable> list = BaseNetworkable.clientEntities.FindInGroup(uid);
		foreach (BaseNetworkable item in list)
		{
			if (!(item == BasePlayer.LocalPlayer))
			{
				item.NetworkDestroy();
			}
		}
	}

	private void OnGroupChange(Message msg)
	{
		uint uid = msg.read.EntityID();
		uint iD = msg.read.GroupID();
		BaseNetworkable baseNetworkable = BaseNetworkable.clientEntities.Find(uid);
		if (baseNetworkable != null)
		{
			baseNetworkable.net.group.ID = iD;
		}
	}

	private void OnEntities(Message packet)
	{
		uint num = packet.read.UInt32();
		Entity info = Entity.Deserialize(packet.read.BytesWithSize());
		CreateOrUpdateEntity(info, packet.time);
		packet.connection.validate.entityUpdates++;
		if (packet.read.length > 1000)
		{
		}
		if (packet.connection.validate.entityUpdates != num)
		{
			UnityEngine.Debug.LogWarning("Entities Out Of Order.. Got " + num + " expected " + packet.connection.validate.entityUpdates);
			UnityEngine.Debug.LogError("Entities Out Of Order");
			Net.cl.Disconnect("Entities Out Of Order");
			packet.connection.validate.entityUpdates = num;
		}
	}

	private static BaseEntity CreateOrUpdateEntity(Entity info, float time)
	{
		BaseEntity baseEntity = BaseNetworkable.clientEntities.Find(info.baseNetworkable.uid) as BaseEntity;
		if ((bool)baseEntity)
		{
			baseEntity.OnNetworkUpdate(info, time);
		}
		else
		{
			baseEntity = GameManager.client.CreateEntity(StringPool.Get(info.baseNetworkable.prefabID), info.baseEntity.pos, Quaternion.Euler(info.baseEntity.rot), startActive: false);
			if (baseEntity == null)
			{
				UnityEngine.Debug.LogWarning("Couldn't create network entity! (" + StringPool.Get(info.baseNetworkable.prefabID) + ")");
				return null;
			}
			baseEntity.isClient = true;
			baseEntity.gameObject.SetActive(value: true);
			baseEntity.gameObject.name = $"CL {baseEntity.gameObject.name}";
			baseEntity.ClientSpawn(info);
		}
		return baseEntity;
	}

	private void OnEntityPositions(Message packet)
	{
		while (packet.read.unread >= 28)
		{
			uint entID = packet.read.EntityID();
			Vector3 pos = packet.read.Vector3();
			Vector3 rot = packet.read.Vector3();
			UpdateEntityPosition(entID, pos, rot, packet.time);
		}
	}

	private static void UpdateEntityPosition(uint entID, Vector3 pos, Vector3 rot, float time)
	{
		BaseEntity baseEntity = BaseNetworkable.clientEntities.Find(entID) as BaseEntity;
		if (!(baseEntity == null))
		{
			baseEntity.OnPositionalFromNetwork(time, pos, rot);
		}
	}

	private void OnEnable()
	{
		gameConfig = GetComponent<GameConfig>();
		Bootstrap.Initialization();
	}

	private void NetworkInit()
	{
		Net.cl.onMessage = OnNetworkMessage;
		Net.cl.onDisconnected = OnClientDisconnected;
	}

	private void Update()
	{
		Net.cl.Cycle();
		if (MainCamera.isValid)
		{
			BuildingBlock.conditionalModelNeighbourQueue.RunQueue(1.0);
			BuildingBlock.conditionalModelUpdateQueue.RunQueue(1.0);
			DistanceFromCamera.Cycle();
			Decals.Cycle();
		}
		RunDebugCommands();
	}

	private void OnDisable()
	{
		Net.cl.Disconnect("closing");
		Net.cl.onMessage = null;
		Net.cl.onDisconnected = null;
	}

	public ServerStatus GetServerStatus(string ip)
	{
		if (gameConfig == null || !gameConfig.isLoaded)
		{
			return ServerStatus.Normal;
		}
		JSON.Array array = gameConfig.json.GetArray("servers_official");
		JSON.Array array2 = gameConfig.json.GetArray("servers_blacklist");
		foreach (Value item in array)
		{
			if (ip.StartsWith(item.Str))
			{
				return ServerStatus.Official;
			}
		}
		foreach (Value item2 in array2)
		{
			if (ip.StartsWith(item2.Str))
			{
				return ServerStatus.Blacklisted;
			}
		}
		return ServerStatus.Normal;
	}

	private void OnApplicationQuit()
	{
		Rust.Application.isQuitting = true;
		EAC.DoShutdown();
	}
}
[Factory("client")]
public class client : ConsoleSystem
{
	[Client]
	public static bool prediction = true;

	public static float tickrate = 20f;

	[Help("Max amount of unacknowledged messages before we assume we're congested", "")]
	[Client]
	public static int maxunack = 4;

	[Client]
	public static bool lerp = true;

	[Client]
	public static void connect(Arg arg)
	{
		if (Net.cl.IsConnected())
		{
			arg.ReplyWith("You're already connecting or connected to a server");
			return;
		}
		ConnectionScreen.Show();
		string @string = arg.GetString(0, "127.0.0.1:28015");
		string[] array = @string.Split(':');
		if (array.Length != 2)
		{
			arg.ReplyWith("Invalid address!");
			ConnectionScreen.FailedWith("invalid_address");
			return;
		}
		int num = array[1].ToInt();
		if (num == 0 || array[0].Length < 4)
		{
			arg.ReplyWith("Invalid address!");
			ConnectionScreen.FailedWith("invalid_address");
		}
		else if (SingletonComponent<global::Client>.Instance == null)
		{
			arg.ReplyWith("Client is missing!");
			ConnectionScreen.FailedWith("invalid_address");
		}
		else
		{
			try
			{
				SingletonComponent<global::Client>.Instance.Connect(array[0], num);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogException(ex);
				ConnectionScreen.FailedWithException(ex);
			}
			ConnectionScreen.SetStatus("connecting");
		}
	}

	[Client]
	public static void disconnect(Arg arg)
	{
		if (!Net.cl.IsConnected())
		{
			arg.ReplyWith("You're not connected");
			return;
		}
		if (SingletonComponent<global::Client>.Instance != null)
		{
			SingletonComponent<global::Client>.Instance.CancelAuthTicket();
		}
		Net.cl.Disconnect("disconnect");
	}

	[Client]
	public static void report(Arg arg)
	{
		string empty = string.Empty;
		empty += "Entity List\n";
		foreach (BaseEntity item in BaseNetworkable.clientEntities.All())
		{
			if (item.IsValid())
			{
				string text = empty;
				empty = text + item.net.ID.ToString().PadRight(10) + " " + item.LookupPrefabName().PadRight(50) + "\n";
			}
			else
			{
				string text = empty;
				empty = text + "(NOT VALID)".PadRight(10) + " " + item.LookupPrefabName().PadRight(50) + "\n";
			}
		}
		string text2 = "cl_report." + DateTime.Now.ToString() + ".txt";
		text2 = text2.Replace('\\', '-');
		text2 = text2.Replace('/', '-');
		text2 = text2.Replace(' ', '_');
		text2 = text2.Replace(':', '.');
		File.WriteAllText(text2, empty);
	}

	public static string GetCacheFolder(string folder)
	{
		string text = "cache/" + folder;
		if (Directory.Exists(text))
		{
			return text;
		}
		Directory.CreateDirectory(text);
		return text;
	}
}
