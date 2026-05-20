// DecompilerFi decompiler from Assembly-CSharp.dll class: WorldItem
using GameMenu;
using ProtoBuf;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WorldItem : BaseEntity
{
	public bool allowPickup = true;

	public Item item;

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		if (item != null)
		{
			BroadcastMessage("OnItemChanged", item, SendMessageOptions.DontRequireReceiver);
		}
		Rigidbody component = GetComponent<Rigidbody>();
		if ((bool)component)
		{
			component.isKinematic = true;
		}
	}

	[RPC_Client]
	public void UpdateItem(RPCMessage packet)
	{
		UpdateItem updateItem = ProtoBuf.UpdateItem.Deserialize(packet.read.BytesWithSize());
		item = ItemManager.Load(updateItem.item, item, isServer: false);
		item.isServer = base.isServer;
		if (item != null)
		{
			BroadcastMessage("OnItemChanged", item, SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual Vector3 IdealMenuPosition(BasePlayer playerUser)
	{
		Collider component = GetComponent<Collider>();
		if (!component)
		{
			return base.transform.position;
		}
		if (component.Raycast(playerUser.eyes.Ray(), out RaycastHit hitInfo, 10f))
		{
			return hitInfo.point;
		}
		return component.ClosestPointOnBounds(playerUser.eyes.position);
	}

	public override Info GetMenuInformation(GameObject primaryObject, BasePlayer player)
	{
		if (item == null)
		{
			return base.GetMenuInformation(primaryObject, player);
		}
		Option[] menuItems = GetMenuItems(player);
		if (menuItems.Length == 0)
		{
			return null;
		}
		Info info = new Info();
		info.action = menuItems[0].title;
		info.icon = menuItems[0].icon;
		info.iconSprite = menuItems[0].iconSprite;
		info.hasMoreOptions = false;
		if (menuItems.Length == 1)
		{
			if (info.icon == "pickup")
			{
				info.action = item.info.displayName.token;
			}
			return info;
		}
		info.hasMoreOptions = true;
		return info;
	}

	public override Option[] GetMenuItems(BasePlayer player)
	{
		Option[] menuItems = base.GetMenuItems(player);
		if (item == null)
		{
			return menuItems;
		}
		List<Option> list = null;
		if (menuItems != null)
		{
			list = menuItems.ToList();
		}
		if (list == null)
		{
			list = new List<Option>();
		}
		if (allowPickup)
		{
			Option option = default(Option);
			option.title = "pick_up";
			option.icon = "pickup";
			option.function = delegate
			{
				ServerRPC("Pickup");
			};
			list.Add(option);
		}
		return list.ToArray();
	}

	internal override void DoClientDestroy()
	{
		base.DoClientDestroy();
		RemoveItem();
	}

	public override Item GetItem()
	{
		return item;
	}

	public virtual void InitializeItem(Item in_item)
	{
		if (item != null)
		{
			RemoveItem();
		}
		item = in_item;
		if (item != null)
		{
			item.OnDirty += OnItemDirty;
			base.name = item.info.shortname + " (world)";
			item.SetWorldEntity(this);
			OnItemDirty(item);
		}
	}

	public virtual void RemoveItem()
	{
		if (item != null)
		{
			item.OnDirty -= OnItemDirty;
			item = null;
		}
	}

	protected virtual void OnItemDirty(Item in_item)
	{
		Assert.Test(item == in_item, "WorldItem:OnItemDirty - dirty item isn't ours!");
		if (item != null)
		{
			BroadcastMessage("OnItemChanged", item, SendMessageOptions.DontRequireReceiver);
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.worldItem != null && info.msg.worldItem.item != null)
		{
			Item item = ItemManager.Load(info.msg.worldItem.item, this.item, base.isServer);
			if (item != null)
			{
				InitializeItem(item);
			}
			else
			{
				item.isServer = base.isServer;
			}
		}
	}
}
