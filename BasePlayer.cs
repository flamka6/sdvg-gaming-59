// DecompilerFi decompiler from Assembly-CSharp.dll class: BasePlayer
using Network;
using ProtoBuf;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[EntityMenuHost]
public class BasePlayer : BaseCombatEntity
{
	public enum CameraMode
	{
		FirstPerson,
		ThirdPerson,
		Eyes
	}

	[Flags]
	public enum PlayerFlags
	{
		InBuildingPrivilege = 0x1,
		HasBuildingPrivilege = 0x2,
		IsAdmin = 0x4,
		ReceivingSnapshot = 0x8,
		Sleeping = 0x10,
		Spectating = 0x20,
		Wounded = 0x40,
		IsDeveloper = 0x80
	}

	[NonSerialized]
	public CameraMode currentViewMode;

	[NonSerialized]
	public CameraMode selectedViewMode;

	public PlayerModel playerModel;

	[NonSerialized]
	public bool Frozen;

	[NonSerialized]
	public PlayerVoiceRecorder voiceRecorder;

	[NonSerialized]
	public PlayerVoiceSpeaker voiceSpeaker;

	[NonSerialized]
	internal ConstructVision constructVisionObject;

	[NonSerialized]
	public GameObject lookingAt;

	[NonSerialized]
	public BaseEntity lookingAtEntity;

	[NonSerialized]
	public Vector3 lookingAtPoint;

	[NonSerialized]
	public float skinColOverride = -1f;

	[NonSerialized]
	public float skinTexOverride = -1f;

	[NonSerialized]
	public float skinMeshOverride = -1f;

	internal bool needsClothesRebuild;

	public static List<BasePlayer> visiblePlayerList = new List<BasePlayer>();

	public static BasePlayer LocalPlayer;

	private FixedRateStepped fixedrateClientTick = new FixedRateStepped
	{
		maxSteps = 5
	};

	internal float usePressTime;

	internal float lastUpdateLookingAt;

	internal int snapshotTotals;

	[InspectorFlags]
	public PlayerFlags playerFlags;

	private uint clActiveItem;

	[NonSerialized]
	private ModelState modelState = new ModelState();

	private Queue<byte[]> queuedTicks = new Queue<byte[]>();

	public PlayerEyes eyes;

	public PlayerInventory inventory;

	public PlayerBlueprints blueprints;

	public PlayerMetabolism metabolism;

	public PlayerInput input;

	public BaseMovement movement;

	public BaseCollision collision;

	public PlayerBelt belt;

	internal BoxCollider triggerCollider;

	public ulong userID;

	public string displayName;

	internal CameraMode idealViewMode
	{
		get
		{
			if (IsSpectating())
			{
				return selectedViewMode;
			}
			if (IsSleeping())
			{
				return CameraMode.Eyes;
			}
			if (IsWounded())
			{
				return CameraMode.Eyes;
			}
			if (IsDead())
			{
				return CameraMode.Eyes;
			}
			return selectedViewMode;
		}
	}

	internal bool shouldDrawBody
	{
		get
		{
			if (!IsLocalPlayer())
			{
				return true;
			}
			if (IsDead())
			{
				return false;
			}
			if (currentViewMode == CameraMode.FirstPerson)
			{
				return false;
			}
			return true;
		}
	}

	public bool constructVision
	{
		set
		{
			if ((bool)constructVisionObject)
			{
				constructVisionObject.gameObject.SetActive(value);
			}
		}
	}

	public override bool CanBeLooted(BasePlayer player)
	{
		if (player == this)
		{
			return false;
		}
		return IsWounded() || IsSleeping();
	}

	[Menu("loot", "Loot", "")]
	[Menu.Description("help_player_desc", "Access this player's inventory. Steal from them or dress them up all pretty,")]
	[Menu.Icon("player_loot")]
	[Menu.ShowIf("Menu_LootPlayer_ShowIf")]
	public void Menu_LootPlayer(BasePlayer player)
	{
		ServerRPC("RPC_LootPlayer");
		UIInventory.OpenLoot("player_corpse");
	}

	public bool Menu_LootPlayer_ShowIf(BasePlayer player)
	{
		return CanBeLooted(player);
	}

	[RPC_Client]
	private void RPC_OpenLootPanel(RPCMessage rpc)
	{
		UIInventory.OpenLoot(rpc.read.String());
	}

