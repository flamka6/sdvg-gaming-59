// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerLoot
using ProtoBuf;
using System;
using System.Collections.Generic;

public class PlayerLoot : EntityComponent<BasePlayer>
{
	public BaseEntity entitySource;

	public Item itemSource;

	public List<ItemContainer> containers = new List<ItemContainer>();

	[NonSerialized]
	private EntityRef clientEntity;

	public bool IsLooting()
	{
		return containers.Count > 0;
	}

	public void Clear()
	{
		if (IsLooting())
		{
			containers.Clear();
			entitySource = null;
			itemSource = null;
		}
	}

	public ItemContainer FindContainer(uint id)
	{
		if (!IsLooting())
		{
			return null;
		}
		foreach (ItemContainer container in containers)
		{
			if (container.uid == id)
			{
				return container;
			}
		}
		return null;
	}

	public Item FindItem(uint id)
	{
		if (!IsLooting())
		{
			return null;
		}
		foreach (ItemContainer container in containers)
		{
			Item item = container.FindItemByUID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		return null;
	}

	public BaseEntity GetClientEntity()
	{
		return clientEntity.Get(serverside: false);
	}

	public void ClientInit(BasePlayer owner)
	{
	}

	[BaseEntity.RPC_Client]
	private void UpdateLoot(BaseEntity.RPCMessage rpc)
	{
		PlayerUpdateLoot playerUpdateLoot = PlayerUpdateLoot.Deserialize(rpc.read.BytesWithSize());
		if (playerUpdateLoot.containers.Count == 0)
		{
			Clear();
			return;
		}
		containers.Clear();
		foreach (ProtoBuf.ItemContainer container in playerUpdateLoot.containers)
		{
			ItemContainer itemContainer = new ItemContainer();
			itemContainer.Load(container);
			containers.Add(itemContainer);
		}
		clientEntity.uid = playerUpdateLoot.entityID;
		LocalPlayer.OnInventoryChanged();
	}
}
