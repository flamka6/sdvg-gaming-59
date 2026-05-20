// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerInventory
using ProtoBuf;
using Rust;
using System.Collections.Generic;

public class PlayerInventory : EntityComponent<BasePlayer>
{
	public enum Type
	{
		Main,
		Belt,
		Wear
	}

	public ItemContainer containerMain;

	public ItemContainer containerBelt;

	public ItemContainer containerWear;

	public ItemCrafter crafting;

	public PlayerLoot loot;

	public override void Awake()
	{
		base.Awake();
		containerMain = new ItemContainer();
		containerBelt = new ItemContainer();
		containerWear = new ItemContainer();
		crafting = GetComponent<ItemCrafter>();
		crafting.AddContainer(containerMain);
		crafting.AddContainer(containerBelt);
		loot = GetComponent<PlayerLoot>();
		if (!loot)
		{
			loot = base.gameObject.AddComponent<PlayerLoot>();
		}
	}

	public void DoDestroy()
	{
		if (containerMain != null)
		{
			containerMain.Kill();
			containerMain = null;
		}
		if (containerBelt != null)
		{
			containerBelt.Kill();
			containerBelt = null;
		}
		if (containerWear != null)
		{
			containerWear.Kill();
			containerWear = null;
		}
	}

	public void ClientInit(BasePlayer owner)
	{
		containerMain.playerOwner = base.baseEntity;
		containerBelt.playerOwner = base.baseEntity;
		containerWear.playerOwner = base.baseEntity;
		loot.ClientInit(base.baseEntity);
		GlobalMessages.onInventoryChanged.Call();
	}

	[BaseEntity.RPC_Client]
	private void UpdatedItemContainer(BaseEntity.RPCMessage packet)
	{
		UpdateItemContainer updateItemContainer = UpdateItemContainer.Deserialize(packet.read.BytesWithSize());
		ItemContainer itemContainer = FindContainerByEnumID((Type)updateItemContainer.type);
		if (itemContainer != null)
		{
			if (updateItemContainer.container.Count > 0)
			{
				itemContainer.Load(updateItemContainer.container[0]);
			}
			if (itemContainer == containerWear)
			{
				base.baseEntity.Cl_ClothingChanged();
			}
			if (base.baseEntity.IsLocalPlayer())
			{
				LocalPlayer.OnInventoryChanged();
			}
		}
	}

	public Item FindItemUID(uint id)
	{
		if (containerMain != null)
		{
			Item item = containerMain.FindItemByUID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (containerBelt != null)
		{
			Item item2 = containerBelt.FindItemByUID(id);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (containerWear != null)
		{
			Item item3 = containerWear.FindItemByUID(id);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return loot.FindItem(id);
	}

	public Item FindItemID(string itemName)
	{
		ItemDefinition itemDefinition = ItemManager.FindItemDefinition(itemName);
		if (itemDefinition == null)
		{
			return null;
		}
		return FindItemID(itemDefinition.itemid);
	}

	public Item FindItemID(int id)
	{
		if (containerMain != null)
		{
			Item item = containerMain.FindItemByItemID(id);
			if (item != null && item.IsValid())
			{
				return item;
			}
		}
		if (containerBelt != null)
		{
			Item item2 = containerBelt.FindItemByItemID(id);
			if (item2 != null && item2.IsValid())
			{
				return item2;
			}
		}
		if (containerWear != null)
		{
			Item item3 = containerWear.FindItemByItemID(id);
			if (item3 != null && item3.IsValid())
			{
				return item3;
			}
		}
		return null;
	}

	public List<Item> FindItemIDs(int id)
	{
		List<Item> list = new List<Item>();
		if (containerMain != null)
		{
			list.AddRange(containerMain.FindItemsByItemID(id));
		}
		if (containerBelt != null)
		{
			list.AddRange(containerBelt.FindItemsByItemID(id));
		}
		if (containerWear != null)
		{
			list.AddRange(containerWear.FindItemsByItemID(id));
		}
		return list;
	}

	public ItemContainer FindContainer(uint id)
	{
		if (containerMain != null && containerMain.uid == id)
		{
			return containerMain;
		}
		if (containerBelt != null && containerBelt.uid == id)
		{
			return containerBelt;
		}
		if (containerWear != null && containerWear.uid == id)
		{
			return containerWear;
		}
		return loot.FindContainer(id);
	}

	public ItemContainer FindContainerByEnumID(Type id)
	{
		switch (id)
		{
		case Type.Main:
			return containerMain;
		case Type.Belt:
			return containerBelt;
		case Type.Wear:
			return containerWear;
		default:
			return null;
		}
	}

	public void Load(ProtoBuf.PlayerInventory msg)
	{
		if (msg.invMain != null)
		{
			containerMain.Load(msg.invMain);
		}
		if (msg.invBelt != null)
		{
			containerBelt.Load(msg.invBelt);
		}
		if (msg.invWear != null)
		{
			containerWear.Load(msg.invWear);
		}
		if ((bool)base.baseEntity && base.baseEntity.isClient && base.baseEntity.IsLocalPlayer())
		{
			LocalPlayer.OnInventoryChanged();
		}
	}

	public int GetAmount(int itemid)
	{
		if (itemid == 0)
		{
			return 0;
		}
		int num = 0;
		num += containerMain.GetAmount(itemid, onlyUsableAmounts: true);
		num += containerBelt.GetAmount(itemid, onlyUsableAmounts: true);
		return num + containerWear.GetAmount(itemid, onlyUsableAmounts: true);
	}

	public Item[] AllItems()
	{
		List<Item> list = new List<Item>();
		list.AddRange(containerMain.itemList);
		list.AddRange(containerBelt.itemList);
		list.AddRange(containerWear.itemList);
		return list.ToArray();
	}

	public void FindAmmo(List<Item> list, AmmoTypes ammoType)
	{
		containerMain.FindAmmo(list, ammoType);
		containerBelt.FindAmmo(list, ammoType);
	}

	public bool HasAmmo(AmmoTypes ammoType)
	{
		return containerMain.HasAmmo(ammoType) | containerBelt.HasAmmo(ammoType);
	}
}