	public bool InFirstPersonMode()
	{
		return currentViewMode == CameraMode.FirstPerson;
	}

	public void UpdateViewMode()
	{
		CameraMode idealViewMode = this.idealViewMode;
		if (idealViewMode != currentViewMode)
		{
			currentViewMode = idealViewMode;
			OnViewModeChanged();
		}
	}

	internal virtual void OnViewModeChanged()
	{
		playerModel.drawShadowOnly = !shouldDrawBody;
		playerModel.Rebuild();
	}

	public void ModifyCamera()
	{
		Item activeItem = belt.GetActiveItem();
		if (activeItem != null)
		{
			HeldEntity heldEntity = activeItem.GetHeldEntity() as HeldEntity;
			if ((bool)heldEntity)
			{
				heldEntity.ModifyCamera();
			}
		}
	}

	[Menu("help_player", "Help Player", "")]
	[Menu.ShowIf("Menu_AssistPlayer_ShowIf")]
	[Menu.Icon("player_assist")]
	[Menu.Description("help_player_desc", "Stop this player from dying by helping them to their feet")]
	public void Menu_AssistPlayer(BasePlayer player)
	{
		ServerRPC("RPC_Assist");
	}

	public bool Menu_AssistPlayer_ShowIf(BasePlayer player)
	{
		return IsWounded();
	}

