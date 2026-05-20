// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseNetworkable
using Network;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class BaseNetworkable : MonoBehaviour
{
	public class SaveInfo
	{
		public Entity msg = new Entity();

		public bool forDisk;

		public Connection forConnection;
	}

	public class LoadInfo
	{
		public Entity msg;

		public bool fromDisk;

		public float time;
	}

	public class EntityRealm
	{
		private Dictionary<uint, BaseNetworkable> entityList = new Dictionary<uint, BaseNetworkable>();

		public int Count => entityList.Count;

		public BaseNetworkable Find(uint uid)
		{
			BaseNetworkable value = null;
			if (!entityList.TryGetValue(uid, out value))
			{
				return null;
			}
			return value;
		}

		public void RegisterID(BaseNetworkable ent)
		{
			if (ent.net != null)
			{
				entityList[ent.net.ID] = ent;
			}
		}

		public void UnregisterID(BaseNetworkable ent)
		{
			if (ent.net != null)
			{
				entityList.Remove(ent.net.ID);
			}
		}

		public List<BaseNetworkable> FindInGroup(uint uid)
		{
			List<BaseNetworkable> list = new List<BaseNetworkable>();
			foreach (KeyValuePair<uint, BaseNetworkable> entity in entityList)
			{
				if (entity.Value.net != null && entity.Value.net.group != null && entity.Value.net.group.ID == uid)
				{
					list.Add(entity.Value);
				}
			}
			return list;
		}

		public List<BaseNetworkable> All()
		{
			return (from x in entityList
				select x.Value).ToList();
		}
	}

	public enum DestroyMode : byte
	{
		None,
		Gib
	}

	[NonSerialized]
	public bool IsClientInitialized;

	[HideInInspector]
	public uint prefabID;

	public Networkable net;

	internal int creationFrame;

	public static EntityRealm clientEntities = new EntityRealm();

	private bool isServersideEntity = true;

	public bool isServer => isServersideEntity;

	public bool isClient
	{
		get
		{
			return !isServer;
		}
		set
		{
			isServersideEntity = !value;
		}
	}

	public void ClientSpawn(Entity info)
	{
		InitShared();
		ClientInit(info);
		PostInitShared();
	}

	public virtual void ClientInit(Entity info)
	{
		isServersideEntity = false;
		IsClientInitialized = true;
		PreNetworkUpdate();
		LoadInfo loadInfo = new LoadInfo();
		loadInfo.msg = info;
		Load(loadInfo);
		Assert.Test(net != null, ".net is null!");
		clientEntities.RegisterID(this);
		Net.cl.SetupNetworkable(net);
		PostNetworkUpdate();
	}

	public void OnNetworkUpdate(Entity entity, float time)
	{
		if (!(base.gameObject == null) && !(base.transform == null))
		{
			LoadInfo loadInfo = new LoadInfo();
			loadInfo.msg = entity;
			loadInfo.time = time;
			PreNetworkUpdate();
			Load(loadInfo);
			PostNetworkUpdate();
		}
	}

	public virtual void PreNetworkUpdate()
	{
	}

	public virtual void PostNetworkUpdate()
	{
	}

	public void NetworkDestroy()
	{
		if (net != null)
		{
			BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
			DoNetworkDestroy();
			clientEntities.UnregisterID(this);
			net.Destroy();
			net = null;
			StopAllCoroutines();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	internal virtual void DoClientDestroy()
	{
		clientEntities.UnregisterID(this);
	}

	internal virtual void DoNetworkDestroy()
	{
	}

	public string LookupPrefabName()
	{
		return StringPool.Get(prefabID);
	}

	public string LookupShortPrefabName()
	{
		return Path.GetFileName(LookupPrefabName());
	}

	public virtual void Awake()
	{
	}

	public virtual void InitShared()
	{
	}

	public virtual void PostInitShared()
	{
	}

	public virtual void DestroyShared()
	{
	}

	protected void OnDestroy()
	{
		if (isClient)
		{
			DestroyShared();
			DoClientDestroy();
		}
	}

	public virtual void Spawn(bool networked = true)
	{
	}

	public virtual void Load(LoadInfo info)
	{
		if (info.msg.baseNetworkable != null)
		{
			ProtoBuf.BaseNetworkable baseNetworkable = info.msg.baseNetworkable;
			if (prefabID != baseNetworkable.prefabID)
			{
				UnityEngine.Debug.LogError("Prefab IDs don't match! " + prefabID + "/" + baseNetworkable.prefabID + " -> " + base.gameObject, base.gameObject);
			}
			if (isClient && net == null)
			{
				net = Net.cl.CreateNetworkable(baseNetworkable.uid, baseNetworkable.group);
				net.owner = this;
			}
		}
	}
}
