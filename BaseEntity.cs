// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseEntity
using GameMenu;
using Network;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class BaseEntity : BaseNetworkable, IProvider, IEntitySource
{
	public class EntityMenuHost : Attribute
	{
	}

	public class Menu : Attribute
	{
		[Serializable]
		public struct Option
		{
			public Translate.Phrase name;

			public Translate.Phrase description;

			public Sprite icon;

			public int order;
		}

		public class Description : Attribute
		{
			public string token;

			public string english;

			public Description(string t, string e)
			{
				token = t;
				english = e;
			}
		}

		public class Icon : Attribute
		{
			public string icon;

			public Icon(string i)
			{
				icon = i;
			}
		}

		public class ShowIf : Attribute
		{
			public string test;

			public ShowIf(string testFunc = "")
			{
				test = testFunc;
			}
		}

		public string phrase;

		public string english;

		public string optionsVariable;

		public Menu(string optionsVariable)
		{
			this.optionsVariable = optionsVariable;
		}

		public Menu(string menuPhrase, string menuEnglish, string menuTestFunc = "")
		{
			phrase = menuPhrase;
			english = menuEnglish;
		}
	}

	[Serializable]
	public struct MovementModify
	{
		public float drag;
	}

	[Flags]
	public enum Flags
	{
		Placeholder = 0x1,
		On = 0x2,
		OnFire = 0x4,
		Open = 0x8,
		Locked = 0x10,
		Debugging = 0x20,
		Disabled = 0x40
	}

	public class RPC_Shared : Attribute
	{
	}

	public struct RPCMessage
	{
		public Connection connection;

		public BasePlayer player;

		public float time;

		public Read read;
	}

	public class RPC_Client : RPC_Shared
	{
	}

	private struct CallInfo
	{
		public MethodInfo method;

		public object thisObject;
	}

	public class RPCCache
	{
		public string name;

		public Action<RPCMessage> action;

		public bool isServer;

		public bool isClient;
	}

	public enum Signal
	{
		Attack,
		DryFire,
		Reload,
		Deploy,
		Flinch_Head,
		Flinch_Chest,
		Flinch_Stomache
	}

	public enum Slot
	{
		Lock,
		Count
	}

	public static class Util
	{
	}

	private Option[] cachedMenuOptions;

	public Model model;

	public Ragdoll ragdoll;

	[NonSerialized]
	public double lastPositionTime = -1.0;

	[NonSerialized]
	public bool hasEntityMenus;

	[NonSerialized]
	public List<BaseEntity> cl_children;

	internal PositionLerp positionLerp;

	internal bool wasDisabled;

	[NonSerialized]
	protected bool isNearToCamera;

	[InspectorFlags]
	public Flags flags;

	[NonSerialized]
	public EntityRef parentEntity;

	[NonSerialized]
	public Vector3 parentLocalPos;

	[NonSerialized]
	public Quaternion parentLocalRot;

	internal BaseEntity addedToParentEntity;

	public Dictionary<uint, RPCCache> rpcCache;

	public bool enableSaving = true;

	[Tooltip("If enabled the entity will send to everyone on the server - regardless of position")]
	public bool globalBroadcast;

	public bool syncPosition;

	private EntityRef[] entitySlots = new EntityRef[1];

	[NonSerialized]
	public uint parentBone;

	protected List<TriggerBase> triggers;

	public Option[] GetEntityMenu(BasePlayer player)
	{
		if (player == this)
		{
			return null;
		}
		if (cachedMenuOptions != null)
		{
			for (int i = 0; i < cachedMenuOptions.Length; i++)
			{
				if (cachedMenuOptions[i].testEnable != null)
				{
					cachedMenuOptions[i].disabled = !cachedMenuOptions[i].testEnable();
				}
			}
			return (from x in cachedMenuOptions
				where !x.disabled
				select x).ToArray();
		}
		List<Option> list = new List<Option>();
		GetMenuOptions(this, list, player);
		EntityComponentBase[] componentsInChildren = GetComponentsInChildren<EntityComponentBase>();
		EntityComponentBase[] array = componentsInChildren;
		foreach (EntityComponentBase obj in array)
		{
			GetMenuOptions(obj, list, player);
		}
		cachedMenuOptions = list.ToArray();
		return cachedMenuOptions;
	}

	private static void GetMenuOptions(UnityEngine.Object obj, List<Option> list, BasePlayer player)
	{
		EntityMenuHost entityMenuHost = Attribute.GetCustomAttribute(obj.GetType(), typeof(EntityMenuHost)) as EntityMenuHost;
		if (entityMenuHost == null)
		{
			return;
		}
		MethodInfo[] methods = obj.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			Menu menu = Attribute.GetCustomAttribute(methodInfo, typeof(Menu)) as Menu;
			if (menu == null)
			{
				continue;
			}
			MethodInfo methodCopy = methodInfo;
			Func<bool> func = null;
			Menu.ShowIf testAttr = Attribute.GetCustomAttribute(methodInfo, typeof(Menu.ShowIf)) as Menu.ShowIf;
			if (testAttr != null)
			{
				MethodInfo testFunc = methods.FirstOrDefault((MethodInfo x) => x.Name == testAttr.test);
				if (testFunc == null)
				{
					UnityEngine.Debug.LogWarning("Couldn't find function: " + testAttr.test, obj);
					continue;
				}
				func = (() => (bool)testFunc.Invoke(obj, new object[1]
				{
					player
				}));
			}
			Action function = delegate
			{
				if (!(obj == null) && !(player == null))
				{
					methodCopy.Invoke(obj, new object[1]
					{
						player
					});
				}
			};
			if (!string.IsNullOrEmpty(menu.optionsVariable))
			{
				FieldInfo field = obj.GetType().GetField(menu.optionsVariable, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					Menu.Option option = (Menu.Option)field.GetValue(obj);
					list.Add(new Option
					{
						title = option.name.token,
						desc = option.description.token,
						iconSprite = option.icon,
						disabled = (func != null && !func()),
						testEnable = func,
						function = function
					});
					continue;
				}
			}
			Menu.Description description = Attribute.GetCustomAttribute(methodInfo, typeof(Menu.Description)) as Menu.Description;
			Menu.Icon icon = Attribute.GetCustomAttribute(methodInfo, typeof(Menu.Icon)) as Menu.Icon;
			Option option2 = default(Option);
			Option option3 = option2;
			option3.title = menu.phrase;
			option3.disabled = (func != null && !func());
			option3.testEnable = func;
			option3.function = function;
			option2 = option3;
			if (description != null)
			{
				option2.desc = description.token;
			}
			if (icon != null)
			{
				option2.icon = icon.icon;
			}
			list.Add(option2);
		}
	}

	public MovementModify GetMovementModify()
	{
		MovementModify result = default(MovementModify);
		result.drag = 0f;
		if (triggers == null)
		{
			return result;
		}
		foreach (TriggerBase trigger in triggers)
		{
			TriggerMovement triggerMovement = trigger as TriggerMovement;
			if (!(triggerMovement == null))
			{
				result.drag = Mathf.Max(triggerMovement.movementModify.drag, result.drag);
			}
		}
		return result;
	}

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		hasEntityMenus = (GetType().GetCustomAttributes(typeof(EntityMenuHost), inherit: true).Length > 0);
		if (!hasEntityMenus)
		{
			EntityComponentBase[] componentsInChildren = GetComponentsInChildren<EntityComponentBase>();
			foreach (EntityComponentBase entityComponentBase in componentsInChildren)
			{
				hasEntityMenus = (entityComponentBase.GetType().GetCustomAttributes(typeof(EntityMenuHost), inherit: true).Length > 0);
				if (hasEntityMenus)
				{
					break;
				}
			}
		}
		UpdatePositionFromNetwork(base.transform.position);
		UpdateRotationFromNetwork(base.transform.rotation);
	}

	public void OnPositionalFromNetwork(float time, Vector3 vPos, Vector3 vAng)
	{
		Quaternion quaternion = Quaternion.Euler(vAng);
		if (!ShouldLerp())
		{
			UpdatePositionFromNetwork(vPos);
			UpdateRotationFromNetwork(quaternion);
		}
		else if (!(lastPositionTime >= (double)time))
		{
			lastPositionTime = time;
			if (positionLerp == null)
			{
				base.transform.position = vPos;
				base.transform.rotation = quaternion;
			}
			StartLerping(time);
			if (positionLerp != null)
			{
				positionLerp.Snapshot(time, vPos, quaternion);
			}
		}
	}

	public void StartLerping(float time)
	{
		if (positionLerp == null)
		{
			positionLerp = base.gameObject.AddComponent<PositionLerp>();
			positionLerp.Initialize(this);
			positionLerp.srcEntity = this;
		}
		if (!positionLerp.enabled)
		{
			positionLerp.enabled = true;
		}
	}

	public virtual bool ShouldLerp()
	{
		return syncPosition;
	}

	public virtual void UpdatePositionFromNetwork(Vector3 vPos)
	{
		if (!(base.transform.position == vPos))
		{
			base.transform.position = vPos;
		}
	}

	public virtual void UpdateRotationFromNetwork(Quaternion qRot)
	{
		if (!(base.transform.rotation == qRot))
		{
			base.transform.rotation = qRot;
		}
	}

	public virtual void DoDestroyEffects(DestroyMode mode, Message msg)
	{
		if (mode != 0 && mode == DestroyMode.Gib)
		{
			base.gameObject.CustomGib(base.gameObject, base.gameObject);
		}
	}

	public Model GetModel()
	{
		return model;
	}

	public virtual Transform[] GetBones()
	{
		return null;
	}

	public virtual Transform FindBone(string strName)
	{
		if ((bool)model)
		{
			return model.FindBone(strName);
		}
		return base.transform;
	}

	public virtual Transform FindClosestBone(Vector3 worldPos)
	{
		if ((bool)model)
		{
			return model.FindClosestBone(worldPos);
		}
		return base.transform;
	}

	internal override void DoNetworkDestroy()
	{
		base.DoNetworkDestroy();
		StopParentFollowing();
	}

	private void UpdateDisableState()
	{
		if (wasDisabled != IsDisabled())
		{
			EntityDisabled entityDisabled = base.gameObject.GetComponent<EntityDisabled>();
			if (entityDisabled == null)
			{
				entityDisabled = base.gameObject.AddComponent<EntityDisabled>();
			}
			entityDisabled.SetStatus(IsDisabled());
			wasDisabled = IsDisabled();
		}
	}

	public override void PostNetworkUpdate()
	{
		base.PostNetworkUpdate();
		UpdateParenting();
		BroadcastMessage("OnPostNetworkUpdate", this, SendMessageOptions.DontRequireReceiver);
		UpdateDisableState();
	}

	public virtual void OnBecameRagdoll(Ragdoll rdoll)
	{
		if (model != null)
		{
			model.gameObject.SetActive(value: false);
		}
		ragdoll = rdoll;
	}

	public virtual Info GetMenuInformation(GameObject primaryObject, BasePlayer player)
	{
		Option[] menuItems = GetMenuItems(player);
		if (menuItems == null || menuItems.Length == 0)
		{
			return null;
		}
		Info info = new Info();
		info.action = menuItems[0].title;
		info.icon = menuItems[0].icon;
		info.iconSprite = menuItems[0].iconSprite;
		info.hasMoreOptions = (menuItems.Length > 1);
		return info;
	}

	public virtual Option[] GetMenuItems(BasePlayer player)
	{
		if (hasEntityMenus)
		{
			return GetEntityMenu(player);
		}
		return null;
	}

	public void SetModel(Model mdl)
	{
		if (!(model == mdl))
		{
			model = mdl;
			UpdateParenting();
			UpdateChildren();
		}
	}

	public virtual void OnUse(BasePlayer player)
	{
		Option[] menuItems = GetMenuItems(player);
		if (menuItems != null && menuItems.Length != 0 && !menuItems[0].disabled)
		{
			menuItems[0].function();
		}
	}

	public virtual void OnUseHeld(BasePlayer player)
	{
		Option[] menuItems = GetMenuItems(player);
		if (menuItems != null && menuItems.Length != 0)
		{
			if (menuItems.Length == 1)
			{
				menuItems[0].function();
			}
			else
			{
				ContextMenuUI.Open(menuItems, ContextMenuUI.MenuType.Use);
			}
		}
	}

	public virtual void OnRendered()
	{
	}

	internal override void DoClientDestroy()
	{
		base.DoClientDestroy();
		if (!addedToParentEntity.IsValid())
		{
			return;
		}
		if (addedToParentEntity.cl_children != null)
		{
			addedToParentEntity.cl_children.Remove(this);
			if (addedToParentEntity.cl_children.Count == 0)
			{
				addedToParentEntity.cl_children = null;
			}
		}
		addedToParentEntity = null;
	}

	internal virtual Transform GetEyeTransform()
	{
		return model.eyeBone;
	}

	public virtual void NearToCameraUpdate()
	{
	}

	public virtual void NearToCameraEnter()
	{
		isNearToCamera = true;
	}

	public virtual void NearToCameraLeave()
	{
		isNearToCamera = false;
	}

	public virtual bool NeedsCrosshair()
	{
		return GetMenuInformation(base.gameObject, BasePlayer.LocalPlayer) != null;
	}

	public virtual void DebugClient(int rep, float time)
	{
	}

	public void OnDebugStart()
	{
		EntityDebug entityDebug = base.gameObject.GetComponent<EntityDebug>();
		if (entityDebug == null)
		{
			entityDebug = base.gameObject.AddComponent<EntityDebug>();
		}
		entityDebug.enabled = true;
	}

	public bool HasFlag(Flags f)
	{
		return (flags & f) == f;
	}

	public bool IsOn()
	{
		return HasFlag(Flags.On);
	}

	public bool IsOpen()
	{
		return HasFlag(Flags.Open);
	}

	public bool IsOnFire()
	{
		return HasFlag(Flags.OnFire);
	}

	public bool IsLocked()
	{
		return HasFlag(Flags.Locked);
	}

	public bool IsDebugging()
	{
		return HasFlag(Flags.Debugging);
	}

	public bool IsDisabled()
	{
		return HasFlag(Flags.Disabled);
	}

	public virtual void OnFlagsChanged(Flags old, Flags next)
	{
		if (IsDebugging() && (old & Flags.Debugging) != (next & Flags.Debugging))
		{
			OnDebugStart();
		}
	}

	public void RequestFileFromServer(uint id, FileStorage.Type type, string responseFunction = "Cl_ReceiveFilePng")
	{
		ServerRPC("SV_RequestFile", id, (byte)type, StringPool.Get(responseFunction));
	}

	[RPC_Client]
	public void Cl_ReceiveFilePng(RPCMessage msg)
	{
		uint num = msg.read.UInt32();
		byte[] data = msg.read.BytesWithSize();
		if (FileStorage.client.Store(data, FileStorage.Type.png) != num)
		{
			UnityEngine.Debug.LogWarning("Client/Server FileStorage CRC differs");
		}
	}

	public BaseEntity GetParentEntity()
	{
		return parentEntity.Get(base.isServer);
	}

	public void UpdateBoneFollower()
	{
		BaseEntity baseEntity = parentEntity.Get(base.isServer);
		if (baseEntity.IsValid())
		{
			string strName = StringPool.Get(parentBone);
			bool flag = parentBone == StringPool.closest;
			BoneFollower boneFollower = base.gameObject.GetComponent<BoneFollower>();
			if (boneFollower == null)
			{
				boneFollower = base.gameObject.AddComponent<BoneFollower>();
			}
			if (flag)
			{
				Vector3 vector = baseEntity.transform.localToWorldMatrix.MultiplyPoint(parentLocalPos);
				Quaternion rhs = baseEntity.transform.rotation * parentLocalRot;
				boneFollower.bone = baseEntity.FindClosestBone(vector);
				boneFollower.offset = boneFollower.bone.worldToLocalMatrix.MultiplyPoint(vector);
				boneFollower.rotationOffset = Quaternion.Inverse(boneFollower.bone.rotation) * rhs;
			}
			else
			{
				boneFollower.bone = baseEntity.FindBone(strName);
				boneFollower.offset = Vector3.zero;
				boneFollower.rotationOffset = Quaternion.identity;
			}
		}
	}

	public void StartParentFollowing()
	{
		UpdateBoneFollower();
	}

	public void StopParentFollowing()
	{
		BoneFollower component = base.gameObject.GetComponent<BoneFollower>();
		if (!(component == null))
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public void UpdateChildren()
	{
		if (cl_children != null)
		{
			foreach (BaseEntity cl_child in cl_children)
			{
				if (cl_child.IsValid())
				{
					cl_child.UpdateParenting();
				}
			}
		}
	}

	public void UpdateParenting()
	{
		if (addedToParentEntity != parentEntity.Get(base.isServer))
		{
			if (addedToParentEntity.IsValid() && addedToParentEntity.cl_children != null)
			{
				addedToParentEntity.cl_children.Remove(this);
				if (addedToParentEntity.cl_children.Count == 0)
				{
					addedToParentEntity.cl_children = null;
				}
			}
			addedToParentEntity = parentEntity.Get(base.isServer);
			if (addedToParentEntity.IsValid())
			{
				if (addedToParentEntity.cl_children == null)
				{
					addedToParentEntity.cl_children = new List<BaseEntity>();
				}
				addedToParentEntity.cl_children.Add(this);
			}
		}
		if (parentEntity.IsValid(base.isServer))
		{
			StartParentFollowing();
			return;
		}
		StopParentFollowing();
		if (parentEntity.uid != 0)
		{
			Invoke("UpdateParenting", 1f);
		}
	}

	public void ServerRPC(SendMethod sendMethod, byte channel, string funcName, params object[] obj)
	{
		if (Net.cl != null && Net.cl.IsConnected() && net != null && Net.cl.write.Start())
		{
			Net.cl.write.PacketID(Message.Type.RPCMessage);
			Net.cl.write.UInt32(net.ID);
			Net.cl.write.UInt32(StringPool.Get(funcName));
			if (obj != null && obj.Length > 0)
			{
				Net.cl.write.Objects(obj);
			}
			Net.cl.write.Send(new SendInfo(broadcast: true));
		}
	}

	public void ServerRPC(string funcName, params object[] obj)
	{
		ServerRPC(SendMethod.Reliable, 0, funcName, obj);
	}

	public void CL_RPCMessage(uint nameID, ulong sourceConnection, Message message)
	{
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.userID == sourceConnection && client.prediction)
		{
			return;
		}
		RPCCache rPCCache = FindRPCMessage(nameID);
		if (rPCCache != null && rPCCache.isClient)
		{
			if (message.read.length > 1000)
			{
			}
			RPCMessage rPCMessage = default(RPCMessage);
			rPCMessage.connection = message.connection;
			rPCMessage.read = message.read;
			rPCMessage.time = message.time;
			RPCMessage obj = rPCMessage;
			try
			{
				rPCCache.action(obj);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[CL_RPCMessage] " + rPCCache.name + " - " + ex.Message);
				UnityEngine.Debug.LogException(ex);
			}
		}
	}

	private CallInfo FindMethod(string name)
	{
		Type type = GetType();
		do
		{
			MethodInfo method = type.GetMethod(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod, null, new Type[1]
			{
				typeof(RPCMessage)
			}, null);
			if (method != null)
			{
				CallInfo result = default(CallInfo);
				result.method = method;
				result.thisObject = this;
				return result;
			}
			type = type.BaseType;
		}
		while (type != null);
		EntityComponentBase[] components = GetComponents<EntityComponentBase>();
		foreach (EntityComponentBase entityComponentBase in components)
		{
			MethodInfo method2 = entityComponentBase.GetType().GetMethod(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod, null, new Type[1]
			{
				typeof(RPCMessage)
			}, null);
			if (method2 != null)
			{
				CallInfo result2 = default(CallInfo);
				result2.method = method2;
				result2.thisObject = entityComponentBase;
				return result2;
			}
		}
		return default(CallInfo);
	}

	public RPCCache FindRPCMessage(uint nameID)
	{
		if (rpcCache != null && rpcCache.TryGetValue(nameID, out RPCCache value))
		{
			return value;
		}
		string text = StringPool.Get(nameID);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		CallInfo callInfo = FindMethod(text);
		if (callInfo.method == null)
		{
			UnityEngine.Debug.LogWarning("Couldn't find RPC method " + text + " -> " + GetType(), base.gameObject);
			return null;
		}
		RPCCache rPCCache = new RPCCache();
		rPCCache.name = text;
		object[] customAttributes = callInfo.method.GetCustomAttributes(inherit: true);
		rPCCache.isClient = customAttributes.Any((object x) => x is RPC_Client);
		rPCCache.action = delegate(RPCMessage rpcMsg)
		{
			if (callInfo.thisObject != null)
			{
				callInfo.method.Invoke(callInfo.thisObject, new object[1]
				{
					rpcMsg
				});
			}
		};
		if (rpcCache == null)
		{
			rpcCache = new Dictionary<uint, RPCCache>();
		}
		rpcCache.Add(nameID, rPCCache);
		return rPCCache;
	}

	public void SendSignalBroadcast(Signal signal)
	{
		ServerRPC("BroadcastSignalFromClient", (int)signal);
		if (client.prediction)
		{
			OnSignal(signal);
		}
	}

	[RPC_Client]
	private void SignalFromServer(RPCMessage msg)
	{
		Signal signal = (Signal)msg.read.Int32();
		OnSignal(signal);
	}

	public virtual void OnSignal(Signal signal)
	{
	}

	public bool HasAnySlot()
	{
		for (int i = 0; i < entitySlots.Length; i++)
		{
			if (entitySlots[i].IsValid(base.isServer))
			{
				return true;
			}
		}
		return false;
	}

	public BaseEntity GetSlot(Slot slot)
	{
		return entitySlots[(int)slot].Get(base.isServer);
	}

	public virtual bool HasSlot(Slot slot)
	{
		return false;
	}

	public virtual BasePlayer ToPlayer()
	{
		return null;
	}

	public override void InitShared()
	{
		base.InitShared();
	}

	public virtual bool EnterTrigger(TriggerBase trigger)
	{
		if (triggers == null)
		{
			triggers = new List<TriggerBase>();
		}
		triggers.Add(trigger);
		return true;
	}

	public virtual void LeaveTrigger(TriggerBase trigger)
	{
		if (triggers != null)
		{
			triggers.Remove(trigger);
		}
	}

	public void RemoveFromTriggers()
	{
		if (triggers != null)
		{
			TriggerBase[] array = triggers.ToArray();
			foreach (TriggerBase triggerBase in array)
			{
				triggerBase.RemoveEntity(this);
			}
		}
	}

	internal virtual float WaterFactor()
	{
		return WaterLevel.Factor(GetComponent<Collider>());
	}

	public virtual float Stability()
	{
		return -1f;
	}

	public virtual float Health()
	{
		return 0f;
	}

	public virtual float MaxHealth()
	{
		return 0f;
	}

	public virtual void OnAttacked(HitInfo info)
	{
	}

	public bool TestAttack(HitInfo info)
	{
		if (info.Initiator == null)
		{
			return true;
		}
		BasePlayer basePlayer = info.Initiator.ToPlayer();
		if (basePlayer == null)
		{
			return true;
		}
		float num = Vector3.Distance(base.transform.position, info.HitPositionWorld);
		if (num > 20f)
		{
			return false;
		}
		if (!basePlayer.IsAlive())
		{
			return false;
		}
		return true;
	}

	public virtual Item GetItem()
	{
		return null;
	}

	public virtual void GiveItem(Item item)
	{
		item.Remove(0f);
	}

	public virtual bool CanBeLooted(BasePlayer player)
	{
		return true;
	}

	public bool Is<T>(Func<T, bool> test) where T : BaseEntity
	{
		if (this is T)
		{
			return test(this as T);
		}
		return false;
	}

	public virtual BaseEntity GetEntity()
	{
		return this;
	}

	public override string ToString()
	{
		return string.Format("{1}[{0}]", (net != null) ? net.ID : 0u, LookupPrefabName());
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseEntity != null)
		{
			ProtoBuf.BaseEntity baseEntity = info.msg.baseEntity;
			Flags old = flags;
			flags = (Flags)baseEntity.flags;
			OnFlagsChanged(old, flags);
			if (info.fromDisk)
			{
				if (baseEntity.pos.IsNaNOrInfinity())
				{
					UnityEngine.Debug.LogWarning(ToString() + " has broken position - " + baseEntity.pos);
					baseEntity.pos = Vector3.zero;
				}
				base.transform.position = baseEntity.pos;
				base.transform.rotation = Quaternion.Euler(baseEntity.rot);
			}
			else
			{
				OnPositionalFromNetwork(info.time, baseEntity.pos, baseEntity.rot);
			}
		}
		if (info.msg.entitySlots != null)
		{
			entitySlots[0].uid = info.msg.entitySlots.slotLock;
		}
		if (info.msg.parent != null)
		{
			parentEntity.uid = info.msg.parent.uid;
			parentBone = info.msg.parent.bone;
			parentLocalPos = info.msg.baseEntity.pos;
			parentLocalRot = Quaternion.Euler(info.msg.baseEntity.rot);
		}
		else
		{
			parentEntity.uid = 0u;
			parentBone = 0u;
		}
	}
}