	public override void ClientInit(Entity info)
	{
		voiceSpeaker = GetComponent<PlayerVoiceSpeaker>();
		base.ClientInit(info);
		inventory.ClientInit(this);
		visiblePlayerList.RemoveAll((BasePlayer x) => x.userID == userID);
		visiblePlayerList.Add(this);
		ulong num = userID;
		CSteamID steamID = SteamUser.GetSteamID();
		if (num == steamID.m_SteamID)
		{
			InitLocalPlayer();
		}
		GameObject gameObject = GameManager.client.CreatePrefab("player/player_model", base.transform.position, Quaternion.identity);
		BaseEntityChild.Setup(gameObject, this);
		model = gameObject.GetComponent<Model>();
		playerModel = gameObject.GetComponent<PlayerModel>();
		playerModel.transform.parent = base.transform.parent;
		playerModel.drawShadowOnly = !shouldDrawBody;
		playerModel.UpdateModelState(modelState);
		playerModel.skinColor = ((!(skinColOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 5977uL) : skinColOverride);
		playerModel.skinNumber = ((!(skinTexOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 3975uL) : skinTexOverride);
		playerModel.meshNumber = ((!(skinMeshOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 2647uL) : skinMeshOverride);
		playerModel.AlwaysAnimate(IsLocalPlayer());
		Cl_ClothingChanged();
		if (!IsLocalPlayer())
		{
			GameObject gameObject2 = GameManager.client.CreatePrefab("player/player_nametag");
			gameObject2.transform.SetParent(model.headBone, worldPositionStays: false);
			PlayerNameTag component = gameObject2.GetComponent<PlayerNameTag>();
			component.Initialize(this);
		}
		if (!IsLocalPlayer())
		{
			GameObject gameObject3 = GameManager.client.CreatePrefab("player/player_collision", base.transform.position, Quaternion.identity);
			BaseEntityChild.Setup(gameObject3, this);
			collision = gameObject3.GetComponent<BaseCollision>();
			collision.Owner = this;
			collision.model = model;
			collision.transform.parent = playerModel.transform;
			collision.Initialize();
			eyes.position = eyes.source.position;
			eyes.rotation = eyes.source.rotation;
		}
	}

	internal void InitLocalPlayer()
	{
		Assert.Test(LocalPlayer != this, "LocalPlayer setup! InitLocalPlayer called multiple times!");
		LocalPlayer = this;
		GameObject gameObject = GameManager.client.CreatePrefab("player/construct_vision");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		Assert.Test(constructVisionObject == null, "constructVision setup! InitLocalPlayer called multiple times!");
		constructVisionObject = gameObject.GetComponent<ConstructVision>();
		constructVisionObject.gameObject.SetActive(value: false);
		voiceRecorder = GetComponent<PlayerVoiceRecorder>();
		voiceRecorder.Init();
		blueprints.ClientInit();
		UpdatePlayerCollider(bEnabled: true, bDucked: false);
		GameObject gameObject2 = GameManager.client.CreatePrefab("player/player_movement", base.transform.position, Quaternion.identity);
		Assert.Test(movement == null, "movement setup! InitLocalPlayer called multiple times!");
		movement = gameObject2.GetComponent<BaseMovement>();
		movement.transform.parent = base.transform.parent;
		movement.Init(this);
		metabolism.ClientInit(this);
		GlobalMessages.onInventoryChanged.Call();
	}

	public bool HasLocalControls()
	{
		if (!IsLocalPlayer())
		{
			return false;
		}
		if (IsSpectating())
		{
			return false;
		}
		if (IsDead())
		{
			return false;
		}
		if (IsSleeping())
		{
			return false;
		}
		if (IsWounded())
		{
			return false;
		}
		return true;
	}

	public override void UpdatePositionFromNetwork(Vector3 vPos)
	{
		if (!HasLocalControls())
		{
			base.UpdatePositionFromNetwork(vPos);
			eyes.position = eyes.source.position;
		}
	}

	public override void UpdateRotationFromNetwork(Quaternion qRot)
	{
		if (!HasLocalControls() && !IsSpectating())
		{
			eyes.rotation = qRot;
		}
	}

	internal override void DoClientDestroy()
	{
		visiblePlayerList.RemoveAll((BasePlayer x) => x.userID == userID);
		if (playerModel != null)
		{
			playerModel.BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
			UnityEngine.Object.Destroy(playerModel.gameObject);
		}
		if (movement != null)
		{
			movement.BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
			UnityEngine.Object.Destroy(movement.gameObject);
		}
		if (collision != null)
		{
			collision.BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
			UnityEngine.Object.Destroy(collision.gameObject);
		}
		if (constructVisionObject != null)
		{
			constructVisionObject.BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
			UnityEngine.Object.Destroy(constructVisionObject.gameObject);
		}
		inventory.DoDestroy();
		base.DoClientDestroy();
	}

	public void Cl_ClothingChanged()
	{
		if ((bool)playerModel)
		{
			needsClothesRebuild = true;
		}
	}

	private void RebuildWorldModel()
	{
		if ((bool)playerModel)
		{
			playerModel.Clear();
			if (inventory.containerWear != null)
			{
				foreach (Item item in inventory.containerWear.itemList)
				{
					if (!item.isBlueprint)
					{
						ItemModWearable component = item.info.GetComponent<ItemModWearable>();
						if ((bool)component)
						{
							component.OnDressModel(item, playerModel);
						}
					}
				}
			}
			playerModel.Rebuild();
		}
	}

	public override void OnSignal(Signal signal)
	{
		base.OnSignal(signal);
		switch (signal)
		{
		case Signal.DryFire:
			break;
		case Signal.Attack:
			playerModel.Attack();
			break;
		case Signal.Flinch_Head:
			playerModel.flinchLocation = 0u;
			playerModel.Flinch();
			break;
		case Signal.Flinch_Chest:
			playerModel.flinchLocation = 1u;
			playerModel.Flinch();
			break;
		case Signal.Flinch_Stomache:
			playerModel.flinchLocation = 2u;
			playerModel.Flinch();
			break;
		case Signal.Deploy:
			playerModel.Deploy();
			break;
		case Signal.Reload:
			playerModel.Reload();
			break;
		}
	}

	public override Transform FindBone(string strName)
	{
		if ((bool)playerModel && strName != string.Empty)
		{
			Transform transform = playerModel.FindBone(strName);
			if ((bool)transform)
			{
				return transform;
			}
		}
		return base.FindBone(strName);
	}

	private void OnDrawGizmos()
	{
		if (IsLocalPlayer() && eyes != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(eyes.position, eyes.position + eyes.Forward() * 10f);
		}
	}

	public override bool ShouldLerp()
	{
		if (IsLocalPlayer())
		{
			return false;
		}
		if (IsDead())
		{
			return false;
		}
		if (IsSleeping())
		{
			return false;
		}
		if (IsWounded())
		{
			return false;
		}
		return true;
	}

	public static BasePlayer FindByID_Clientside(ulong userID)
	{
		return visiblePlayerList.Find((BasePlayer x) => x.userID == userID);
	}

	public static float GetRandomFloatBasedOnUserID(ulong steamid, ulong seed)
	{
		int seed2 = UnityEngine.Random.seed;
		UnityEngine.Random.seed = (int)(seed + steamid);
		float result = UnityEngine.Random.Range(0f, 1f);
		UnityEngine.Random.seed = seed2;
		return result;
	}

	internal void ClientUpdate()
	{
		if (IsLocalPlayer())
		{
			ClientUpdateLocalPlayer();
		}
		if (needsClothesRebuild)
		{
			needsClothesRebuild = false;
			RebuildWorldModel();
			UpdateProtectionFromClothing();
			if (IsLocalPlayer() && (bool)SingletonComponent<uiPlayerPreview>.Instance)
			{
				SingletonComponent<uiPlayerPreview>.Instance.UpdateFrom(playerModel);
			}
		}
		modelState.holdType = HoldType.none;
		HeldEntity heldEntity = GetHeldEntity();
		if ((bool)heldEntity)
		{
			modelState.holdType = heldEntity.GetHoldType();
		}
		if ((bool)movement)
		{
			movement.gameObject.SetActive(IsAlive() && !IsSpectating());
		}
		if ((bool)playerModel)
		{
			Ray ray = eyes.Ray();
			playerModel.gameObject.SetActive(IsAlive() && !IsSpectating());
			playerModel.position = base.transform.position;
			playerModel.rotation = eyes.rotation;
			playerModel.aimAt = ray.origin + ray.direction * 100f - eyes.EyeOffset();
			playerModel.visible = !IsDead();
			playerModel.isIncapacitated = IsWounded();
			playerModel.UpdateModelState(modelState);
			playerModel.FrameUpdate();
		}
		if ((bool)voiceSpeaker)
		{
			voiceSpeaker.ClientFrame(this);
			if ((bool)playerModel)
			{
				playerModel.voiceVolume = voiceSpeaker.currentVolume;
			}
		}
	}

	public bool IsLocalPlayer()
	{
		return this == LocalPlayer;
	}

	internal void ClientUpdateLocalPlayer()
	{
		fixedrateClientTick.rate = 1f / client.tickrate;
		while (fixedrateClientTick.ShouldStep())
		{
			ClientTick(fixedrateClientTick.rate);
		}
		UpdateViewMode();
		BaseViewModel.HideViewmodel = (currentViewMode != CameraMode.FirstPerson);
		voiceRecorder.ClientFrame(this);
		if (Frozen)
		{
			return;
		}
		ContextMenuUI.FrameUpdate(this);
		if ((bool)movement)
		{
			movement.FrameUpdate(this, modelState);
		}
		input.FrameUpdate(modelState);
		HeldEntityViewAngles();
		input.ApplyViewAngles();
		eyes.FrameUpdate(MainCamera.mainCamera, modelState.ducked);
		belt.FrameUpdate();
		UpdateLookingAt();
		HeldEntityFrame();
		if (CanRotate())
		{
			Transform transform = base.transform;
			Vector3 eulerAngles = eyes.rotation.eulerAngles;
			transform.rotation = Quaternion.Euler(new Vector3(0f, eulerAngles.y, 0f));
		}
		if (IsAdmin() || IsDeveloper())
		{
			if (UnityEngine.Input.GetKeyDown(KeyCode.F3))
			{
				selectedViewMode++;
				if (selectedViewMode > CameraMode.Eyes)
				{
					selectedViewMode = CameraMode.FirstPerson;
				}
			}
		}
		else
		{
			selectedViewMode = CameraMode.FirstPerson;
		}
	}

	private void ClientTick(float fTickRate)
	{
		if (Net.cl != null && Net.cl.IsConnected() && !LoadingScreen.isOpen)
		{
			PlayerTick tick = new PlayerTick();
			InitClientTick(tick);
			input.ClientTick();
			ClientInput(tick, input.state, fTickRate);
			SendClientTick(tick);
		}
	}

	public void FixedUpdate()
	{
		if (IsLocalPlayer() && HasLocalControls() && (bool)movement && !Frozen)
		{
			movement.DoFixedUpdate(modelState);
		}
	}

	public virtual void BlockSprint(float duration)
	{
		movement.BlockSprint(duration);
	}

	public bool CanMove()
	{
		if (!HasLocalControls())
		{
			return false;
		}
		return true;
	}

	public bool CanRotate()
	{
		if (IsSpectating())
		{
			return true;
		}
		if (!HasLocalControls())
		{
			return false;
		}
		return true;
	}

	internal virtual void ClientInput(PlayerTick tick, InputState state, float fTickRate)
	{
		modelState.ducked = false;
		modelState.sprinting = false;
		modelState.sleeping = IsSleeping();
		modelState.waterLevel = WaterFactor();
		voiceRecorder.ClientInput(state);
		Item activeItem = belt.GetActiveItem();
		if (activeItem != null)
		{
			tick.activeItem = activeItem.uid;
		}
		if (HasLocalControls())
		{
			belt.ClientInput(state, fTickRate);
			UIInventory.ClientInput(state);
		}
		else
		{
			UIInventory.Close();
			MapInterface.SetOpen(open: false);
		}
		if (!Frozen)
		{
			HeldItemTick(fTickRate);
			if ((bool)movement)
			{
				movement.ClientInput(state, modelState, fTickRate);
			}
			UseAction(state);
			if (state.WasJustPressed(BUTTON.CHAT) && input.hadInputBuffer && graphics.chat && chat.enabled)
			{
				chat.open();
			}
			MapInterface.DoPlayerUpdate();
			MapInterface.SetOpen(state.IsDown(BUTTON.MAP));
		}
	}

	internal void UseAction(InputState state)
	{
		if (!state.IsDown(BUTTON.USE))
		{
			if (Time.realtimeSinceStartup - usePressTime < InputConVar.holdtime)
			{
				usePressTime = 0f;
				QuickUse();
			}
			return;
		}
		if (state.WasJustPressed(BUTTON.USE))
		{
			usePressTime = Time.realtimeSinceStartup;
		}
		if (usePressTime != 0f && Time.realtimeSinceStartup - usePressTime > InputConVar.holdtime)
		{
			usePressTime = 0f;
			LongUse();
		}
	}

	internal void QuickUse()
	{
		if (!HeldItemUse() && !(lookingAt == null))
		{
			lookingAt.SendMessage("OnUse", this, SendMessageOptions.DontRequireReceiver);
		}
	}

	internal void LongUse()
	{
		if (!(lookingAt == null))
		{
			lookingAt.SendMessage("OnUseHeld", this, SendMessageOptions.DontRequireReceiver);
		}
	}

	internal void UpdateLookingAt()
	{
		if (lastUpdateLookingAt > Time.realtimeSinceStartup)
		{
			return;
		}
		lastUpdateLookingAt = Time.realtimeSinceStartup + 0.05f;
		float num = 2f;
		lookingAt = null;
		lookingAtEntity = null;
		lookingAtPoint = eyes.position + eyes.Forward() * 64f;
		HitTest hitTest = new HitTest();
		hitTest.AttackRay = eyes.Ray();
		hitTest.MaxDistance = 64f;
		hitTest.ignoreEntity = this;
		if (GameTrace.Trace(hitTest, CollisionSettings.PlayerUse()))
		{
			lookingAtPoint = hitTest.HitPointWorld();
			if (hitTest.HitDistance > num)
			{
				return;
			}
			lookingAt = hitTest.gameObject;
		}
		if (!(lookingAt == null))
		{
			lookingAtEntity = lookingAt.ToBaseEntity();
			if ((bool)lookingAtEntity)
			{
				lookingAt = lookingAtEntity.gameObject;
			}
		}
	}

	[RPC_Client]
	private void OnDied(RPCMessage msg)
	{
		UIDeathScreen.StartDeathScreenIntro();
		UIInventory.Close();
	}

	[RPC_Client]
	private void OnRespawnInformation(RPCMessage msg)
	{
		UIDeathScreen.OnRespawnInformation(RespawnInformation.Deserialize(msg.read.BytesWithSize()));
		UIInventory.Close();
	}

	public void OnLand(float fVelocity)
	{
		Effect.client.Run("fx/screen_land");
		if (fVelocity < -5f)
		{
			BlockSprint(1f);
		}
		if (fVelocity < -8f)
		{
			ServerRPC("OnPlayerLanded", fVelocity);
		}
	}

	[RPC_Client]
	private void StartLoading(RPCMessage msg)
	{
		MainCamera.SetShouldRender(should: false);
		snapshotTotals = 0;
		LoadingScreen.Update("Receiving Data");
		LoadingScreen.Show();
		TerrainTreeBatch.pendingRefresh = true;
	}

	[RPC_Client]
	private void FinishLoading(RPCMessage msg)
	{
		StartCoroutine(FinishedLoadingRoutine());
	}

	private IEnumerator FinishedLoadingRoutine()
	{
		LoadingScreen.Update("Warming Up");
		yield return new WaitForEndOfFrame();
		BuildingBlock.conditionalModelNeighbourQueue.Clear();
		LoadingScreen.Update("Refreshing Dynamic Decor");
		yield return new WaitForEndOfFrame();
		eyes.FrameUpdate(MainCamera.mainCamera, ducked: false);
		DecorSpawn.RefreshAll();
		GrassSpawn.RefreshAll();
		if ((bool)SingletonComponent<CullGrid>.Instance)
		{
			SingletonComponent<CullGrid>.Instance.Refresh();
		}
		if ((bool)TerrainMeta.TreeBatch)
		{
			TerrainMeta.TreeBatch.Refresh();
		}
		yield return new WaitForSeconds(0.5f);
		LoadingScreen.Update("Entering Game");
		yield return new WaitForSeconds(0.5f);
		MainCamera.SetShouldRender(should: true);
		MainMenuSystem.Hide();
		LoadingScreen.Hide();
		ServerRPC("ClientLoadingComplete");
	}

	[RPC_Client]
	private void UnlockedBlueprint(RPCMessage msg)
	{
	}

	[RPC_Client]
	private void DirectionalDamage(RPCMessage msg)
	{
		Vector3 pos = msg.read.Vector3();
		if ((bool)SingletonComponent<UIUnderlay>.Instance)
		{
			SingletonComponent<UIUnderlay>.Instance.DirectionalDamage(pos);
		}
	}

	public bool HasPlayerFlag(PlayerFlags f)
	{
		return (playerFlags & f) == f;
	}

	public bool IsReceivingSnapshot()
	{
		return HasPlayerFlag(PlayerFlags.ReceivingSnapshot);
	}

	public bool IsAdmin()
	{
		return HasPlayerFlag(PlayerFlags.IsAdmin);
	}

	public bool IsDeveloper()
	{
		return HasPlayerFlag(PlayerFlags.IsDeveloper);
	}

	private Item GetHeldItem()
	{
		return belt.GetActiveItem();
	}

	private HeldEntity GetHeldEntity()
	{
		if (IsLocalPlayer())
		{
			Item heldItem = GetHeldItem();
			if (heldItem == null)
			{
				return null;
			}
			HeldEntity heldEntity = heldItem.GetHeldEntity() as HeldEntity;
			if (heldEntity == null)
			{
				return null;
			}
			if (heldEntity.ownerPlayer != this)
			{
				return null;
			}
			return heldEntity;
		}
		if (clActiveItem == 0)
		{
			return null;
		}
		Item item = inventory.containerBelt.FindItemByUID(clActiveItem);
		if (item == null)
		{
			return null;
		}
		return item.GetHeldEntity() as HeldEntity;
	}

	private void HeldEntityViewAngles()
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (!(heldEntity == null) && !(heldEntity.ownerPlayer != this))
		{
			heldEntity.EditViewAngles();
		}
	}

	private void HeldEntityFrame()
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (!(heldEntity == null) && !(heldEntity.ownerPlayer != this))
		{
			heldEntity.Frame();
		}
	}

	private void HeldItemTick(float delta)
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (!(heldEntity == null) && !(heldEntity.ownerPlayer != this))
		{
			heldEntity.OnTick(delta);
		}
	}

	private bool HeldItemUse()
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (heldEntity == null)
		{
			return false;
		}
		if (heldEntity.ownerPlayer != this)
		{
			return false;
		}
		return false;
	}

	public void HeldEntityStart()
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (!(heldEntity == null))
		{
			heldEntity.OnDeploy();
		}
	}

	public void HeldEntityEnd()
	{
		Assert.Test(IsLocalPlayer(), "Not Local Player!");
		HeldEntity heldEntity = GetHeldEntity();
		if (!(heldEntity == null))
		{
			heldEntity.OnHolster();
		}
	}

	[RPC_Client]
	private void OnModelState(RPCMessage data)
	{
		ModelState.Deserialize(data.read.BytesWithSize(), modelState);
		OnModelStateChanged();
	}

	private void OnModelStateChanged()
	{
		if (!IsLocalPlayer() && playerModel != null)
		{
			playerModel.UpdateModelState(modelState);
		}
	}

	public void P2PMessage(P2PMessages.Type type, BinaryReader data)
	{
		switch (type)
		{
		case P2PMessages.Type.VOICE:
			voiceSpeaker.Receive(data);
			break;
		}
	}

	public void P2PBroadcast(float radius, P2PMessages.Type type, byte[] data, bool includeSelf = true)
	{
		Vector3 position = base.transform.position;
		using (MemoryStream memoryStream = new MemoryStream(data.Length + 1))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write((byte)type);
				binaryWriter.Write(data);
				byte[] array = memoryStream.ToArray();
				foreach (BasePlayer visiblePlayer in visiblePlayerList)
				{
					if (!(visiblePlayer == this) && !(Vector3.Distance(position, visiblePlayer.transform.position) > radius) && visiblePlayer.userID != 0L)
					{
						SteamNetworking.SendP2PPacket(new CSteamID(visiblePlayer.userID), array, (uint)(data.Length + 1), EP2PSend.k_EP2PSendReliable);
					}
				}
				if (includeSelf)
				{
					SingletonComponent<SteamSystem>.Instance.ProcessSteamNetworkingPacket(array, new CSteamID(userID));
				}
			}
		}
	}

	public bool IsSleeping()
	{
		return HasPlayerFlag(PlayerFlags.Sleeping);
	}

	public bool IsSpectating()
	{
		return HasPlayerFlag(PlayerFlags.Spectating);
	}

	public bool CanBuild()
	{
		if (!HasPlayerFlag(PlayerFlags.InBuildingPrivilege))
		{
			return true;
		}
		return HasPlayerFlag(PlayerFlags.HasBuildingPrivilege);
	}

	public void SendProjectileAttack(PlayerProjectileAttack attack)
	{
		ServerRPC("OnProjectileAttack", attack.ToProtoBytes());
	}

	public void SharedProjectileAttack(HitInfo info)
	{
		if (info.HitEntity != null)
		{
			info.HitEntity.OnAttacked(info);
		}
		if (base.isServer)
		{
			Effect.server.ImpactEffect(info);
		}
		else
		{
			Effect.client.ImpactEffect(info);
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.basePlayer == null)
		{
			return;
		}
		ProtoBuf.BasePlayer basePlayer = info.msg.basePlayer;
		userID = basePlayer.userid;
		displayName = basePlayer.name;
		playerFlags = (PlayerFlags)basePlayer.playerFlags;
		if (basePlayer.metabolism != null)
		{
			metabolism.Load(basePlayer.metabolism);
		}
		if (basePlayer.inventory != null)
		{
			inventory.Load(basePlayer.inventory);
		}
		if (IsAdmin() || IsDeveloper())
		{
			skinColOverride = basePlayer.skinCol;
			skinTexOverride = basePlayer.skinTex;
			skinMeshOverride = basePlayer.skinMesh;
			if ((bool)playerModel)
			{
				float num = playerModel.skinColor + playerModel.skinNumber + playerModel.meshNumber;
				playerModel.skinColor = ((!(skinColOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 5977uL) : skinColOverride);
				playerModel.skinNumber = ((!(skinTexOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 3975uL) : skinTexOverride);
				playerModel.meshNumber = ((!(skinMeshOverride >= 0f)) ? GetRandomFloatBasedOnUserID(userID, 2647uL) : skinMeshOverride);
				if (num != playerModel.skinColor + playerModel.skinNumber + playerModel.meshNumber)
				{
					playerModel.Rebuild();
				}
			}
		}
		if (basePlayer.modelState != null)
		{
			modelState = basePlayer.modelState;
			OnModelStateChanged();
		}
		if (info.msg.basePlayer.persistantData != null)
		{
			ClientUpdatePersistantData(info.msg.basePlayer.persistantData);
		}
		clActiveItem = basePlayer.heldEntity;
	}

	[RPC_Client]
	private void ForcePositionTo(RPCMessage msg)
	{
		Vector3 vector = msg.read.Vector3();
		UpdatePositionFromNetwork(vector);
		if ((bool)movement)
		{
			movement.TeleportTo(vector, this);
		}
	}

	private void InitClientTick(PlayerTick tick)
	{
		tick.activeItem = 0u;
		tick.inputState = null;
	}

	internal void SendClientTick(PlayerTick tick)
	{
		tick.inputState = input.state.current;
		tick.position = base.transform.position;
		tick.eyePos = eyes.position;
		tick.modelState = modelState;
		if (Net.cl.write.Start())
		{
			Net.cl.write.PacketID(Message.Type.Tick);
			Net.cl.write.BytesWithSize(tick.ToProtoBytes());
			Net.cl.write.Send(new SendInfo(broadcast: true));
		}
	}

	public bool IsWounded()
	{
		return HasPlayerFlag(PlayerFlags.Wounded);
	}

	public override BasePlayer ToPlayer()
	{
		return this;
	}

	public override float StartHealth()
	{
		return UnityEngine.Random.Range(50f, 60f);
	}

	public override float StartMaxHealth()
	{
		return 100f;
	}

	public override void Awake()
	{
		base.Awake();
		inventory = GetComponent<PlayerInventory>();
		blueprints = GetComponent<PlayerBlueprints>();
		metabolism = GetComponent<PlayerMetabolism>();
		eyes = GetComponent<PlayerEyes>();
		input = GetComponent<PlayerInput>();
		belt = GetComponent<PlayerBelt>();
	}

	public override void InitShared()
	{
		baseProtection = ScriptableObject.CreateInstance<ProtectionProperties>();
		base.InitShared();
	}

	public override void DestroyShared()
	{
		UnityEngine.Object.Destroy(baseProtection);
		base.DestroyShared();
	}

	public void Update()
	{
		if (base.isClient)
		{
			ClientUpdate();
		}
	}

	public float MaxDeployDistance(Item item)
	{
		return 8f;
	}

	public void ClientUpdatePersistantData(PersistantPlayer data)
	{
		blueprints.ClientUpdate(data);
	}

	public float GetSpeed(bool bRunning, bool bDucking)
	{
		if (bDucking)
		{
			return 2f;
		}
		if (bRunning)
		{
			return 6f;
		}
		return 3f;
	}

	public override void OnAttacked(HitInfo info)
	{
		if (TestAttack(info))
		{
			base.OnAttacked(info);
		}
	}

	public void UpdatePlayerCollider(bool bEnabled, bool bDucked)
	{
		if (triggerCollider == null)
		{
			triggerCollider = base.gameObject.GetComponent<BoxCollider>();
		}
		triggerCollider.enabled = bEnabled;
		triggerCollider = base.gameObject.GetComponent<BoxCollider>();
		triggerCollider.isTrigger = true;
	}

	public bool CanAttack()
	{
		bool flag = modelState.waterLevel > 0.6f;
		if (movement != null)
		{
			if (movement.adminCheat)
			{
				return true;
			}
			if (movement.IsRunning)
			{
				return false;
			}
			if (!flag && !movement.IsGrounded)
			{
				return false;
			}
		}
		if (!flag && !modelState.onground)
		{
			return false;
		}
		if (modelState.waterLevel > 0.75f)
		{
			return false;
		}
		return true;
	}

	public bool IsOnGround()
	{
		if (movement != null)
		{
			return movement.IsGrounded;
		}
		return modelState.onground;
	}

	public bool IsRunning()
	{
		if (movement != null)
		{
			return movement.IsRunning;
		}
		if (modelState != null)
		{
			return modelState.sprinting;
		}
		return false;
	}

	public bool IsDucked()
	{
		if (movement != null)
		{
			return movement.IsDucked;
		}
		if (modelState != null)
		{
			return modelState.ducked;
		}
		return false;
	}

	public void ChatMessage(string msg)
	{
		if (base.isClient)
		{
			ConsoleSystem.Run.Client.Normal("chat.add", 0, msg);
		}
	}

	public void ConsoleMessage(string msg)
	{
		if (base.isClient)
		{
			ConsoleSystem.Run.Client.Normal("echo " + msg);
		}
	}

	private void UpdateProtectionFromClothing()
	{
		baseProtection.Clear();
		foreach (Item item in inventory.containerWear.itemList)
		{
			if (!item.isBlueprint)
			{
				ItemModWearable component = item.info.GetComponent<ItemModWearable>();
				if (!(component == null))
				{
					component.CollectProtection(item, baseProtection);
				}
			}
		}
		for (int i = 0; i < baseProtection.amounts.Length; i++)
		{
			baseProtection.amounts[i] *= 0.2f;
		}
	}
}
